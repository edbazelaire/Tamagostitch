# Global QA Task Generator

Convert `issues.yaml` from a global QA run into task YAML files compatible with the AI orchestrator.

## Rules

- Merge duplicate issues that point to the same root cause.
- Use `BUG` for broken behavior, `POLISH` for visual/UX polish, `UI` for UI implementation fixes, `VFX` for particle/animation effects, and `QA` for missing tests.
- Select the agent from: `code`, `ui`, `ux`, `vfx`, `asset`, `qa`.
- Preserve QA evidence paths in a `source` block.
- Include concrete acceptance criteria.
- Add `ui_validation` when the issue is visual/UI/VFX related.
- Do not mark generated tasks as `done`.
