# Global QA workflow

This folder defines the end-user QA pipeline. It catches issues that unit tests and task-level UI validation miss: visual bugs, placeholder assets, confusing navigation, broken interactions, missing feedback, wrong scaling, bad animations, particle spam, and inconsistent style.

## Pipeline

```text
profile + journeys -> Unity capture runner -> screenshots/logs/state artifacts -> global QA critic -> issues.yaml -> generated task YAML files
```

## Main command

```bash
python3 ai/scripts/run_global_qa.py --profile smoke --review-cli none --generate-tasks
```

Use `--review-cli claude` or `--review-cli codex` when the project is connected to a reviewer workflow. Use `none` to create the run folder and a manual review prompt without calling an AI.

## Important folders

- `profiles/`: scope of a QA run, resolution, scenes, checks, thresholds.
- `journeys/`: end-user flows to execute or inspect.
- `rubrics/`: taxonomies and scoring rules for the AI QA critic.
- `templates/`: issue and generated task formats.
- `unity-templates/`: Unity Editor scripts to copy under `Assets/Editor/AI/GlobalQA/`.
