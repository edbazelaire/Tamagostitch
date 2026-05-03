# AI workflow index

This folder is the contextual entrypoint for a new AI agent joining the project.

## Read order for a new agent

1. `AGENT_ONBOARDING.md` - what the agent is allowed to do and how to reason about the repo.
2. `TASK_LIFECYCLE.md` - how tasks move from TODO to implementation to validation.
3. `ORCHESTRATOR_ENTRYPOINT.md` - how the orchestrator selects, delegates, validates, and reviews tasks.
4. `UI_VALIDATION_ENTRYPOINT.md` - how visual/UI/UX task validation works.
5. `GLOBAL_QA.md` - how the end-user QA workflow generates bugs and TODO candidates.

## Main commands

```bash
bash ai/scripts/bootstrap_ai_workflow.sh
python3 ai/scripts/run_orchestrator_loop.py --once --dry-run
python3 ai/scripts/run_global_qa.py --profile smoke --review-cli none --generate-tasks --dry-run
```

## Core folders

- `ai/tasks/`: task groups and task YAML files.
- `ai/prompts/`: role prompts for agents and reviewers.
- `ai/scripts/`: executable workflow tooling.
- `ai/ui-system/`: visual design system and review rubric.
- `ai/ui-validation/`: per-task UI validation workflow.
- `ai/global-qa/`: end-user QA profiles, journeys, rubrics, and templates.
- `artifacts/`: generated run evidence, validation reports, screenshots, logs, reviews.
