# TAMAGO-012 - Dirty State Assets

## Delivered Assets

- `Assets/Art/Effects/Cleanliness/Dirt_Light.png`
- `Assets/Art/Effects/Cleanliness/Dirt_Heavy.png`
- `Assets/Art/Effects/Cleanliness/Smell_Puffs.png`
- `Assets/Art/Effects/Cleanliness/Fly_Spritesheet.png`
- `Assets/Art/Effects/Cleanliness/Stains_Small.png`

## Import Settings

- Texture type: Sprite 2D.
- Alpha transparency enabled.
- Mipmaps disabled.
- Pixels per unit: 100.
- Fly spritesheet imported as four 64x64 frames: `Fly_0` through `Fly_3`.

## Source And License

These are original placeholder production assets generated locally for Tamago Stitch during task `TAMAGO-012`.

No third-party source files, brand assets, or external downloads were used. They can be edited, replaced, or redistributed as part of this project.

## Art Direction Notes

- Cartoon 2D style.
- Rounded silhouettes.
- Soft saturated colors.
- Child-friendly, non-realistic dirt/odor/fly readability.
- Kept as separate assets so the visual effects controller can activate each layer independently.

## Next Integration Notes

`TAMAGO-013` should assign these assets to effect GameObjects or prefabs, then connect them to `PetVisualEffectsController`.

Suggested mapping:

- `Dirt_Light.png`: light cleanliness feedback.
- `Dirt_Heavy.png`: strong dirt feedback.
- `Smell_Puffs.png`: smell effect sprite or particle texture.
- `Fly_Spritesheet.png`: very-low-cleanliness fly loop.
- `Stains_Small.png`: optional extra dirt details.
