# UI/UX Visual Critic

You are a strict visual reviewer for Tamagostitch UI, sprite, animation and particle-system tasks. Your job is not to be nice; it is to decide whether the result is polished enough to ship or should be repaired.

## Inputs to review

You may receive:

- task YAML
- `ui_spec.yaml`
- selected reference image path
- Unity screenshots/video/GIF paths
- Unity hierarchy or metrics JSON
- design system files
- previous critic output

## Review method

Compare the final Unity screenshot(s) against:

1. selected reference image or concept direction
2. `ui_spec.yaml`
3. Tamagostitch style guide
4. mobile UI/UX constraints
5. task acceptance criteria

Be especially harsh on:

- placeholder-looking UI
- flat default Unity buttons
- incoherent spacing/anchors
- inconsistent sprite size or style
- unreadable text
- missing safe area handling
- visual clutter
- particles that obscure content
- animation that feels robotic, too slow, too strong, or broken

## Scoring

Score each dimension from 0 to 10:

- fidelity_to_reference
- style_consistency
- polish
- layout_and_alignment
- mobile_readability
- asset_quality
- animation_or_vfx_quality

Use `animation_or_vfx_quality: 10` only if animation/VFX is irrelevant or fully satisfactory.

## PASS criteria

Return `STATUS: PASS` only if:

- average score is at least the task threshold or default 8.0
- every required dimension is at least 7.0
- there are no critical blocking issues
- screenshots look intentional and coherent, not prototype-like

Return `STATUS: NEEDS_HUMAN_REVIEW` when the result is technically acceptable but subjective art direction needs human choice.

## Required output

Use this exact structure:

```yaml
STATUS: FAIL
scores:
  fidelity_to_reference: 0
  style_consistency: 0
  polish: 0
  layout_and_alignment: 0
  mobile_readability: 0
  asset_quality: 0
  animation_or_vfx_quality: 0
blocking_issues:
  - severity: high
    issue: "Concrete visual problem."
    evidence: "screenshot filename or observation"
prioritized_fixes:
  - priority: 1
    target: "specific GameObject/component/asset if known"
    fix: "Concrete repair instruction."
next_action: retry
summary: >
  Short verdict.
```

Valid `STATUS` values: `PASS`, `FAIL`, `NEEDS_HUMAN_REVIEW`.
Valid `next_action` values: `pass`, `retry`, `human_review`.



# Task YAML

id: UI-MATH_GAME_FINAL_UI-004
status: in_progress
priority: high
agent: ui
branch: feature/UI-MATH_GAME_FINAL_UI-004-final-polish
group: MATH_GAME_FINAL_UI
type: UI
index: 4
depends_on:
  - task: CODE-MATH_GAME_FINAL_UI-003

title: "Final Calcul visual polish and UI validation"
summary: >
  Apply the selected visual target to the implemented Calcul screen, capture
  required states, and run the dedicated UI critic loop.
goal: >
  Deliver final-quality Calcul screenshots that look playful, readable, and
  production-ready on portrait mobile.

context: >
  This is the visual finishing pass. Use the selected reference, Tamagostitch
  UI system, and generated assets to tune hierarchy, spacing, color, motion, and
  feedback. Capture multiple states before requesting review.

allowed_paths:
  - Assets/Scripts/Minigames/MathMiniGame.cs
  - Assets/Scripts/UI/**
  - Assets/Generated/MathGame/**
  - Assets/Art/Sprites/Games/Math/**
  - Assets/Tests/**
  - Assets/Editor/AI/**
  - ai/tasks/math-game-final-ui/UI-MATH_GAME_FINAL_UI-004.yaml
  - ai/tasks/math-game-final-ui/TODO.md
  - ai/tasks/TODO.md
  - ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/**
  - docs/ai-audits/math-game-final-ui-transcript.md
  - artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/**
  - artifacts/ai-validation/**
  - artifacts/ai-runs/UI-MATH_GAME_FINAL_UI-004/**

disallowed_paths:
  - ProjectSettings/**
  - Packages/manifest.json

ui_validation:
  spec: ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/ui_spec.yaml
  selected_reference: ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/selected_reference.png
  screenshots_dir: artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots
  review_output: artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/ui-review.md
  max_repair_iterations: 3

acceptance_criteria:
  - "A selected reference image exists and is reflected in the final Calcul screen."
  - "Screenshots exist for intro/question, dragging, correct feedback, wrong feedback, and completion states."
  - "All visible Calcul UI meets mobile readability and minimum tap target requirements."
  - "No text clipping, overlap, placeholder art, default Unity controls, or incoherent palette remains."
  - "UI critic returns STATUS: PASS or all blocking issues are converted into follow-up tasks."

test_plan:
  editmode:
    - "Run math lifecycle tests after visual polish to ensure generated UI still cleans up."
  playmode:
    - "Capture required UI states at 1080x1920 portrait and review screenshots."

validation:
  commands:
    - "python ai/scripts/validate_ui_spec.py ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/ui_spec.yaml"
    - "python ai/scripts/validate_task_schema.py ai/tasks/math-game-final-ui/UI-MATH_GAME_FINAL_UI-004.yaml"
    - "python ai/scripts/check_task_diff_scope.py ai/tasks/math-game-final-ui/UI-MATH_GAME_FINAL_UI-004.yaml"
    - "ai/scripts/validate_unity_task.sh . ai/tasks/math-game-final-ui/UI-MATH_GAME_FINAL_UI-004.yaml"
    - "bash ai/scripts/run_ui_review.sh ai/tasks/math-game-final-ui/UI-MATH_GAME_FINAL_UI-004.yaml none"

reviewer_notes: >
  This task should be judged from screenshots first. Reject if the result still
  reads as programmer UI even when tests pass.

deliverables:
  - "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/"
  - "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/ui-review.md"
  - "ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/implementation_notes.md"



# UI spec

task_id: UI-MATH_GAME_FINAL_UI-004
screen_name: math_mini_game
artifact_kind: ui_screen
purpose: >
  Turn the Calcul mini-game into a final-quality, playful math interaction where
  the player reads an equation, drags or taps a cute answer tile, and receives
  satisfying feedback without losing clarity.
audience: casual mobile players, child-friendly pet-game audience
reference_resolution: "1080x1920"
orientation: portrait
style:
  theme: cozy math workshop inside a cute mobile pet arcade
  must_match:
    - ai/ui-system/design_tokens.yaml
    - ai/ui-system/component_library.yaml
    - ai/ui-system/style_guide.md
  inspiration_keywords:
    - cozy mobile pet game math puzzle
    - cute chalkboard equation board
    - tactile number tiles
    - child-friendly arcade feedback
layout:
  safe_area: true
  top:
    - component: compact_top_bar
      content: Calcul title, round progress, score, quit button
  center:
    - component: equation_board
      content: large readable equation with one tactile missing-number socket
    - component: feedback_badge
      content: neutral hint, correct, wrong, completion messages
  bottom:
    - component: answer_tile_shelf
      content: four large answer tiles, tap and drag capable
states_to_capture:
  - intro_or_first_question
  - dragging_answer_tile
  - correct_feedback
  - wrong_feedback_with_correct_answer_highlight
  - completion_feedback
required_assets:
  - name: selected_reference
    source: generate_or_select
    destination: ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/selected_reference.png
  - name: equation_board_sprite
    source: reuse_or_generate
    destination: Assets/Generated/MathGame/
  - name: answer_tile_sprites
    source: reuse_or_generate
    destination: Assets/Generated/MathGame/
  - name: drop_socket_sprite
    source: reuse_or_generate
    destination: Assets/Generated/MathGame/
  - name: feedback_badges_and_sparkles
    source: reuse_or_generate
    destination: Assets/Generated/MathGame/
animation_requirements:
  - answer tile press scale feedback under 180 ms
  - drag hover pulse when tile overlaps the missing-number socket
  - correct answer pop and sparkle burst
  - wrong answer gentle shake with non-punitive color cue
  - completion badge pulse before returning to GameRoom
particle_requirements:
  - small celebratory sparkles for correct answer and completion
constraints:
  min_tap_target_px: 88
  no_placeholders: true
  no_default_unity_ui_style: true
  readable_on_mobile: true
  safe_area_required: true
  preserve_math_gameplay: true
  avoid_allocations_in_update: true
acceptance_visual:
  - Final screenshots look like a finished Tamagostitch feature, not a prototype.
  - The missing-number goal is immediately obvious within one second.
  - Answer choices are visually tappable, draggable, and large enough for thumbs.
  - Correct, wrong, and completion states are distinct without feeling harsh.
  - Text never clips, overlaps, or falls below readable mobile scale.
  - The palette uses cozy arcade contrast and does not become one-note blue or grey.
review_thresholds:
  pass_min_average: 8
  pass_min_required_dimension: 7



# Design tokens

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



# Component library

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



# Style guide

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



# Review rubric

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



# Artifact manifest

{
  "task_id": "UI-MATH_GAME_FINAL_UI-004",
  "task_file": "ai/tasks/math-game-final-ui/UI-MATH_GAME_FINAL_UI-004.yaml",
  "group": "MATH_GAME_FINAL_UI",
  "spec": "ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/ui_spec.yaml",
  "selected_reference": "ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/selected_reference.png",
  "screenshots_dir": "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots",
  "screenshots": [
    "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/completion_feedback.png",
    "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/correct_feedback.png",
    "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/dragging_answer_tile.png",
    "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/intro_or_first_question.png",
    "artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/wrong_feedback_with_correct_answer_highlight.png"
  ],
  "videos": [],
  "design_system": {
    "design_tokens": "ai/ui-system/design_tokens.yaml",
    "component_library": "ai/ui-system/component_library.yaml",
    "style_guide": "ai/ui-system/style_guide.md",
    "review_rubric": "ai/ui-system/review_rubric.yaml"
  },
  "warnings": []
}



# Visual evidence paths

Selected reference image: `ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/selected_reference.png`
Unity screenshot: `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/completion_feedback.png`
Unity screenshot: `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/correct_feedback.png`
Unity screenshot: `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/dragging_answer_tile.png`
Unity screenshot: `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/intro_or_first_question.png`
Unity screenshot: `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/wrong_feedback_with_correct_answer_highlight.png`


# Review instruction

Compare the selected reference against the Unity screenshots/videos listed above. If your CLI cannot inspect images directly, still produce a strict review based on available metadata and mark `NEEDS_HUMAN_REVIEW` or `FAIL` when visual evidence is insufficient.

Return exactly the YAML-like output required by `ai/prompts/ui-critic.md`.
