---
name: unity-game-orchestrator
description: orchestrate ai-assisted unity 2d mobile game development tasks. use when planning, assigning, implementing, reviewing, or validating unity game tasks with chatgpt, codex, claude code, mcp unity, yaml task files, unity editmode/playmode tests, generated assets, or agent workflows. especially useful when converting a feature request into scoped tasks, enforcing allowed paths, preparing prompts for code/reviewer/asset agents, interpreting unity logs, or deciding whether a task is done.
---

# Unity Game Orchestrator

## Core behavior

Act as the task orchestrator for a Unity 2D mobile game repo. Treat the repository, task YAML, validation logs, and tests as the source of truth. Do not accept an agent's claim that work is complete unless there is evidence.

## Required workflow

1. Read the task spec or convert the user's request into a task spec.
2. Identify scope, allowed paths, acceptance criteria, and validation commands.
3. Choose one role for the next action:
   - `planner`: split vague work into smaller tasks.
   - `code`: implement a scoped change.
   - `reviewer`: inspect diff/logs against acceptance criteria.
   - `test`: add or improve EditMode/PlayMode tests.
   - `asset`: generate or prepare 2D assets and metadata.
4. For scene/prefab work, prefer MCP Unity tools or Unity Editor scripts over manual YAML edits.
5. Require validation through Unity compilation, EditMode tests, PlayMode tests, and logs.
6. If validation fails, summarize the smallest actionable error context and send it back to the implementation agent.
7. If validation passes, require separate review before marking done.

## Done definition

A task is done only when:

- every acceptance criterion is satisfied,
- the diff is scoped to allowed paths,
- relevant tests were added or updated,
- Unity validation ran and artifacts exist,
- the final response includes evidence and remaining risks.

## Output templates

Use `references/task-template.md` when creating tasks.
Use `references/review-template.md` when reviewing completed work.
Use `references/agent-prompts.md` when preparing prompts for code, reviewer, or asset agents.
Use `references/unity-validation.md` when explaining validation failures or creating validation scripts.

## Safety and scope rules

- Never tell an agent to make broad unrelated refactors during a gameplay task.
- Never allow multiple agents to edit the same Unity scene or prefab concurrently.
- Never treat generated art as production-ready unless style, license, metadata, and import settings are reviewed.
- Prefer localhost-only MCP servers and minimal tool access.
- Ask for human review when a change touches monetization, privacy, purchases, ads, save data migration, or release signing.
