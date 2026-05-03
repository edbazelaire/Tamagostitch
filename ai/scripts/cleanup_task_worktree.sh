#!/usr/bin/env bash
set -euo pipefail

TASK_ID_OR_PATH="${1:?Usage: ai/scripts/cleanup_task_worktree.sh TASK_ID_OR_WORKTREE_PATH [--force]}"
FORCE="${2:-}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/../.." && pwd)"

if [[ -d "$TASK_ID_OR_PATH" ]]; then
  WORKTREE_DIR="$TASK_ID_OR_PATH"
else
  WORKTREE_DIR="$ROOT_DIR/.worktrees/$TASK_ID_OR_PATH"
fi

if [[ ! -d "$WORKTREE_DIR" ]]; then
  echo "Worktree not found: $WORKTREE_DIR" >&2
  exit 1
fi

ARGS=(worktree remove "$WORKTREE_DIR")
if [[ "$FORCE" == "--force" ]]; then
  ARGS+=(--force)
fi
(cd "$ROOT_DIR" && git "${ARGS[@]}")
