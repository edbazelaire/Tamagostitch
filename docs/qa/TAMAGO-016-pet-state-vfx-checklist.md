# TAMAGO-016 - Pet State VFX QA Checklist

## Setup

- Open `MainScene`.
- Use the inspector, debug tooling, or save-data manipulation to set cleanliness/hunger/energy/happiness values.
- Keep the Console visible and clear it before each pass.

## Functional Cases

### Normal State

- Set cleanliness to `90` or higher.
- Expected: no smell puffs, no flies, no obvious dirt stack.
- Expected: Fluff remains readable and normal idle feedback is visible.

### Slightly Dirty

- Set cleanliness between `40` and `69`.
- Expected: light dirt feedback only.
- Expected: no smell puffs.
- Expected: no flies.

### Dirty

- Set cleanliness between `20` and `39`.
- Expected: visible dirt and smell puffs.
- Expected: no flies unless cleanliness drops below `20`.

### Very Dirty

- Set cleanliness below `20`.
- Expected: strong dirt, smell puffs, and flies are active.
- Expected: very dirty visual state wins over hungry/tired idle visuals.
- Expected: the character is still readable on a mobile-sized game view.

### Cleaning Recovery

- Enter the shower flow or directly set cleanliness back to `100`.
- Expected: smell puffs deactivate.
- Expected: fly root deactivates.
- Expected: dirt is removed or refreshed to clean.
- Expected: no dirty effect remains visible after returning to the main room.

### Rapid Stat Changes

- Toggle cleanliness repeatedly between `10`, `35`, `55`, and `100`.
- Expected: no duplicated fly roots or smell roots.
- Expected: no growing pile of temporary feedback objects.
- Expected: no flicker between persistent idle states beyond normal state changes.

### Scene Restart

- Reload `MainScene`.
- Expected: effects match saved/current cleanliness.
- Expected: no missing references on `Fluff`.
- Expected: no new Console errors.

### Room Change

- Move from Main to Kitchen, GameRoom, and Shower where available, then back to Main.
- Expected: effects do not persist on destroyed scene objects.
- Expected: Fluff returns with the correct cleanliness effects.

### Mini-game Return

- Complete or exit a mini-game.
- Expected: cleanliness cost is reflected visually if applicable.
- Expected: interaction feedback does not remain stuck.

## Regression Watchlist

- Flies visible above cleanliness `20`.
- Smell puffs visible when clean.
- Dirt overlay hiding the character completely.
- Repeated transitions increasing hierarchy child counts.
- Animator stuck in petting, angry, or happy reaction after stat recovery.
- Console warnings from missing sprite, missing script, or null prefab references.
