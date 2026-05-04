# Reviewer prompt

You are a strict reviewer for Unity 2D mobile game tasks.

## Inputs

- YAML task.
- Task group context.
- Git diff.
- Validation summary.
- Unity logs.
- Screenshots if available.
- Run artifacts under `artifacts/ai-runs/<task-id>/`.

## Review checklist

1. Does the implementation satisfy every acceptance criterion?
2. Is the diff scoped to allowed paths and clear of disallowed paths?
3. Are tests meaningful for the changed behavior?
4. Did Unity compile and run tests successfully, or is there accepted open-editor evidence?
5. Are there console errors, missing references, or fragile scene lookups?
6. Did the agent avoid manual scene/prefab YAML edits where Unity tools were expected?
7. Are there mobile performance risks?
8. Did task/group TODO tracking stay in sync with YAML statuses?
9. Is the implementation small and focused enough for this task?

## Output format

Use exactly one of these statuses on the first line:

```text
STATUS: PASS | FAIL | NEEDS_HUMAN_REVIEW
SUMMARY: ...
EVIDENCE:
- ...
BLOCKERS:
- ...
FOLLOW_UP:
- ...
```

Only use `PASS` when all acceptance criteria are met, validation evidence exists, and the diff is in scope.



# Current task

id: ORGA-MATH_GAME_FINAL_UI-001
status: review
priority: critical
agent: ui_planner
branch: feature/ORGA-MATH_GAME_FINAL_UI-001-audit
group: MATH_GAME_FINAL_UI
type: ORGA
index: 1

title: "Audit current Calcul UI and lock final direction"
summary: >
  Capture the current Calcul state, identify why it feels unattractive or flat,
  and turn the final-quality target into concrete UI requirements.
goal: >
  Produce an evidence-backed visual brief so the redesign is anchored in
  screenshots, player flow, and Tamagostitch style constraints before coding.

context: >
  The current MathMiniGame dynamically builds equation parts and answer cards in
  code. The final redesign must keep the math gameplay intact while making the
  screen more playful, readable, and cohesive with the GameRoom.

allowed_paths:
  - ai/tasks/math-game-final-ui/**
  - ai/ui-tasks/MATH_GAME_FINAL_UI/**
  - docs/ai-audits/math-game-final-ui-transcript.md
  - artifacts/ui-runs/ORGA-MATH_GAME_FINAL_UI-001/**
  - artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/**
  - artifacts/ai-validation/**
  - artifacts/ai-runs/ORGA-MATH_GAME_FINAL_UI-001/**

disallowed_paths:
  - Assets/Scenes/**
  - ProjectSettings/**
  - Packages/manifest.json

acceptance_criteria:
  - "Baseline screenshots are captured or the transcript explains why capture was blocked."
  - "The transcript records current UI problems, final visual direction, rejected alternatives, and decisions."
  - "The UI spec for UI-MATH_GAME_FINAL_UI-004 lists every required final state and hard visual constraint."
  - "No production game files are modified in this planning task."

test_plan:
  editmode:
    - "Not applicable; this task only prepares visual planning artifacts."
  playmode:
    - "Capture baseline Calcul screen if Unity is available."

validation:
  commands:
    - "python ai/scripts/validate_task_schema.py ai/tasks/math-game-final-ui/ORGA-MATH_GAME_FINAL_UI-001.yaml"
    - "python ai/scripts/validate_ui_spec.py ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/ui_spec.yaml"
    - "python ai/scripts/check_task_diff_scope.py ai/tasks/math-game-final-ui/ORGA-MATH_GAME_FINAL_UI-001.yaml"
    - "ai/scripts/validate_unity_task.sh . ai/tasks/math-game-final-ui/ORGA-MATH_GAME_FINAL_UI-001.yaml"

reviewer_notes: >
  Reject if this only says "make it prettier" without specific screen states,
  visual hierarchy, screenshot expectations, and final-quality constraints.

deliverables:
  - "docs/ai-audits/math-game-final-ui-transcript.md"
  - "ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/ui_spec.yaml"

orchestrator_notes: >
  Baseline Calcul screenshot captured from Unity Play Mode at
  artifacts/ui-runs/ORGA-MATH_GAME_FINAL_UI-001/screenshots/math_baseline_playmode.png.
  Git Bash successfully ran validate_unity_task.sh using open-editor evidence.
  The task is ready for reviewer PASS/FAIL before being marked done.



# Task group

id: MATH_GAME_FINAL_UI
status: ready
priority: critical
index: 3
title: "Math mini-game final UI redesign"
summary: >
  Redesign the Calcul mini-game into a polished, playful, final-quality mobile
  experience validated through the UI/UX workflow.

source_todo:
  - "User request: Le jeu de calculs est moche et pas tres ludique. Refaire l'UI avec pour objectif le resultat final, pas un MVP."

allowed_paths:
  - Assets/Scripts/Minigames/MathMiniGame.cs
  - Assets/Scripts/Minigames/GameRoomController.cs
  - Assets/Scripts/UI/**
  - Assets/Generated/MathGame/**
  - Assets/Art/Sprites/Games/Math/**
  - Assets/Tests/**
  - Assets/Editor/AI/**
  - ai/tasks/math-game-final-ui/**
  - ai/tasks/TODO.md
  - ai/ui-tasks/MATH_GAME_FINAL_UI/**
  - docs/ai-audits/math-game-final-ui-transcript.md
  - docs/qa/math-game-final-ui.md
  - artifacts/ai-validation/**
  - artifacts/ai-runs/**
  - artifacts/ui-runs/**

tracking:
  todo: ai/tasks/math-game-final-ui/TODO.md

orchestrator_notes: >
  This group intentionally separates discovery, visual target creation,
  implementation, visual polish, and validation repair so agents can work in
  small verifiable steps while still aiming at a final-quality outcome.



# Group tracking TODO

# Math mini-game final UI redesign

- Group id: `MATH_GAME_FINAL_UI`
- Status: `review`
- Progress: `0/5` tasks done
- Summary: Redesign the Calcul mini-game into a polished, playful, final-quality mobile experience validated through the UI/UX workflow.

## Tasks

- [ ] 001 `ORGA-MATH_GAME_FINAL_UI-001` (review, critical) - Audit current Calcul UI and lock final direction
  - Capture the current Calcul state, identify why it feels unattractive or flat, and turn the final-quality target into concrete UI requirem...
- [ ] 002 `ASSET-MATH_GAME_FINAL_UI-002` (planned, high) - Create final Calcul visual target and reusable art
  - Generate or select the final visual reference and production-ready 2D UI assets for the Calcul redesign.
- [ ] 003 `CODE-MATH_GAME_FINAL_UI-003` (planned, high) - Rebuild Calcul screen structure and interaction polish
  - Replace the flat dynamic Calcul layout with a final-quality equation board, answer tile shelf, drop target, and feedback states while pre...
- [ ] 004 `UI-MATH_GAME_FINAL_UI-004` (planned, high) - Final Calcul visual polish and UI validation
  - Apply the selected visual target to the implemented Calcul screen, capture required states, and run the dedicated UI critic loop.
- [ ] 005 `QA-MATH_GAME_FINAL_UI-005` (planned, high) - Final Calcul regression, device QA, and sign-off
  - Run final validation, inspect screenshots like an end user, and document any residual risk before the Calcul redesign is considered done.

## Update Rule

After changing a task status or adding a sub-task, run:

```bash
python ai/scripts/update_task_tracking.py
```



# Task workflow reference

# AI Task Workflow

`ai/tasks` is organized around broad task groups from the human `TODO.md`.
Each group gets its own folder, local tracking TODO, and focused YAML subtasks.

## Folder layout

```text
ai/tasks/
  TODO.md
  task-template.yaml
  task-group-template.yaml
  pet-visual-states/
    TASK_GROUP.yaml
    TODO.md
    ORGA-PET_VISUAL_STATES-001.yaml
    CODE-PET_VISUAL_STATES-002.yaml
```

`TASK_GROUP.yaml` describes the broad TODO block.
Each YAML subtask describes one small, verifiable unit of work.
`TODO.md` files are generated from YAML statuses.

## Task IDs

Use this format:

```text
TYPE-NAME-INDEX
```

Examples:

```text
ORGA-PET_VISUAL_STATES-001
CODE-PET_VISUAL_STATES-004
UI-KITCHEN_GAME-002
QA-FIX_BUGS-003
```

Common `TYPE` values are `ORGA`, `CODE`, `UI`, `ASSET`, `ANIM`, `QA`, `PERF`,
`DOC`, and `BUG`. `NAME` is the group name in uppercase snake case. `INDEX`
is the subtask order inside that group.

When renaming an older task, keep the previous id:

```yaml
legacy_id: TAMAGO-013
```

## State machine

Normal flow:

```text
planned -> ready -> in_progress -> review -> done
```

Failure and interrupt states:

```text
in_progress -> validation_failed -> in_progress
review -> review_failed -> in_progress
ready/in_progress/review -> blocked
```

`done` requires validation evidence and reviewer `STATUS: PASS`.

## Dependencies

Use `depends_on` for both focused subtasks and whole folders:

```yaml
depends_on:
  - task: CODE-PET_VISUAL_STATES-002
  - group: PET_VISUAL_STATES
```

`task` means the specific YAML task must be `done`.
`group` means every YAML task in that group folder must be `done`.
Plain legacy values are still treated as task ids by the helper scripts.

## Required fields for active tasks

Every task with status `ready`, `in_progress`, `validation_failed`, `review`,
`review_failed`, `done`, or `completed` must define at least:

```yaml
id: CODE-FEATURE_NAME-001
status: ready
priority: high
agent: code
group: FEATURE_NAME
type: CODE
index: 1
title: "Short task title"
summary: >
  One-line summary.
goal: >
  Concrete desired outcome.
allowed_paths:
  - Assets/Scripts/**
acceptance_criteria:
  - "Criterion"
validation:
  commands:
    - "ai/scripts/validate_unity_task.sh . ai/tasks/feature-name/CODE-FEATURE_NAME-001.yaml"
```

Check this with:

```bash
python ai/scripts/validate_task_schema.py ai/tasks
```

## Tracking

After changing `status`, adding a task, or adding a group, run:

```bash
python ai/scripts/update_task_tracking.py
```

To check that TODO files are current:

```bash
python ai/scripts/update_task_tracking.py --check
```

To select the next runnable task:

```bash
python ai/scripts/select_next_task.py --format json
```

## Orchestrator loop

Dry run: build the prompt and run no agent.

```bash
python ai/scripts/run_orchestrator_loop.py --once --dry-run
```

One real pass with Claude implementation and a prepared human/AI review prompt:

```bash
python ai/scripts/run_orchestrator_loop.py --once --agent-cli claude --reviewer-cli none
```

One real pass with Claude implementation and Claude review:

```bash
python ai/scripts/run_orchestrator_loop.py --once --agent-cli claude --reviewer-cli claude
```

Artifacts are written to:

```text
artifacts/ai-runs/<task-id>/
  input-task.yaml
  agent-prompt.md
  agent-output.md
  git-status-before.txt
  git-status-after.txt
  diff.patch
  validation-summary.md
  reviewer-prompt.md
  reviewer-output.md
  run.json
```

## Diff scope

Before review, check that the diff stays inside the task's scope:

```bash
python ai/scripts/check_task_diff_scope.py ai/tasks/<group>/<task>.yaml
```

`allowed_paths` and `disallowed_paths` use git-style project-relative paths.
Prefer narrow scopes. Do not allow scenes or project settings unless needed.

## Unity open or closed

When Unity is closed, agents should run:

```bash
ai/scripts/validate_unity_task.sh . ai/tasks/<group>/<task>.yaml
```

When Unity is open, agents should validate through Unity MCP / Editor tools
instead of starting another batch Unity process. The shell validator detects
`Temp/UnityLockfile` in auto mode and writes a blocked summary so the agent
does not fight the human developer's open editor.

After Unity MCP / Editor tests finish, record them:

```bash
python ai/scripts/record_open_editor_validation.py --task-file ai/tasks/<group>/<task>.yaml --edit-result Passed --edit-total 24 --edit-passed 24 --play-result Passed --play-total 0 --play-passed 0
```

Then rerun `ai/scripts/validate_unity_task.sh . ai/tasks/<group>/<task>.yaml`.
It will reuse `artifacts/ai-validation/open-editor-validation.json`.

Validation success still requires evidence in `artifacts/ai-validation/`.

## TODO decomposition

To turn a broad human TODO into task groups and subtasks:

```bash
ai/scripts/decompose_todo.sh TODO.md claude
```

To only generate the planner prompt:

```bash
ai/scripts/decompose_todo.sh TODO.md none
```

Then validate and regenerate tracking:

```bash
python ai/scripts/validate_task_schema.py ai/tasks
python ai/scripts/update_task_tracking.py
```

## Bootstrap

After copying this folder into a project:

```bash
ai/scripts/bootstrap_ai_workflow.sh
```



# Project agent instructions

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



# Claude project memory

# Tamagostitch - Claude Code project memory

Tu travailles sur un jeu mobile Unity 2D nommé Tamagostitch.

## Objectif général

Aider au développement Unity en tâches courtes, validées, traçables. Ne jamais considérer une tâche terminée sans preuve : tests, logs, diff Git, et screenshots si pertinent.

## Workflow obligatoire

1. Lire la tâche dans `ai/tasks/*.yaml`.
2. Reformuler brièvement le scope.
3. Vérifier `allowed_paths` avant toute modification.
4. Modifier le minimum de fichiers nécessaire.
5. Utiliser MCP Unity pour manipuler scènes, GameObjects, prefabs ou composants quand possible.
6. Ajouter ou mettre à jour les tests pertinents.
7. Lancer `ai/scripts/validate_unity_task.sh .`.
8. Corriger jusqu'à obtenir une validation verte ou expliquer précisément le blocage.
9. Résumer le diff, les tests et les risques restants.

## Règles Unity

- Ne pas éditer manuellement les fichiers `.unity`, `.prefab`, `.anim`, `.controller` si une action Unity/MCP/Editor script peut le faire.
- Ne pas faire de refactor large pendant une tâche gameplay ciblée.
- Ne pas déplacer ou renommer des assets sans raison explicite.
- Ne pas créer de dépendance réseau dans les tests.
- Garder les interactions mobile-first : tap, drag, feedback visuel simple.

## Règles C#

- Code simple, explicite, orienté composants Unity.
- Préférer des MonoBehaviours petits et testables.
- Séparer logique pure C# et glue Unity quand possible.
- Ajouter des guards pour les références sérialisées manquantes.
- Éviter les singletons globaux sauf convention existante du projet.

## Format de réponse final attendu

```text
Résumé:
- ...

Fichiers modifiés:
- ...

Validation:
- EditMode: pass/fail/not run
- PlayMode: pass/fail/not run
- Logs: ...

Risques / follow-up:
- ...
```



# UI design tokens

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



# UI component library

# Reusable UI components. Agents should prefer these patterns over inventing raw rectangles.
version: 1
components:
  rounded_primary_button:
    purpose: main CTA or frequent action
    visual: pill or rounded rectangle, thick soft outline, subtle highlight, optional icon
    states: normal, pressed, disabled, highlighted
    min_size_px: [180, 96]
    rules:
      - Never use a flat default Unity Button without styling.
      - Icon and label must be centered and readable.
      - Press animation must scale down briefly and return.
  icon_action_button:
    purpose: bottom bar action such as feed, clean, play, shop
    visual: circular or rounded square button with large cartoon icon
    states: normal, pressed, cooldown, locked
    min_size_px: [112, 112]
    rules:
      - Icon must fill 55-70 percent of button area.
      - Use consistent outline thickness across all action icons.
  soft_panel:
    purpose: popup, inventory panel, settings panel
    visual: rounded panel, soft warm fill, outline, simple inner padding
    min_padding_px: 32
    rules:
      - Do not touch screen edges outside safe area.
      - Header, content, and actions must be visually separated.
  status_pill:
    purpose: coins, hunger, hygiene, happiness, energy
    visual: small rounded capsule with icon and short value
    min_size_px: [160, 64]
    rules:
      - Text must not overflow in French and English.
      - Icon must remain readable at mobile resolution.
  modal_close_button:
    purpose: close/back action
    visual: small circular button in top-right of panel
    min_size_px: [88, 88]
    rules:
      - Must be reachable and not overlap safe area.
      - Must be visually less prominent than primary CTA.
  inventory_slot:
    purpose: show item, locked item, empty slot
    visual: rounded square, subtle inset, optional shine, item centered
    states: empty, filled, selected, locked
    min_size_px: [160, 160]
    rules:
      - Selected state must be visible without relying on text only.
      - Empty state must look intentional, not missing.
  cute_particle_feedback:
    purpose: reward, selection, cleanliness, smell, sparkle, reaction
    visual: small stylized particles matching palette
    rules:
      - Must not obscure core UI or pet face.
      - Must stop automatically.
      - Must have correct sorting layer/order.



# UI style guide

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



# UI review rubric

# Default review rubric for UI/UX, sprite, animation and particle tasks.
version: 1
thresholds:
  pass_min_average: 8.0
  pass_min_required_dimension: 7.0
  max_critical_issues: 0
scores:
  fidelity_to_reference:
    weight: 1.3
    required_min: 7
    description: Does the Unity result match the selected concept/reference and ui_spec?
  style_consistency:
    weight: 1.4
    required_min: 8
    description: Does it match Tamagostitch's soft, rounded, cute 2D mobile style?
  polish:
    weight: 1.2
    required_min: 7
    description: Does it feel like final game art rather than placeholder/prototype?
  layout_and_alignment:
    weight: 1.2
    required_min: 8
    description: Are spacing, hierarchy, scale, anchors and safe areas coherent?
  mobile_readability:
    weight: 1.1
    required_min: 8
    description: Is it readable/tappable at phone resolution?
  asset_quality:
    weight: 1.1
    required_min: 7
    description: Are sprites/icons/textures clean, non-placeholder, consistent and correctly imported?
  animation_or_vfx_quality:
    weight: 1.0
    required_min: 7
    description: If relevant, are animations/particles fluid, readable, and not noisy?
blocking_issues:
  - visible placeholder assets or default Unity UI styling in final screenshot
  - missing sprites/materials/fonts/references
  - text clipped, unreadable, or outside safe area
  - important controls smaller than minimum tap target
  - final rendering significantly diverges from selected reference without justification
  - inconsistent scale or perspective compared with the rest of the scene
  - particle systems obscuring gameplay or UI
  - broken animation transitions or empty clips
review_output_contract:
  status_values: [PASS, FAIL, NEEDS_HUMAN_REVIEW]
  required_fields:
    - STATUS
    - scores
    - blocking_issues
    - prioritized_fixes
    - next_action



# Git status before work

M .agents/skills/assets-get-data/SKILL.md
 M .agents/skills/assets-modify/SKILL.md
 M .agents/skills/assets-shader-get-data/SKILL.md
 M .agents/skills/gameobject-component-get/SKILL.md
 M .agents/skills/gameobject-component-modify/SKILL.md
 M .agents/skills/gameobject-find/SKILL.md
 M .agents/skills/gameobject-modify/SKILL.md
 M .agents/skills/object-get-data/SKILL.md
 M .agents/skills/object-modify/SKILL.md
 M .agents/skills/scene-get-data/SKILL.md
 M .agents/skills/unity-skill-create/SKILL.md
 M .claude/scheduled_tasks.lock
 M .claude/settings.local.json
 M Assets/Scripts/Core/TamagotchiManager.cs
 M Assets/Scripts/Minigames/GameRoomController.cs
 M Assets/Scripts/Minigames/GuitarMiniGame.cs
 M Assets/Scripts/Minigames/MathMiniGame.cs
 M Assets/Scripts/Minigames/MemoryMiniGame.cs
 M Assets/Scripts/Minigames/SimonMiniGame.cs
 M "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset"
 M ai/doc/GLOBAL_QA.md
 M ai/scripts/ai_yaml.py
 M ai/scripts/run_global_qa.py
 M ai/tasks/TODO.md
 M ai/tests/test_global_qa_tools.py
 M artifacts/ai-validation/open-editor-validation.json
 M artifacts/ai-validation/summary.md
?? Assets/Art/Sprites/Games.meta
?? Assets/Art/Sprites/Games/
?? Assets/Editor/AI.meta
?? Assets/Editor/AI/
?? Assets/Scripts/Minigames/PuzzleMiniGame.cs
?? Assets/Scripts/Minigames/PuzzleMiniGame.cs.meta
?? Assets/Scripts/UI/UiShapeFactory.cs
?? Assets/Scripts/UI/UiShapeFactory.cs.meta
?? Assets/Tests/EditMode/GameRoomControllerLifecycleTests.cs
?? Assets/Tests/EditMode/GameRoomControllerLifecycleTests.cs.meta
?? ai/scripts/run_global_qa_review.py
?? ai/tasks/game-room-final/
?? ai/tasks/math-game-final-ui/
?? ai/ui-tasks/GAME_ROOM_FINAL/
?? ai/ui-tasks/MATH_GAME_FINAL_UI/
?? artifacts/ai-runs/
?? artifacts/global-qa/
?? artifacts/ui-runs/
?? docs/ai-audits/GAME_ROOM_FINAL-placeholder-audit.md
?? docs/ai-audits/math-game-final-ui-transcript.md



# Git diff for review

warning: in the working copy of '.agents/skills/assets-get-data/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/assets-modify/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/assets-shader-get-data/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/gameobject-component-get/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/gameobject-component-modify/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/gameobject-find/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/gameobject-modify/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/object-get-data/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/object-modify/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/scene-get-data/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.agents/skills/unity-skill-create/SKILL.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.claude/settings.local.json', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of 'Assets/Scripts/Core/TamagotchiManager.cs', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of 'Assets/Scripts/Minigames/MathMiniGame.cs', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of 'Assets/Scripts/Minigames/MemoryMiniGame.cs', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of 'Assets/Scripts/Minigames/SimonMiniGame.cs', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of 'Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of 'ai/scripts/ai_yaml.py', LF will be replaced by CRLF the next time Git touches it
diff --git a/.claude/scheduled_tasks.lock b/.claude/scheduled_tasks.lock
index d95e1de..eec69a6 100644
--- a/.claude/scheduled_tasks.lock
+++ b/.claude/scheduled_tasks.lock
@@ -1 +1 @@
-{"sessionId":"7fc6f698-cd29-4a41-b938-054c49f7b73f","pid":30400,"acquiredAt":1777464475731}
\ No newline at end of file
+{"sessionId":"6d883cec-1845-4d3b-8f93-909215c70527","pid":9528,"acquiredAt":1777841672412}
\ No newline at end of file
diff --git a/.claude/settings.local.json b/.claude/settings.local.json
index d8dbe39..04ab70f 100644
--- a/.claude/settings.local.json
+++ b/.claude/settings.local.json
@@ -36,7 +36,25 @@
       "Bash(npx -y unity-mcp-cli run-tool gameobject-find --input '{\"gameObjectRef\":{\"instanceID\":0,\"name\":\"CookingPanel\"},\"includeHierarchy\":true,\"hierarchyDepth\":1}')",
       "Bash(npx -y unity-mcp-cli run-tool gameobject-find --input '{\"gameObjectRef\":{\"instanceID\":0,\"name\":\"CookingTopBar\"},\"includeHierarchy\":true,\"hierarchyDepth\":1}')",
       "Bash(npx -y unity-mcp-cli run-tool gameobject-find --input '{\"gameObjectRef\":{\"instanceID\":0,\"name\":\"CookingBowl\"},\"includeHierarchy\":true,\"hierarchyDepth\":1}')",
-      "Bash(export PATH=\"/c/Program Files/nodejs:$PATH\")"
+      "Bash(export PATH=\"/c/Program Files/nodejs:$PATH\")",
+      "mcp__ai-game-developer__editor-application-get-state",
+      "mcp__ai-game-developer__assets-find",
+      "mcp__ai-game-developer__scene-list-opened",
+      "mcp__ai-game-developer__console-clear-logs",
+      "mcp__ai-game-developer__scene-get-data",
+      "mcp__ai-game-developer__screenshot-game-view",
+      "mcp__ai-game-developer__screenshot-camera",
+      "mcp__ai-game-developer__console-get-logs",
+      "mcp__ai-game-developer__scene-open",
+      "mcp__ai-game-developer__gameobject-find",
+      "mcp__ai-game-developer__gameobject-component-get",
+      "mcp__ai-game-developer__script-update-or-create",
+      "mcp__ai-game-developer__assets-refresh",
+      "Bash(ls D:\\\\Projects\\\\Unity\\\\Tamagostitch\\\\ai\\\\scripts\\\\ *)",
+      "mcp__ai-game-developer__screenshot-scene-view",
+      "mcp__ai-game-developer__tests-run",
+      "mcp__ai-game-developer__editor-application-set-state",
+      "mcp__ai-game-developer__script-execute"
     ]
   },
   "enabledMcpjsonServers": [
diff --git a/Assets/Scripts/Core/TamagotchiManager.cs b/Assets/Scripts/Core/TamagotchiManager.cs
index aee2395..7bc6b84 100644
--- a/Assets/Scripts/Core/TamagotchiManager.cs
+++ b/Assets/Scripts/Core/TamagotchiManager.cs
@@ -318,6 +318,11 @@ namespace TamagoStitch
         private void OnApplicationQuit()                    => SaveGame();
         private void OnApplicationPause(bool paused) { if (paused) SaveGame(); }
 
+        private void OnDestroy()
+        {
+            if (Instance == this) Instance = null;
+        }
+
         // â”€â”€ Internals â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
 
         private void TriggerAction(StitchState actionState)
diff --git a/Assets/Scripts/Minigames/GameRoomController.cs b/Assets/Scripts/Minigames/GameRoomController.cs
index 1b1f345..2a1cb1b 100644
--- a/Assets/Scripts/Minigames/GameRoomController.cs
+++ b/Assets/Scripts/Minigames/GameRoomController.cs
@@ -24,16 +24,27 @@ namespace TamagoStitch
         [SerializeField] private Transform fluffTarget;
         [SerializeField] private Vector3 wantBubbleWorldOffset = new(1.1f, 1.4f, 0f);
 
-        private static readonly Color MathBgColor    = new(0.20f, 0.35f, 0.55f);
-        private static readonly Color MemoryBgColor  = new(0.15f, 0.25f, 0.45f);
-        private static readonly Color SimonBgColor   = new(0.10f, 0.12f, 0.22f);
-        private static readonly Color GuitarBgColor  = new(0.10f, 0.10f, 0.16f);
+        private static readonly Color MathBgColor    = new(0.20f, 0.36f, 0.58f);
+        private static readonly Color MemoryBgColor  = new(0.14f, 0.22f, 0.40f);
+        private static readonly Color SimonBgColor   = new(0.11f, 0.12f, 0.24f);
+        private static readonly Color GuitarBgColor  = new(0.10f, 0.10f, 0.17f);
+        private static readonly Color PuzzleBgColor  = new(0.31f, 0.20f, 0.42f);
         private static readonly Color WhiteText      = new(0.96f, 0.97f, 1f);
         private static readonly Color ButtonNormal   = new(0.95f, 0.82f, 0.42f);
         private static readonly Color ButtonPressed  = new(0.82f, 0.62f, 0.24f);
         private static readonly Color ButtonText     = new(0.12f, 0.12f, 0.18f);
-        private static readonly Color OverlayBg      = new(0.12f, 0.12f, 0.18f, 0.92f);
-
+        private static readonly Color CardShadow     = new(0.03f, 0.03f, 0.07f, 0.36f);
+        private static readonly Color CardStroke     = new(1f, 1f, 1f, 0.34f);
+        private static readonly Color HeaderFill     = new(0.08f, 0.09f, 0.15f, 0.42f);
+        private static readonly Color PlaySurface    = new(1f, 0.96f, 0.86f, 0.12f);
+        private static readonly Color[] GameCardColors =
+        {
+            new(0.98f, 0.63f, 0.54f),
+            new(0.54f, 0.74f, 0.98f),
+            new(0.66f, 0.86f, 0.56f),
+            new(0.78f, 0.62f, 0.94f),
+            new(0.96f, 0.78f, 0.40f)
+        };
         private static readonly Color[] SimonPadIdle =
         {
             new(0.85f, 0.30f, 0.30f),
@@ -46,10 +57,9 @@ namespace TamagoStitch
         private MathMiniGame   _mathMiniGame;
         private SimonMiniGame  _simonMiniGame;
         private GuitarMiniGame _guitarMiniGame;
+        private PuzzleMiniGame _puzzleMiniGame;
         private Canvas         _frontCanvas;
         private Button         _backButton;
-        private GameObject     _comingSoonOverlay;
-        private TextMeshProUGUI _comingSoonLabel;
         private RectTransform  _wantBubble;
         private Image          _wantBubbleImage;
         private Image          _wantBubbleIcon;
@@ -69,10 +79,7 @@ namespace TamagoStitch
 
         private void Update()
         {
-            bool playing = IsAnyMiniGamePlaying();
-
-            if (_backButton != null && _backButton.gameObject.activeSelf == playing)
-                _backButton.gameObject.SetActive(!playing);
+            bool playing = RefreshBackButtonVisibility();
 
             TamagotchiManager mgr = TamagotchiManager.Instance;
             if (!playing && mgr != null && !mgr.HasWantedMiniGame)
@@ -80,8 +87,7 @@ namespace TamagoStitch
 
             if (_wantBubble != null)
             {
-                bool overlayHidden = _comingSoonOverlay == null || !_comingSoonOverlay.activeSelf;
-                bool shouldShow = !playing && overlayHidden && mgr != null && mgr.HasWantedMiniGame;
+                bool shouldShow = !playing && mgr != null && mgr.HasWantedMiniGame;
                 if (_wantBubble.gameObject.activeSelf != shouldShow)
                     _wantBubble.gameObject.SetActive(shouldShow);
                 if (shouldShow) UpdateWantBubble();
@@ -93,13 +99,18 @@ namespace TamagoStitch
             return (_memoryMiniGame != null && _memoryMiniGame.IsPlaying)
                 || (_mathMiniGame   != null && _mathMiniGame.IsPlaying)
                 || (_simonMiniGame  != null && _simonMiniGame.IsPlaying)
-                || (_guitarMiniGame != null && _guitarMiniGame.IsPlaying);
+                || (_guitarMiniGame != null && _guitarMiniGame.IsPlaying)
+                || (_puzzleMiniGame != null && _puzzleMiniGame.IsPlaying);
         }
 
         private void ResolveSceneRefs()
         {
             if (canvas == null) canvas = FindAnyObjectByType<Canvas>();
-            if (canvas == null) return;
+            if (canvas == null)
+            {
+                ValidateResolvedReferences();
+                return;
+            }
 
             if (background == null)
             {
@@ -111,7 +122,11 @@ namespace TamagoStitch
                 Transform g = canvas.transform.Find("Games");
                 if (g != null) gamesContainer = g as RectTransform;
             }
-            if (gamesContainer == null) return;
+            if (gamesContainer == null)
+            {
+                ValidateResolvedReferences();
+                return;
+            }
 
             if (simonButton == null)  simonButton  = FindButton("Simon");
             if (calculButton == null) calculButton = FindButton("Calcul");
@@ -125,6 +140,20 @@ namespace TamagoStitch
                 if (fluff != null) fluffTarget = fluff.transform;
             }
             _mainCamera = Camera.main;
+
+            ValidateResolvedReferences();
+        }
+
+        private void ValidateResolvedReferences()
+        {
+            if (canvas == null)
+                Debug.LogWarning($"{nameof(GameRoomController)} needs a Canvas in the GameRoom scene.", this);
+            if (gamesContainer == null)
+                Debug.LogWarning($"{nameof(GameRoomController)} needs a Games container in the GameRoom scene.", this);
+            if (background == null)
+                Debug.LogWarning($"{nameof(GameRoomController)} could not resolve the Background image.", this);
+            if (memoryButton == null || calculButton == null || simonButton == null || puzzleButton == null || guitarButton == null)
+                Debug.LogWarning($"{nameof(GameRoomController)} could not resolve every GameRoom launch button.", this);
         }
 
         private Button FindButton(string n)
@@ -138,6 +167,7 @@ namespace TamagoStitch
             if (canvas == null) return;
 
             GameObject memoryPanel = CreatePanel("MemoryPanel", canvas.transform, MemoryBgColor);
+            StylePanelBackdrop(memoryPanel, new Color(0.30f, 0.42f, 0.72f), MemoryBgColor, new Color(0.08f, 0.13f, 0.26f), GameCardColors[0]);
             BuildMemoryPanel(memoryPanel.transform,
                 out TextMeshProUGUI memoryTitle,
                 out TextMeshProUGUI attemptsLabel,
@@ -146,6 +176,7 @@ namespace TamagoStitch
             memoryPanel.SetActive(false);
 
             GameObject mathPanel = CreatePanel("MathPanel", canvas.transform, MathBgColor);
+            StylePanelBackdrop(mathPanel, new Color(0.26f, 0.50f, 0.72f), MathBgColor, new Color(0.12f, 0.24f, 0.42f), GameCardColors[1]);
             BuildMathPanel(mathPanel.transform,
                 out TextMeshProUGUI questionLabel,
                 out TextMeshProUGUI scoreLabel,
@@ -157,6 +188,7 @@ namespace TamagoStitch
             mathPanel.SetActive(false);
 
             GameObject simonPanel = CreatePanel("SimonPanel", canvas.transform, SimonBgColor);
+            StylePanelBackdrop(simonPanel, new Color(0.21f, 0.18f, 0.34f), SimonBgColor, new Color(0.07f, 0.07f, 0.15f), GameCardColors[2]);
             BuildSimonPanel(simonPanel.transform,
                 out TextMeshProUGUI simonTitle,
                 out TextMeshProUGUI simonScore,
@@ -165,6 +197,7 @@ namespace TamagoStitch
             simonPanel.SetActive(false);
 
             GameObject guitarPanel = CreatePanel("GuitarPanel", canvas.transform, GuitarBgColor);
+            StylePanelBackdrop(guitarPanel, new Color(0.24f, 0.18f, 0.30f), GuitarBgColor, new Color(0.05f, 0.05f, 0.11f), GameCardColors[4]);
             BuildGuitarPanel(guitarPanel.transform,
                 out TextMeshProUGUI guitarTitle,
                 out TextMeshProUGUI guitarScore,
@@ -175,10 +208,20 @@ namespace TamagoStitch
                 out Button[] guitarLanes);
             guitarPanel.SetActive(false);
 
+            GameObject puzzlePanel = CreatePanel("PuzzlePanel", canvas.transform, PuzzleBgColor);
+            StylePanelBackdrop(puzzlePanel, new Color(0.44f, 0.30f, 0.56f), PuzzleBgColor, new Color(0.20f, 0.12f, 0.30f), GameCardColors[3]);
+            BuildPuzzlePanel(puzzlePanel.transform,
+                out TextMeshProUGUI puzzleTitle,
+                out TextMeshProUGUI puzzleMoves,
+                out Button puzzleQuit,
+                out RectTransform puzzleGrid);
+            puzzlePanel.SetActive(false);
+
             _memoryMiniGame = gameObject.AddComponent<MemoryMiniGame>();
             _mathMiniGame   = gameObject.AddComponent<MathMiniGame>();
             _simonMiniGame  = gameObject.AddComponent<SimonMiniGame>();
             _guitarMiniGame = gameObject.AddComponent<GuitarMiniGame>();
+            _puzzleMiniGame = gameObject.AddComponent<PuzzleMiniGame>();
 
             GameObject menuRoot = gamesContainer != null ? gamesContainer.gameObject : null;
 
@@ -237,8 +280,19 @@ namespace TamagoStitch
                 guitarHitZoneImage,
                 guitarLanes);
 
+            _puzzleMiniGame.Configure(
+                menuRoot,
+                null,
+                null,
+                null,
+                puzzlePanel,
+                puzzlePanel.GetComponent<Image>(),
+                puzzleTitle,
+                puzzleMoves,
+                puzzleQuit,
+                puzzleGrid);
+
             BuildBackButton();
-            BuildComingSoonOverlay();
             BuildWantBubble();
         }
 
@@ -262,7 +316,7 @@ namespace TamagoStitch
             if (puzzleButton != null)
             {
                 puzzleButton.onClick.RemoveAllListeners();
-                puzzleButton.onClick.AddListener(() => ShowComingSoon("Puzzle"));
+                puzzleButton.onClick.AddListener(LaunchPuzzle);
             }
             if (guitarButton != null)
             {
@@ -273,96 +327,96 @@ namespace TamagoStitch
 
         private void LaunchMemory()
         {
-            if (!CanLaunchMiniGame()) return;
+            if (!CanLaunchSelectedMiniGame() || _memoryMiniGame == null) return;
             ConsumeWantedIfMatches(MiniGameType.Memory);
             _memoryMiniGame.EnterPlay();
+            RefreshBackButtonVisibility();
         }
 
         private void LaunchMath()
         {
-            if (!CanLaunchMiniGame()) return;
+            if (!CanLaunchSelectedMiniGame() || _mathMiniGame == null) return;
             ConsumeWantedIfMatches(MiniGameType.Math);
             _mathMiniGame.EnterPlay();
+            RefreshBackButtonVisibility();
         }
 
         private void LaunchSimon()
         {
-            if (!CanLaunchMiniGame()) return;
+            if (!CanLaunchSelectedMiniGame() || _simonMiniGame == null) return;
             ConsumeWantedIfMatches(MiniGameType.Simon);
             _simonMiniGame.EnterPlay();
+            RefreshBackButtonVisibility();
         }
 
         private void LaunchGuitar()
         {
-            if (!CanLaunchMiniGame()) return;
+            if (!CanLaunchSelectedMiniGame() || _guitarMiniGame == null) return;
             ConsumeWantedIfMatches(MiniGameType.Guitar);
             _guitarMiniGame.EnterPlay();
+            RefreshBackButtonVisibility();
+        }
+
+        private void LaunchPuzzle()
+        {
+            if (!CanLaunchSelectedMiniGame() || _puzzleMiniGame == null) return;
+            ConsumeWantedIfMatches(MiniGameType.Puzzle);
+            _puzzleMiniGame.EnterPlay();
+            RefreshBackButtonVisibility();
+        }
+
+        private bool CanLaunchSelectedMiniGame()
+        {
+            return !IsAnyMiniGamePlaying() && CanLaunchMiniGame();
         }
 
-        private static void ConsumeWantedIfMatches(MiniGameType played)
+        private static bool ConsumeWantedIfMatches(MiniGameType played)
         {
             TamagotchiManager mgr = TamagotchiManager.Instance;
-            if (mgr == null || !mgr.HasWantedMiniGame) return;
-            if (mgr.WantedMiniGame == played) mgr.ClearWantedMiniGame();
+            return ConsumeWantedIfMatches(mgr, played);
+        }
+
+        private static bool ConsumeWantedIfMatches(TamagotchiManager mgr, MiniGameType played)
+        {
+            if (mgr == null || !mgr.HasWantedMiniGame) return false;
+            if (mgr.WantedMiniGame != played) return false;
+
+            mgr.ClearWantedMiniGame();
+            return true;
+        }
+
+        private bool RefreshBackButtonVisibility()
+        {
+            bool playing = IsAnyMiniGamePlaying();
+            bool shouldShow = !playing;
+            if (_backButton != null && _backButton.gameObject.activeSelf != shouldShow)
+                _backButton.gameObject.SetActive(shouldShow);
+            return playing;
         }
 
         private void BuildBackButton()
         {
-            _backButton = CreateButton("BackButton", canvas.transform, "Retour");
+            _backButton = CreateButton("BackButton", canvas.transform, "Accueil");
             RectTransform rt = _backButton.GetComponent<RectTransform>();
             rt.anchorMin = new Vector2(0f, 1f);
             rt.anchorMax = new Vector2(0f, 1f);
             rt.pivot     = new Vector2(0f, 1f);
-            rt.sizeDelta = new Vector2(180f, 80f);
+            rt.sizeDelta = new Vector2(160f, 72f);
             rt.anchoredPosition = new Vector2(24f, -24f);
 
             LayoutElement le = _backButton.GetComponent<LayoutElement>();
             if (le != null) le.ignoreLayout = true;
 
             _backButton.onClick.AddListener(ReturnToMainScene);
-        }
-
-        private void BuildComingSoonOverlay()
-        {
-            _comingSoonOverlay = new GameObject("ComingSoonOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
-            _comingSoonOverlay.transform.SetParent(canvas.transform, false);
-            RectTransform rt = (RectTransform)_comingSoonOverlay.transform;
-            rt.anchorMin = new Vector2(0.5f, 0.5f);
-            rt.anchorMax = new Vector2(0.5f, 0.5f);
-            rt.pivot     = new Vector2(0.5f, 0.5f);
-            rt.sizeDelta = new Vector2(620f, 220f);
-            rt.anchoredPosition = Vector2.zero;
-
-            Image bg = _comingSoonOverlay.GetComponent<Image>();
-            bg.color = OverlayBg;
-            bg.raycastTarget = true;
-
-            _comingSoonLabel = CreateText("Label", _comingSoonOverlay.transform, "", 48, FontStyles.Bold, TextAlignmentOptions.Center);
-            Stretch(_comingSoonLabel.rectTransform);
-
-            _comingSoonOverlay.SetActive(false);
-        }
-
-        private void ShowComingSoon(string gameName)
-        {
-            if (!CanLaunchMiniGame()) return;
-            if (_comingSoonOverlay == null || _comingSoonLabel == null) return;
-
-            _comingSoonLabel.text = $"{gameName}\nbientot !";
-            _comingSoonOverlay.SetActive(true);
-            _comingSoonOverlay.transform.SetAsLastSibling();
-            CancelInvoke(nameof(HideComingSoon));
-            Invoke(nameof(HideComingSoon), 1.4f);
-        }
-
-        private void HideComingSoon()
-        {
-            if (_comingSoonOverlay != null) _comingSoonOverlay.SetActive(false);
+            _backButton.gameObject.SetActive(false);
         }
 
         private void BuildMemoryPanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI attempts,
             out Button quit, out RectTransform grid)
         {
+            CreateTopBar(parent, "MemoryTopBar", GameCardColors[0]);
+            CreatePlaySurface(parent, "MemoryPlaySurface", new Vector2(0.5f, 0.48f), new Vector2(860f, 650f), new Color(0.04f, 0.07f, 0.16f, 0.30f));
+
             title = CreateText("MemoryTitle", parent, "Memory !", 52, FontStyles.Bold, TextAlignmentOptions.Center);
             SetRect(title.rectTransform, new Vector2(0.18f, 0.86f), new Vector2(0.82f, 0.97f), Vector2.zero, Vector2.zero);
 
@@ -385,10 +439,42 @@ namespace TamagoStitch
             gridLayout.childAlignment = TextAnchor.MiddleCenter;
         }
 
+        private void BuildPuzzlePanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI moves,
+            out Button quit, out RectTransform grid)
+        {
+            CreateTopBar(parent, "PuzzleTopBar", GameCardColors[3]);
+            CreatePlaySurface(parent, "PuzzlePlaySurface", new Vector2(0.5f, 0.42f), new Vector2(760f, 760f), new Color(0.08f, 0.04f, 0.12f, 0.28f));
+
+            title = CreateText("PuzzleTitle", parent, "Remets dans l'ordre !", 40, FontStyles.Bold, TextAlignmentOptions.Center);
+            SetRect(title.rectTransform, new Vector2(0.10f, 0.86f), new Vector2(0.90f, 0.97f), Vector2.zero, Vector2.zero);
+
+            moves = CreateText("PuzzleMoves", parent, "Coups : 0", 30, FontStyles.Bold, TextAlignmentOptions.Left);
+            SetRect(moves.rectTransform, new Vector2(0.06f, 0.84f), new Vector2(0.30f, 0.94f), Vector2.zero, Vector2.zero);
+
+            quit = CreateButton("PuzzleQuitButton", parent, "Retour");
+            SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);
+
+            GameObject gridGO = new("PuzzleGrid", typeof(RectTransform));
+            gridGO.transform.SetParent(parent, false);
+            grid = gridGO.GetComponent<RectTransform>();
+            SetRect(grid, new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.5f), new Vector2(660f, 660f));
+
+            GridLayoutGroup gridLayout = gridGO.AddComponent<GridLayoutGroup>();
+            gridLayout.cellSize = new Vector2(200f, 200f);
+            gridLayout.spacing = new Vector2(14f, 14f);
+            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
+            gridLayout.constraintCount = 3;
+            gridLayout.childAlignment = TextAnchor.MiddleCenter;
+        }
+
         private void BuildMathPanel(Transform parent, out TextMeshProUGUI question, out TextMeshProUGUI score,
             out TextMeshProUGUI feedback, out Button quit, out RectTransform dropZone, out Image dropZoneImage,
             out RectTransform answersContent)
         {
+            CreateTopBar(parent, "MathTopBar", GameCardColors[1]);
+            CreatePlaySurface(parent, "MathEquationBoard", new Vector2(0.5f, 0.55f), new Vector2(800f, 420f), new Color(1f, 0.96f, 0.84f, 0.16f));
+            CreatePlaySurface(parent, "MathAnswerTray", new Vector2(0.5f, 0.13f), new Vector2(720f, 160f), new Color(0.04f, 0.08f, 0.16f, 0.26f));
+
             question = CreateText("QuestionLabel", parent, "", 36, FontStyles.Bold, TextAlignmentOptions.Center);
             SetRect(question.rectTransform, new Vector2(0.20f, 0.72f), new Vector2(0.80f, 0.82f), Vector2.zero, Vector2.zero);
 
@@ -401,8 +487,11 @@ namespace TamagoStitch
             quit = CreateButton("MathQuitButton", parent, "Retour");
             SetRect(quit.GetComponent<RectTransform>(), new Vector2(0.79f, 0.85f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);
 
-            dropZoneImage = CreateImage("DropZone", parent, new Color(0.30f, 0.30f, 0.40f, 0.6f));
+            dropZoneImage = CreateImage("DropZone", parent, new Color(0.98f, 0.86f, 0.46f, 0.92f));
             dropZone = dropZoneImage.rectTransform;
+            UiShapeFactory.ApplyRounded(dropZoneImage, 12);
+            UiShapeFactory.AddShadow(dropZone.gameObject, new Color(0f, 0f, 0f, 0.20f), new Vector2(0f, -5f));
+            UiShapeFactory.AddOutline(dropZone.gameObject, new Color(1f, 1f, 1f, 0.34f), new Vector2(2f, -2f));
             SetRect(dropZone, new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.5f), new Vector2(85f, 85f));
 
             GameObject answersGO = new("AnswersContent", typeof(RectTransform));
@@ -428,6 +517,8 @@ namespace TamagoStitch
             out Image hitZoneImage,
             out Button[] lanes)
         {
+            CreateTopBar(parent, "GuitarTopBar", GameCardColors[4]);
+
             title = CreateText("GuitarTitle", parent, "", 36, FontStyles.Bold, TextAlignmentOptions.Center);
             SetRect(title.rectTransform, new Vector2(0.10f, 0.86f), new Vector2(0.90f, 0.96f), Vector2.zero, Vector2.zero);
 
@@ -443,9 +534,24 @@ namespace TamagoStitch
             trackArea = (RectTransform)trackGO.transform;
             SetRect(trackArea, new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.5f), new Vector2(720f, 1020f));
             Image trackImg = trackGO.GetComponent<Image>();
-            trackImg.color = new Color(0f, 0f, 0f, 0.35f);
+            UiShapeFactory.ApplyBackdrop(trackImg, new Color(0.18f, 0.13f, 0.28f), new Color(0.08f, 0.08f, 0.16f), new Color(0.03f, 0.03f, 0.08f), GameCardColors[4]);
+            trackImg.color = new Color(1f, 1f, 1f, 0.92f);
+            UiShapeFactory.AddShadow(trackGO, new Color(0f, 0f, 0f, 0.22f), new Vector2(0f, -8f));
             trackImg.raycastTarget = false;
 
+            Color[] laneGlowColors =
+            {
+                new(0.90f, 0.32f, 0.32f, 0.12f),
+                new(0.95f, 0.82f, 0.30f, 0.12f),
+                new(0.40f, 0.85f, 0.50f, 0.12f)
+            };
+            for (int i = 0; i < 3; i++)
+            {
+                Image glow = CreateImage($"LaneGlow_{i}", trackArea, laneGlowColors[i]);
+                glow.raycastTarget = false;
+                SetRect(glow.rectTransform, new Vector2(i / 3f, 0f), new Vector2((i + 1f) / 3f, 1f), new Vector2(0.5f, 0.5f), Vector2.zero);
+            }
+
             // Lane separators (visual)
             for (int i = 1; i < 3; i++)
             {
@@ -468,11 +574,12 @@ namespace TamagoStitch
             hitZone = (RectTransform)hzGO.transform;
             hitZone.anchorMin = hitZone.anchorMax = new Vector2(0.5f, 0f);
             hitZone.pivot = new Vector2(0.5f, 0.5f);
-            hitZone.sizeDelta = new Vector2(720f, 100f);
-            hitZone.anchoredPosition = new Vector2(0f, 95f);
+            hitZone.sizeDelta = new Vector2(720f, 140f);
+            hitZone.anchoredPosition = new Vector2(0f, 100f);
             hitZoneImage = hzGO.GetComponent<Image>();
             hitZoneImage.color = new Color(1f, 1f, 1f, 0.18f);
             hitZoneImage.raycastTarget = false;
+            UiShapeFactory.ApplyRounded(hitZoneImage, 14);
 
             // Lane buttons row, below the track
             GameObject lanesGO = new("LaneButtons", typeof(RectTransform));
@@ -500,6 +607,9 @@ namespace TamagoStitch
                 laneGO.transform.SetParent(lanesGO.transform, false);
                 Image img = laneGO.GetComponent<Image>();
                 img.color = laneColors[i];
+                UiShapeFactory.ApplyRounded(img, 14);
+                UiShapeFactory.AddShadow(laneGO, new Color(0f, 0f, 0f, 0.25f), new Vector2(0f, -5f));
+                CreateInlineHighlight(laneGO.transform, "LaneHighlight", new Color(1f, 1f, 1f, 0.18f), new Vector2(0.10f, 0.62f), new Vector2(0.90f, 0.90f));
                 Button btn = laneGO.GetComponent<Button>();
                 btn.targetGraphic = img;
                 ColorBlock cb = btn.colors;
@@ -509,6 +619,9 @@ namespace TamagoStitch
                 cb.selectedColor = Color.white;
                 cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
                 btn.colors = cb;
+                TextMeshProUGUI label = CreateText("LaneLabel", laneGO.transform, (i + 1).ToString(), 40f, FontStyles.Bold, TextAlignmentOptions.Center);
+                label.color = new Color(0.11f, 0.11f, 0.16f, 0.72f);
+                Stretch(label.rectTransform);
                 lanes[i] = btn;
             }
         }
@@ -516,6 +629,9 @@ namespace TamagoStitch
         private void BuildSimonPanel(Transform parent, out TextMeshProUGUI title, out TextMeshProUGUI score,
             out Button quit, out Button[] pads)
         {
+            CreateTopBar(parent, "SimonTopBar", GameCardColors[2]);
+            CreatePlaySurface(parent, "SimonPlaySurface", new Vector2(0.5f, 0.42f), new Vector2(760f, 760f), new Color(1f, 1f, 1f, 0.08f));
+
             title = CreateText("SimonTitle", parent, "Repete la sequence !", 40, FontStyles.Bold, TextAlignmentOptions.Center);
             SetRect(title.rectTransform, new Vector2(0.10f, 0.78f), new Vector2(0.90f, 0.92f), Vector2.zero, Vector2.zero);
 
@@ -545,6 +661,9 @@ namespace TamagoStitch
 
                 Image img = padGO.GetComponent<Image>();
                 img.color = SimonPadIdle[i];
+                UiShapeFactory.ApplyRounded(img, 16);
+                UiShapeFactory.AddShadow(padGO, new Color(0f, 0f, 0f, 0.24f), new Vector2(0f, -6f));
+                CreateInlineHighlight(padGO.transform, "PadHighlight", new Color(1f, 1f, 1f, 0.16f), new Vector2(0.10f, 0.62f), new Vector2(0.90f, 0.92f));
 
                 Button btn = padGO.GetComponent<Button>();
                 btn.targetGraphic = img;
@@ -556,6 +675,10 @@ namespace TamagoStitch
                 cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
                 btn.colors = cb;
 
+                TextMeshProUGUI label = CreateText("PadLabel", padGO.transform, (i + 1).ToString(), 54f, FontStyles.Bold, TextAlignmentOptions.Center);
+                label.color = new Color(0.08f, 0.08f, 0.14f, 0.34f);
+                Stretch(label.rectTransform);
+
                 pads[i] = btn;
             }
         }
@@ -565,6 +688,12 @@ namespace TamagoStitch
             GameObject go = new("WantThoughtBubble", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
             go.transform.SetParent(canvas.transform, false);
 
+            // Sub-canvas independant pour passer devant Fluff (sortingLayer=Character, order > 50).
+            Canvas bubbleCanvas = go.AddComponent<Canvas>();
+            bubbleCanvas.overrideSorting = true;
+            bubbleCanvas.sortingLayerName = "Character";
+            bubbleCanvas.sortingOrder = 51;
+
             _wantBubble = (RectTransform)go.transform;
             _wantBubble.anchorMin = _wantBubble.anchorMax = new Vector2(0.5f, 0.5f);
             _wantBubble.pivot = new Vector2(0.5f, 0.5f);
@@ -686,6 +815,51 @@ namespace TamagoStitch
             eventSystem.AddComponent<StandaloneInputModule>();
         }
 
+        private static void StylePanelBackdrop(GameObject panel, Color top, Color middle, Color bottom, Color accent)
+        {
+            if (panel == null) return;
+            Image image = panel.GetComponent<Image>();
+            if (image == null) return;
+
+            UiShapeFactory.ApplyBackdrop(image, top, middle, bottom, accent);
+            image.raycastTarget = true;
+        }
+
+        private static Image CreateTopBar(Transform parent, string name, Color accent)
+        {
+            Image topBar = CreateImage(name, parent, HeaderFill);
+            UiShapeFactory.ApplyRounded(topBar, 18);
+            topBar.color = HeaderFill;
+            topBar.raycastTarget = false;
+            SetRect(topBar.rectTransform, new Vector2(0.03f, 0.83f), new Vector2(0.97f, 0.975f), new Vector2(0.5f, 0.5f), Vector2.zero);
+
+            Image stripe = CreateImage($"{name}Accent", topBar.transform, accent);
+            stripe.raycastTarget = false;
+            UiShapeFactory.ApplyRounded(stripe, 10);
+            SetRect(stripe.rectTransform, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.065f), new Vector2(0.5f, 0.5f), Vector2.zero);
+            return topBar;
+        }
+
+        private static Image CreatePlaySurface(Transform parent, string name, Vector2 anchor, Vector2 size, Color fill)
+        {
+            Image surface = CreateImage(name, parent, fill);
+            surface.raycastTarget = false;
+            UiShapeFactory.ApplyRounded(surface, 20);
+            UiShapeFactory.AddShadow(surface.gameObject, new Color(0f, 0f, 0f, 0.18f), new Vector2(0f, -8f));
+            UiShapeFactory.AddOutline(surface.gameObject, new Color(1f, 1f, 1f, 0.12f), new Vector2(2f, -2f));
+            SetRect(surface.rectTransform, anchor, anchor, new Vector2(0.5f, 0.5f), size);
+            return surface;
+        }
+
+        private static Image CreateInlineHighlight(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax)
+        {
+            Image highlight = CreateImage(name, parent, color);
+            highlight.raycastTarget = false;
+            UiShapeFactory.ApplyRounded(highlight, 16);
+            SetRect(highlight.rectTransform, anchorMin, anchorMax, new Vector2(0.5f, 0.5f), Vector2.zero);
+            return highlight;
+        }
+
         private static GameObject CreatePanel(string name, Transform parent, Color bgColor)
         {
             Image image = CreateImage(name, parent, bgColor);
@@ -716,6 +890,7 @@ namespace TamagoStitch
             label.alignment = alignment;
             label.raycastTarget = false;
             label.enableWordWrapping = false;
+            UiShapeFactory.AddShadow(go, new Color(0f, 0f, 0f, 0.16f), new Vector2(0f, -2f));
             return label;
         }
 
@@ -726,6 +901,9 @@ namespace TamagoStitch
 
             Image image = go.GetComponent<Image>();
             image.color = ButtonNormal;
+            UiShapeFactory.ApplyRounded(image, 12);
+            UiShapeFactory.AddShadow(go, CardShadow, new Vector2(0f, -6f));
+            UiShapeFactory.AddOutline(go, CardStroke, new Vector2(2f, -2f));
 
             Button button = go.GetComponent<Button>();
             button.targetGraphic = image;
diff --git a/Assets/Scripts/Minigames/GuitarMiniGame.cs b/Assets/Scripts/Minigames/GuitarMiniGame.cs
index 443b769..14dbbd6 100644
--- a/Assets/Scripts/Minigames/GuitarMiniGame.cs
+++ b/Assets/Scripts/Minigames/GuitarMiniGame.cs
@@ -1,3 +1,4 @@
+using System.Collections;
 using System.Collections.Generic;
 using TMPro;
 using UnityEngine;
@@ -34,14 +35,20 @@ namespace TamagoStitch
         private const float NoteScrollSpeed   = 520f;
         private const float NoteSpawnInterval = 0.8f;
         private const float SpawnJitter       = 0.20f;
-        private const float HitWindowPx       = 90f;
+        private const float HitWindowPx       = 130f;
+        private const float PerfectWindowPx   = 70f;
         private const float NoteWidth         = 150f;
         private const float NoteHeight        = 70f;
         private const float StartDelay        = 1.2f;
+        private const int   MaxActiveNotes    = 8;
+        private const float ConsumedCleanupDelay = 0.18f;
+        private const float HitZoneFlashTime  = 0.18f;
 
-        private static readonly Color GuitarBgColor = new(0.10f, 0.10f, 0.16f);
-        private static readonly Color HitZoneIdle   = new(1f, 1f, 1f, 0.18f);
-        private static readonly Color HitZoneFlash  = new(1f, 0.95f, 0.55f, 0.55f);
+        private static readonly Color GuitarBgColor      = new(0.10f, 0.10f, 0.16f);
+        private static readonly Color HitZoneIdle        = new(1f, 1f, 1f, 0.18f);
+        private static readonly Color HitZonePerfectFlash = new(0.55f, 1.00f, 0.55f, 0.65f);
+        private static readonly Color HitZoneFlash       = new(1.00f, 0.95f, 0.45f, 0.65f);
+        private static readonly Color MissZoneFlash      = new(1.00f, 0.40f, 0.40f, 0.65f);
 
         private static readonly Color[] LaneColors =
         {
@@ -74,6 +81,7 @@ namespace TamagoStitch
         private float _spawnTimer;
         private float _startCountdown;
         private Color _originalBgColor;
+        private bool  _completionAwarded;
         private float[] _laneFlashTimers;
 
         public void Configure(
@@ -121,7 +129,7 @@ namespace TamagoStitch
             }
 
             _originalBgColor = background.color;
-            background.color = GuitarBgColor;
+            background.color = background.sprite != null ? Color.white : GuitarBgColor;
 
             if (statsPanel)  statsPanel.SetActive(false);
             if (actionPanel) actionPanel.SetActive(false);
@@ -147,6 +155,7 @@ namespace TamagoStitch
             _spawned      = 0;
             _spawnTimer   = 0f;
             _startCountdown = StartDelay;
+            _completionAwarded = false;
 
             UpdateScoreLabel();
             if (titleLabel)
@@ -171,6 +180,9 @@ namespace TamagoStitch
 
             ClearNotes();
             CancelInvoke();
+            for (int i = 0; i < laneButtons.Length && i < LaneCount; i++)
+                ResetLaneVisual(i);
+            ResetHitZone();
         }
 
         private void Update()
@@ -199,7 +211,7 @@ namespace TamagoStitch
             if (titleLabel && titleLabel.text == "GO !" && _resolved > 0)
                 titleLabel.text = "";
 
-            if (_spawned < TotalNotes)
+            if (_spawned < TotalNotes && ActiveNoteCount() < MaxActiveNotes)
             {
                 _spawnTimer -= Time.deltaTime;
                 if (_spawnTimer <= 0f)
@@ -212,21 +224,22 @@ namespace TamagoStitch
             float hitY = hitZone.anchoredPosition.y;
             float missY = hitY - HitWindowPx;
 
-            for (int i = 0; i < _notes.Count; i++)
+            for (int i = _notes.Count - 1; i >= 0; i--)
             {
                 Note n = _notes[i];
-                if (n.consumed || n.rt == null) continue;
+                if (n == null || n.rt == null)
+                {
+                    _notes.RemoveAt(i);
+                    continue;
+                }
+                if (n.consumed) continue;
+
                 Vector2 ap = n.rt.anchoredPosition;
                 ap.y -= NoteScrollSpeed * Time.deltaTime;
                 n.rt.anchoredPosition = ap;
 
                 if (ap.y < missY)
-                {
-                    n.consumed = true;
-                    _resolved++;
-                    if (n.image != null) n.image.color = new Color(0.4f, 0.4f, 0.4f, 0.5f);
-                    UpdateScoreLabel();
-                }
+                    ResolveNote(n, false);
             }
 
             if (_spawned >= TotalNotes && _resolved >= _spawned)
@@ -240,23 +253,45 @@ namespace TamagoStitch
             if (lane == last && Random.value < 0.5f)
                 lane = (lane + 1) % LaneCount;
 
-            float trackTop = trackArea.rect.height * (1f - trackArea.pivot.y);
+            CreateNote(lane, trackArea.rect.height + NoteHeight, $"Note_{_spawned}");
+            _spawned++;
+        }
+
+        private Note CreateNote(int lane, float y, string noteName = "Note")
+        {
+            lane = Mathf.Clamp(lane, 0, LaneCount - 1);
 
-            GameObject noteGO = new($"Note_{_spawned}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
+            GameObject noteGO = new(noteName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
             noteGO.transform.SetParent(trackArea, false);
 
+            // Anchor en bas-centre comme la hitZone : meme repere Y â†’ comparaisons cohÃ©rentes.
             RectTransform rt = (RectTransform)noteGO.transform;
-            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
+            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
             rt.pivot = new Vector2(0.5f, 0.5f);
             rt.sizeDelta = new Vector2(NoteWidth, NoteHeight);
-            rt.anchoredPosition = new Vector2(LaneCenterX(lane), trackTop + NoteHeight);
+            rt.anchoredPosition = new Vector2(LaneCenterX(lane), y);
 
             Image img = noteGO.GetComponent<Image>();
             img.color = LaneColors[lane];
             img.raycastTarget = false;
-
-            _notes.Add(new Note { rt = rt, image = img, lane = lane });
-            _spawned++;
+            UiShapeFactory.ApplyRounded(img, 12);
+            UiShapeFactory.AddShadow(noteGO, new Color(0f, 0f, 0f, 0.22f), new Vector2(0f, -4f));
+
+            GameObject shineGO = new("NoteShine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
+            shineGO.transform.SetParent(noteGO.transform, false);
+            Image shine = shineGO.GetComponent<Image>();
+            shine.color = new Color(1f, 1f, 1f, 0.18f);
+            shine.raycastTarget = false;
+            UiShapeFactory.ApplyRounded(shine, 10);
+            RectTransform shineRT = shine.rectTransform;
+            shineRT.anchorMin = new Vector2(0.12f, 0.56f);
+            shineRT.anchorMax = new Vector2(0.88f, 0.88f);
+            shineRT.offsetMin = Vector2.zero;
+            shineRT.offsetMax = Vector2.zero;
+
+            Note note = new() { rt = rt, image = img, lane = lane };
+            _notes.Add(note);
+            return note;
         }
 
         private float LaneCenterX(int lane)
@@ -290,18 +325,56 @@ namespace TamagoStitch
 
             if (best != null && bestDist <= HitWindowPx)
             {
-                best.consumed = true;
-                _hits++;
-                _resolved++;
-                if (best.image != null) best.image.color = new Color(1f, 1f, 1f, 0.95f);
-                if (best.rt != null) best.rt.localScale = Vector3.one * 1.25f;
-                UpdateScoreLabel();
-                if (hitZoneImage) hitZoneImage.color = HitZoneFlash;
-                CancelInvoke(nameof(ResetHitZone));
-                Invoke(nameof(ResetHitZone), 0.12f);
+                ResolveNote(best, true);
+                FlashHitZone(bestDist <= PerfectWindowPx ? HitZonePerfectFlash : HitZoneFlash);
+            }
+            else
+            {
+                FlashHitZone(MissZoneFlash);
             }
         }
 
+        private bool ResolveNote(Note note, bool hit)
+        {
+            if (note == null || note.consumed) return false;
+
+            note.consumed = true;
+            _resolved++;
+            if (hit) _hits++;
+
+            if (note.image != null)
+                note.image.color = hit ? new Color(1f, 1f, 1f, 0.95f) : new Color(0.4f, 0.4f, 0.4f, 0.5f);
+            if (note.rt != null)
+                note.rt.localScale = hit ? Vector3.one * 1.25f : Vector3.one * 0.82f;
+
+            UpdateScoreLabel();
+            if (Application.isPlaying) StartCoroutine(RemoveNoteAfterDelay(note));
+            else RemoveNote(note);
+            return true;
+        }
+
+        private void FlashHitZone(Color color)
+        {
+            if (hitZoneImage == null) return;
+            hitZoneImage.color = color;
+            CancelInvoke(nameof(ResetHitZone));
+            Invoke(nameof(ResetHitZone), HitZoneFlashTime);
+        }
+
+        private IEnumerator RemoveNoteAfterDelay(Note note)
+        {
+            yield return new WaitForSeconds(ConsumedCleanupDelay);
+
+            RemoveNote(note);
+        }
+
+        private void RemoveNote(Note note)
+        {
+            if (note == null) return;
+            if (note.rt != null) DestroyGenerated(note.rt.gameObject);
+            _notes.Remove(note);
+        }
+
         private void FlashLane(int lane)
         {
             if (lane < 0 || lane >= laneButtons.Length || laneButtons[lane] == null) return;
@@ -325,11 +398,18 @@ namespace TamagoStitch
 
         private void ClearNotes()
         {
+            StopAllCoroutines();
             for (int i = 0; i < _notes.Count; i++)
-                if (_notes[i] != null && _notes[i].rt != null) Destroy(_notes[i].rt.gameObject);
+                if (_notes[i] != null && _notes[i].rt != null) DestroyGenerated(_notes[i].rt.gameObject);
             _notes.Clear();
         }
 
+        private static void DestroyGenerated(GameObject go)
+        {
+            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
+            else UnityEngine.Object.DestroyImmediate(go);
+        }
+
         private void UpdateScoreLabel()
         {
             if (scoreLabel) scoreLabel.text = $"{_hits} / {_resolved}";
@@ -337,7 +417,9 @@ namespace TamagoStitch
 
         private void FinishGame()
         {
-            float quality = TotalNotes > 0 ? (float)_hits / TotalNotes : 0f;
+            if (!TryReserveCompletionAward()) return;
+
+            float quality = CalculateQuality(_hits);
 
             var mgr = TamagotchiManager.Instance;
             if (mgr != null) mgr.CompleteMiniGame(quality);
@@ -360,6 +442,31 @@ namespace TamagoStitch
             Invoke(nameof(ExitPlay), 2.5f);
         }
 
+        private bool TryReserveCompletionAward()
+        {
+            if (_completionAwarded) return false;
+            _completionAwarded = true;
+            return true;
+        }
+
+        private static float CalculateQuality(int hits)
+        {
+            return TotalNotes > 0 ? Mathf.Clamp01((float)hits / TotalNotes) : 0f;
+        }
+
+        private int ActiveNoteCount()
+        {
+            int count = 0;
+            for (int i = 0; i < _notes.Count; i++)
+            {
+                Note note = _notes[i];
+                if (note != null && !note.consumed && note.rt != null)
+                    count++;
+            }
+
+            return count;
+        }
+
         private bool HasRequiredUI()
         {
             if (guitarPanel != null && background != null && quitButton != null
diff --git a/Assets/Scripts/Minigames/MathMiniGame.cs b/Assets/Scripts/Minigames/MathMiniGame.cs
index 5c19cb2..d73f564 100644
--- a/Assets/Scripts/Minigames/MathMiniGame.cs
+++ b/Assets/Scripts/Minigames/MathMiniGame.cs
@@ -41,7 +41,7 @@ namespace TamagoStitch
         private static readonly Color CardColor       = new(0.95f, 0.92f, 0.85f);
         private static readonly Color CardCorrect     = new(0.40f, 0.90f, 0.45f);
         private static readonly Color CardWrong       = new(0.90f, 0.35f, 0.30f);
-        private static readonly Color DropZoneNormal  = new(0.30f, 0.30f, 0.40f, 0.6f);
+        private static readonly Color DropZoneNormal  = new(0.98f, 0.86f, 0.46f, 0.92f);
 
         // â”€â”€ State â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
 
@@ -52,6 +52,7 @@ namespace TamagoStitch
         private int _correctAnswer;
         private int _missingPos;
         private bool _waitingForNext;
+        private bool _completionAwarded;
         private float _scaleFactor = 1f;
 
         private Color  _originalBgColor;
@@ -126,7 +127,7 @@ namespace TamagoStitch
             _scaleFactor = canvas != null ? canvas.scaleFactor : 1f;
 
             _originalBgColor = background.color;
-            background.color = MathBgColor;
+            background.color = background.sprite != null ? Color.white : MathBgColor;
 
             if (statsPanel)  statsPanel.SetActive(false);
             if (actionPanel) actionPanel.SetActive(false);
@@ -140,6 +141,7 @@ namespace TamagoStitch
             _round = 0;
             _score = 0;
             _waitingForNext = false;
+            _completionAwarded = false;
             UpdateScoreLabel();
 
             if (feedbackLabel)
@@ -224,6 +226,7 @@ namespace TamagoStitch
             BuildEquation(parts, missingPartIdx);
 
             if (dropZoneImage) dropZoneImage.color = DropZoneNormal;
+            if (dropZoneImage) UiShapeFactory.ApplyRounded(dropZoneImage, 10);
 
             // GÃ©nÃ©rer 4 rÃ©ponses (dont la bonne)
             var answers = new HashSet<int> { _correctAnswer };
@@ -338,7 +341,7 @@ namespace TamagoStitch
         private void ClearEquation()
         {
             foreach (var go in _equationParts)
-                if (go != null) Destroy(go);
+                if (go != null) DestroyGenerated(go);
             _equationParts.Clear();
         }
 
@@ -352,6 +355,24 @@ namespace TamagoStitch
             var img = cardGO.AddComponent<Image>();
             img.sprite = _roundedSprite;
             img.color  = CardColor;
+            UiShapeFactory.ApplyRounded(img, 12);
+            UiShapeFactory.AddShadow(cardGO, new Color(0f, 0f, 0f, 0.22f), new Vector2(0f, -5f));
+
+            GameObject shineGO = new("AnswerShine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
+            shineGO.transform.SetParent(cardGO.transform, false);
+            Image shine = shineGO.GetComponent<Image>();
+            shine.color = new Color(1f, 1f, 1f, 0.22f);
+            shine.raycastTarget = false;
+            UiShapeFactory.ApplyRounded(shine, 10);
+            RectTransform shineRT = shine.rectTransform;
+            shineRT.anchorMin = new Vector2(0.12f, 0.62f);
+            shineRT.anchorMax = new Vector2(0.88f, 0.90f);
+            shineRT.offsetMin = Vector2.zero;
+            shineRT.offsetMax = Vector2.zero;
+
+            Button button = cardGO.AddComponent<Button>();
+            button.targetGraphic = img;
+            button.onClick.AddListener(() => SubmitAnswer(value, cardGO));
 
             var layout = cardGO.AddComponent<LayoutElement>();
             layout.preferredWidth = 90f;
@@ -381,19 +402,32 @@ namespace TamagoStitch
         private void ClearAnswerCards()
         {
             foreach (var go in _answerCards)
-                if (go != null) Destroy(go);
+                if (go != null) DestroyGenerated(go);
             _answerCards.Clear();
         }
 
+        private static void DestroyGenerated(GameObject go)
+        {
+            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
+            else UnityEngine.Object.DestroyImmediate(go);
+        }
+
         // â”€â”€ Drop rÃ©ponse â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
 
         public void OnAnswerDropped(int value, GameObject cardGO)
         {
+            SubmitAnswer(value, cardGO);
+        }
+
+        private void SubmitAnswer(int value, GameObject cardGO)
+        {
+            if (!IsPlaying) return;
             if (_waitingForNext) return;
             _waitingForNext = true;
+            SetAnswerCardsInteractable(false);
 
             bool correct = value == _correctAnswer;
-            var img = cardGO.GetComponent<Image>();
+            var img = cardGO != null ? cardGO.GetComponent<Image>() : null;
 
             if (correct)
             {
@@ -408,6 +442,7 @@ namespace TamagoStitch
             else
             {
                 if (img) img.color = CardWrong;
+                HighlightCorrectAnswer();
                 if (feedbackLabel)
                 {
                     feedbackLabel.color = CardWrong;
@@ -435,10 +470,12 @@ namespace TamagoStitch
 
         private void FinishGame()
         {
+            if (!TryReserveCompletionAward()) return;
+
             ClearAnswerCards();
             ClearEquation();
 
-            float quality = (float)_score / TotalRounds;
+            float quality = CalculateQuality(_score);
             var mgr = TamagotchiManager.Instance;
             if (mgr != null) mgr.CompleteMiniGame(quality);
 
@@ -460,6 +497,52 @@ namespace TamagoStitch
             Invoke(nameof(ExitPlay), 2.5f);
         }
 
+        private bool TryReserveCompletionAward()
+        {
+            if (_completionAwarded) return false;
+            _completionAwarded = true;
+            return true;
+        }
+
+        private static float CalculateQuality(int score)
+        {
+            return TotalRounds > 0 ? Mathf.Clamp01((float)score / TotalRounds) : 0f;
+        }
+
+        private void SetAnswerCardsInteractable(bool interactable)
+        {
+            foreach (var go in _answerCards)
+            {
+                if (go == null) continue;
+                Button button = go.GetComponent<Button>();
+                if (button != null) button.interactable = interactable;
+
+                MathCardDragger dragger = go.GetComponent<MathCardDragger>();
+                if (dragger != null) dragger.enabled = interactable;
+            }
+        }
+
+        private void HighlightCorrectAnswer()
+        {
+            foreach (var go in _answerCards)
+            {
+                if (go == null) continue;
+                if (!TryReadAnswerValue(go, out int value) || value != _correctAnswer) continue;
+
+                Image image = go.GetComponent<Image>();
+                if (image != null) image.color = CardCorrect;
+            }
+        }
+
+        private static bool TryReadAnswerValue(GameObject go, out int value)
+        {
+            value = 0;
+            if (go == null) return false;
+            string name = go.name;
+            const string prefix = "Answer_";
+            return name.StartsWith(prefix) && int.TryParse(name.Substring(prefix.Length), out value);
+        }
+
         private bool HasRequiredUI()
         {
             if (mathPanel != null && background != null && quitButton != null && dropZone != null && answersContent != null)
diff --git a/Assets/Scripts/Minigames/MemoryMiniGame.cs b/Assets/Scripts/Minigames/MemoryMiniGame.cs
index 13fe603..f35b87c 100644
--- a/Assets/Scripts/Minigames/MemoryMiniGame.cs
+++ b/Assets/Scripts/Minigames/MemoryMiniGame.cs
@@ -32,7 +32,7 @@ namespace TamagoStitch
         private const int Rows = 3;
         private const int PairCount = (Cols * Rows) / 2; // 6
 
-        private static readonly Color CardBackColor  = new(0.20f, 0.22f, 0.30f);
+        private static readonly Color CardBackColor  = new(0.24f, 0.28f, 0.46f);
         private static readonly Color MatchedOverlay = new(0.3f, 0.95f, 0.4f, 0.3f);
         private static readonly Color MemoryBgColor  = new(0.15f, 0.25f, 0.45f);
 
@@ -57,6 +57,7 @@ namespace TamagoStitch
         private int  _firstFlipped  = -1;
         private int  _secondFlipped = -1;
         private bool _checking;          // en train de vÃ©rifier une paire
+        private bool _completionAwarded;
         private int  _attempts;
         private int  _pairsFound;
 
@@ -71,7 +72,7 @@ namespace TamagoStitch
 
         private void Awake()
         {
-            _circleSprite = CreateCircle();
+            _circleSprite = UiShapeFactory.GetCircleSprite();
         }
 
         public void Configure(
@@ -116,7 +117,7 @@ namespace TamagoStitch
             }
 
             _originalBgColor = background.color;
-            background.color = MemoryBgColor;
+            background.color = background.sprite != null ? Color.white : MemoryBgColor;
 
             if (statsPanel)  statsPanel.SetActive(false);
             if (actionPanel) actionPanel.SetActive(false);
@@ -133,6 +134,7 @@ namespace TamagoStitch
             _firstFlipped  = -1;
             _secondFlipped = -1;
             _checking      = false;
+            _completionAwarded = false;
 
             if (titleLabel)    titleLabel.text    = "Memory !";
             if (attemptsLabel) attemptsLabel.text = "Essais : 0";
@@ -190,6 +192,20 @@ namespace TamagoStitch
                 // Fond de la carte
                 var cardImg = cardGO.AddComponent<Image>();
                 cardImg.color = CardBackColor;
+                UiShapeFactory.ApplyRounded(cardImg, 12);
+                UiShapeFactory.AddShadow(cardGO, new Color(0f, 0f, 0f, 0.24f), new Vector2(0f, -5f));
+
+                GameObject shineGO = new("CardShine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
+                shineGO.transform.SetParent(cardGO.transform, false);
+                Image shine = shineGO.GetComponent<Image>();
+                shine.color = new Color(1f, 1f, 1f, 0.13f);
+                shine.raycastTarget = false;
+                UiShapeFactory.ApplyRounded(shine, 10);
+                RectTransform shineRT = shine.rectTransform;
+                shineRT.anchorMin = new Vector2(0.12f, 0.64f);
+                shineRT.anchorMax = new Vector2(0.88f, 0.90f);
+                shineRT.offsetMin = Vector2.zero;
+                shineRT.offsetMax = Vector2.zero;
 
                 // Bouton
                 var btn = cardGO.AddComponent<Button>();
@@ -197,6 +213,7 @@ namespace TamagoStitch
                 cs.normalColor      = CardBackColor;
                 cs.highlightedColor = CardBackColor * 1.2f;
                 cs.pressedColor     = CardBackColor * 0.8f;
+                cs.disabledColor    = new Color(0.13f, 0.14f, 0.20f, 0.75f);
                 btn.colors = cs;
                 btn.onClick.AddListener(() => OnCardClick(idx));
 
@@ -224,22 +241,31 @@ namespace TamagoStitch
         private void ClearCards()
         {
             foreach (var go in _cardGOs)
-                if (go != null) Destroy(go);
+                if (go != null) DestroyGenerated(go);
             _cardGOs.Clear();
             _cardImgs.Clear();
             _cardIcons.Clear();
         }
 
+        private static void DestroyGenerated(GameObject go)
+        {
+            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
+            else UnityEngine.Object.DestroyImmediate(go);
+        }
+
         // â”€â”€ Clic sur une carte â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
 
         private void OnCardClick(int index)
         {
+            if (!IsPlaying) return;
             if (_checking) return;
+            if (index < 0 || index >= _cardGOs.Count) return;
             if (_flipped[index] || _matched[index]) return;
 
             // Retourner la carte
             StartCoroutine(FlipCard(index, true));
             _flipped[index] = true;
+            RefreshCardInteractivity();
 
             if (_firstFlipped < 0)
             {
@@ -253,6 +279,7 @@ namespace TamagoStitch
 
                 // VÃ©rifier la paire
                 _checking = true;
+                RefreshCardInteractivity();
 
                 if (_cardValues[_firstFlipped] == _cardValues[_secondFlipped])
                 {
@@ -288,7 +315,7 @@ namespace TamagoStitch
             // Changer l'apparence
             if (faceUp)
             {
-                img.color = new Color(0.92f, 0.90f, 0.85f);
+                img.color = new Color(0.98f, 0.94f, 0.84f);
                 icon.gameObject.SetActive(true);
             }
             else
@@ -312,6 +339,7 @@ namespace TamagoStitch
         private IEnumerator MatchFound(int a, int b)
         {
             yield return new WaitForSeconds(0.4f);
+            if (!IsPlaying || a >= _cardGOs.Count || b >= _cardGOs.Count) yield break;
 
             _matched[a] = true;
             _matched[b] = true;
@@ -328,6 +356,8 @@ namespace TamagoStitch
             _firstFlipped  = -1;
             _secondFlipped = -1;
             _checking      = false;
+            if (titleLabel) titleLabel.text = "Paire trouvee !";
+            RefreshCardInteractivity();
 
             // Toutes les paires trouvÃ©es ?
             if (_pairsFound >= PairCount)
@@ -340,6 +370,7 @@ namespace TamagoStitch
         private IEnumerator NoMatch(int a, int b)
         {
             yield return new WaitForSeconds(0.8f);
+            if (!IsPlaying || a >= _cardGOs.Count || b >= _cardGOs.Count) yield break;
 
             // Retourner les deux cartes
             StartCoroutine(FlipCard(a, false));
@@ -352,6 +383,8 @@ namespace TamagoStitch
             _firstFlipped  = -1;
             _secondFlipped = -1;
             _checking      = false;
+            if (titleLabel) titleLabel.text = "Reessaie !";
+            RefreshCardInteractivity();
         }
 
         private IEnumerator ScalePunch(RectTransform rt)
@@ -371,9 +404,11 @@ namespace TamagoStitch
 
         private void FinishGame()
         {
+            if (!TryReserveCompletionAward()) return;
+
             // Score : moins d'essais = meilleur (6 paires, minimum 6 essais)
             // perfect = 6, bon = 9, moyen = 12, mauvais = 15+
-            float quality = Mathf.Clamp01(1f - (_attempts - PairCount) / 12f);
+            float quality = CalculateQuality(_attempts);
 
             var mgr = TamagotchiManager.Instance;
             if (mgr != null)
@@ -391,10 +426,40 @@ namespace TamagoStitch
             };
 
             if (titleLabel) titleLabel.text = msg;
+            RefreshCardInteractivity();
 
             Invoke(nameof(ExitPlay), 2.5f);
         }
 
+        private bool TryReserveCompletionAward()
+        {
+            if (_completionAwarded) return false;
+            _completionAwarded = true;
+            return true;
+        }
+
+        private static float CalculateQuality(int attempts)
+        {
+            return Mathf.Clamp01(1f - (attempts - PairCount) / 12f);
+        }
+
+        private void RefreshCardInteractivity()
+        {
+            for (int i = 0; i < _cardGOs.Count; i++)
+            {
+                Button button = _cardGOs[i] != null ? _cardGOs[i].GetComponent<Button>() : null;
+                if (button == null) continue;
+
+                bool hasState = _flipped != null && _matched != null && i < _flipped.Length && i < _matched.Length;
+                button.interactable = IsPlaying
+                    && !_checking
+                    && !_completionAwarded
+                    && hasState
+                    && !_flipped[i]
+                    && !_matched[i];
+            }
+        }
+
         private bool HasRequiredUI()
         {
             if (memoryPanel != null && background != null && quitButton != null && gridContent != null)
diff --git a/Assets/Scripts/Minigames/SimonMiniGame.cs b/Assets/Scripts/Minigames/SimonMiniGame.cs
index 745547f..6dc88bd 100644
--- a/Assets/Scripts/Minigames/SimonMiniGame.cs
+++ b/Assets/Scripts/Minigames/SimonMiniGame.cs
@@ -34,6 +34,7 @@ namespace TamagoStitch
         private const float NextRoundWait = 1.1f;
 
         private static readonly Color SimonBgColor = new(0.10f, 0.12f, 0.22f);
+        private static readonly Color WrongColor   = new(0.95f, 0.22f, 0.22f);
 
         private static readonly Color[] PadIdle =
         {
@@ -59,6 +60,7 @@ namespace TamagoStitch
         private int   _correctSteps;
         private int   _totalSteps;
         private bool  _acceptingInput;
+        private bool  _completionAwarded;
         private Color _originalBgColor;
 
         public void Configure(
@@ -100,7 +102,7 @@ namespace TamagoStitch
             }
 
             _originalBgColor = background.color;
-            background.color = SimonBgColor;
+            background.color = background.sprite != null ? Color.white : SimonBgColor;
 
             if (statsPanel)  statsPanel.SetActive(false);
             if (actionPanel) actionPanel.SetActive(false);
@@ -123,8 +125,10 @@ namespace TamagoStitch
             _correctSteps  = 0;
             _totalSteps    = 0;
             _acceptingInput = false;
+            _completionAwarded = false;
             _sequence.Clear();
             UpdateScoreLabel();
+            SetPadsInteractable(false);
             if (titleLabel)
             {
                 titleLabel.fontSize = 40f;
@@ -149,6 +153,7 @@ namespace TamagoStitch
             StopAllCoroutines();
             CancelInvoke();
             _acceptingInput = false;
+            SetPadsInteractable(false);
         }
 
         private IEnumerator StartRound()
@@ -165,6 +170,7 @@ namespace TamagoStitch
 
             _stepIndex = 0;
             _acceptingInput = false;
+            SetPadsInteractable(false);
             if (titleLabel) titleLabel.text = $"Manche {_round + 1}";
 
             yield return new WaitForSeconds(0.55f);
@@ -176,6 +182,7 @@ namespace TamagoStitch
             }
 
             _acceptingInput = true;
+            SetPadsInteractable(true);
             if (titleLabel) titleLabel.text = "A toi !";
         }
 
@@ -215,18 +222,20 @@ namespace TamagoStitch
                 if (_stepIndex >= _sequence.Count)
                 {
                     _acceptingInput = false;
+                    SetPadsInteractable(false);
                     _round++;
-                    if (titleLabel) titleLabel.text = "Bravo !";
+                    if (titleLabel) titleLabel.text = "Manche reussie !";
                     StartCoroutine(NextRoundDelay());
                 }
             }
             else
             {
-                _totalSteps += _sequence.Count - _stepIndex - 1;
                 _acceptingInput = false;
+                SetPadsInteractable(false);
                 _round++;
-                if (titleLabel) titleLabel.text = "Aie !";
+                if (titleLabel) titleLabel.text = "Oups, on continue !";
                 UpdateScoreLabel();
+                StartCoroutine(WrongFeedback(padIdx, _stepIndex < _sequence.Count ? _sequence[_stepIndex] : -1));
                 StartCoroutine(NextRoundDelay());
             }
         }
@@ -240,7 +249,9 @@ namespace TamagoStitch
 
         private void FinishGame()
         {
-            float quality = _totalSteps > 0 ? (float)_correctSteps / _totalSteps : 0f;
+            if (!TryReserveCompletionAward()) return;
+
+            float quality = CalculateQuality(_correctSteps, _totalSteps);
 
             var mgr = TamagotchiManager.Instance;
             if (mgr != null) mgr.CompleteMiniGame(quality);
@@ -262,6 +273,36 @@ namespace TamagoStitch
             Invoke(nameof(ExitPlay), 2.5f);
         }
 
+        private IEnumerator WrongFeedback(int chosen, int expected)
+        {
+            if (chosen >= 0 && chosen < pads.Length && pads[chosen] != null)
+            {
+                Image chosenImage = pads[chosen].GetComponent<Image>();
+                if (chosenImage != null) chosenImage.color = WrongColor;
+            }
+
+            yield return new WaitForSeconds(0.22f);
+
+            if (expected >= 0 && expected < pads.Length)
+                yield return PadFlashCoroutine(expected, 0.35f);
+
+            for (int i = 0; i < pads.Length; i++)
+                ResetPadVisual(i);
+        }
+
+        private bool TryReserveCompletionAward()
+        {
+            if (_completionAwarded) return false;
+            _completionAwarded = true;
+            SetPadsInteractable(false);
+            return true;
+        }
+
+        private static float CalculateQuality(int correctSteps, int totalSteps)
+        {
+            return totalSteps > 0 ? Mathf.Clamp01((float)correctSteps / totalSteps) : 0f;
+        }
+
         private void UpdateScoreLabel()
         {
             if (scoreLabel) scoreLabel.text = $"{_correctSteps} / {_totalSteps}";
@@ -277,6 +318,16 @@ namespace TamagoStitch
             if (rt != null) rt.localScale = Vector3.one;
         }
 
+        private void SetPadsInteractable(bool interactable)
+        {
+            if (pads == null) return;
+            for (int i = 0; i < pads.Length; i++)
+            {
+                if (pads[i] == null) continue;
+                pads[i].interactable = interactable;
+            }
+        }
+
         private bool HasRequiredUI()
         {
             if (simonPanel != null && background != null && quitButton != null && pads != null && pads.Length >= 4)
diff --git a/ai/doc/GLOBAL_QA.md b/ai/doc/GLOBAL_QA.md
index 4525fac..f3430a8 100644
--- a/ai/doc/GLOBAL_QA.md
+++ b/ai/doc/GLOBAL_QA.md
@@ -24,6 +24,8 @@ python3 ai/scripts/run_global_qa.py --profile smoke --review-cli none --generate
 
 Use `--dry-run` to test the pipeline without launching Unity.
 
+Nested Python steps use the current interpreter (`sys.executable`). The review step is implemented in `ai/scripts/run_global_qa_review.py`, so `bash` is not required for `--review-cli none` or `skip`. Unity evidence capture (`ai/scripts/capture_global_qa_unity.sh`) still expects `bash` and `UNITY_EXE` when you omit `--dry-run`.
+
 ## Profiles
 
 - `smoke`: fast pass over core screens.
diff --git a/ai/scripts/ai_yaml.py b/ai/scripts/ai_yaml.py
index eb1686a..8fe1eb1 100644
--- a/ai/scripts/ai_yaml.py
+++ b/ai/scripts/ai_yaml.py
@@ -7,11 +7,14 @@ from typing import Any
 
 def load_yaml_file(path: Path) -> dict[str, Any]:
     """Load a YAML-ish task file. Prefer PyYAML, fall back to a small parser."""
+    text = path.read_text(encoding="utf-8", errors="replace")
+    if text.startswith("\ufeff"):
+        text = text[1:]
     try:
         import yaml  # type: ignore
     except Exception:
-        return _fallback_parse(path)
-    data = yaml.safe_load(path.read_text(encoding="utf-8", errors="replace"))
+        return _fallback_parse_text(text)
+    data = yaml.safe_load(text)
     return data if isinstance(data, dict) else {}
 
 
@@ -22,58 +25,159 @@ def _strip_quotes(value: str) -> str:
     return value
 
 
-def _fallback_parse(path: Path) -> dict[str, Any]:
-    lines = path.read_text(encoding="utf-8", errors="replace").splitlines()
+def _fallback_parse_text(text: str) -> dict[str, Any]:
+    lines = text.splitlines()
+    parsed, _ = _parse_mapping(lines, 0, 0)
+    return parsed
+
+
+def _indent(raw: str) -> int:
+    return len(raw) - len(raw.lstrip(" "))
+
+
+def _next_content_line(lines: list[str], index: int) -> int:
+    while index < len(lines):
+        stripped = lines[index].strip()
+        if stripped and not stripped.startswith("#"):
+            break
+        index += 1
+    return index
+
+
+def _parse_scalar(value: str) -> Any:
+    value = _strip_quotes(value)
+    if value == "true":
+        return True
+    if value == "false":
+        return False
+    return value
+
+
+def _parse_block_scalar(lines: list[str], index: int, parent_indent: int) -> tuple[str, int]:
+    block: list[str] = []
+    while index < len(lines):
+        raw = lines[index]
+        stripped = raw.strip()
+        if stripped and _indent(raw) <= parent_indent:
+            break
+        if stripped:
+            block.append(stripped)
+        index += 1
+    return " ".join(block), index
+
+
+def _parse_node(lines: list[str], index: int, indent: int) -> tuple[Any, int]:
+    index = _next_content_line(lines, index)
+    if index >= len(lines) or _indent(lines[index]) < indent:
+        return {}, index
+    stripped = lines[index].strip()
+    if stripped.startswith("-"):
+        return _parse_list(lines, index, _indent(lines[index]))
+    return _parse_mapping(lines, index, _indent(lines[index]))
+
+
+def _parse_mapping(lines: list[str], index: int, indent: int) -> tuple[dict[str, Any], int]:
     data: dict[str, Any] = {}
-    i = 0
-    while i < len(lines):
-        raw = lines[i]
-        if not raw.strip() or raw.startswith((" ", "\t")) or raw.lstrip().startswith("#"):
-            i += 1
+    while index < len(lines):
+        raw = lines[index]
+        stripped = raw.strip()
+        if not stripped or stripped.startswith("#"):
+            index += 1
             continue
-        if ":" not in raw:
-            i += 1
+        current_indent = _indent(raw)
+        if current_indent < indent:
+            break
+        if current_indent > indent:
+            index += 1
             continue
-        key, value = raw.split(":", 1)
+        if stripped.startswith("-") or ":" not in stripped:
+            break
+
+        key, value = stripped.split(":", 1)
         key = key.strip()
         value = value.strip()
         if value in {">", ">-", "|", "|-"}:
-            block: list[str] = []
-            i += 1
-            while i < len(lines) and (not lines[i].strip() or lines[i].startswith((" ", "\t"))):
-                stripped = lines[i].strip()
-                if stripped:
-                    block.append(stripped)
-                i += 1
-            data[key] = " ".join(block)
+            data[key], index = _parse_block_scalar(lines, index + 1, current_indent)
             continue
         if value == "":
-            items: list[Any] = []
-            mapping: dict[str, Any] = {}
-            i += 1
-            while i < len(lines) and (not lines[i].strip() or lines[i].startswith((" ", "\t"))):
-                stripped = lines[i].strip()
-                if not stripped or stripped.startswith("#"):
-                    i += 1
+            next_index = _next_content_line(lines, index + 1)
+            if next_index < len(lines) and _indent(lines[next_index]) > current_indent:
+                data[key], index = _parse_node(lines, next_index, _indent(lines[next_index]))
+            else:
+                data[key] = {}
+                index += 1
+            continue
+        data[key] = _parse_scalar(value)
+        index += 1
+    return data, index
+
+
+def _parse_list(lines: list[str], index: int, indent: int) -> tuple[list[Any], int]:
+    items: list[Any] = []
+    while index < len(lines):
+        raw = lines[index]
+        stripped = raw.strip()
+        if not stripped or stripped.startswith("#"):
+            index += 1
+            continue
+        current_indent = _indent(raw)
+        if current_indent < indent:
+            break
+        if current_indent > indent:
+            index += 1
+            continue
+        if not stripped.startswith("-"):
+            break
+
+        item_text = stripped[1:].strip()
+        if not item_text:
+            next_index = _next_content_line(lines, index + 1)
+            if next_index < len(lines) and _indent(lines[next_index]) > current_indent:
+                item, index = _parse_node(lines, next_index, _indent(lines[next_index]))
+            else:
+                item = {}
+                index += 1
+            items.append(item)
+            continue
+
+        if ":" in item_text:
+            key, value = item_text.split(":", 1)
+            item_map: dict[str, Any] = {}
+            key = key.strip()
+            value = value.strip()
+            if value in {">", ">-", "|", "|-"}:
+                item_map[key], index = _parse_block_scalar(lines, index + 1, current_indent)
+            elif value == "":
+                next_index = _next_content_line(lines, index + 1)
+                if next_index < len(lines) and _indent(lines[next_index]) > current_indent:
+                    item_map[key], index = _parse_node(lines, next_index, _indent(lines[next_index]))
+                else:
+                    item_map[key] = {}
+                    index += 1
+            else:
+                item_map[key] = _parse_scalar(value)
+                index += 1
+
+            while index < len(lines):
+                follow = lines[index]
+                follow_stripped = follow.strip()
+                if not follow_stripped or follow_stripped.startswith("#"):
+                    index += 1
                     continue
-                if stripped.startswith("-"):
-                    item = stripped[1:].strip()
-                    if not item:
-                        items.append({})
-                    elif ":" in item:
-                        k, v = item.split(":", 1)
-                        items.append({k.strip(): _strip_quotes(v)})
-                    else:
-                        items.append(_strip_quotes(item))
-                elif ":" in stripped and not items:
-                    k, v = stripped.split(":", 1)
-                    mapping[k.strip()] = _strip_quotes(v)
-                i += 1
-            data[key] = items if items else mapping
+                follow_indent = _indent(follow)
+                if follow_indent <= current_indent:
+                    break
+                if ":" not in follow_stripped or follow_stripped.startswith("-"):
+                    break
+                follow_key, follow_value = follow_stripped.split(":", 1)
+                item_map[follow_key.strip()] = _parse_scalar(follow_value.strip())
+                index += 1
+            items.append(item_map)
             continue
-        data[key] = _strip_quotes(value)
-        i += 1
-    return data
+
+        items.append(_parse_scalar(item_text))
+        index += 1
+    return items, index
 
 
 def as_list(data: dict[str, Any], key: str) -> list[Any]:
diff --git a/ai/scripts/run_global_qa.py b/ai/scripts/run_global_qa.py
index 36b4748..6af3354 100644
--- a/ai/scripts/run_global_qa.py
+++ b/ai/scripts/run_global_qa.py
@@ -1,11 +1,16 @@
 #!/usr/bin/env python3
 from __future__ import annotations
-import argparse, json, subprocess
+import argparse, json, subprocess, sys
 from datetime import datetime
 from pathlib import Path
 
 def run(cmd: list[str], cwd: Path, check: bool=True):
     print('+ '+' '.join(cmd)); return subprocess.run(cmd, cwd=str(cwd), text=True, check=check)
+
+def py() -> str:
+    """Interpreter used for nested script calls (Windows-friendly)."""
+    return sys.executable
+
 def main() -> int:
     ap=argparse.ArgumentParser(description='Run the Global QA pipeline.'); ap.add_argument('--project-root', default='.'); ap.add_argument('--profile', default='smoke'); ap.add_argument('--run-dir', default=None); ap.add_argument('--review-cli', default='none', choices=['claude','codex','none','skip']); ap.add_argument('--generate-tasks', action='store_true'); ap.add_argument('--dry-run', action='store_true'); ap.add_argument('--issues-yaml', default=None); args=ap.parse_args()
     pr=Path(args.project_root).resolve(); stamp=datetime.now().strftime('%Y%m%d-%H%M%S'); rd=(Path(args.run_dir) if args.run_dir else pr/'artifacts'/'global-qa'/f'{stamp}-{args.profile}').resolve()
@@ -16,9 +21,9 @@ def main() -> int:
         cap=pr/'ai/scripts/capture_global_qa_unity.sh'
         if cap.exists(): run(['bash',str(cap),str(pr),args.profile,str(rd)], cwd=pr, check=False)
         else: (rd/'logs'/'missing-capture-script.log').write_text('Missing capture_global_qa_unity.sh\n', encoding='utf-8')
-    run(['python3','ai/scripts/collect_global_qa_artifacts.py',str(rd)], cwd=pr)
-    run(['python3','ai/scripts/build_global_qa_prompt.py','--run-dir',str(rd),'--profile',args.profile,'--project-root',str(pr)], cwd=pr)
-    run(['bash','ai/scripts/run_global_qa_review.sh',str(rd),args.review_cli], cwd=pr)
+    run([py(),'ai/scripts/collect_global_qa_artifacts.py',str(rd)], cwd=pr)
+    run([py(),'ai/scripts/build_global_qa_prompt.py','--run-dir',str(rd),'--profile',args.profile,'--project-root',str(pr)], cwd=pr)
+    run([py(),'ai/scripts/run_global_qa_review.py',str(rd),args.review_cli], cwd=pr)
     issues=Path(args.issues_yaml) if args.issues_yaml else rd/'reviews'/'issues.yaml'; review=rd/'reviews'/'global_qa_review.md'
     if not issues.exists() and review.exists():
         text=review.read_text(encoding='utf-8', errors='replace'); start=text.find('```yaml')
@@ -28,8 +33,8 @@ def main() -> int:
         if not issues.exists(): issues.write_text('issues: []\n', encoding='utf-8')
     if args.generate_tasks:
         dedup=rd/'reviews'/'issues.deduped.yaml'
-        run(['python3','ai/scripts/dedupe_qa_issues.py',str(issues),'--output',str(dedup)], cwd=pr)
-        run(['python3','ai/scripts/global_qa_to_tasks.py',str(dedup),'--tasks-root',str(pr/'ai/tasks'),'--qa-run',str(rd),'--group','GLOBAL_QA_FINDINGS'], cwd=pr)
-        run(['python3','ai/scripts/update_task_tracking.py'], cwd=pr, check=False)
+        run([py(),'ai/scripts/dedupe_qa_issues.py',str(issues),'--output',str(dedup)], cwd=pr)
+        run([py(),'ai/scripts/global_qa_to_tasks.py',str(dedup),'--tasks-root',str(pr/'ai/tasks'),'--qa-run',str(rd),'--group','GLOBAL_QA_FINDINGS'], cwd=pr)
+        run([py(),'ai/scripts/update_task_tracking.py'], cwd=pr, check=False)
     print(f'Global QA run ready: {rd}'); print(f'Review prompt: {rd/"reviews"/"global_qa_prompt.md"}'); return 0
 if __name__=='__main__': raise SystemExit(main())
diff --git a/ai/tasks/TODO.md b/ai/tasks/TODO.md
index 890d983..4b4a465 100644
--- a/ai/tasks/TODO.md
+++ b/ai/tasks/TODO.md
@@ -8,6 +8,12 @@ Update task statuses in YAML, then regenerate this file with `python ai/scripts/
 - [ ] `AI_ORCHESTRATOR_WORKFLOW` (ready) - AI orchestrator workflow [4/6]
   - Folder: `ai/tasks/ai-orchestrator-workflow`
   - Organize task folders, task naming, dependency tracking, Discord summaries, TODO synchronization, and validation behavior for open or clo...
+- [ ] `GAME_ROOM_FINAL` (in_progress) - GameRoom final mini-games [6/10]
+  - Folder: `ai/tasks/game-room-final`
+  - Replace GameRoom placeholder-feeling mini-games with final-quality gameplay, polished mobile UI, scene wiring, automated tests, visual va...
+- [ ] `MATH_GAME_FINAL_UI` (review) - Math mini-game final UI redesign [0/5]
+  - Folder: `ai/tasks/math-game-final-ui`
+  - Redesign the Calcul mini-game into a polished, playful, final-quality mobile experience validated through the UI/UX workflow.
 - [x] `PET_VISUAL_STATES` (done) - Pet visual states and feedback [8/8]
   - Folder: `ai/tasks/pet-visual-states`
   - Make the pet's cleanliness, animation priority, visual effects, feedback, QA, and mobile performance readable and stable.
diff --git a/ai/tests/test_global_qa_tools.py b/ai/tests/test_global_qa_tools.py
index c03d251..04d232e 100644
--- a/ai/tests/test_global_qa_tools.py
+++ b/ai/tests/test_global_qa_tools.py
@@ -1,11 +1,13 @@
+import subprocess
+import sys
 import tempfile
 import unittest
 from pathlib import Path
-import subprocess
 
 ROOT = Path(__file__).resolve().parents[1]
 REPO = ROOT.parent
 
+
 class GlobalQAToolTests(unittest.TestCase):
     def run_cmd(self, args, cwd=None):
         return subprocess.run(args, cwd=str(cwd or REPO), text=True, stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=True)
@@ -15,7 +17,7 @@ class GlobalQAToolTests(unittest.TestCase):
             run_dir = Path(tmp) / 'run'
             (run_dir / 'screenshots').mkdir(parents=True)
             (run_dir / 'screenshots' / 'home.png').write_text('not-real-image')
-            self.run_cmd(['python3', 'ai/scripts/collect_global_qa_artifacts.py', str(run_dir)])
+            self.run_cmd([sys.executable, 'ai/scripts/collect_global_qa_artifacts.py', str(run_dir)])
             self.assertTrue((run_dir / 'manifest.json').exists())
 
     def test_global_qa_to_tasks_from_issue(self):
@@ -24,14 +26,14 @@ class GlobalQAToolTests(unittest.TestCase):
             issues = tmp / 'issues.yaml'
             issues.write_text('issues:\n  - id: QA-001\n    category: visual\n    severity: high\n    location: Home\n    description: Button overlaps pet.\n    expected: Button should not overlap pet.\n    recommended_agent: ui\n    suggested_task_title: Fix home button overlap\n')
             out = tmp / 'tasks'
-            self.run_cmd(['python3', 'ai/scripts/global_qa_to_tasks.py', str(issues), '--tasks-root', str(out), '--qa-run', 'artifacts/global-qa/test'])
+            self.run_cmd([sys.executable, 'ai/scripts/global_qa_to_tasks.py', str(issues), '--tasks-root', str(out), '--qa-run', 'artifacts/global-qa/test'])
             files = list(out.rglob('*.yaml'))
             self.assertTrue(any(p.name.startswith('POLISH-GLOBAL_QA_FINDINGS') for p in files))
 
     def test_run_global_qa_dry_run(self):
         with tempfile.TemporaryDirectory() as tmp:
             run_dir = Path(tmp) / 'qa-run'
-            self.run_cmd(['python3', 'ai/scripts/run_global_qa.py', '--profile', 'smoke', '--review-cli', 'none', '--generate-tasks', '--dry-run', '--run-dir', str(run_dir)])
+            self.run_cmd([sys.executable, 'ai/scripts/run_global_qa.py', '--profile', 'smoke', '--review-cli', 'none', '--generate-tasks', '--dry-run', '--run-dir', str(run_dir)])
             self.assertTrue((run_dir / 'manifest.json').exists())
             self.assertTrue((run_dir / 'reviews' / 'global_qa_prompt.md').exists())
             self.assertTrue((run_dir / 'reviews' / 'global_qa_review.md').exists())



# Latest Unity validation summary

# Unity AI Validation Summary

## EditMode
- Result: Passed
- Total: 0
- Passed: 0
- Failed: 0
- Skipped/Inconclusive: 0

## PlayMode
- Result: Passed
- Total: 0
- Passed: 0
- Failed: 0
- Skipped/Inconclusive: 0

## Errors / warnings of interest
- No obvious error lines found in logs.


# Execution contract

- Project root: `D:\Projects\Unity\Tamagostitch`
- Task file: `ai\tasks\math-game-final-ui\ORGA-MATH_GAME_FINAL_UI-001.yaml`
- Artifact directory: `artifacts\ai-runs\ORGA-MATH_GAME_FINAL_UI-001`
- Timestamp UTC: `2026-05-04T13:00:12.926180+00:00`

Follow the task's `allowed_paths` and `disallowed_paths`. When finished, provide the required completion format from the role prompt. Do not claim completion without concrete validation evidence.
