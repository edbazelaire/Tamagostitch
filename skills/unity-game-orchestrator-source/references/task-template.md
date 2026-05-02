# Unity AI task template

Use this structure for scoped tasks.

```yaml
id: TAMAGO-000
status: ready
priority: medium
agent: code
branch: feature/TAMAGO-000-short-name

title: "Short task title"
goal: >
  Describe the desired outcome.

context: >
  Add scene names, prefab names, scripts, and constraints.

allowed_paths:
  - Assets/Scripts/**
  - Assets/Prefabs/**
  - Assets/Scenes/**
  - Assets/Tests/**

disallowed_paths:
  - ProjectSettings/**
  - Packages/manifest.json

unity_mcp_expected_actions:
  - get_scene_info
  - get_console_logs
  - run_tests

acceptance_criteria:
  - "Criterion 1"
  - "Criterion 2"

test_plan:
  editmode:
    - "EditMode test idea"
  playmode:
    - "PlayMode test idea"

validation:
  commands:
    - "ai/scripts/validate_unity_task.sh ."
  required_artifacts:
    - "artifacts/ai-validation/summary.md"
```
