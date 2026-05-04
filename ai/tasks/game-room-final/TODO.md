# GameRoom final mini-games

- Group id: `GAME_ROOM_FINAL`
- Status: `in_progress`
- Progress: `6/10` tasks done
- Summary: Replace GameRoom placeholder-feeling mini-games with final-quality gameplay, polished mobile UI, scene wiring, automated tests, visual va...

## Tasks

- [x] 001 `ORGA-GAME_ROOM_FINAL-001` (done, critical) - Audit GameRoom placeholders and final-quality target
  - Identify every placeholder-feeling GameRoom surface and define the final task map for gameplay, UI, QA, and validation.
- [x] 002 `CODE-GAME_ROOM_FINAL-002` (done, critical) - Harden GameRoom shell, navigation, and shared mini-game UX
  - Remove placeholder shell behavior, make GameRoom menu and mini-game lifecycle deterministic, and add tests around launching, exiting, and...
- [x] 003 `CODE-GAME_ROOM_FINAL-003` (done, high) - Finalize Memory and Math mini-games
  - Turn Memory and Math from solid-color prototype interactions into polished, readable, replayable mobile mini-games with deterministic tests.
- [x] 004 `CODE-GAME_ROOM_FINAL-004` (done, high) - Finalize Simon mini-game
  - Make Simon feel like a finished sequence-memory game with strong visual cues, clear input windows, and stable scoring.
- [x] 005 `CODE-GAME_ROOM_FINAL-005` (done, high) - Finalize Puzzle mini-game
  - Polish the 3x3 sliding puzzle with solvable generation, visual movement feedback, completion clarity, and reset-safe tests.
- [x] 006 `CODE-GAME_ROOM_FINAL-006` (done, high) - Finalize Guitar rhythm mini-game
  - Turn Guitar into a polished rhythm-lite game with reliable hit windows, feedback, miss handling, and mobile-safe object usage.
- [ ] 007 `UI-GAME_ROOM_FINAL-007` (in_progress, high) - Final GameRoom UI and visual validation pass
  - Replace default/procedural placeholder styling with polished mobile GameRoom menu and per-game visual states, then run UI screenshot review.
- [ ] 008 `QA-GAME_ROOM_FINAL-008` (planned, high) - GameRoom PlayMode and end-to-end QA
  - Add and run GameRoom PlayMode coverage for launching every game, completing representative flows, exiting, rewards, and scene navigation.
- [ ] 009 `PERF-GAME_ROOM_FINAL-009` (planned, medium_high) - GameRoom mobile performance and cleanup pass
  - Verify GameRoom mini-games stay lightweight on mobile and do not allocate or grow UI objects during normal repeated play.
- [ ] 010 `QA-GAME_ROOM_FINAL-010` (planned, high) - Final global QA and issue-to-task sweep for GameRoom
  - Run global QA with screenshots/review artifacts, convert any remaining GameRoom issues into tasks, and only mark the feature done when th...

## Update Rule

After changing a task status or adding a sub-task, run:

```bash
python ai/scripts/update_task_tracking.py
```
