# Templates: Sprites and Animation

## 1) Brief Template

```text
Task: [single sprite | animation sequence | spritesheet]
Subject: [character/object/icon]
Action/State: [idle/happy/sad/sleep/eat/etc.]
Style: cute cartoony mobile
Camera: [full body/bust/icon/close]
Background: transparent
Canvas: [e.g. 512x512]
Frame size: [e.g. 256x256]
Frame count: [e.g. 8]
FPS: [e.g. 8]
Loop: [yes/no]
Palette constraints: [optional]
Notes: [project-specific details]
```

## 2) Image Generation Prompt Template

Use this when generating a single sprite:

```text
Create a 2D game sprite for a mobile tamagotchi-style game.
Subject: [subject].
State/action: [state].
Style: cute cartoony, clean silhouette, readable at small size.
Framing: [camera].
Color: cohesive palette, soft contrast.
Background: transparent.
Output: one production-ready sprite centered in canvas [size].
```

Use this when generating an animation frame set:

```text
Create a coherent 2D sprite animation frame sequence for Unity.
Subject: [subject].
Animation: [action], [frame_count] frames, loop [yes/no].
Style: cute cartoony mobile game, consistent model proportions across frames.
Each frame must preserve character readability and smooth motion arc.
Background: transparent.
Output: frames suitable for spritesheet assembly with frame size [frame_size].
```

## 3) Asset Delivery Template

```text
Asset Summary
- Purpose: [...]
- Style: cute cartoony mobile
- Scope: [single sprite / N-frame animation]

Files
- [file_1.png]
- [file_2.png]
- ...

Animation Spec
- Clip: [clip_name]
- FPS: [fps]
- Loop: [true/false]
- Frame order:
  - [frame_00]
  - [frame_01]
  - [...]

Unity Import Settings
- Texture Type: Sprite (2D and UI)
- Sprite Mode: [Single/Multiple]
- Pixels Per Unit: [value]
- Filter Mode: [Bilinear/Point]
- Compression: [None/Low/Normal]
- Mip Maps: Off
- Slicing: [Grid by cell size / Manual]
- Pivot: [Bottom Center / Custom]

QA Notes
- Readability on small screen: [pass/fail + note]
- Loop smoothness: [pass/fail + note]
- Naming consistency: [pass/fail + note]
- Performance note: [texture/frame budget comment]
```

## 4) Unity Animator Setup Template

```text
Animator Setup
1. Create clip: [clip_name]
2. Add frames in order: [f00..fNN]
3. Set sample rate: [fps]
4. Enable Loop Time: [true/false]
5. Add state in Animator: [state_name]
6. Add transition conditions:
   - [condition_1]
   - [condition_2]
7. Test in play mode with target sprite scale
```

## 5) Revision Template

```text
Revision Request
- Keep: [what to preserve]
- Change: [what to modify]
- Priority: [silhouette | expression | timing | color | polish]
- Constraints: [no size change / no palette change / etc.]
- Expected output: [updated frames, same naming]
```
