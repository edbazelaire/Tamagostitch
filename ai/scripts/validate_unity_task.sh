#!/usr/bin/env bash
set -euo pipefail

PROJECT_PATH="${1:-.}"
TASK_FILE="${2:-${AI_TASK_FILE:-}}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$PROJECT_PATH" && pwd)"
ARTIFACTS="$ROOT_DIR/artifacts/ai-validation"
mkdir -p "$ARTIFACTS"
VALIDATION_MODE="${AI_UNITY_VALIDATION_MODE:-auto}"
if [[ -n "$TASK_FILE" && ! -f "$TASK_FILE" && -f "$ROOT_DIR/$TASK_FILE" ]]; then
  TASK_FILE="$ROOT_DIR/$TASK_FILE"
fi

if command -v python3 >/dev/null 2>&1; then
  PYTHON_BIN="python3"
elif command -v python >/dev/null 2>&1; then
  PYTHON_BIN="python"
else
  echo "[AI Validation] Python executable not found"
  exit 1
fi

echo "[AI Validation] Project: $ROOT_DIR"
echo "[AI Validation] Artifacts: $ARTIFACTS"
if [[ -n "$TASK_FILE" ]]; then
  echo "[AI Validation] Task: $TASK_FILE"
fi

notify_status() {
  local status="$1"
  local title="$2"
  local args=(
    "$PYTHON_BIN" "$SCRIPT_DIR/notify_ai_status.py"
    --status "$status"
    --project "Tamagostitch"
    --title "$title"
    --artifacts "$ARTIFACTS"
  )
  if [[ -n "$TASK_FILE" ]]; then
    args+=(--task-file "$TASK_FILE")
  fi
  "${args[@]}" || true
}

project_appears_open() {
  [[ -f "$ROOT_DIR/Temp/UnityLockfile" ]]
}

if [[ "$VALIDATION_MODE" == "auto" ]] && project_appears_open; then
  VALIDATION_MODE="open-editor"
fi

if [[ "$VALIDATION_MODE" == "open-editor" ]]; then
  OPEN_EDITOR_EVIDENCE="$ARTIFACTS/open-editor-validation.json"
  if [[ -f "$OPEN_EDITOR_EVIDENCE" ]]; then
    if [[ -n "$TASK_FILE" ]]; then
      if ! "$PYTHON_BIN" - "$OPEN_EDITOR_EVIDENCE" "$TASK_FILE" <<'PY'
import json
import sys

evidence_path, requested_task = sys.argv[1], sys.argv[2]
with open(evidence_path, encoding="utf-8") as handle:
    recorded_task = str(json.load(handle).get("task_file", ""))
recorded = recorded_task.replace("\\", "/")
requested = requested_task.replace("\\", "/")
if not recorded or not (recorded.endswith(requested) or requested.endswith(recorded)):
    print(f"[AI Validation] Open-editor evidence belongs to '{recorded_task}', not '{requested_task}'.", file=sys.stderr)
    sys.exit(1)
PY
      then
        cat > "$ARTIFACTS/summary.md" <<EOF
# Unity AI Validation Summary

## Open Editor Mode
- Result: blocked
- Reason: existing open-editor evidence does not match the requested task.
- Evidence: \`$OPEN_EDITOR_EVIDENCE\`
- Task: \`$TASK_FILE\`
EOF
        cat "$ARTIFACTS/summary.md"
        notify_status "blocked" "Unity open-editor validation evidence mismatch"
        exit 2
      fi
    fi
    "$PYTHON_BIN" "$SCRIPT_DIR/summarize_unity_results.py" --artifacts "$ARTIFACTS"
    cat "$ARTIFACTS/summary.md"
    VALIDATION_STATUS="passed"
    if grep -Eq -- "- Failed: [1-9]" "$ARTIFACTS/summary.md"; then
      VALIDATION_STATUS="failed"
    fi
    notify_status "$VALIDATION_STATUS" "Unity open-editor validation finished"
    if [[ "$VALIDATION_STATUS" != "passed" ]]; then
      exit 1
    fi
    echo "[AI Validation] Passed using open-editor evidence"
    exit 0
  fi

  cat > "$ARTIFACTS/summary.md" <<EOF
# Unity AI Validation Summary

## Open Editor Mode
- Result: blocked
- Reason: Unity appears to be open for this project, so batchmode validation was not started.
- Project: \`$ROOT_DIR\`

## Required next step
- Run EditMode and PlayMode tests through the open Unity Editor / Unity MCP tools.
- Record the result with \`python ai/scripts/record_open_editor_validation.py ...\`.
- If the project is closed, rerun with \`AI_UNITY_VALIDATION_MODE=batch ai/scripts/validate_unity_task.sh .\`.

## Why
- This avoids starting a second Unity process against the same project lock while a human is working in the Editor.
EOF
  cat "$ARTIFACTS/summary.md"
  notify_status "blocked" "Unity validation waiting for open-editor test run"
  exit 2
fi

if [[ "$VALIDATION_MODE" != "auto" && "$VALIDATION_MODE" != "batch" ]]; then
  echo "[AI Validation] Unsupported AI_UNITY_VALIDATION_MODE: $VALIDATION_MODE" >&2
  exit 1
fi

UNITY_BIN="$($SCRIPT_DIR/find_unity.sh)"
echo "[AI Validation] Unity: $UNITY_BIN"

run_tests() {
  local platform="$1"
  local result_file="$ARTIFACTS/${platform}-results.xml"
  local platform_lower
  platform_lower="$(printf "%s" "$platform" | tr "[:upper:]" "[:lower:]")"
  local log_file="$ARTIFACTS/unity-${platform_lower}.log"
  local console_file="$ARTIFACTS/unity-${platform_lower}-console.log"

  rm -f "$result_file" "$log_file" "$console_file"

  echo "[AI Validation] Running $platform tests"
  set +e
  "$UNITY_BIN" \
    -batchmode \
    -nographics \
    -projectPath "$ROOT_DIR" \
    -runTests \
    -testPlatform "$platform" \
    -testResults "$result_file" \
    -logFile "$log_file" \
    2>&1 | tee "$console_file"
  local code=$?
  set -e

  if [[ $code -ne 0 ]]; then
    echo "[AI Validation] $platform failed with exit code $code"
    return $code
  fi

  if [[ ! -f "$result_file" ]]; then
    echo "[AI Validation] $platform did not produce a result XML: $result_file"
    return 1
  fi

  echo "[AI Validation] $platform passed"
}

EDIT_CODE=0
PLAY_CODE=0
run_tests EditMode || EDIT_CODE=$?
run_tests PlayMode || PLAY_CODE=$?

"$PYTHON_BIN" "$SCRIPT_DIR/summarize_unity_results.py" --artifacts "$ARTIFACTS"
cat "$ARTIFACTS/summary.md"

VALIDATION_STATUS="passed"
if [[ $EDIT_CODE -ne 0 || $PLAY_CODE -ne 0 ]]; then
  VALIDATION_STATUS="failed"
fi

notify_status "$VALIDATION_STATUS" "Unity validation finished"

if [[ $EDIT_CODE -ne 0 || $PLAY_CODE -ne 0 ]]; then
  echo "[AI Validation] Failed"
  exit 1
fi

echo "[AI Validation] Passed"
