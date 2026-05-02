---
name: sprites-2d-animation
description: Creates 2D sprite and animation asset plans for Unity mobile games in a cute cartoony style, including frame breakdowns, naming, spritesheet specs, and import settings. Use when the user asks for sprite creation, character animation, spritesheet setup, 2D art pipeline guidance, or production-ready asset checklists.
---

# Sprites 2D + Animation (Unity)

## Purpose

Produce consistent 2D sprite assets and animation-ready outputs for a mobile Unity project, with a default cute/cartoony style aligned to TamagoStitch.

## Default Assumptions

- Target platform: mobile (Android/iOS).
- Art direction: cute/cartoony, readable on small screens.
- Priority: fast iteration, visual coherence, low production friction.
- Naming: explicit English names.

## Trigger Conditions

Use this skill when the request includes one or more of:

- creating a character sprite, prop, icon, or background element
- creating an animation (idle, walk, react, sleep, etc.)
- defining frame lists, timing, or animation states
- building/exporting spritesheets
- preparing Unity import and slicing settings
- standardizing naming and folder conventions for 2D assets

## Quick Start Workflow

Copy this checklist and update it during execution:

```text
Sprite/Animation Task Progress
- [ ] 1) Capture brief (subject, style, state, camera, constraints)
- [ ] 2) Define asset spec (size, pivot, naming, frame count)
- [ ] 3) Produce visuals (single sprite or frame sequence)
- [ ] 4) Build spritesheet metadata and import setup
- [ ] 5) Validate readability/performance for mobile
- [ ] 6) Return final package (files + settings + usage notes)
```

## 1) Brief Capture

Collect or infer:

- subject: character, UI icon, object, FX, decor
- state/action: happy, sad, sleepy, cleaning, eating, etc.
- camera/framing: full body, bust, icon, close-up
- size target: logical canvas and pixel density
- background: transparent unless explicitly requested otherwise
- animation target: loop/non-loop, duration, mood

If key details are missing, ask only the minimum needed to proceed.

## 2) Asset Spec Definition

Define a clear spec before generating:

- `asset_id`: short slug, e.g. `stitch_idle`
- `canvas`: e.g. `512x512` (single), `1024x1024` (sheet)
- `frame_size`: e.g. `256x256`
- `frame_count`: e.g. `8`
- `fps`: e.g. `8`, `10`, or `12` for mobile-friendly 2D loops
- `pivot`: usually bottom-center for characters
- `pixels_per_unit`: usually `100` (or project standard)
- `naming`: `asset_action_variant_fXX` (2-digit frame index)

## 3) Visual Production Rules

For character sprites:

- keep silhouette readable at small size
- exaggerate expression and pose clarity
- avoid noisy micro-details that break on phone screens
- keep color palette limited and coherent
- preserve model consistency across frames (head/body proportions)

For animation frames:

- animate primary motion first (torso/head), then secondary motion
- use subtle overlap (ears/hands/accessories) for life
- keep loop endpoints compatible (first and last transition smoothly)

## 4) Spritesheet and Unity Setup

When returning output, provide:

- frame order list
- sheet layout (rows/columns)
- import settings:
  - Texture Type: `Sprite (2D and UI)`
  - Sprite Mode: `Multiple` (sheet) or `Single`
  - Filter Mode: `Bilinear` (cartoony) or `Point` (pixel art)
  - Compression: low artifacts preferred for character faces
  - Mip Maps: `Off` for UI/2D sprites in most cases
- slicing mode:
  - grid by cell size for regular sheets
  - manual slice for irregular frames

## 5) Animation Clip Spec

Return a compact clip definition:

```text
Clip: stitch_idle
Loop: true
FPS: 8
Frames:
- stitch_idle_base_f00
- stitch_idle_base_f01
- stitch_idle_base_f02
- stitch_idle_base_f03
- stitch_idle_base_f04
- stitch_idle_base_f05
- stitch_idle_base_f06
- stitch_idle_base_f07
```

## 6) QA Gates (Must Pass)

Before finalizing:

- readability pass at small display size
- silhouette clarity pass (grayscale quick check if needed)
- temporal pass (no obvious pop between loop edges)
- technical pass (naming, frame order, sheet dimensions)
- mobile cost pass (reasonable texture size/frame count)

## Output Contract

Deliver results in this order:

1. Asset summary (what was produced and intended use)
2. File list with exact names
3. Animation spec (frames + fps + loop)
4. Unity import/slicing settings
5. Quick QA notes and any tradeoffs

## Naming Convention

Use this pattern consistently:

- Single sprite: `category_subject_state_variant`
- Frame: `category_subject_action_variant_fXX`
- Sheet: `category_subject_action_sheet_v01`

Examples:

- `char_stitch_happy_default`
- `char_stitch_sleep_loop_f03`
- `char_stitch_sleep_sheet_v01`

## Constraints and Guardrails

- Prefer simple, production-ready output over over-designed concepts.
- Prioritize consistency with existing project art direction.
- Keep terminology consistent (`sprite`, `frame`, `sheet`, `clip`, `pivot`).
- If asked for major style shift, confirm before generating a full set.

## Additional Resources

- Prompt and response templates: [templates.md](templates.md)
