# AI Task Workflow

`ai/tasks` is organized around broad task groups from the human `TODO.md`.
Each group gets its own folder, local tracking TODO, and focused YAML subtasks.

## Folder layout

```text
ai/tasks/
  TODO.md
  task-template.yaml
  task-group-template.yaml
  pet-visual-states/
    TASK_GROUP.yaml
    TODO.md
    ORGA-PET_VISUAL_STATES-001.yaml
    CODE-PET_VISUAL_STATES-002.yaml
```

`TASK_GROUP.yaml` describes the broad TODO block.
Each YAML subtask describes one small, verifiable unit of work.
`TODO.md` files are generated from YAML statuses.

## Task IDs

Use this format:

```text
TYPE-NAME-INDEX
```

Examples:

```text
ORGA-PET_VISUAL_STATES-001
CODE-PET_VISUAL_STATES-004
UI-KITCHEN_GAME-002
QA-FIX_BUGS-003
```

Common `TYPE` values are `ORGA`, `CODE`, `UI`, `ASSET`, `ANIM`, `QA`, `PERF`,
`DOC`, and `BUG`. `NAME` is the group name in uppercase snake case. `INDEX`
is the subtask order inside that group.

When renaming an older task, keep the previous id:

```yaml
legacy_id: TAMAGO-013
```

## State machine

Normal flow:

```text
planned -> ready -> in_progress -> review -> done
```

Failure and interrupt states:

```text
in_progress -> validation_failed -> in_progress
review -> review_failed -> in_progress
ready/in_progress/review -> blocked
```

`done` requires validation evidence and reviewer `STATUS: PASS`.

## Dependencies

Use `depends_on` for both focused subtasks and whole folders:

```yaml
depends_on:
  - task: CODE-PET_VISUAL_STATES-002
  - group: PET_VISUAL_STATES
```

`task` means the specific YAML task must be `done`.
`group` means every YAML task in that group folder must be `done`.
Plain legacy values are still treated as task ids by the helper scripts.

## Required fields for active tasks

Every task with status `ready`, `in_progress`, `validation_failed`, `review`,
`review_failed`, `done`, or `completed` must define at least:

```yaml
id: CODE-FEATURE_NAME-001
status: ready
priority: high
agent: code
group: FEATURE_NAME
type: CODE
index: 1
title: "Short task title"
summary: >
  One-line summary.
goal: >
  Concrete desired outcome.
allowed_paths:
  - Assets/Scripts/**
acceptance_criteria:
  - "Criterion"
validation:
  commands:
    - "ai/scripts/validate_unity_task.sh . ai/tasks/feature-name/CODE-FEATURE_NAME-001.yaml"
```

Check this with:

```bash
python ai/scripts/validate_task_schema.py ai/tasks
```

## Tracking

After changing `status`, adding a task, or adding a group, run:

```bash
python ai/scripts/update_task_tracking.py
```

To check that TODO files are current:

```bash
python ai/scripts/update_task_tracking.py --check
```

To select the next runnable task:

```bash
python ai/scripts/select_next_task.py --format json
```

## Orchestrator loop

Dry run: build the prompt and run no agent.

```bash
python ai/scripts/run_orchestrator_loop.py --once --dry-run
```

One real pass with Claude implementation and a prepared human/AI review prompt:

```bash
python ai/scripts/run_orchestrator_loop.py --once --agent-cli claude --reviewer-cli none
```

One real pass with Claude implementation and Claude review:

```bash
python ai/scripts/run_orchestrator_loop.py --once --agent-cli claude --reviewer-cli claude
```

Artifacts are written to:

```text
artifacts/ai-runs/<task-id>/
  input-task.yaml
  agent-prompt.md
  agent-output.md
  git-status-before.txt
  git-status-after.txt
  diff.patch
  validation-summary.md
  reviewer-prompt.md
  reviewer-output.md
  run.json
```

## Diff scope

Before review, check that the diff stays inside the task's scope:

```bash
python ai/scripts/check_task_diff_scope.py ai/tasks/<group>/<task>.yaml
```

`allowed_paths` and `disallowed_paths` use git-style project-relative paths.
Prefer narrow scopes. Do not allow scenes or project settings unless needed.

## Unity open or closed

When Unity is closed, agents should run:

```bash
ai/scripts/validate_unity_task.sh . ai/tasks/<group>/<task>.yaml
```

When Unity is open, agents should validate through Unity MCP / Editor tools
instead of starting another batch Unity process. The shell validator detects
`Temp/UnityLockfile` in auto mode and writes a blocked summary so the agent
does not fight the human developer's open editor.

After Unity MCP / Editor tests finish, record them:

```bash
python ai/scripts/record_open_editor_validation.py --task-file ai/tasks/<group>/<task>.yaml --edit-result Passed --edit-total 24 --edit-passed 24 --play-result Passed --play-total 0 --play-passed 0
```

Then rerun `ai/scripts/validate_unity_task.sh . ai/tasks/<group>/<task>.yaml`.
It will reuse `artifacts/ai-validation/open-editor-validation.json`.

Validation success still requires evidence in `artifacts/ai-validation/`.

## TODO decomposition

To turn a broad human TODO into task groups and subtasks:

```bash
ai/scripts/decompose_todo.sh TODO.md claude
```

To only generate the planner prompt:

```bash
ai/scripts/decompose_todo.sh TODO.md none
```

Then validate and regenerate tracking:

```bash
python ai/scripts/validate_task_schema.py ai/tasks
python ai/scripts/update_task_tracking.py
```

## Bootstrap

After copying this folder into a project:

```bash
ai/scripts/bootstrap_ai_workflow.sh
```
