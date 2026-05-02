#!/usr/bin/env bash
set -euo pipefail

PROJECT_PATH="${1:-.}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$PROJECT_PATH" && pwd)"
ARTIFACTS="$ROOT_DIR/artifacts/ai-validation"
mkdir -p "$ARTIFACTS"

UNITY_BIN="$($SCRIPT_DIR/find_unity.sh)"

echo "[AI Validation] Project: $ROOT_DIR"
echo "[AI Validation] Unity: $UNITY_BIN"
echo "[AI Validation] Artifacts: $ARTIFACTS"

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

if command -v python3 >/dev/null 2>&1; then
  PYTHON_BIN="python3"
elif command -v python >/dev/null 2>&1; then
  PYTHON_BIN="python"
else
  echo "[AI Validation] Python executable not found"
  exit 1
fi

"$PYTHON_BIN" "$SCRIPT_DIR/summarize_unity_results.py" --artifacts "$ARTIFACTS"
cat "$ARTIFACTS/summary.md"

VALIDATION_STATUS="passed"
if [[ $EDIT_CODE -ne 0 || $PLAY_CODE -ne 0 ]]; then
  VALIDATION_STATUS="failed"
fi

"$PYTHON_BIN" "$SCRIPT_DIR/notify_ai_status.py" \
  --status "$VALIDATION_STATUS" \
  --project "Tamagostitch" \
  --title "Unity validation finished" \
  --artifacts "$ARTIFACTS" || true

if [[ $EDIT_CODE -ne 0 || $PLAY_CODE -ne 0 ]]; then
  echo "[AI Validation] Failed"
  exit 1
fi

echo "[AI Validation] Passed"
