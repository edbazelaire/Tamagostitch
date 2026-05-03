#!/usr/bin/env bash
set -euo pipefail

TODO_FILE="${1:-TODO.md}"
AGENT_CLI="${2:-claude}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/../.." && pwd)"
PROMPT_OUT="$ROOT_DIR/artifacts/ai-runs/decompose-todo-prompt.md"
mkdir -p "$(dirname "$PROMPT_OUT")"

if [[ ! -f "$ROOT_DIR/$TODO_FILE" && ! -f "$TODO_FILE" ]]; then
  echo "TODO file not found: $TODO_FILE" >&2
  exit 1
fi

TODO_PATH="$TODO_FILE"
if [[ -f "$ROOT_DIR/$TODO_FILE" ]]; then
  TODO_PATH="$ROOT_DIR/$TODO_FILE"
fi

{
  cat "$ROOT_DIR/ai/prompts/planner-decompose-todo.md"
  echo
  echo '# Existing task workflow reference'
  cat "$ROOT_DIR/ai/tasks/README.md"
  echo
  echo '# Existing global task tracking'
  cat "$ROOT_DIR/ai/tasks/TODO.md" 2>/dev/null || true
  echo
  echo '# Human TODO brief to decompose'
  cat "$TODO_PATH"
} > "$PROMPT_OUT"

echo "[AI Planner] Prompt: $PROMPT_OUT"
case "$AGENT_CLI" in
  claude)
    command -v claude >/dev/null 2>&1 || { echo "Claude CLI not found" >&2; exit 127; }
    claude < "$PROMPT_OUT"
    ;;
  codex)
    command -v codex >/dev/null 2>&1 || { echo "Codex CLI not found" >&2; exit 127; }
    codex < "$PROMPT_OUT"
    ;;
  none)
    echo "Planner CLI set to none. Prompt is ready at: $PROMPT_OUT"
    ;;
  *)
    echo "Unsupported planner CLI: $AGENT_CLI" >&2
    exit 1
    ;;
esac
