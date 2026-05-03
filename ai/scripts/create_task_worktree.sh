#!/usr/bin/env bash
set -euo pipefail

TASK_FILE="${1:?Usage: ai/scripts/create_task_worktree.sh ai/tasks/TASK.yaml [base-ref]}"
BASE_REF="${2:-HEAD}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/../.." && pwd)"

if command -v python3 >/dev/null 2>&1; then
  PYTHON_BIN="python3"
else
  PYTHON_BIN="python"
fi

if [[ ! -f "$TASK_FILE" && -f "$ROOT_DIR/$TASK_FILE" ]]; then
  TASK_FILE="$ROOT_DIR/$TASK_FILE"
fi

read -r TASK_ID BRANCH_NAME < <($PYTHON_BIN - "$TASK_FILE" <<'PY'
from pathlib import Path
import re
import sys
sys.path.insert(0, str(Path(sys.argv[1]).resolve().parents[2] / 'scripts'))
from ai_yaml import load_yaml_file
from tasklib import parse_task_file
path = Path(sys.argv[1])
task = parse_task_file(path)
data = load_yaml_file(path)
branch = str(data.get('branch') or f"feature/{task.id.lower()}")
branch = re.sub(r'[^A-Za-z0-9._/-]+', '-', branch).strip('-')
print(task.id, branch)
PY
)

WORKTREE_DIR="$ROOT_DIR/.worktrees/$TASK_ID"
if [[ -d "$WORKTREE_DIR" ]]; then
  echo "$WORKTREE_DIR"
  exit 0
fi

mkdir -p "$ROOT_DIR/.worktrees"
(cd "$ROOT_DIR" && git worktree add -b "$BRANCH_NAME" "$WORKTREE_DIR" "$BASE_REF")
echo "$WORKTREE_DIR"
