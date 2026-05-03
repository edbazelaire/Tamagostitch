#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/../.." && pwd)"

if command -v python3 >/dev/null 2>&1; then
  PYTHON_BIN="python3"
else
  PYTHON_BIN="python"
fi

chmod +x "$ROOT_DIR"/ai/scripts/*.sh "$ROOT_DIR"/ai/scripts/*.py
$PYTHON_BIN "$ROOT_DIR/ai/scripts/validate_task_schema.py" "$ROOT_DIR/ai/tasks"
$PYTHON_BIN -m unittest discover "$ROOT_DIR/ai/tests"
$PYTHON_BIN "$ROOT_DIR/ai/scripts/update_task_tracking.py" --check || {
  echo "Tracking files are out of date. Regenerating them now."
  $PYTHON_BIN "$ROOT_DIR/ai/scripts/update_task_tracking.py"
}

echo "AI workflow bootstrap passed."
