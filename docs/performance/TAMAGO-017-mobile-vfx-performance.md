# TAMAGO-017 - Mobile VFX Performance Pass

## Scope

Reviewed the current dirty-state and interaction feedback stack for mobile safety:

- `DirtOverlay`
- `PetVisualEffectsController`
- `FlySwarmEffect`
- `PetInteractionFeedback`
- `Fluff.prefab` effect roots

## Current Maximums

- Dirt spots: `DirtOverlay.GenerateSpots(dirtLevel)` targets about `dirtLevel / 5`, so normal dirty-state use tops out around 20 spots.
- Smell effect: one inactive/active `SpriteRenderer` root, no particle system and no repeated instantiation.
- Flies: one inactive/active root with 3 `SpriteRenderer` children and 4 animation frames.
- Interaction feedback: capped by `PetInteractionFeedback.maxTransientEffects`, currently 24 temporary particles.
- Fly animation: no physics, no allocations per frame, no spawned objects in `Update()`.

## Cleanup And Disable Rules

- `PetVisualEffectsController` deactivates smell and flies when cleanliness returns to clean/light-dirty thresholds.
- `PetInteractionFeedback` destroys transient objects when capped, completed, disabled, or cleared.
- `FlySwarmEffect` only moves existing child renderers.
- The QA tests cover clean recovery and rapid transitions without duplicate effect roots.

## Mobile Risk Assessment

Risk is low for the current effect set.

The only moderate-cost layer is transparent overdraw from dirt spots plus smell/fly sprites. The current counts are small enough for a 2D mobile Tamagotchi-style screen, but avoid increasing dirt spot counts or adding full-screen translucent effects without profiling.

## Recommendations

- Keep fly count at 3 unless a device profile proves there is room for more.
- Keep interaction feedback cap at 24 or lower.
- If future smell becomes a ParticleSystem, cap max particles below 16 and stop with clear on disable.
- Avoid spawning/destroying flies each state change; keep the current active/inactive root pattern.
- In a later device pass, profile a worst case: very dirty + active feedback taps + bath transition.
