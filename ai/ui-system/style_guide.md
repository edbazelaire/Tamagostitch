# Tamagostitch UI/UX Style Guide

Use this guide for UI, animation, sprite integration and particle-system tasks.

## Visual direction

Tamagostitch should feel like a polished cozy mobile pet game: bright, cute, rounded, soft, child-friendly, and readable. Prefer saturated but soft colors, thick clean outlines, simple cartoon shading and generous spacing.

Avoid anything that feels like a placeholder: flat default Unity buttons, plain grey boxes, unstyled text, raw rectangles, misaligned icons, inconsistent sprite scales, or particle effects that look like default Unity examples.

## Design priorities

1. Readable on a phone first.
2. Cute and friendly before realistic.
3. Consistent with existing game art before novelty.
4. Clear hierarchy: the player should instantly know what matters.
5. Every visible element must look intentional.

## UI layout rules

- Design for portrait mobile unless the task explicitly says otherwise.
- Respect safe areas.
- Use large tap targets; default minimum is 88 px at 1080x1920 reference resolution.
- Bottom controls should be thumb-friendly.
- Keep major controls aligned to a spacing scale instead of hand-placed random values.
- Avoid dense UI. Use fewer, larger, more expressive components.

## Sprite rules

- Match outline thickness, perspective, palette and shading style.
- Avoid mixed resolutions or blurry imports.
- Imported UI sprites should use consistent pixels-per-unit/import settings for their usage.
- If a task requires generated assets, store prompt, seed/model/provider and source image path in the task artifact folder.

## Animation rules

- UI animation should be short and responsive.
- Button press feedback should be simple scale/settle, not slow motion.
- Pet/character idle animation should be subtle and looping.
- Animation must not fight readability.

## Particle/VFX rules

- Particles should support the interaction, not dominate the screen.
- Use cartoon particles: sparkles, soft puffs, cute bubbles, smell wisps, small hearts, etc.
- Keep emission moderate and stop effects automatically.
- Verify sorting order in screenshots.

## Final review principle

A UI/UX task is not done because it compiles. It is done only when the captured result looks intentional, coherent, mobile-friendly, and close enough to the selected visual target or style guide.
