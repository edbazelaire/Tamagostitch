# GAME_ROOM_FINAL Placeholder Audit

Task: `ORGA-GAME_ROOM_FINAL-001`

## Current Read

The GameRoom is no longer an empty placeholder, but it still reads like a
prototype because most of the feature is built from procedural solid-color UI
at runtime. The current implementation is useful as a gameplay scaffold, not as
final presentation.

Relevant files inspected:

- `Assets/Scripts/Minigames/GameRoomController.cs`
- `Assets/Scripts/Minigames/MemoryMiniGame.cs`
- `Assets/Scripts/Minigames/MathMiniGame.cs`
- `Assets/Scripts/Minigames/SimonMiniGame.cs`
- `Assets/Scripts/Minigames/PuzzleMiniGame.cs`
- `Assets/Scripts/Minigames/GuitarMiniGame.cs`
- `Assets/Scenes/GameRoom.unity`
- `Assets/Tests/EditMode/*.cs`

The scene has a `GameRoomController`, but its serialized scene references are
empty (`canvas`, `background`, `gamesContainer`, all buttons, `fluffTarget`).
The controller currently survives by finding objects by name and constructing
all mini-game panels at runtime.

There are no GameRoom-specific automated tests in `Assets/Tests/EditMode`.

## Placeholder Risks By Area

### GameRoom Shell

- Runtime-generated panels and controls make the scene hard to inspect and
  visually tune in Unity.
- Completed games still coexist with `ComingSoonOverlay` code, which should not
  be part of the final path for Memory, Math, Simon, Puzzle, or Guitar.
- Empty serialized references create a fragile dependency on hierarchy names.
- There is no automated coverage for launch gating, wanted mini-game
  consumption, back navigation, or repeated launch/exit cleanup.
- Menu and in-game states have no screenshot evidence.

### Memory

- Uses generated color circles and solid card blocks, so it looks functional but
  not final.
- Pair check timing is coroutine-driven and needs tests to prove clicks cannot
  race during `_checking`.
- Completion reward and cleanup are not covered by tests.
- There is no final visual target for card backs, icons, match feedback, or
  completion feedback.

### Math

- Drag/drop exists, but the UI is built from plain answer rectangles and a
  simple drop zone.
- Needs a mobile-safe tap fallback or strong drag reliability validation.
- Difficulty and answer generation need deterministic tests.
- Correct/wrong feedback is text-only plus color, which may not be enough for a
  finished child-friendly mobile feature.

### Simon

- Core loop exists, but final polish is limited to pad color changes.
- Watch/input phases need stronger visual language and tests.
- Wrong input behavior advances rounds; this may be acceptable for a friendly
  game, but it needs explicit design confirmation in code/tests.
- No PlayMode evidence proves tapping state, score, and finish flow.

### Puzzle

- Sliding puzzle logic exists, but visuals are numbered blocks.
- The scramble is created through legal moves, so solvability is likely good,
  but it needs tests for not-starting-solved and legal move behavior.
- There is no movement animation or strong final success feedback.
- Tiles are created once and retained; repeated sessions need tests to prove no
  stale board state persists.

### Guitar

- Guitar is the most game-like placeholder, but notes are spawned and left as
  consumed objects until cleanup.
- There is no object cap or pooling/cleanup guard during long sessions.
- Hit/miss resolution and double-count prevention need deterministic tests.
- Visuals are colored lanes/rectangles without final art, rhythm feedback,
  or screenshot validation.

## Final-Quality Bar

The GameRoom is done only when:

- Every visible GameRoom surface looks intentional and coherent with
  Tamagostitch UI style.
- All five games are launchable and completable without placeholder or
  coming-soon messaging.
- Each game has clear input, success, failure/miss, completion, reward, and exit
  feedback.
- Repeated sessions do not leak generated UI objects, listeners, coroutines,
  notes, cards, answer objects, or stale board state.
- Mobile readability is validated at portrait phone scale.
- EditMode or PlayMode coverage exists for all practical logic.
- Unity validation evidence exists.
- UI screenshots and a UI review artifact exist for the menu and each game.
- Global QA either passes cleanly or creates follow-up tasks for remaining
  GameRoom issues.

## Task Map

1. `ORGA-GAME_ROOM_FINAL-001` audits the current placeholder state and creates
   the final task map.
2. `CODE-GAME_ROOM_FINAL-002` hardens the GameRoom shell, navigation, launch
   gating, wanted-game behavior, and shared lifecycle cleanup.
3. `CODE-GAME_ROOM_FINAL-003` finalizes Memory and Math gameplay, feedback,
   scoring, and tests.
4. `CODE-GAME_ROOM_FINAL-004` finalizes Simon gameplay, phase feedback, scoring,
   and tests.
5. `CODE-GAME_ROOM_FINAL-005` finalizes Puzzle solvability, move feedback,
   completion, reset behavior, and tests.
6. `CODE-GAME_ROOM_FINAL-006` finalizes Guitar hit/miss logic, note cleanup,
   feedback, and tests.
7. `UI-GAME_ROOM_FINAL-007` performs the final visual/UI pass with a UI spec,
   screenshots, and UI critic review.
8. `QA-GAME_ROOM_FINAL-008` adds end-to-end GameRoom QA and PlayMode/open-editor
   coverage.
9. `PERF-GAME_ROOM_FINAL-009` checks mobile performance and cleanup growth.
10. `QA-GAME_ROOM_FINAL-010` runs the final global QA and converts remaining
    findings into tasks.

## Immediate Next Task

Start `CODE-GAME_ROOM_FINAL-002`. It should preserve the existing gameplay work
while making the GameRoom shell deterministic and testable. Do not spend visual
polish time there beyond removing placeholder paths that block the lifecycle.

## Known Workflow Note

The local YAML fallback parser had to be fixed so `validation.commands` nested
lists are read correctly without PyYAML. This was necessary before the
GameRoom tasks could be validated by the orchestrator.
