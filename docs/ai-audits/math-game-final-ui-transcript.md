# Math Game Final UI Redesign Transcript

Date: 2026-05-04
Branch: `codex/ui-validation-math-redesign-tasks`

## Request

The Calcul mini-game currently feels unattractive and not playful enough. The
target is a final-quality redesign, not a minimum viable pass. The work should
use the orchestrator task workflow and the UI validation feature so the result
is driven by specs, references, screenshots, and visual review evidence.

## Current Understanding

- The relevant gameplay implementation is `Assets/Scripts/Minigames/MathMiniGame.cs`.
- It already supports round generation, tap fallback, drag/drop answers,
  feedback, scoring, completion, and cleanup.
- Existing tests in `GameRoomControllerLifecycleTests` already cover the Calcul
  launch path, answer cards, tap fallback, score advance, and cleanup.
- The visual weak points are likely hierarchy and charm: the current equation
  and answer cards are mostly generated as simple UI elements, so they can still
  read as programmer UI even when functionally correct.

## Decisions

1. Split the work into five orchestrator tasks:
   - audit and final direction,
   - reference/art creation,
   - structural implementation,
   - final visual polish with UI validation,
   - QA sign-off.
2. Make the UI validation task explicit with `ui_validation` metadata, a
   dedicated `ui_spec.yaml`, required screenshots, and a selected reference.
3. Preserve the existing math gameplay. The redesign should change how the game
   feels and reads, not silently alter scoring or round rules.
4. Treat screenshots as required evidence. The final task cannot pass merely
   because it compiles.
5. Require several states: first question, dragging, correct feedback, wrong
   feedback, and completion.

## Visual Direction

Chosen target: a cozy math workshop inside the Tamagostitch GameRoom. The
screen should have a compact top bar, a large readable equation board, a clear
missing-number socket, chunky answer tiles near the thumb zone, and friendly
feedback badges. Correct answers should pop and sparkle; wrong answers should
shake gently and highlight the right choice without feeling punishing.

Rejected directions:

- Generic school worksheet UI: too static and not game-like.
- Pure arcade neon: too far from the cozy pet-game tone.
- Minimal flat UI: would solve readability but not the "ludique" goal.
- Heavy decorative scene with tiny equation controls: attractive but would hurt
  mobile usability.

## Images Created

The asset task `ASSET-MATH_GAME_FINAL_UI-002` created a deterministic reference
mockup and reusable sprite targets:

- `ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/selected_reference.png`
- `Assets/Generated/MathGame/equation_board.png`
- `Assets/Generated/MathGame/equation_inner_board.png`
- `Assets/Generated/MathGame/answer_tile_normal.png`
- `Assets/Generated/MathGame/answer_tile_correct.png`
- `Assets/Generated/MathGame/answer_tile_wrong.png`
- `Assets/Generated/MathGame/drop_socket.png`
- `Assets/Generated/MathGame/feedback_badge_correct.png`
- `Assets/Generated/MathGame/feedback_badge_wrong.png`
- `Assets/Generated/MathGame/feedback_badge_complete.png`
- `Assets/Generated/MathGame/math_sparkles.png`

Metadata is recorded in `Assets/Generated/MathGame/asset_metadata.yaml`.

## Screenshots

Baseline captured from Unity Play Mode:

- `artifacts/ui-runs/ORGA-MATH_GAME_FINAL_UI-001/screenshots/math_baseline_playmode.png`

Observed baseline issues:

- The screen is functionally readable but feels static and low-energy.
- The palette is dominated by blue/grey, with weak contrast between the
  background and the central equation panel.
- The top area is oversized for the amount of information shown.
- The equation board is a broad translucent panel, not a playful object.
- The missing-number socket is visible but does not strongly invite drag/drop.
- The answer cards are usable but small and plain compared with final mobile
  game expectations.
- There is little personality: no math theme, no pet-game charm, no feedback
  anticipation, and no clear visual reward language.

The required future captures are defined in `ui_spec.yaml`:

- `intro_or_first_question`
- `dragging_answer_tile`
- `correct_feedback`
- `wrong_feedback_with_correct_answer_highlight`
- `completion_feedback`

Implementation capture from `CODE-MATH_GAME_FINAL_UI-003`:

- `artifacts/ui-runs/CODE-MATH_GAME_FINAL_UI-003/screenshots/math_redesign_question_v3.png`

Compared with the baseline, this version adds a stronger equation board,
larger answer tiles, a larger drop socket, and a readable feedback badge. It is
still intentionally left for the next UI-validation polish pass to tune final
top-bar density, multi-state captures, animation/VFX, and critic scoring.

Expected output folder:
`artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/`

## Validation Logic

The sequence uses the existing project rules:

- each task has narrow `allowed_paths`,
- UI tasks include a `ui_validation` block,
- `validate_ui_spec.py` checks the visual spec,
- `validate_task_schema.py` checks orchestrator compatibility,
- `check_task_diff_scope.py` checks file scope,
- `validate_unity_task.sh` remains the required Unity validation gate,
- the UI critic must return `STATUS: PASS` or a human must explicitly accept
  remaining issues.

## Validation Evidence From This Planning Pass

- Branch created: `codex/ui-validation-math-redesign-tasks`.
- Next task selected by orchestrator selector:
  `ORGA-MATH_GAME_FINAL_UI-001`.
- UI spec validation:
  `python ai/scripts/validate_ui_spec.py ai/ui-tasks/MATH_GAME_FINAL_UI/UI-MATH_GAME_FINAL_UI-004/ui_spec.yaml`
  passed.
- Task schema validation:
  `python ai/scripts/validate_task_schema.py ai/tasks/math-game-final-ui`
  passed for 6 files.
- UI validation tool tests:
  `python -m unittest ai.tests.test_ui_validation_tools`
  ran 3 tests and passed.
- Unity validation:
  `C:\Program Files\Git\bin\bash.exe ai/scripts/validate_unity_task.sh . ai/tasks/math-game-final-ui/ORGA-MATH_GAME_FINAL_UI-001.yaml`
  passed using open-editor evidence.

Blocked or partial checks:

- `check_task_diff_scope.py` reports many out-of-scope files because the working
  tree already contained unrelated dirty changes before this planning pass.
- The default `bash` command resolves to the Windows WSL launcher and no WSL
  distribution is installed. Git Bash was used successfully instead.

## Risks To Watch

- The current dynamic UI may need careful cleanup so repeated launches do not
  leak generated objects.
- If asset generation produces a beautiful but impractical reference, the UI
  implementer should favor mobile readability over decoration.
- Visual polish should not edit large scene files unless a later task explicitly
  expands scope.
- Existing unrelated dirty files in the repository should not be reverted or
  mixed into this task sequence.
