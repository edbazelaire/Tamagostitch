# TAMAGO-010 - Pet State Systems Audit

## Scope

This audit maps the current pet stats, cleanliness, animation, and visual feedback systems so the next agents can add low-cleanliness effects without another broad search pass.

No gameplay, scene, prefab, script, package, or project setting behavior was changed for this task.

## Current Stat And State System

- Main runtime owner: `Assets/Scripts/Core/TamagotchiManager.cs`.
- Scene owner: `Assets/Scenes/MainScene.unity` contains a `GameManager` object with `TamagoStitch.TamagotchiManager`.
- Persistent save owner: `Assets/Scripts/Core/SaveManager.cs`.

Important values:

- `cleanliness` is serialized on `TamagotchiManager`, default `80`.
- `cleanlinessDecayRate` is serialized, default `0.5` per second.
- `playDirtCost` and `miniGameDirtCost` are serialized, default `10`.
- `SaveData` stores `cleanliness`, so dirty state survives saves and offline decay/load flows.

Important events:

- `OnStatsChanged(float hunger, float happiness, float energy, float cleanliness)`.
- `OnStateChanged(StitchState state)`.

Current `StitchState` values:

- `Neutral`
- `Happy`
- `Hungry`
- `Sad`
- `Sleepy`
- `Sleeping`
- `Eating`
- `Playing`
- `Dirty`
- `Angry`

Current priority in `RefreshState()`:

1. `Sleeping`
2. `Hungry` when hunger is below `20`
3. `Sleepy` when energy is below `20`
4. `Dirty` when cleanliness is below `30`
5. `Sad` when happiness is below `20`
6. `Happy` when hunger, happiness, and energy are all above `60`
7. `Neutral`

Observations:

- There is already a single dirty threshold at cleanliness `< 30`.
- There is no current progressive cleanliness state such as light, low, or very low.
- `Update()` calls `RefreshState()` and then `OnStatsChanged`, so passive decay updates both state and stats.
- `AddCleanliness()` and `SetCleanliness()` only invoke `OnStatsChanged`; they do not immediately call `RefreshState()`. This is acceptable during normal runtime because `Update()` catches up, but the next task should consider an explicit state refresh when cleaning completes or when setting cleanliness in tests/tools.

## Existing Cleanliness Visuals

Main component: `Assets/Scripts/UI/DirtOverlay.cs`.

Prefab location:

- `Assets/Art/Sprites/Characters/Fluff.prefab`
- Child object: `DirtOverlay`
- Component: `TamagoStitch.DirtOverlay`

Current behavior:

- Polls `TamagotchiManager.Instance.Cleanliness` every `0.5` second.
- Converts cleanliness to `dirtLevel = 100 - cleanliness`.
- Refreshes spots when dirt level changes by at least `refreshThreshold`, currently `3`.
- Clears all dirt when `dirtLevel < 5`.
- Generates approximately `dirtLevel / 5` dirt spots, up to about 20 spots.
- Uses `SpriteMaskInteraction.VisibleInsideMask` for dirt spots, so spots stay inside the animated body silhouette.
- Syncs its `SpriteMask` sprite in `LateUpdate()` with the body sprite used by animation.
- Has fallback generated soft-circle sprites when no sprites are assigned.

Bath mode API already available:

- `FreezeForBath()`
- `UnfreezeAfterBath()`
- `GenerateSpots(float dirtLevel)`
- `ClearAllSpots()`
- `RemoveRandomSpot()`
- `ScrubArea(...)`
- `SpawnFoamAt(...)`
- `ClearAllBubbles()`
- `SpawnWaterDrop()`
- `SpawnStar()`

Prefab constraints:

- `Fluff.prefab` has `bubbleSprites: []` and `dirtSprites: []`, so it currently relies on fallback generated circles.
- Existing imported shower sprites exist at `Assets/Art/Icons/Shower/Bulles.png` and `Assets/Art/Icons/Shower/Dirt.png`, but they are not assigned on the prefab.
- `DirtOverlay` already creates and destroys GameObjects dynamically for spots, bubbles, stars, and drops. New persistent smell/fly effects should be separate active/inactive children or pooled objects, not extra repeated spawn loops inside `Update()`.

## Bath Scene Integration

Main component: `Assets/Scripts/Minigames/BathMiniGame.cs`.

Scene location:

- `Assets/Scenes/ShowerScene.unity`
- Object: `BathMiniGame`

Current behavior:

- The serialized `dirtOverlay` reference in `ShowerScene` is empty, but `BathMiniGame.Start()` finds `DirtOverlay` at runtime.
- Bath flow calls `FreezeForBath()`, generates spots from current cleanliness, removes spots/bubbles during phases, and sets cleanliness to `100` on completion/exit.
- Rinse/soap/dry phases call `AddCleanliness()` progressively.
- Dry completion plays `Happy_01` directly on the Animator.

Integration note:

- Future low-cleanliness effects must not interfere with bath mode. If smell/fly effects are attached to Fluff, they should be disabled during the shower scene once cleaning progresses or when `SetCleanliness(100)` is called.

## Existing Animation System

Main visual bridge: `Assets/Scripts/UI/StitchVisual.cs`.

Prefab location:

- `Assets/Art/Sprites/Characters/Fluff.prefab`
- Component: `TamagoStitch.StitchVisual`
- Animator reference assigned.
- `SleepZzz` reference assigned.

Current behavior:

- Subscribes to `TamagotchiManager.OnStateChanged`.
- Applies color feedback for all major states.
- Has optional sprite slots, but most state visuals fall back to colors.
- Handles Animator only for `Sleeping`: plays `Sleeping`, then triggers `cancel` when leaving sleep.
- Starts/stops `SleepZzz` only when `Sleeping`.
- Applies a scale punch for action states such as eating, playing, happy, and angry.

Animator assets:

- Controller: `Assets/Art/Sprites/Characters/Animations/FluffController.controller`
- Clips found:
  - `Idle.anim`
  - `Happy_01.anim`
  - `Happy_02.anim`
  - `Sleeping.anim`
  - `Petting_Head.anim`
  - `Petting_Body.anim`
  - `Petting_Cheek_L.anim`
  - `Petting_Cheek_R.anim`
  - `Angry_01.anim`
  - `Enervée.anim`
  - `BadFood_Spit.anim`
  - `Refuse_Caress.anim`

Controller observations:

- The controller has one known parameter: trigger `cancel`.
- Most animation changes are driven by scripts calling `animator.Play(...)`.
- `Sleeping` has a `cancel` transition back to idle.
- There are no dedicated `IdleDirty`, `IdleHungry`, `IdleTired`, or `IdleSad` clips yet.

Interaction feedback component:

- `Assets/Scripts/UI/FluffPetting.cs` also controls the same Animator.
- It plays `Petting_01`, cheek/body petting clips, `Happy_01`, `Happy_02`, `Angry_01`, `Enervée`, `BadFood_Spit`, `Refuse_Caress`, and `Idle` directly.
- It creates temporary speech bubbles, food hearts, soap-bubble reaction particles, and spit particles.

Animation risk:

- Any future state animation controller must coordinate with `FluffPetting` temporary feedback. Otherwise idle-state animations may override petting/food reaction clips, or temporary reactions may leave the visual state stale afterward.

## Existing VFX Patterns

Useful pattern:

- `Assets/Scripts/UI/SleepZzz.cs` is a compact particle component with explicit `StartZzz()` and `StopZzz()` methods.
- It disables the GameObject and clears particles on stop.
- It caps particles at `12`.

Existing particle prefabs:

- `Assets/Art/Particles/Zzz.prefab`
- `Assets/Art/Particles/ShowerWater.prefab`
- `Assets/Art/Particles/WaterDrippingHeavy2D.prefab`
- `Assets/Art/Particles/WaterFallSoft2D.prefab`

Missing for the requested dirty-state work:

- No smell/odor particle prefab was found.
- No fly sprite, fly spritesheet, or fly prefab was found.
- No assigned strong/light dirt overlay sprites are currently on `Fluff.prefab`.

## Recommended Integration Strategy

Add one central component on `Fluff.prefab`, probably named `PetVisualEffectsController` or `CharacterVisualStateController`.

Recommended responsibilities:

- Subscribe to `TamagotchiManager.OnStatsChanged`.
- Optionally subscribe to `TamagotchiManager.OnStateChanged` for high-level state context.
- Convert cleanliness to progressive visual tiers:
  - `Clean`: cleanliness `>= 70`
  - `LightDirty`: cleanliness `>= 40` and `< 70`
  - `Dirty`: cleanliness `>= 20` and `< 40`
  - `VeryDirty`: cleanliness `< 20`
- Drive existing `DirtOverlay.GenerateSpots(100 - cleanliness)` only when an immediate refresh is needed. Let `DirtOverlay` keep its own polling for routine updates unless central ownership is introduced intentionally.
- Toggle smell particles for `Dirty` and `VeryDirty`.
- Toggle flies only for `VeryDirty`.
- Provide explicit methods:
  - `SetDirtLevel(float dirtLevel)`
  - `SetSmellEffectActive(bool active)`
  - `SetFliesActive(bool active)`
  - `RefreshVisualState()`
- Use assigned child objects/prefabs and activate/deactivate them. Avoid creating new effect GameObjects every stats event.

Recommended code boundaries:

- Keep `TamagotchiManager` responsible for gameplay stats and high-level `StitchState`.
- Keep `DirtOverlay` responsible for body-masked spot generation and bath-specific spot manipulation.
- Put smell/fly orchestration in the new visual controller.
- Use `SleepZzz` as the style reference for a smell particle component: explicit start/stop, `StopEmittingAndClear`, low max particle count, `playOnAwake = false`.

Recommended state priority update:

- Define whether `VeryDirty` should visually outrank hungry/energy/happiness. The current gameplay `Dirty` state is below hungry and sleepy but above sad.
- If the desired game-design priority is "very dirty is critical," add a separate cleanliness tier or priority decision rather than only relying on `StitchState.Dirty`.
- If keeping current gameplay priorities, smell/fly effects can still react directly to cleanliness through `OnStatsChanged`, independent from `CurrentState`.

## Assets Needed Next

Priority assets:

- Light dirt spot sprite variant with transparent background.
- Strong dirt spot sprite variant with transparent background.
- Green cartoon odor particle sprite or material.
- Fly sprite or small spritesheet.
- Optional fly path prefab or simple controller child around Fluff.

Suggested import locations:

- `Assets/Art/Effects/Cleanliness/`
- `Assets/Art/Particles/Smell.prefab`
- `Assets/Art/Effects/Cleanliness/FlyLoop.prefab`

## QA Checklist For Future Implementation

- Cleanliness normal: no smell, no flies, minimal/no dirt spots.
- Cleanliness light-low: light spots only.
- Cleanliness low: visible spots plus smell.
- Cleanliness very low: strong spots, smell, and flies.
- Cleaning through `BathMiniGame`: effects reduce and disappear correctly.
- Direct `SetCleanliness(100)`: effects disappear promptly.
- Rapid cleanliness changes: no duplicated fly objects, no endless particle emission, no orphaned spawned objects.
- Petting or food reaction animation while dirty: temporary animation plays, then dirty visual feedback returns without fighting the Animator.
- Scene changes between Main, Shower, Kitchen, and GameRoom do not leave effects active on missing/destroyed objects.

## Technical Risks

- `AddCleanliness()` and `SetCleanliness()` do not refresh `CurrentState` immediately. Future implementation should either call a refresh method after cleanliness changes or make visual effects react directly to `OnStatsChanged`.
- `DirtOverlay` already polls cleanliness and spawns/destroys objects. A second controller should not duplicate dirt spawning logic unless `DirtOverlay` is refactored into a passive API.
- `FluffPetting` and `StitchVisual` both control the same Animator. New state animations need a guard for temporary feedback, or a single visual-state owner.
- `BathMiniGame` finds `DirtOverlay` at runtime because the serialized reference is empty in `ShowerScene`. This currently works, but future prefab restructuring could break it.
- Missing assets are the biggest blocker for a polished dirty-state result: smell and fly effects do not exist yet.
- Mobile performance should cap particle counts and avoid transparent overdraw stacks around Fluff.

## Recommended Next Tasks

1. `TAMAGO-011`: implement `PetVisualEffectsController` with progressive cleanliness tiers and inspector references, using placeholder smell/fly children if assets are not final.
2. `TAMAGO-012`: create/import cleanliness VFX assets: light/strong dirt sprites, green odor particles, fly loop.
3. `TAMAGO-013`: connect low-cleanliness visual feedback and bath cleanup behavior.
4. `TAMAGO-014`: define the animation priority layer and prevent idle-state animation from interrupting petting/food reactions.

## Validation Plan

- Run the baseline Unity validation script.
- Confirm EditMode tests still pass.
- Confirm PlayMode validation still produces a result artifact even if no PlayMode tests exist yet.
