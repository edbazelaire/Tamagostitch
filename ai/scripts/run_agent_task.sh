#!/usr/bin/env bash
set -euo pipefail

TASK_FILE="${1:?Usage: ai/scripts/run_agent_task.sh ai/tasks/TASK.yaml [claude|codex]}"
AGENT="${2:-claude}"

if [[ ! -f "$TASK_FILE" ]]; then
  echo "Task file not found: $TASK_FILE" >&2
  exit 1
fi

case "$AGENT" in
  claude)
    cat ai/prompts/code-agent.md "$TASK_FILE" | claude
    ;;
  codex)
    cat ai/prompts/code-agent.md "$TASK_FILE" | codex
    ;;
  *)
    echo "Unsupported agent: $AGENT" >&2
    exit 1
    ;;
esac
