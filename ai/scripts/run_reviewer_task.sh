#!/usr/bin/env bash
set -euo pipefail

TASK_FILE="${1:?Usage: ai/scripts/run_reviewer_task.sh ai/tasks/TASK.yaml [claude|codex|none]}"
REVIEWER_CLI="${2:-claude}"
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

PROMPT_FILE="$($PYTHON_BIN "$SCRIPT_DIR/build_agent_prompt.py" "$TASK_FILE" --project-root "$ROOT_DIR" --role reviewer)"
TASK_ID="$($PYTHON_BIN - "$TASK_FILE" <<'PY'
from pathlib import Path
import sys
sys.path.insert(0, str(Path(sys.argv[1]).resolve().parents[2] / 'scripts'))
from tasklib import parse_task_file
print(parse_task_file(Path(sys.argv[1])).id)
PY
)"
RUN_DIR="$ROOT_DIR/artifacts/ai-runs/$TASK_ID"
mkdir -p "$RUN_DIR"

echo "[AI Reviewer] Prompt: $PROMPT_FILE"
case "$REVIEWER_CLI" in
  claude)
    if ! command -v claude >/dev/null 2>&1; then
      echo "Claude CLI not found. Reviewer prompt is ready at: $PROMPT_FILE" >&2
      exit 127
    fi
    claude < "$PROMPT_FILE" | tee "$RUN_DIR/reviewer-output.md"
    ;;
  codex)
    if ! command -v codex >/dev/null 2>&1; then
      echo "Codex CLI not found. Reviewer prompt is ready at: $PROMPT_FILE" >&2
      exit 127
    fi
    codex < "$PROMPT_FILE" | tee "$RUN_DIR/reviewer-output.md"
    ;;
  none)
    echo "Reviewer CLI set to none. Prompt is ready at: $PROMPT_FILE" | tee "$RUN_DIR/reviewer-output.md"
    ;;
  *)
    echo "Unsupported reviewer CLI: $REVIEWER_CLI" >&2
    exit 1
    ;;
esac
