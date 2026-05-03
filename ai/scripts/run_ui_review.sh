#!/usr/bin/env bash
set -euo pipefail

TASK_FILE="${1:?Usage: ai/scripts/run_ui_review.sh ai/tasks/TASK.yaml [claude|codex|none]}"
CRITIC_CLI="${2:-claude}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/../.." && pwd)"

if command -v python3 >/dev/null 2>&1; then
  PYTHON_BIN="python3"
elif command -v python >/dev/null 2>&1; then
  PYTHON_BIN="python"
else
  echo "Python executable not found" >&2
  exit 1
fi

if [[ ! -f "$TASK_FILE" && -f "$ROOT_DIR/$TASK_FILE" ]]; then
  TASK_FILE="$ROOT_DIR/$TASK_FILE"
fi

if [[ ! -f "$TASK_FILE" ]]; then
  echo "Task file not found: $TASK_FILE" >&2
  exit 1
fi

PROMPT_FILE="$($PYTHON_BIN "$SCRIPT_DIR/build_ui_critic_prompt.py" "$TASK_FILE" --project-root "$ROOT_DIR" | tail -n 1)"
TASK_ID="$(sed -n 's/^id:[[:space:]]*//p' "$TASK_FILE" | head -n 1 | tr -d '"' | tr -d "'" | tr -d '[:space:]')"
if [[ -z "$TASK_ID" ]]; then
  echo "Could not read task id from $TASK_FILE" >&2
  exit 1
fi
RUN_DIR="$ROOT_DIR/artifacts/ui-runs/$TASK_ID"
mkdir -p "$RUN_DIR"
OUTPUT="$RUN_DIR/ui-review.md"

echo "[UI Critic] Prompt: $PROMPT_FILE"
echo "[UI Critic] Output: $OUTPUT"

case "$CRITIC_CLI" in
  claude)
    if ! command -v claude >/dev/null 2>&1; then
      echo "Claude CLI not found. Prompt is ready at: $PROMPT_FILE" >&2
      exit 127
    fi
    claude < "$PROMPT_FILE" | tee "$OUTPUT"
    ;;
  codex)
    if ! command -v codex >/dev/null 2>&1; then
      echo "Codex CLI not found. Prompt is ready at: $PROMPT_FILE" >&2
      exit 127
    fi
    codex < "$PROMPT_FILE" | tee "$OUTPUT"
    ;;
  none)
    cat > "$OUTPUT" <<EOF
STATUS: NEEDS_HUMAN_REVIEW
scores:
  fidelity_to_reference: 0
  style_consistency: 0
  polish: 0
  layout_and_alignment: 0
  mobile_readability: 0
  asset_quality: 0
  animation_or_vfx_quality: 0
blocking_issues:
  - severity: medium
    issue: "UI critic CLI set to none; prompt generated but visual review was not executed."
    evidence: "$PROMPT_FILE"
prioritized_fixes: []
next_action: human_review
summary: >
  Run this prompt with a vision-capable reviewer or perform a manual review.
EOF
    cat "$OUTPUT"
    ;;
  *)
    echo "Unsupported UI critic CLI: $CRITIC_CLI" >&2
    exit 1
    ;;
esac

$PYTHON_BIN "$SCRIPT_DIR/score_ui_review.py" "$OUTPUT"
