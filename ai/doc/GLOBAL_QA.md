# Global QA entrypoint

Global QA is a project-wide end-user review workflow. It is different from task-level validation: it searches for new problems across the whole game and turns them into actionable tasks.

## Goal

Replace part of the manual playtest loop:

```text
play the game -> notice bugs/polish issues -> write TODO -> prioritize fixes
```

with:

```text
run global QA -> collect evidence -> AI QA critic -> issues.yaml -> generated task YAML
```

## Main command

```bash
python3 ai/scripts/run_global_qa.py --profile smoke --review-cli none --generate-tasks
```

Use `--dry-run` to test the pipeline without launching Unity.

Nested Python steps use the current interpreter (`sys.executable`). The review step is implemented in `ai/scripts/run_global_qa_review.py`, so `bash` is not required for `--review-cli none` or `skip`. Unity evidence capture (`ai/scripts/capture_global_qa_unity.sh`) still expects `bash` and `UNITY_EXE` when you omit `--dry-run`.

## Profiles

- `smoke`: fast pass over core screens.
- `daily`: broader daily QA pass.
- `visual_pass`: visual/UX polish-oriented pass.

## Evidence generated

Each run writes under:

```text
artifacts/global-qa/<timestamp>-<profile>/
```

Expected artifacts: screenshots, logs, state dumps, scene hierarchy, visible objects, review prompt, AI/human review, `issues.yaml`, and generated tasks.

## Human review mode

When `--review-cli none` is used, the system creates `reviews/global_qa_prompt.md` and a placeholder review. Give that prompt and the artifacts to a visual-capable AI or review manually, then place the result in `reviews/issues.yaml` and rerun task generation.
