# Math mini-game final UI redesign

- Group id: `MATH_GAME_FINAL_UI`
- Status: `review`
- Progress: `3/5` tasks done
- Summary: Redesign the Calcul mini-game into a polished, playful, final-quality mobile experience validated through the UI/UX workflow.

## Tasks

- [x] 001 `ORGA-MATH_GAME_FINAL_UI-001` (done, critical) - Audit current Calcul UI and lock final direction
  - Capture the current Calcul state, identify why it feels unattractive or flat, and turn the final-quality target into concrete UI requirem...
- [x] 002 `ASSET-MATH_GAME_FINAL_UI-002` (done, high) - Create final Calcul visual target and reusable art
  - Generate or select the final visual reference and production-ready 2D UI assets for the Calcul redesign.
- [x] 003 `CODE-MATH_GAME_FINAL_UI-003` (done, high) - Rebuild Calcul screen structure and interaction polish
  - Replace the flat dynamic Calcul layout with a final-quality equation board, answer tile shelf, drop target, and feedback states while pre...
- [ ] 004 `UI-MATH_GAME_FINAL_UI-004` (review, high) - Final Calcul visual polish and UI validation
  - Apply the selected visual target to the implemented Calcul screen, capture required states, and run the dedicated UI critic loop.
- [ ] 005 `QA-MATH_GAME_FINAL_UI-005` (planned, high) - Final Calcul regression, device QA, and sign-off
  - Run final validation, inspect screenshots like an end user, and document any residual risk before the Calcul redesign is considered done.

## Update Rule

After changing a task status or adding a sub-task, run:

```bash
python ai/scripts/update_task_tracking.py
```
