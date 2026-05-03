# TAMAGO-015 - Interaction Feedback Pass

## Current Interaction List

- Petting Fluff on head, cheeks, and body.
- Finishing a petting session.
- Good food reaction.
- Wanted recipe reaction.
- Bad food reaction.
- Refused petting after a bad meal.
- Bath cleaning phases.
- Game-room minigames.

## Implemented Reusable API

`PetInteractionFeedback` now provides:

- `PlayPositiveFeedback()`
- `PlayNegativeFeedback()`
- `PlayStatIncreaseFeedback(PetFeedbackStat stat)`
- `PlayStatDecreaseFeedback(PetFeedbackStat stat)`
- `ClearTransientEffects()`

The component uses short scale/position feedback and capped temporary particles. It does not require external assets and avoids unbounded effect creation through `maxTransientEffects`.

## Integrated Calls

`FluffPetting` now uses the reusable component for:

- positive feedback at the end of petting;
- stat-increase feedback for good food;
- stat-decrease feedback for bad food;
- negative feedback when petting is refused.

## Mobile Notes

- Particle count is capped.
- Particle lifetimes are short.
- Rendering uses small generated sprites on the existing `Character` sorting layer.
- Existing bespoke feedback remains in place; this component adds a reusable layer for future interactions.
