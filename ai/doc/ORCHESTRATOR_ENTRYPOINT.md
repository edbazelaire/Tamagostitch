# Orchestrator entrypoint

The orchestrator is responsible for the loop:

```text
select next task -> build prompt -> launch agent -> validate -> review -> update tracking -> next
```

## Main scripts

- `ai/scripts/select_next_task.py`: choose the next ready task.
- `ai/scripts/build_agent_prompt.py`: assemble task, group, TODO, git status, and context.
- `ai/scripts/run_agent_task.sh`: launch Claude/Codex for one task.
- `ai/scripts/validate_unity_task.sh`: run Unity validation.
- `ai/scripts/check_task_diff_scope.py`: verify the diff respects task scope.
- `ai/scripts/run_orchestrator_loop.py`: central runner.

## When to call Global QA

Run Global QA when a milestone is finished, before generating the next sprint TODO, after a batch of UI/UX changes, before a build shared with testers, or when the human developer would normally manually playtest the game.
