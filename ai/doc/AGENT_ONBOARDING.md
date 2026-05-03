# Agent onboarding

You are operating inside a Unity 2D mobile game project. The goal of the AI workflow is to turn high-level TODOs into small tasks, implement them safely, validate the game, review the output, and generate follow-up tasks when quality is insufficient.

## Ground rules

- Respect `allowed_paths` and `disallowed_paths` in every task YAML.
- Do not mark work as done only because it compiles.
- Always produce or reference validation evidence: logs, screenshots, test output, review output.
- For UI/UX/VFX tasks, visual quality matters as much as functionality.
- For global QA tasks, think like an end user and report issues that a player would notice.
- Avoid broad edits to scenes, prefabs, `ProjectSettings`, or package manifests unless the task explicitly allows them.

## Useful context

- Read `ai/tasks/TODO.md` for the current global task list.
- Read the task YAML and its `TASK_GROUP.yaml` before working.
- Read `ai/ui-system/style_guide.md` before visual work.
- Read `ai/global-qa/rubrics/end_user_review.yaml` before QA review work.
