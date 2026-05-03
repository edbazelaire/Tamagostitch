# AI Task Tracking

This file is generated from `ai/tasks/*/TASK_GROUP.yaml` and task YAML status fields.
Update task statuses in YAML, then regenerate this file with `python ai/scripts/update_task_tracking.py`.

## Groups

- [ ] `AI_ORCHESTRATOR_WORKFLOW` (ready) - AI orchestrator workflow [4/6]
  - Folder: `ai/tasks/ai-orchestrator-workflow`
  - Organize task folders, task naming, dependency tracking, Discord summaries, TODO synchronization, and validation behavior for open or clo...
- [x] `PET_VISUAL_STATES` (done) - Pet visual states and feedback [8/8]
  - Folder: `ai/tasks/pet-visual-states`
  - Make the pet's cleanliness, animation priority, visual effects, feedback, QA, and mobile performance readable and stable.
- [ ] `UI_UX_VALIDATION_WORKFLOW` (planned) - UI/UX validation workflow [0/1]
  - Folder: `ai/tasks/ui-ux-validation-workflow`
  - Add a visual-first workflow for UI, sprite, animation and particle tasks: ui_spec, selected references, Unity screenshots, visual critic...
- [ ] `EXAMPLE_KITCHEN_GAME` (example) - Example Kitchen Game task [0/1]
  - Folder: `ai/tasks/example-kitchen-game`
  - Example folder showing how one TODO.md feature block becomes a task group with one or more executable YAML tasks.
- [ ] `GLOBAL_QA_WORKFLOW` (ready) - Global end-user QA workflow [0/1]
  - Folder: `ai/tasks/global-qa-workflow`
  - Add and validate the workflow that captures end-user QA evidence and generates follow-up tasks.

## Next Task

Use `python ai/scripts/select_next_task.py --format json` to select the next ready task with satisfied dependencies.
