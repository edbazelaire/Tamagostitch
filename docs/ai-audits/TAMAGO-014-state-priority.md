# TAMAGO-014 - State Priority Model

## Runtime Rule

`PetVisualStatePriority.Resolve(...)` is now the explicit source for idle-state priority.

Priority order:

1. Sleeping
2. Very dirty, cleanliness below `20`
3. Hungry, hunger below `20`
4. Tired, energy below `20`
5. Regular dirty, cleanliness below `30`
6. Sad, happiness below `20`
7. Happy, hunger/happiness/energy all above `60`
8. Neutral

## Interaction States

Temporary interaction animations remain owned by existing interaction code:

- `TamagotchiManager.TriggerAction(...)` keeps `Eating`, `Playing`, and other action states active for their action duration.
- `FluffPetting` still owns petting, food reaction, refusal, and bad-food animation clips.

This keeps the priority resolver focused on persistent idle needs while avoiding interruption of short feedback animations.

## Design Notes

- Very low cleanliness now wins over hunger and tiredness so the new smell/fly/dirt feedback is not hidden by another critical need.
- Regular dirt remains below hunger and tiredness to avoid overusing the dirty state.
- Hunger still prepares the wanted recipe whenever hunger is critical, even if very dirty is the visual winner.
- The rules are covered by EditMode tests so future state additions can be made intentionally.
