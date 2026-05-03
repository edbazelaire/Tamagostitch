# AI orchestrator workflow

- Group id: `AI_ORCHESTRATOR_WORKFLOW`
- Status: `ready`
- Progress: `4/6` tasks done
- Summary: Organize task folders, task naming, dependency tracking, Discord summaries, TODO synchronization, and validation behavior for open or clo...

## Tasks

- [ ] 001 `ORGA-AI_ORCHESTRATOR_WORKFLOW-001` (blocked, high) - Restructure AI task orchestration and tracking
  - Split ai/tasks into documented task groups, add flexible dependencies, improve Discord task summaries, automate TODO tracking, and docume...
- [x] 002 `CODE-AI_ORCHESTRATOR_WORKFLOW-002` (done, high) - Implement autonomous orchestrator loop
  - Add a local runner that selects ready tasks, launches agents, validates output, prepares review, and records artifacts.
- [x] 003 `CODE-AI_ORCHESTRATOR_WORKFLOW-003` (done, high) - Add task schema and diff-scope validation
  - Add automated checks for task YAML completeness and changed-file scope.
- [x] 004 `ORGA-AI_ORCHESTRATOR_WORKFLOW-004` (done, medium_high) - Add TODO decomposition workflow
  - Add a planner prompt and shell entrypoint for converting human TODO briefs into task groups and subtasks.
- [x] 005 `CODE-AI_ORCHESTRATOR_WORKFLOW-005` (done, medium) - Add worktree and bootstrap helpers
  - Add scripts for optional per-task git worktrees and first-run workflow checks.
- [ ] 006 `QA-AI_ORCHESTRATOR_WORKFLOW-006` (ready, high) - Verify local orchestrator loop in the real Unity project
  - Run the new orchestrator workflow in the connected project and document any environment-specific fixes.

## Update Rule

After changing a task status or adding a sub-task, run:

```bash
python ai/scripts/update_task_tracking.py
```
