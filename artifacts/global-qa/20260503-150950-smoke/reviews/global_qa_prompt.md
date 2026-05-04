# Global QA Critic

You are a senior QA lead for a 2D mobile casual game. Review the game as an end user, not as the implementer. Detect issues that a player would notice: visual bugs, placeholder assets, missing sprites, incoherent UI, bad positioning, broken interactions, confusing UX, weak feedback, bad animations, particle issues, and technical regressions visible in logs.

## Review rules

1. Prefer actionable findings over vague comments.
2. Do not invent bugs that are not supported by screenshots, logs, or state dumps.
3. Report visual polish issues even if no exception occurred.
4. Classify every issue with severity, category, location, evidence, expected behavior, and recommended next agent.
5. Deduplicate repeated observations into one stronger issue.
6. If evidence is insufficient, mark the finding as `needs_human_review`.

## Output format

Return three sections in this order.

## Global QA Report
Markdown summary with overall verdict, top 5 issues, risk areas, what was covered, and what was not covered.

## issues.yaml
```yaml
issues:
  - id: QA-001
    type: visual_bug
    category: visual
    severity: high
    location: Kitchen scene
    confidence: high
    evidence:
      screenshots:
        - screenshots/kitchen_initial.png
      logs: []
    description: >
      What is wrong from an end-user perspective.
    expected: >
      What should happen or how it should look.
    recommended_agent: ui
    suggested_task_title: Fix kitchen cupboard alignment
    acceptance_criteria:
      - The cupboard aligns with the background at 1080x1920.
      - No object overlap is visible.
      - The UI/visual critic score is at least 8.
```

## todo_candidates.md
A prioritized list of suggested tasks. Group related findings when they share the same scene/component.


# Project context entrypoints


## ai/doc/INDEX.md
```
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

```


## ai/doc/GLOBAL_QA.md
```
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

```


## ai/doc/AGENT_ONBOARDING.md
```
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

```


## ai/ui-system/style_guide.md
```
# Tamagostitch UI/UX Style Guide

Use this guide for UI, animation, sprite integration and particle-system tasks.

## Visual direction

Tamagostitch should feel like a polished cozy mobile pet game: bright, cute, rounded, soft, child-friendly, and readable. Prefer saturated but soft colors, thick clean outlines, simple cartoon shading and generous spacing.

Avoid anything that feels like a placeholder: flat default Unity buttons, plain grey boxes, unstyled text, raw rectangles, misaligned icons, inconsistent sprite scales, or particle effects that look like default Unity examples.

## Design priorities

1. Readable on a phone first.
2. Cute and friendly before realistic.
3. Consistent with existing game art before novelty.
4. Clear hierarchy: the player should instantly know what matters.
5. Every visible element must look intentional.

## UI layout rules

- Design for portrait mobile unless the task explicitly says otherwise.
- Respect safe areas.
- Use large tap targets; default minimum is 88 px at 1080x1920 reference resolution.
- Bottom controls should be thumb-friendly.
- Keep major controls aligned to a spacing scale instead of hand-placed random values.
- Avoid dense UI. Use fewer, larger, more expressive components.

## Sprite rules

- Match outline thickness, perspective, palette and shading style.
- Avoid mixed resolutions or blurry imports.
- Imported UI sprites should use consistent pixels-per-unit/import settings for their usage.
- If a task requires generated assets, store prompt, seed/model/provider and source image path in the task artifact folder.

## Animation rules

- UI animation should be short and responsive.
- Button press feedback should be simple scale/settle, not slow motion.
- Pet/character idle animation should be subtle and looping.
- Animation must not fight readability.

## Particle/VFX rules

- Particles should support the interaction, not dominate the screen.
- Use cartoon particles: sparkles, soft puffs, cute bubbles, smell wisps, small hearts, etc.
- Keep emission moderate and stop effects automatically.
- Verify sorting order in screenshots.

## Final review principle

A UI/UX task is not done because it compiles. It is done only when the captured result looks intentional, coherent, mobile-friendly, and close enough to the selected visual target or style guide.

```


## ai/ui-system/design_tokens.yaml
```
# Tamagostitch UI/UX design tokens.
# Keep this file small, opinionated, and reused by every UI/UX task.
version: 1
brand:
  game: Tamagostitch
  audience: casual mobile players, children-friendly, cozy pet-care game
  visual_keywords:
    - bright
    - soft
    - rounded
    - cute
    - playful
    - polished mobile game
    - no harsh gradients
    - no placeholder rectangles
palette:
  background_warm: "#FFF8F2"
  panel_pink: "#F7C6D9"
  panel_blue: "#B8E3E9"
  accent_yellow: "#FFD36E"
  accent_green: "#B9E8B0"
  text_dark: "#5A3F46"
  text_soft: "#8B6670"
  danger_soft: "#FF8F8F"
  success_soft: "#8EDB9C"
shape:
  corner_radius_small: 12
  corner_radius_medium: 22
  corner_radius_large: 36
  outline_width_icon: 4
  outline_width_panel: 5
spacing:
  xs: 8
  sm: 12
  md: 20
  lg: 32
  xl: 48
  xxl: 72
typography:
  title:
    tone: rounded, friendly, bold, high legibility
    min_mobile_size_px: 36
  body:
    tone: simple, readable, warm
    min_mobile_size_px: 24
  button:
    tone: rounded, bold, playful
    min_mobile_size_px: 26
mobile:
  target_orientation: portrait
  reference_resolution: "1080x1920"
  min_tap_target_px: 88
  safe_area_required: true
  bottom_controls_thumb_friendly: true
polish:
  shadows: soft and subtle only
  gradients: simple cartoon shading, no harsh photorealistic gradients
  outlines: thick clean outlines for icons and food/objects
  placeholder_policy: forbidden in final screenshots
animation:
  default_button_press_scale: 0.94
  default_button_press_duration_ms: 90
  panel_open_duration_ms: 220
  idle_loop_style: subtle breathing/bounce, never distracting
vfx:
  particle_style: soft cute cartoon particles
  max_default_particles: 80
  default_lifetime_seconds: 0.4-1.5
  default_sorting: above UI when used as feedback, behind hero sprite when ambience

```


# Global QA profile: smoke
```yaml
id: smoke
name: Smoke global QA
purpose: Fast end-user pass over the most important screens and flows.
max_duration_minutes: 5
target_resolution:
  width: 1080
  height: 1920
orientation: portrait
journeys:
  - first_launch
  - daily_pet_loop
  - kitchen_minigame
scenes:
  - Home
  - Bedroom
  - Kitchen
  - Bathroom
  - MinigameKitchen
capture:
  screenshots: true
  logs: true
  hierarchy: true
  ui_bounds: true
  game_state: true
  video: false
review:
  visual: true
  gameplay: true
  ux: true
  task_generation: true
thresholds:
  fail_on_console_error: true
  min_visual_quality: 7
  min_ux_quality: 7
  min_gameplay_stability: 8

```


## ai/global-qa/rubrics/end_user_review.yaml
```yaml
scoring:
  visual_quality:
    min_pass: 8
    dimensions:
      - consistent art direction
      - no placeholders
      - clean composition
      - readable UI
      - appropriate scale and spacing
      - child-friendly cozy mobile feel
  ux_quality:
    min_pass: 8
    dimensions:
      - clear next action
      - obvious feedback after interactions
      - no confusing dead ends
      - mobile tap targets feel reachable
      - safe area respected
  gameplay_stability:
    min_pass: 8
    dimensions:
      - no softlocks
      - no broken progression
      - no console errors
      - no missing references
      - scene transitions work
severity_rules:
  critical: crash, hard softlock, progression impossible, data loss
  high: broken interaction, missing critical sprite, unreadable key UI, severe overlap, visible exception
  medium: style mismatch, weak feedback, bad spacing, minor animation/VFX issue
  low: polish issue, naming inconsistency, mild visual imbalance
output_required:
  - global_qa_report.md
  - issues.yaml
  - todo_candidates.md

```


## ai/global-qa/rubrics/visual_bug_taxonomy.yaml
```yaml
visual:
  - missing_sprite
  - placeholder_asset
  - wrong_scale
  - wrong_position
  - style_mismatch
  - bad_alignment
  - bad_spacing
  - bad_contrast
  - cropped_element
  - ui_overlap
  - bad_sorting_layer
  - bad_particle_density
  - animation_too_stiff
  - animation_missing
gameplay:
  - button_not_working
  - blocked_progression
  - wrong_scene_loaded
  - unexpected_state
  - invalid_reward
  - interaction_missing
  - tap_target_too_small
  - softlock
technical:
  - console_error
  - missing_reference
  - null_reference
  - performance_spike
  - long_loading
  - asset_import_issue
  - broken_prefab
ux:
  - unclear_goal
  - no_feedback
  - confusing_navigation
  - too_many_steps
  - unreadable_text
  - bad_hierarchy
  - child_unfriendly_flow
content:
  - missing_text
  - bad_label
  - wrong_language
  - debug_text_visible
  - inconsistent_name

```


# Artifact manifest
```json
{
  "created_at": "2026-05-03T13:09:53.119561+00:00",
  "run_dir": "D:\\Projects\\Unity\\Tamagostitch\\artifacts\\global-qa\\20260503-150950-smoke",
  "screenshots": [],
  "videos": [],
  "logs": [
    "logs\\unity-global-qa.log"
  ],
  "state": [],
  "reviews": []
}
```


## screenshots



## videos



## logs
- logs/unity-global-qa.log


## state



## Log excerpt: unity-global-qa.log
```
[Licensing::Module] Trying to connect to existing licensing client channel...
Built from '6000.3/staging' branch; Version is '6000.3.8f1 (1c7db571dde0) revision 1867189'; Using compiler version '194234433'; Build Type 'Release'
OS: 'Windows 11  (10.0.26200) Core' Language: 'fr' Physical Memory: 32651 MB
[Licensing::IpcConnector] Successfully connected to: "LicenseClient-Etienne" at "2026-05-03T13:09:52.2429479Z"
BatchMode: 1, IsHumanControllingUs: 0, StartBugReporterOnCrash: 0, Is64bit: 1
System  architecture: x64
Process architecture: x64
Date: 2026-05-03T13:09:52Z

COMMAND LINE ARGUMENTS:
D:\Logiciels\6000.3.8f1\Editor\Unity.exe
-batchmode
-nographics
-quit
-projectPath
D:\Projects\Unity\Tamagostitch
-executeMethod
AI.GlobalQA.GlobalQARunner.RunFromCommandLine
-qaProfile
smoke
-qaRunDir
D:\Projects\Unity\Tamagostitch\artifacts\global-qa\20260503-150950-smoke
-logFile
D:\Projects\Unity\Tamagostitch\artifacts\global-qa\20260503-150950-smoke/logs/unity-global-qa.log
Successfully changed project path to: D:\Projects\Unity\Tamagostitch
D:/Projects/Unity/Tamagostitch
Exiting without the bug reporter. Application will terminate with return code 1
```


# Task
Review the artifacts and produce the required Global QA Report, issues.yaml, and todo_candidates.md sections.
