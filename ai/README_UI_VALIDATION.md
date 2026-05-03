# AI UI/UX Validation Workflow

This layer improves UI, sprite, animation and particle tasks by adding a visual target, hard checks, screenshot evidence and a dedicated visual critic.

## Core idea

Do not let the implementation agent invent visuals from a vague instruction. Use this pipeline:

```text
brief -> ui_spec.yaml -> concept/reference -> Unity implementation -> screenshots -> visual critic -> repair loop -> approval
```

## Important folders

```text
ai/ui-system/
  design_tokens.yaml
  component_library.yaml
  style_guide.md
  review_rubric.yaml

ai/ui-validation/
  templates/
  unity/Editor/AIUIScreenCapture.cs

ai/ui-tasks/<GROUP>/<TASK_ID>/
  ui_spec.yaml
  concept_prompt.md
  assets_needed.yaml
  selected_reference.png
  implementation_notes.md

artifacts/ui-runs/<TASK_ID>/
  manifest.json
  ui-critic-prompt.md
  ui-review.md
  screenshots/
```

## Creating a UI task folder

```bash
python3 ai/scripts/create_ui_task_folder.py ai/tasks/<group>/<task>.yaml
```

Then edit:

```text
ai/ui-tasks/<GROUP>/<TASK_ID>/ui_spec.yaml
```

Add one selected reference image:

```text
ai/ui-tasks/<GROUP>/<TASK_ID>/selected_reference.png
```

## Capturing screenshots from Unity

Copying happens automatically when using the shell script, but you can also manually copy:

```text
ai/ui-validation/unity/Editor/AIUIScreenCapture.cs
```

into:

```text
Assets/Editor/AIUIScreenCapture.cs
```

Then run:

```bash
export UNITY_EXE="/path/to/Unity"
bash ai/scripts/capture_ui_screenshot.sh UI-HOME-001 default 1080 1920
```

If the Unity Editor is already open, use the menu item:

```text
AI > Validation > Capture UI Screenshot
```

For complex screens with multiple states, capture each state separately and store images under:

```text
artifacts/ui-runs/<TASK_ID>/screenshots/
```

## Running UI review

Dry/human-review mode:

```bash
bash ai/scripts/run_ui_review.sh ai/tasks/<group>/<task>.yaml none
```

With Claude or Codex:

```bash
bash ai/scripts/run_ui_review.sh ai/tasks/<group>/<task>.yaml claude
bash ai/scripts/run_ui_review.sh ai/tasks/<group>/<task>.yaml codex
```

The review output is written to:

```text
artifacts/ui-runs/<TASK_ID>/ui-review.md
```

## Repair loop

If `STATUS: FAIL`, feed `ui-review.md` back to the UI implementer. Apply only the prioritized fixes, recapture screenshots, then rerun the critic.

Recommended maximum: 2 repair iterations before human review.

## Pass criteria

A UI task can pass only when:

- Unity validation passes.
- Screenshots/video exist for required states.
- The visual critic returns `STATUS: PASS`, or a human explicitly accepts `NEEDS_HUMAN_REVIEW`.
- There are no visible placeholders, missing sprites, text clipping, broken animations, or incoherent layout.
