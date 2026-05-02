# Tamagostitch agent instructions

This repository is a Unity 2D mobile game. Agents must work in small, verifiable tasks.

## Required workflow

1. Read the assigned YAML task in `ai/tasks/`.
2. Respect `allowed_paths`.
3. Make the smallest implementation that satisfies the acceptance criteria.
4. Prefer Unity MCP tools or Unity Editor scripts for scene/prefab changes.
5. Add or update tests.
6. Run `ai/scripts/validate_unity_task.sh .`.
7. Do not report success unless validation evidence exists.

## Unity rules

- Avoid hand-editing `.unity`, `.prefab`, `.anim`, `.controller` files.
- Do not modify large scenes and unrelated systems in the same task.
- Keep generated assets under `Assets/Generated/` with metadata.
- Keep test artifacts under `artifacts/ai-validation/`, not committed unless needed.

## Coding style

- C# should be simple and component-oriented.
- Prefer serialized fields over hard-coded scene lookups.
- Validate required references in `Awake` or `OnValidate`.
- Keep mobile performance in mind: avoid allocations in `Update`, avoid expensive hierarchy searches per frame.

## Done definition

A task is done only if:

- acceptance criteria are satisfied,
- EditMode or PlayMode tests were added/updated when relevant,
- Unity validation ran,
- the diff is scoped,
- remaining risks are documented.
