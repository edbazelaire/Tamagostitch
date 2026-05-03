#!/usr/bin/env bash
set -euo pipefail

TASK_INPUT="${1:?Usage: ai/scripts/run_agent_task.sh ai/tasks/TASK.yaml-or-folder [claude|codex] [--dry-run]}"
AGENT_CLI="${2:-claude}"
DRY_RUN="${3:-}"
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

TASK_FILE="$TASK_INPUT"
if [[ -d "$TASK_INPUT" ]]; then
  GROUP_NAME="$(basename "$TASK_INPUT")"
  TASK_FILE="$($PYTHON_BIN "$SCRIPT_DIR/select_next_task.py" --tasks-root "$ROOT_DIR/ai/tasks" --group "$GROUP_NAME" --format path)"
fi

if [[ ! -f "$TASK_FILE" && -f "$ROOT_DIR/$TASK_FILE" ]]; then
  TASK_FILE="$ROOT_DIR/$TASK_FILE"
fi

if [[ ! -f "$TASK_FILE" ]]; then
  echo "Task file not found: $TASK_FILE" >&2
  exit 1
fi

$PYTHON_BIN "$SCRIPT_DIR/validate_task_schema.py" "$TASK_FILE"
PROMPT_FILE="$($PYTHON_BIN "$SCRIPT_DIR/build_agent_prompt.py" "$TASK_FILE" --project-root "$ROOT_DIR")"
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
cp "$TASK_FILE" "$RUN_DIR/input-task.yaml"
(cd "$ROOT_DIR" && git status --short > "$RUN_DIR/git-status-before.txt" 2>&1 || true)

echo "[AI Agent] Task: $TASK_FILE"
echo "[AI Agent] Prompt: $PROMPT_FILE"
echo "[AI Agent] Artifacts: $RUN_DIR"

if [[ "$DRY_RUN" == "--dry-run" ]]; then
  echo "[AI Agent] Dry run. Agent was not launched."
  exit 0
fi

case "$AGENT_CLI" in
  claude)
    if ! command -v claude >/dev/null 2>&1; then
      echo "Claude CLI not found. Prompt is ready at: $PROMPT_FILE" >&2
      exit 127
    fi
    claude < "$PROMPT_FILE" | tee "$RUN_DIR/agent-output.md"
    ;;
  codex)
    if ! command -v codex >/dev/null 2>&1; then
      echo "Codex CLI not found. Prompt is ready at: $PROMPT_FILE" >&2
      exit 127
    fi
    codex < "$PROMPT_FILE" | tee "$RUN_DIR/agent-output.md"
    ;;
  none)
    echo "Agent CLI set to none. Prompt is ready at: $PROMPT_FILE" | tee "$RUN_DIR/agent-output.md"
    ;;
  *)
    echo "Unsupported agent CLI: $AGENT_CLI" >&2
    exit 1
    ;;
esac

(cd "$ROOT_DIR" && git status --short > "$RUN_DIR/git-status-after.txt" 2>&1 || true)
(cd "$ROOT_DIR" && git diff -- > "$RUN_DIR/diff.patch" 2>&1 || true)
