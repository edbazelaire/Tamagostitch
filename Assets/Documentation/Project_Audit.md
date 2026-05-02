# Tamagostitch Project Audit

## Current Playable Loops

- Main care loop: hunger, happiness, energy, cleanliness, sleep, save/load, offline decay.
- Interaction loop: petting zones on Fluff, hearts, speech bubbles, refusal after bad food.
- Kitchen loop: select ingredients, stir, reveal food, decorate, give to Fluff, resolve good/bad reactions.
- Shower loop: shower, soap, shower, towel, clean Fluff, return to main scene.
- Mini-games: MainScene sends the player to `GameRoom`, where Memory and Calcul run as dedicated flows and reward Fluff based on score.

## Cleanup Completed

- `Assets/Epic Toon FX` and empty `Assets/Todo.md` were moved to `_ProjectArchive/2026-05-02-cleanup`.
- Removed the unused `BathMiniGame` GameObject from `MainScene`.
- Removed obsolete `QuitButton` and `SelectRecipeButton` handling from `KitchenController`.
- Trimmed unused recipe/decorations enum values.
- NuGet/MCP plugin DLLs have `Any` disabled in their import settings, so they stay available for editor tooling where configured without entering player builds.
- Added `Assets/Scenes/GameRoom.unity` as the dedicated mini-game room.

## Remaining Manual QA

- Start in `MainScene`, wait for stats to move, sleep/wake, quit/reopen, confirm save/offline behavior.
- Cook one exact recipe, one imperfect recipe, one sweet+salty mix, and each bad ingredient reaction.
- Finish the shower sequence in the intended order and confirm cleanliness reaches 100.
- From MainScene, tap Play, confirm `GameRoom` opens, then complete Memory and Calcul with different scores and confirm reward size visibly changes.
- Build the target platform and confirm no `Epic Toon FX` or MCP/NuGet runtime DLLs are included.
