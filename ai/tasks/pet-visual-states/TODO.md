# Pet visual states and feedback

- Group id: `PET_VISUAL_STATES`
- Status: `done`
- Progress: `8/8` tasks done
- Summary: Make the pet's cleanliness, animation priority, visual effects, feedback, QA, and mobile performance readable and stable.

## Tasks

- [x] 001 `ORGA-PET_VISUAL_STATES-001` (done, high) - Audit current pet stats, animations, and visual effects
  - Map the current pet state, cleanliness, animation, and visual feedback systems before implementation.
- [x] 002 `CODE-PET_VISUAL_STATES-002` (done, high) - Create modular pet visual effects controller
  - Add the central controller that toggles dirt, smell, flies, and future pet visual effects.
- [x] 003 `ASSET-PET_VISUAL_STATES-003` (done, high) - Produce and integrate dirty-state VFX assets
  - Produce the dirt, smell, fly, and stain assets needed for low-cleanliness feedback.
- [x] 004 `CODE-PET_VISUAL_STATES-004` (done, high) - Connect low-cleanliness thresholds to dirt, smell, and flies
  - Connect cleanliness thresholds to progressive visual feedback on the pet.
- [x] 005 `CODE-PET_VISUAL_STATES-005` (done, medium_high) - Organize pet visual states and animation priorities
  - Make pet animation and visual state priority explicit and testable.
- [x] 006 `UI-PET_VISUAL_STATES-006` (done, medium) - Add reusable feedback for player interactions
  - Add reusable visual feedback hooks for pet interactions and stat changes.
- [x] 007 `QA-PET_VISUAL_STATES-007` (done, medium) - Create functional QA checklist and tests for pet states and effects
  - Create the human and automated checks for pet state VFX cleanup and stability.
- [x] 008 `PERF-PET_VISUAL_STATES-008` (done, medium) - Mobile performance pass for pet visual effects
  - Check particle, fly, overlay, and feedback costs for mobile safety.

## Update Rule

After changing a task status or adding a sub-task, run:

```bash
python ai/scripts/update_task_tracking.py
```
