# Implementation Notes

Record the selected visual direction, generated asset metadata, Unity component
decisions, screenshot paths, visual critic notes, and repair iterations here.

Initial implementation bias:

- Preserve existing round generation, scoring, tap fallback, drag/drop behavior,
  and completion award logic.
- Build a stronger hierarchy: top bar, central equation board, missing-number
  socket, bottom answer tile shelf, and animated feedback badge.
- Keep all generated runtime objects tracked and destroyed on `ExitPlay`.
- Add tests for final Calcul chrome and repeated launch cleanup.

## CODE-MATH_GAME_FINAL_UI-003 notes

- Runtime Calcul UI now creates `EquationInnerBoard` under `MathEquationBoard`.
- Answer tiles use 124 px preferred dimensions for thumb-friendly tap targets.
- Drop socket is set to 112 px immediately and after layout positioning.
- A persistent `MathFeedbackBadge` sits behind feedback text.
- Screenshot captured:
  `artifacts/ui-runs/CODE-MATH_GAME_FINAL_UI-003/screenshots/math_redesign_question_v3.png`.
- Unity MCP `GameRoomControllerLifecycleTests` class run still reports unrelated
  failures in Guitar/Puzzle/global lifecycle tests, but the Calcul lifecycle
  test is no longer among the failing results.

## UI-MATH_GAME_FINAL_UI-004 screenshots

- `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/intro_or_first_question.png`
- `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/dragging_answer_tile.png`
- `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/correct_feedback.png`
- `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/wrong_feedback_with_correct_answer_highlight.png`
- `artifacts/ui-runs/UI-MATH_GAME_FINAL_UI-004/screenshots/completion_feedback.png`

`run_ui_review.sh` was run with reviewer CLI `none`, producing
`STATUS: NEEDS_HUMAN_REVIEW`. The current screenshot set is enough to inspect
the direction, but final PASS still needs a vision-capable review or explicit
human approval.
