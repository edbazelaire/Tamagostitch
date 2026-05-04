# Global QA review — smoke profile (manual MCP-driven pass)

- Date: 2026-05-03
- Profile: smoke
- Reviewer: Claude (visual review via MCP screenshot-camera)
- Resolution captured: 1080x1920 portrait
- Project scenes inspected: MainScene, GameRoom, KitchenScene, ShowerScene

## How this run was produced

The Unity batch capture (`capture_global_qa_unity.sh` -> `GlobalQARunner`) failed previously
with exit code 1 (see `artifacts/global-qa/20260503-150950-smoke/logs/unity-global-qa.log`).
Instead of a batch-mode capture, this pass drove the Unity Editor live through
`mcp__ai-game-developer__*` tools: each scene was opened with `scene-open`, photographed
with `screenshot-camera` (Main Camera, 1080x1920), and inspected with `scene-get-data` and
`console-get-logs`.

## Console health

Only one stale error appears in the console (the earlier `screenshot-game-view`
"render texture not available" failure from MCP, unrelated to game runtime). No exceptions,
missing references, or null reference errors were raised by opening any of the four scenes.

## Per-scene observations

### MainScene (Home)

- StatsPanel header has a hard-edged dark-blue band that clips the **Faim** icon at the top
  and clashes with the soft pastel art behind it. Safe-area / top inset is not respected.
- The four stat icons at the top (Faim/Bonheur/Énergie/Propreté) and the four action
  icons in the bottom panel reuse **the same artwork** (chicken+bowl, smiling cat, sleeping
  cat, soapy cat). A player can't tell at a glance "this is my hunger gauge" vs "this is the
  feed action".
- Stat rings (`RingBG` / `RingFill`) show no visible fill state and no numeric value, so
  the player has no indication of current need levels.
- French labels are missing accents: should be **Énergie** and **Propreté** (currently
  "Energie" and "Proprete").
- Bottom action buttons have icons only, no text labels. Sleep vs Play are visually similar
  and easy to confuse for a child.
- No header/title, no settings button, no coin/progress counter — the screen feels bare
  vs typical pet-care mobile games.

### GameRoom

- Minigame items (jigsaw, Simon disc, cards, dice/pawn, guitar) **float in front of the
  shelves** instead of sitting inside the cubbies. The placement reads as decals pasted on
  the wall art rather than physical objects on shelves.
- No UI at all — no back button, no stat bar, no labels. A player who taps in here has no
  way to return to MainScene without a system gesture.
- Fluff is rendered with a thick black outline that visually clashes with the soft pastel
  scene (same outline issue across all scenes).

### KitchenScene

- No UI overlay — no back/quit button, no progress, no stat bar. Same dead-end risk as
  GameRoom.
- The mixing bowl in the foreground is hugely out of scale (~30% of the screen) compared
  to the rest of the kitchen.
- The whisk floats free in mid-air on the bottom-right with no plausible support.
- The pink "soap-shaped" object on the counter reads as bathroom soap, not a kitchen
  ingredient. Either the sprite is wrong or it needs to be relabeled (e.g., a plate of ham).
- Fluff is **not present** in this scene; there's no narrative framing of why the player
  is here.

### ShowerScene

- Fluff is rendered at ~50% of the screen height — far too large for the room scale and
  for a portrait mobile composition. The character's feet are also clipped at the bottom.
- No UI — no back button, no soap-meter, no progress indicator. Same dead-end as GameRoom
  and KitchenScene.
- No interaction prompt: a first-time player won't know they should tap the soap bottles,
  shower head, etc.

## Cross-cutting observations

- **Character outline is too heavy.** The black ~6px outline around Fluff is consistent
  across all four scenes and clashes with the soft cozy palette. Consider a soft drop
  shadow or a colored outline instead.
- **No persistent navigation/back UI.** Three of four scenes have no way to return to
  MainScene from the captured frame. This is a softlock risk if scene navigation isn't
  implemented in code yet.
- **Smoke profile doesn't match reality.** `ai/global-qa/profiles/smoke.yaml` lists scenes
  named `Home`, `Bedroom`, `Kitchen`, `Bathroom`, `MinigameKitchen` and a journey targeting
  `KitchenButton` / `Fridge` / `IngredientSlot01` / `CookButton`. The actual project has
  `MainScene`, `GameRoom`, `KitchenScene`, `ShowerScene`, no `KitchenButton` in MainScene,
  and the actual minigames are **Memory** and **Math** (see `Canvas/MemoryPanel`,
  `Canvas/MathPanel`, `MemoryMiniGame`, `MathMiniGame`). The journeys need to be rewritten
  before `wait_for_scene` / `tap_object` checks can produce useful signal.
- **Unity batch-mode capture is broken.** `capture_global_qa_unity.sh` -> `GlobalQARunner`
  exits with code 1 in batch mode. As long as that path is broken, the pipeline produces
  empty `screenshots/` folders and a placeholder review. Either fix the runner or document
  the live-MCP path used for this run.

## Severity summary

| Severity | Count | Examples |
|----------|-------|----------|
| critical | 0     | -        |
| high     | 4     | Stat-icon vs action-icon duplication, no rings/values, no back/UI, oversized Fluff in shower |
| medium   | 5     | Floating items in GameRoom, oversized bowl in kitchen, soap-as-ingredient, missing accents, profile/scene mismatch |
| low      | 3     | Heavy black outline, no header/coin counter, no labels under action buttons |

```yaml
issues:
  - id: QA-001
    type: ui_bug
    category: ui
    severity: high
    location: MainScene / Canvas/StatsPanel
    evidence:
      screenshots:
        - screenshots/mainscene_home.png
    description: >
      Top stat icons (Faim, Bonheur, Energie, Proprete) reuse the exact same artwork as
      the bottom action buttons (Feed, Play, Sleep, Bath). Players cannot distinguish
      "current need level" from "action to take", so the Stats panel and Action panel
      look like two redundant rows of the same buttons.
    expected: >
      Stat icons should be abstract status glyphs (e.g. fork, smile, battery, soap drop)
      with a visible filled ring and a percentage. Action icons stay as the illustrated
      buttons.
    recommended_agent: ui
    suggested_task_title: Differentiate stat icons from action icons in MainScene
    acceptance_criteria:
      - Stat panel uses status-glyph icons distinct from action button icons
      - Each stat ring fills proportionally to current value 0..1
      - A numeric label (or fill) is visible for each stat at 1080x1920
      - UI critic score >= 8

  - id: QA-002
    type: ui_bug
    category: ui
    severity: high
    location: MainScene / Canvas/StatsPanel header
    evidence:
      screenshots:
        - screenshots/mainscene_home.png
    description: >
      The dark-blue header band behind the four stat rings has hard rectangular edges
      and clips the Faim icon at the top. It looks unfinished against the soft cozy art.
    expected: >
      Header should respect the top safe area, have rounded corners or a soft fade, and
      not clip any child icon.
    recommended_agent: ui
    suggested_task_title: Polish StatsPanel header (safe area, rounded corners, no clipping)
    acceptance_criteria:
      - No icon is clipped at 1080x1920 portrait
      - Top inset >= notch height on a reference iPhone 14 safe area
      - Header corners are rounded or softly faded into the background

  - id: QA-003
    type: ux_bug
    category: ux
    severity: high
    location: GameRoom, KitchenScene, ShowerScene
    evidence:
      screenshots:
        - screenshots/gameroom.png
        - screenshots/kitchenscene.png
        - screenshots/showerscene.png
    description: >
      GameRoom, KitchenScene and ShowerScene have no UI overlay — no back button, no
      stat bar, no progress. A player who navigates into one of these scenes has no
      visible way to return home and no idea what to interact with first.
    expected: >
      Each non-home scene shows a persistent back/home button (top-left), a minimal
      stat strip, and at least one interaction hint on first entry.
    recommended_agent: ui
    suggested_task_title: Add persistent back button + minimal HUD to sub-scenes
    acceptance_criteria:
      - Back button visible top-left in GameRoom, KitchenScene, ShowerScene
      - Tapping it returns to MainScene
      - Stat strip (or condensed icons) visible in each sub-scene
      - First-entry interaction hint shown once per scene per session

  - id: QA-004
    type: visual_bug
    category: visual
    severity: high
    location: ShowerScene / Fluff
    evidence:
      screenshots:
        - screenshots/showerscene.png
    description: >
      Fluff occupies roughly half the screen height in ShowerScene and his feet clip the
      bottom edge. He overwhelms the room and breaks the bathroom scale.
    expected: >
      Fluff should sit at approximately 25-35% of screen height, fully visible, centered
      under the shower head.
    recommended_agent: scene
    suggested_task_title: Rescale and reposition Fluff in ShowerScene
    acceptance_criteria:
      - Fluff bounding height is between 25 and 35 percent of viewport at 1080x1920
      - Feet are not clipped
      - Fluff is roughly centered horizontally under the shower head

  - id: QA-005
    type: visual_bug
    category: visual
    severity: medium
    location: GameRoom / minigame items
    evidence:
      screenshots:
        - screenshots/gameroom.png
    description: >
      The jigsaw, Simon disc, cards, dice/pawn and guitar are placed on top of shelves
      and walls but visually float; they look like decals pasted on the background art
      rather than objects sitting in cubbies.
    expected: >
      Each minigame item should sit inside a cubby with a subtle shadow and a slight
      hover/pulse animation indicating it is tappable.
    recommended_agent: scene
    suggested_task_title: Reseat GameRoom minigame items inside shelves with shadow + idle pulse
    acceptance_criteria:
      - Each item is contained inside a shelf cubby
      - Each item has a soft contact shadow
      - Each item has a low-amplitude idle pulse or hover indicating tappability

  - id: QA-006
    type: visual_bug
    category: visual
    severity: medium
    location: KitchenScene
    evidence:
      screenshots:
        - screenshots/kitchenscene.png
    description: >
      The mixing bowl in the foreground is far too large (covers ~30% of the screen) and
      the whisk floats unsupported in mid-air on the bottom-right.
    expected: >
      Bowl scaled down to roughly worktop scale; whisk either resting against the bowl
      or held by Fluff.
    recommended_agent: scene
    suggested_task_title: Rescale kitchen bowl and reposition floating whisk
    acceptance_criteria:
      - Bowl height is at most 20 percent of viewport
      - Whisk has a plausible support (bowl rim or held)

  - id: QA-007
    type: visual_bug
    category: visual
    severity: medium
    location: KitchenScene / pink soap-shaped item
    evidence:
      screenshots:
        - screenshots/kitchenscene.png
    description: >
      A pink soap-bar-shaped item on the kitchen counter reads as bathroom soap rather
      than a food ingredient.
    expected: >
      Replace with an unambiguous food sprite (slice of ham, plate, cookie...) or move
      the soap to ShowerScene.
    recommended_agent: scene
    suggested_task_title: Replace ambiguous "soap" item in KitchenScene
    acceptance_criteria:
      - The replaced sprite is recognizable as food in under 2 seconds
      - No bathroom sprite remains in KitchenScene

  - id: QA-008
    type: text_bug
    category: i18n
    severity: medium
    location: MainScene / StatsPanel labels
    evidence:
      screenshots:
        - screenshots/mainscene_home.png
    description: >
      Stat labels are missing French diacritics: "Energie" and "Proprete" should be
      "Énergie" and "Propreté".
    expected: >
      Both labels render with proper accents in the active TMP font.
    recommended_agent: ui
    suggested_task_title: Fix French accents on Énergie and Propreté labels
    acceptance_criteria:
      - "Énergie" and "Propreté" rendered with accents in MainScene
      - TMP font fallback covers É and é glyphs

  - id: QA-009
    type: tooling_bug
    category: qa-pipeline
    severity: medium
    location: ai/global-qa/profiles/smoke.yaml + journeys/*.yaml
    evidence:
      screenshots: []
      logs:
        - artifacts/global-qa/20260503-150950-smoke/logs/unity-global-qa.log
    description: >
      The smoke profile lists scenes "Home, Bedroom, Kitchen, Bathroom, MinigameKitchen"
      and the kitchen_minigame journey expects KitchenButton / Fridge / IngredientSlot01
      / CookButton. The actual project has scenes MainScene / GameRoom / KitchenScene /
      ShowerScene, no KitchenButton in MainScene, and the implemented minigames are
      Memory and Math (Canvas/MemoryPanel, Canvas/MathPanel, MemoryMiniGame, MathMiniGame).
      Every wait_for_scene / tap_object check against the current build fails or is a
      no-op.
    expected: >
      Profile and journeys reference the real scene names and the real interactive
      objects. A new journey covers the Memory + Math minigames.
    recommended_agent: orchestrator
    suggested_task_title: Realign smoke profile + journeys with current scenes and minigames
    acceptance_criteria:
      - smoke.yaml lists MainScene / GameRoom / KitchenScene / ShowerScene
      - daily_pet_loop targets the four real ActionPanel buttons
      - kitchen_minigame is rewritten or replaced with a memory_minigame + math_minigame journey
      - global QA dry-run reports no missing-target warnings

  - id: QA-010
    type: tooling_bug
    category: qa-pipeline
    severity: medium
    location: ai/scripts/capture_global_qa_unity.sh + AI.GlobalQA.GlobalQARunner
    evidence:
      logs:
        - artifacts/global-qa/20260503-150950-smoke/logs/unity-global-qa.log
    description: >
      Unity batch capture exits with return code 1 before producing any screenshots,
      leaving the pipeline with an empty screenshots/ folder and a placeholder review.
    expected: >
      Either GlobalQARunner.RunFromCommandLine succeeds and writes screenshots/logs/
      state, or the capture path is documented as deprecated and the live-MCP path is
      the official one.
    recommended_agent: orchestrator
    suggested_task_title: Repair (or deprecate) Unity batch-mode global-QA capture
    acceptance_criteria:
      - Either run_global_qa.py without --dry-run produces non-empty screenshots/, or
      - GLOBAL_QA.md documents the live-editor MCP path as canonical and removes the
        broken batch path

  - id: QA-011
    type: visual_bug
    category: visual
    severity: low
    location: All scenes / Fluff
    evidence:
      screenshots:
        - screenshots/mainscene_home.png
        - screenshots/gameroom.png
        - screenshots/showerscene.png
    description: >
      Fluff is rendered with a thick black outline that clashes with the soft pastel
      palette of every scene.
    expected: >
      Replace the black stroke with a soft drop shadow or a colored stroke (e.g., dark
      lavender) tuned per scene.
    recommended_agent: ui
    suggested_task_title: Soften Fluff outline / drop shadow across scenes
    acceptance_criteria:
      - Outline is soft or colored, not pure black
      - Visual critic scores Fluff integration >= 8 in all four scenes

  - id: QA-012
    type: ux_bug
    category: ux
    severity: low
    location: MainScene / Canvas/ActionPanel
    evidence:
      screenshots:
        - screenshots/mainscene_home.png
    description: >
      Action buttons have icons only. The Play and Sleep icons (smiling cat vs sleeping
      cat) are visually similar and easy to confuse for a young player.
    expected: >
      Add a short text label under each action button or use more contrasted icons.
    recommended_agent: ui
    suggested_task_title: Add labels under Feed/Play/Sleep/Bath action buttons
    acceptance_criteria:
      - Each action button has a short label readable at 1080x1920
      - Play vs Sleep is unambiguous in user testing
```
