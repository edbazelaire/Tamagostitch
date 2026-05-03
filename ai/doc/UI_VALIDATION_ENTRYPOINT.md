# UI/UX validation entrypoint

UI/UX validation is task-level. It validates whether a specific screen, animation, sprite integration, or VFX task meets its visual target.

## Flow

```text
ui_spec.yaml -> selected_reference.png -> Unity implementation -> screenshots -> UI critic -> repair loop
```

## Key folders

- `ai/ui-system/`: project-wide design system.
- `ai/ui-validation/templates/`: spec and critic output templates.
- `ai/ui-tasks/`: per-task UI artifacts.
- `ai/prompts/ui-critic.md`: visual critic prompt.

## Rule

A UI task is not done if it only works mechanically. It must also pass visual quality thresholds or be explicitly sent to human review.
