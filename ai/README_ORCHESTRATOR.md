# AI Orchestrator Setup

This folder implements a local, repo-centric orchestration workflow for Unity 2D mobile development.

## What it does

The workflow is designed to support this loop:

```text
human TODO -> task groups -> YAML subtasks -> agent execution -> diff scope check -> Unity validation -> AI review -> next task
```

## First run

From the project root:

```bash
ai/scripts/bootstrap_ai_workflow.sh
```

This will:

- make helper scripts executable;
- validate task YAML files;
- run Python tests;
- verify generated TODO tracking is synchronized.

## Decompose a broad TODO

```bash
ai/scripts/decompose_todo.sh TODO.md claude
```

To only prepare the planner prompt without running an agent:

```bash
ai/scripts/decompose_todo.sh TODO.md none
```

## Select the next task

```bash
python ai/scripts/select_next_task.py --format json
```

## Run the orchestrator loop

Dry run:

```bash
python ai/scripts/run_orchestrator_loop.py --once --dry-run
```

Implementation with Claude, then stop at review:

```bash
python ai/scripts/run_orchestrator_loop.py --once --agent-cli claude --reviewer-cli none
```

Implementation and review with Claude:

```bash
python ai/scripts/run_orchestrator_loop.py --once --agent-cli claude --reviewer-cli claude
```

Use Codex instead of Claude:

```bash
python ai/scripts/run_orchestrator_loop.py --once --agent-cli codex --reviewer-cli codex
```

## Task state machine

```text
planned -> ready -> in_progress -> review -> done
```

Failure states:

```text
in_progress -> validation_failed -> in_progress
review -> review_failed -> in_progress
ready/in_progress/review -> blocked
```

The orchestrator does not mark a task `done` unless a reviewer output contains `STATUS: PASS`.

## Per-task artifacts

Each run writes to:

```text
artifacts/ai-runs/<task-id>/
```

Expected contents include:

```text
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

## Safety checks

Validate task schema:

```bash
python ai/scripts/validate_task_schema.py ai/tasks
```

Check changed files against task scope:

```bash
python ai/scripts/check_task_diff_scope.py ai/tasks/<group>/<task>.yaml
```

Regenerate TODO tracking:

```bash
python ai/scripts/update_task_tracking.py
```

## Optional worktrees

Create a per-task worktree:

```bash
ai/scripts/create_task_worktree.sh ai/tasks/<group>/<task>.yaml
```

Remove it later:

```bash
ai/scripts/cleanup_task_worktree.sh <TASK_ID>
```

## Unity validation

Closed Unity project:

```bash
ai/scripts/validate_unity_task.sh . ai/tasks/<group>/<task>.yaml
```

Open Unity project:

1. Run tests through Unity MCP / Editor tools.
2. Record evidence:

```bash
python ai/scripts/record_open_editor_validation.py --task-file ai/tasks/<group>/<task>.yaml --edit-result Passed --edit-total 24 --edit-passed 24 --play-result Passed --play-total 0 --play-passed 0
```

3. Rerun validator:

```bash
ai/scripts/validate_unity_task.sh . ai/tasks/<group>/<task>.yaml
```

## UI/UX visual validation extension

For UI, sprite, animation and particle work, prefer visual-first tasks with an explicit `ui_validation` block in the task YAML:

```yaml
agent: ui
type: UI
ui_validation:
  spec: ai/ui-tasks/GROUP/TASK_ID/ui_spec.yaml
  selected_reference: ai/ui-tasks/GROUP/TASK_ID/selected_reference.png
  screenshots_dir: artifacts/ui-runs/TASK_ID/screenshots
  review_output: artifacts/ui-runs/TASK_ID/ui-review.md
  max_repair_iterations: 2
```

Create the task artifact folder with:

```bash
python3 ai/scripts/create_ui_task_folder.py ai/tasks/<group>/<task>.yaml
```

Capture screenshots with:

```bash
bash ai/scripts/capture_ui_screenshot.sh TASK_ID default 1080 1920
```

Run the specialized visual critic with:

```bash
bash ai/scripts/run_ui_review.sh ai/tasks/<group>/<task>.yaml claude
```

Or make the orchestrator run visual review for UI tasks:

```bash
python3 ai/scripts/run_orchestrator_loop.py --once --ui-review-cli claude
```

The critic output is saved under `artifacts/ui-runs/<TASK_ID>/ui-review.md`. A UI task should not be considered complete unless the normal Unity validation passes and the UI critic returns `STATUS: PASS`, or a human explicitly approves `NEEDS_HUMAN_REVIEW`.


## Global QA workflow

Run end-user QA passes with:

```bash
python3 ai/scripts/run_global_qa.py --profile smoke --review-cli none --generate-tasks
```

Read `ai/doc/GLOBAL_QA.md` and `ai/global-qa/README.md` for the full workflow.
