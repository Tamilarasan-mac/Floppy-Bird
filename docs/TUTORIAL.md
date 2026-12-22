# Floppy Bird — Complete Step-by-Step Tutorial & Reference

> **Who this is for:** someone who has never built a Unity game before. Every step explains *what* to do, *why* it works, and *how to check* that it worked. You do not need to memorise anything — the project in this repository is the finished result, and every single number in it is written down here.

> **How to use this document**
> - **Part A — Build it step by step (18 steps):** rebuild the whole game from an empty Unity project. Each step is small, testable and ends with a *Verify* check.
> - **Part B — Scene & prefab reference:** every GameObject and UI element in the finished project with its exact Inspector values (components, position, rotation, scale, Rigidbody, colliders, script variables, tags, layers).
> - **Part C — Script reference:** every variable, field, property and method in every C# script, explained in plain English.
> - **Part D — Common mistakes & fixes:** the errors beginners hit most often, what causes them, and how to fix them.
> - **Part E — Testing guide:** a full manual test plan, how to read the Console, and how to build and test a standalone player.

**Shortcuts if you just want to run the finished game:** see the [README](../README.md) — open `Assets/Scenes/Game.unity` and press **Play**, or run `Tools → Floppy Bird → Rebuild Everything` to regenerate the scene from code.

---

## Table of contents

- [What you are building](#what-you-are-building)
- [Prerequisites](#prerequisites)
- [Part A — Build the game step by step](#part-a--build-the-game-step-by-step)
  - [Step 1 — Create the Unity project & settings](#step-1--create-the-unity-project--settings)
  - [Step 2 — Create the folder layout](#step-2--create-the-folder-layout)
  - [Step 3 — Generate the art and audio](#step-3--generate-the-art-and-audio)
  - [Step 4 — Configure tags, layers and Physics 2D](#step-4--configure-tags-layers-and-physics-2d)
  - [Step 5 — Configure texture & audio import settings](#step-5--configure-texture--audio-import-settings)
  - [Step 6 — Create the materials (and the TMP outline material)](#step-6--create-the-materials-and-the-tmp-outline-material)
  - [Step 7 — Build the Bird animator](#step-7--build-the-bird-animator)
  - [Step 8 — Create the Bird prefab](#step-8--create-the-bird-prefab)
  - [Step 9 — Create the Pipe prefab](#step-9--create-the-pipe-prefab)
  - [Step 10 — Write the gameplay scripts](#step-10--write-the-gameplay-scripts)
  - [Step 11 — Write the support scripts](#step-11--write-the-support-scripts)
  - [Step 12 — Write UIManager](#step-12--write-uimanager)
  - [Step 13 — Write GameManager](#step-13--write-gamemanager)
  - [Step 14 — Build the scene: camera and background](#step-14--build-the-scene-camera-and-background)
  - [Step 15 — Add the gameplay objects](#step-15--add-the-gameplay-objects)
  - [Step 16 — Add the Managers and audio sources](#step-16--add-the-managers-and-audio-sources)
  - [Step 17 — Build the UI Canvas and panels](#step-17--build-the-ui-canvas-and-panels)
  - [Step 18 — Wire everything, set up the build, test and ship](#step-18--wire-everything-set-up-the-build-test-and-ship)
- [Part B — Complete GameObject reference](#part-b--complete-gameobject-reference)
- [Part C — Script-by-script reference](#part-c--script-by-script-reference)
- [Part D — Common mistakes & fixes](#part-d--common-mistakes--fixes)
- [Part E — Testing guide](#part-e--testing-guide)
- [Appendix — Cheat sheet](#appendix--cheat-sheet)

---

## What you are building

A complete one-button arcade game (a Flappy Bird clone) with:

- a bird that falls under gravity and flaps upward on **Space**, **left click** or **tap**;
- two-part pipe pairs spawning on a timer with random, always-reachable gaps;
- a score that goes up by 1 per pipe passed and a best score saved between sessions;
- a main menu, a 3-2-1-GO countdown, a HUD, a pause menu and a Game Over panel;
- juice: wing-flap animation, smooth nose-up / nose-down rotation, idle hover, score punch, card pop, "NEW BEST!" badge, camera shake, spark particle burst, and a scrolling parallax background (clouds, city, ground);
- synthesized sound effects and looping music with persistent sound/music toggles.

**Key design numbers** (memorise nothing — they are all in Part B):

| Thing | Value | Why |
| --- | --- | --- |
| Camera | Orthographic, size **5** | Shows 10 world units vertically: y from −5 to +5 |
| Screen shape | 9:16 portrait, 540×960 reference | At 9:16, 10 units tall → `10 × 9 / 16 = 5.625` units wide: x from −2.8125 to +2.8125 |
| Ground top edge | y = **−3.8** | Ground object at y = −4.45, sprite 1.30 tall → top at −4.45 + 0.65 = −3.8 |
| Bird start | (−1.2, 0.5) | Left third of the screen, slightly above centre |
| Canvas reference | 1080 × 1920, match 0.5 | UI authored at 2× the 540×960 window |
| Bird flap speed | 6.2 units/s | Snappy upward kick |
| Bird gravity | 3 × 9.81 ≈ 29.4 units/s² | Falls noticeably faster than it rises |
| Pipe gap | 2.65 units | Bird is 0.72 tall / 0.44 collider → comfortable but tense |
| Pipe speed / spawn interval | 2.6 u/s / 1.35 s | Pipes are ~3.5 units apart, about 0.88 bird-widths of space per gap |

---

## Prerequisites

- **Unity 6** (this project was made with **6000.7.1f1**). Unity 6.x works; older versions do not have some APIs used here.
- Basic familiarity with the Unity Editor windows (Hierarchy, Inspector, Project, Console). No prior C# required to follow Part A, but Part C assumes you have read a little C#.
- **Python 3** with `pillow` and `numpy` — only if you want to regenerate the art/audio (`pip install pillow numpy`). The generated files are already committed, so this is optional.
- The finished project in this folder is your **reference answer**. When in doubt, compare your object with Part B or with `Assets/Editor/FloppyBirdProjectBuilder.cs`, which contains the exact same values as code.

> **The fast lane:** this repository also contains an editor script, `Assets/Editor/FloppyBirdProjectBuilder.cs`, that builds the prefabs, scene and UI from code (`Tools → Floppy Bird → Rebuild Everything`). You can use it as an answer key at any time — but try the manual steps first, because doing them by hand is how you learn.

---

# Part A — Build the game step by step

Each step has the same shape:

1. **Goal** — what you are about to create.
2. **Do this** — exact clicks and values.
3. **Why** — the idea behind it.
4. **Verify** — how to see that it worked before moving on.

> **Before you begin:** in Unity, work in the **Scene view** for layout and press **Play** in the Game view to test. If something looks wrong in the Game view, first check the aspect ratio: set the Game view to **Portrait 9:16** (e.g. 540×960) using the aspect dropdown at the top-left of the Game view.

---

## Step 1 — Create the Unity project & settings

### Goal
A fresh Unity 6 project with the 2D URP renderer, the new Input System, TextMeshPro resources and the right player settings.

### Do this

1. Open **Unity Hub → New project**. Choose the **Universal 2D** template (it sets up URP with the 2D Renderer) and Unity **6000.7.1f1**. Name it `Floppy Bird`.
2. Open **Window → Package Manager**. Make sure these packages are installed:
   - **Input System** (`com.unity.inputsystem`) — if Unity asks *"Do you want to enable the new input backends?"* click **Yes**; the Editor restarts.
   - **TextMeshPro** (part of `com.unity.ugui` in Unity 6).
   - Optional: **Pipeline** (`com.unity.pipeline`) 1.2.0 — only used for command-line automation during development. The game does not need it at runtime. See the README for how to remove it.
3. Import **TMP Essential Resources**: **Window → TextMeshPro → Import TMP Essential Resources**. This creates `Assets/TextMesh Pro/` including the `LiberationSans SDF` font.
4. Open **Edit → Project Settings → Player**. Expand **Other Settings** and set:
   - **Color Space:** Linear (URP default)
   - **UI Toolkit / Active Input Handling:** Input System Package (New). (Found under *Other Settings → Active Input Handling*; the value in `ProjectSettings.asset` is `activeInputHandler: 1`.)
   - Under **Resolution and Presentation:** Fullscreen Mode **Windowed**, Default Screen Width **540**, Default Screen Height **960**, Resizable Window **on**.
   - Under **Resolution and Presentation → Allowed Orientations for Auto Rotation:** only **Portrait** (for mobile).
   - Under **Player → Resolution and Presentation**, **Run In Background** **on** (so the game keeps running when its window loses focus).
   - **Product Name:** `Floppy Bird`, **Company Name:** `FloppyBird`.
5. Create the folder tree shown in Step 2.

> The finished project has `activeInputHandler: 1` (Input System only), which means the old `UnityEngine.Input` / `Input.GetAxis` API is **not** available. Every script here uses `UnityEngine.InputSystem` (`Keyboard.current`, `Mouse.current`, `Touchscreen.current`) instead.

### Why
- **URP 2D Renderer** is the modern 2D lighting/blit pipeline in Unity 6. It is needed for the `Universal Render Pipeline/2D/Sprite-Unlit-Default` shader to render.
- **New Input System** reads Space, mouse clicks and touches with a polling API that works identically on desktop and mobile, and it provides `InputSystemUIInputModule` for UI clicks.
- **TMP Essential Resources** contains the font and the outline material used by the title, score and countdown text.
- **Windowed 540×960** makes the game launch as a phone-shaped portrait window on desktop.

### Verify
- The Console window shows no red errors.
- `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` exists in the Project window.

---

## Step 2 — Create the folder layout

### Goal
A clean, organised project. Every asset has one obvious home.

### Do this
In the **Project** window, right-click `Assets` → **Create → Folder**, and create:

```
Assets/
├── Animations/     ← animation clips + animator controller
├── Audio/          ← generated .wav files
├── Editor/         ← editor-only scripts (FloppyBirdProjectBuilder.cs)
├── Materials/      ← SpriteUnlit.mat, ParticleSpark.mat
├── Prefabs/        ← Bird.prefab, Pipe.prefab
├── Resources/      ← reserved for runtime-loaded assets (empty in this project)
├── Scenes/         ← Game.unity
├── Scripts/        ← the 11 runtime C# scripts
├── Sprites/
│   ├── Background/
│   ├── Bird/
│   ├── FX/
│   └── Pipes/
└── UI/
    └── Materials/  ← TMP_Outline.mat
```

### Why
- Scripts and assets live in separate folders so that reimporting art never touches code.
- `Assets/Scripts` compiles into `Assembly-CSharp`; `Assets/Editor` compiles into `Assembly-CSharp-Editor`, which can use UnityEditor APIs and is **excluded from player builds**.
- All runtime scripts use the namespace `FloppyBird` so that two classes with generic names (like `Bird` or `Pipe`) never clash with other packages.

### Verify
The folders appear in the Project window and there are no compile errors in the Console.

---

## Step 3 — Generate the art and audio

### Goal
Every sprite, icon and sound used by the game.

### Do this
The repository ships a generator for each asset type. From the project root run:

```bash
pip install pillow numpy        # one-time, only these two libraries
python3 Tools/generate_sprites.py
python3 Tools/generate_audio.py
```

Both scripts are deterministic (fixed random seeds), so running them again produces identical files. If you prefer not to run Python, just copy the generated files from the repository into the same paths.

**Sprites** (all imported at **100 pixels per unit** except `Pipes/`, which are **32 pixels per unit**):

| File | Pixels | World size | Purpose |
| --- | --- | --- | --- |
| `Sprites/Background/sky_gradient.png` | 16 × 512 | 0.16 × 5.12 | Vertical sky gradient (blue → pale) stretched by scale `(200, 2.2)` to cover the screen |
| `Sprites/Background/clouds.png` | 1536 × 320 | 15.36 × 3.20 | Seamless band of clouds (two copies scroll side by side) |
| `Sprites/Background/city.png` | 1536 × 240 | 15.36 × 2.40 | Seamless city skyline (two copies, scaled `(1, 1.35)`) |
| `Sprites/Background/ground.png` | 1536 × 130 | 15.36 × 1.30 | Seamless grass/dirt strip (two copies) |
| `Sprites/Bird/bird_up.png` | 96 × 72 | 0.96 × 0.72 | Wing up (start of flap) |
| `Sprites/Bird/bird_mid.png` | 96 × 72 | 0.96 × 0.72 | Wings level (glide pose) |
| `Sprites/Bird/bird_down.png` | 96 × 72 | 0.96 × 0.72 | Wing down (end of flap) |
| `Sprites/FX/particle_spark.png` | 32 × 32 | 0.32 × 0.32 | Soft glowing dot for the hit particles |
| `Sprites/Pipes/pipe_body.png` | 32 × 32 | 1.0 × 1.0 (at 32 PPU) | Seamless tile for pipe shafts |
| `Sprites/Pipes/pipe_cap.png` | 48 × 20 | 1.5 × 0.625 (at 32 PPU) | Pipe opening lip |
| `UI/ui_round.png` | 128 × 128 | UI pixels | 9-sliced rounded rectangle (border 40 px) for pills, buttons, cards |
| `UI/ui_circle.png` | 128 × 128 | UI pixels | Circle for the pause button |
| `UI/icon_pause.png` | 64 × 64 | UI pixels | Two pause bars |
| `UI/icon_sound_on.png` / `icon_sound_off.png` | 64 × 64 | UI pixels | Speaker with / without waves |
| `UI/icon_music_on.png` / `icon_music_off.png` | 64 × 64 | UI pixels | Music note with / without wave |

**Audio** (all mono 44.1 kHz 16-bit WAV):

| File | Used for |
| --- | --- |
| `Audio/wing.wav` | Flap whoosh |
| `Audio/point.wav` | Score "ding" (also the confirmation sound when sound is switched back on) |
| `Audio/hit.wav` | Crash crunch |
| `Audio/gameover.wav` | Descending "sad trombone" jingle |
| `Audio/countdown.wav` | Tick for "3", "2", "1" |
| `Audio/go.wav` | Happy chime for "GO!" |
| `Audio/music.wav` | Looping background tune (seamless loop: the end flows into the start) |

### Why
- A *sprite* is just an image with a **Pixels Per Unit (PPU)** setting. At 100 PPU, a 1536-pixel-wide image becomes 15.36 world units wide — wider than the 5.625-unit visible camera, so a single copy more than covers the screen; two copies make wrapping seamless.
- The pipe art uses **32 PPU** so the 32×32 body tile is exactly 1×1 world unit, which makes gap arithmetic trivial (`gapSize` in units).
- The needle-like pause area, buttons and sprites are all sized so the art never needs stretching: sprites are drawn at their real size, and the 9-sliced UI sprites are stretched by Unity's **Sliced** image mode without distorting the rounded corners.

### Verify
- All PNGs appear in `Assets/Sprites/**` and `Assets/UI/`.
- All WAVs appear in `Assets/Audio/`.
- Select `clouds.png` in the Project window; the Inspector preview shows a skyline of clouds that repeats cleanly at the left and right edges.

---

## Step 4 — Configure tags, layers and Physics 2D

### Goal
Names for the things collisions care about: `Pipe`, `Ground`, `Bird` and `ScoreZone`.

### Do this

1. **Edit → Project Settings → Tags and Layers**.
2. Under **Tags**, add (click **+**):
   - `Pipe`
   - `Ground`
   - `Bird`
   - `ScoreZone`
3. Under **Layers**, in the empty slots starting at index 8, type:
   - User Layer **8**: `Pipe`
   - User Layer **9**: `Ground`
   - User Layer **10**: `Bird`

   Layers 0–7 are built in (`Default`, `TransparentFX`, `Ignore Raycast`, `Water`, `UI`, …) — do not touch them.
4. Leave the **Physics 2D** settings at their defaults:
   - Gravity `(0, -9.81)`
   - Simulation Mode `Fixed Timestep` (0.02 s)
   - The layer collision matrix: leave every box ticked. (The bird has colliders only for pipes and the ground, so other pairs never matter.)

### Why
- **Tags** are small string labels. `Bird.OnCollisionEnter2D` checks `collision.collider.CompareTag("Pipe")` / `CompareTag("Ground")`, and `ScoreTrigger` checks `other.CompareTag("Bird")`. Without the tags, collisions still happen but the scripts ignore them!
- **Layers** put objects on named channels. This game uses them for clarity, sorting in the editor, and to make future changes easy (for example, you could untick Pipe↔Bird in the collision matrix to make the bird pass through pipes — layers let you do that without deleting colliders). Layers are **not** the same as *Sorting Layers*: sorting order decides what draws in front, layers decide what collides with what.
- `MainCamera` (a built-in tag) lets `Camera.main` find the camera from `PipeSpawner`.

### Verify
Open **Tags and Layers**: the four tags and three layers are listed. Select nothing; there should be no console errors.

---

## Step 5 — Configure texture & audio import settings

### Goal
Every image imports as a usable 2D sprite, and every sound imports as high-quality mono PCM.

### Do this

**Sprites.** Select all `.png` files under `Assets/Sprites/` and `Assets/UI/` (click the first, Shift-click the last per folder). In the Inspector set:

| Setting | Value | Notes |
| --- | --- | --- |
| Texture Type | **Sprite (2D and UI)** | Not "Default" — a Default texture cannot be assigned to a `SpriteRenderer` |
| Sprite Mode | Single | One image = one sprite |
| Pixels Per Unit | **100** (everything except Pipes) / **32** (only `Assets/Sprites/Pipes/*.png`) | World size = pixels ÷ PPU |
| Mesh Type | **Full Rect** | **Required** for Tiled and Sliced draw modes; "Tight" breaks the tiling |
| Pivot | Center | All sprites are centred |
| Wrap Mode | Clamp | |
| Filter Mode | Bilinear | Smooth scaling |
| Generate Mip Maps | **off** | Not needed in 2D, avoids blur |
| Alpha Is Transparency | **on** | Removes the dark halo at transparent edges |
| Non-Power of 2 | None | Keeps exact pixel dimensions |
| Compression | **None** | Sharp UI and crisp shapes at this small size |
| Max Size | 2048 | Big enough for 1536-px backgrounds at 2K |
| Sprite Border (only `UI/ui_round.png`) | **L 40, R 40, T 40, B 40** | Defines the 9-slice corners |

Click **Apply** (or **Apply** in the bottom bar for multi-selection).

> **Tip:** the Editor script's `ConfigureTextureImporters()` in `FloppyBirdProjectBuilder.cs` applies exactly these settings. Use it as a reference if you are unsure which checkbox lives in which foldout.

**Audio.** Select all `.wav` files in `Assets/Audio/`. In the Inspector:

| Setting | Value | Why |
| --- | --- | --- |
| Load Type | **Decompress On Load** | Small clips; no latency on first play |
| Compression Format | **PCM** | Uncompressed: loop points are sample-accurate (music has no gap) |
| Preload Audio Data | **on** | Loaded with the scene |
| Force To Mono | **on** | All our sounds are 2D, mono plays from every speaker the same |

### Why
- The **PPU** setting is the bridge between pixels and the physics world. Get it wrong and a pipe is 3× too thin or your bird is 100× too large.
- **Full Rect** meshes are mandatory for `SpriteDrawMode.Tiled` (pipes) and `Image.Type.Sliced` (UI panels). With Tight meshes the renderer only has the outline polygons and tiled/cut rendering behaves badly.
- **Clamp** on clouds/city/ground looks fine on the single sprite; seamlessness comes from the two-copy scrolling trick (Step 14), not from the wrap mode.
- **PCM + Decompress On Load** avoids MP3/Vorbis encoder padding, which otherwise adds a tiny silence at the end of `music.wav` and makes the loop hiccup every cycle.

### Verify
Select `pipe_body.png`: Pixels Per Unit shows **32** and Mesh Type shows **Full Rect**. Select `ui_round.png`: Sprite Border shows `L 40 R 40 T 40 B 40`. Select `music.wav`: shows Force To Mono checked and PCM format.

---

## Step 6 — Create the materials (and the TMP outline material)

### Goal
Shared materials so every SpriteRenderer uses the URP 2D unlit shader, plus a TMP material with a navy outline.

### Do this

1. **Assets/Materials/SpriteUnlit.mat** — right-click `Assets/Materials` → **Create → Material**, name it `SpriteUnlit`. In the Inspector:
   - **Shader:** `Universal Render Pipeline/2D/Sprite-Unlit-Default`
   - **Base Map / Color:** white, alpha 1.
   - Leave everything else at defaults.
2. **Assets/Materials/ParticleSpark.mat** — duplicate the same setup with the same shader, name `ParticleSpark`.
3. **Assets/UI/Materials/TMP_Outline.mat**:
   - In the Project window locate `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat`.
   - Duplicate it (**Cmd/Ctrl + D**) and move the copy to `Assets/UI/Materials/TMP_Outline.mat`.
   - Select the copy and in the **Material** section of the Inspector set:
     - **Face Color:** white
     - **Outline Color:** RGB `(0.10, 0.16, 0.28)` — hex `#1A2947` (deep navy)
     - **Outline Thickness:** `0.2`
     - **Outline Softness:** `0.05`

### Why
- A material is a shader plus its parameters. URP's `Sprite-Unlit-Default` renders 2D sprites unlit (not affected by 3D lights), which is exactly what a flat cartoon game wants.
- Sharing one material between many sprites lets Unity batch their draw calls (faster rendering). That is why every `SpriteRenderer` in the scene points to `SpriteUnlit.mat` rather than each having its own material.
- For TextMeshPro, the **material holds the face and outline looks**, while the component's `text.color` tints the **face only** (vertex colours multiply the face, not the outline). That is why one navy-outlined material can be shared by white title text, a yellow "BIRD" title and yellow "GO!" — only the face colour changes.

### Verify
- `Assets/Materials/` shows `SpriteUnlit.mat`, `ParticleSpark.mat`; `Assets/UI/Materials/` shows `TMP_Outline.mat`.
- Select `TMP_Outline.mat` and confirm the outline color swatch looks dark navy and the thickness is 0.2.

---

## Step 7 — Build the Bird animator

### Goal
A tiny two-state animator: a single-frame **Glide** pose, and a 3-frame **Flap** animation that plays whenever the `Flap` trigger fires, then returns to Glide.

### Do this

**1. Create the clips** (these can be made with the Animation window on a temporary GameObject with a `SpriteRenderer`, or read from `Assets/Animations/BirdGlide.anim` / `BirdFlap.anim` in this repo):

| Clip | Loop | Sample rate | Sprite keyframes on `SpriteRenderer → Sprite` |
| --- | --- | --- | --- |
| `BirdGlide.anim` | **on** | 12 fps | `t = 0.000` → `bird_mid` (one keyframe — the clip holds the pose) |
| `BirdFlap.anim` | off | 14 fps | `t = 0.0000` → `bird_up`; `t = 0.0714` (1/14) → `bird_mid`; `t = 0.1429` (2/14) → `bird_down` |

`BirdFlap` lasts about 0.214 s including the last frame's duration. The animation animates the SpriteRenderer's **Sprite** field (`m_Sprite`) — this is a *sprite swap* animation, not a texture/UV animation. In the Animation window, drop the sprite onto the **Sprite** property of the SpriteRenderer and drag the keys in the dope sheet.

**2. Create the controller** `Assets/Animations/Bird.controller` (**Assets → Create → Animator Controller**), then in the **Animator** window:

- **Parameters:** add a **Trigger** named `Flap`.
- **States:** `Glide` (default, orange) with motion `BirdGlide`; `Flap` with motion `BirdFlap`.
- **Transition 1 — Any State → Flap:**
  - Has Exit Time: **off**
  - Transition Duration: **0**
  - Can Transition To Self: **on**
  - Conditions: `Flap` (trigger)
- **Transition 2 — Flap → Glide:**
  - Has Exit Time: **on**, Exit Time: **0.9**
  - Transition Duration: **0.04**
  - Conditions: none

**3. Save the assets.** Do not add the Animator to a GameObject yet — that happens in the Bird prefab (Step 8).

### Why
- **Sprite-swap clips** are the standard 2D animation technique: the whole clip is just a list of (time, sprite) pairs. No bones, no skinning.
- **Any State → Flap with Can Transition To Self** lets the player mash the flap button: every tap restarts the wing animation from the top, even while it is already playing.
- **Flap → Glide with Exit Time 0.9** returns to the resting pose a fraction before the clip ends so the next flap or glide blends smoothly (0.04 s cross-fade). `Glide` is just one keyframe, so during a glide the bird keeps the middle-wing sprite.
- The `Flap` trigger is set from code by `Bird.Flap()` using a hashed parameter name (`Animator.StringToHash("Flap")`), which is faster and cannot be mistyped silently.

### Verify
Open `Bird.controller` in the Animator window: you should see the orange default `Glide` node, the `Flap` node, an `Any State` arrow into `Flap` labelled `Flap`, and a `Flap → Glide` arrow. Parameters list shows `Flap (Trigger)`.

---

## Step 8 — Create the Bird prefab

### Goal
A reusable Bird GameObject with rendering, physics, collider, animation and the `Bird` script.

### Do this

1. In the Hierarchy, create an empty GameObject named `Bird` (**GameObject → Create Empty**).
2. In the Inspector set the **Tag** to `Bird` and the **Layer** to `Bird` (layer 10). (Click **Tag → Add Tag…** if you skipped Step 4.)
3. With `Bird` selected, **Add Component** and configure:

| Component | Settings |
| --- | --- |
| **Sprite Renderer** | Sprite `Assets/Sprites/Bird/bird_mid.png`; Material `SpriteUnlit`; Color white; Sorting Order **10**; Draw Mode Simple |
| **Rigidbody 2D** | Body Type **Dynamic**; Mass **1**; Linear Damping **0**; Angular Damping **0**; Gravity Scale **3**; Constrain Rotation → **Freeze Rotation Z** on; Collision Detection **Continuous**; Interpolate **Interpolate**; **Simulated** off (untick while building the prefab — `BeginFlight()` switches it on) |
| **Circle Collider 2D** | Radius **0.24**; Offset X **0.03**, Y **−0.02**; Is Trigger off; Material none |
| **Animator** | Controller `Bird`; Apply Root Motion off; Update Mode Normal; Culling Mode **Always Animate** |
| **Bird** (script) | Add `Assets/Scripts/Bird.cs` and set the values in the table below |

**Bird script values:**

| Field | Value |
| --- | --- |
| Flap Velocity | `6.2` |
| Gravity Scale | `3` |
| Max Fall Speed | `-9.5` |
| Death Bounce Velocity | `2` |
| Upward Angle | `28` |
| Downward Angle | `-78` |
| Fall Tilt Multiplier | `8.5` |
| Rotation Speed Up | `16` |
| Rotation Speed Down | `5.5` |
| Start Position | X `-1.2`, Y `0.5` |
| Idle Bob Speed | `3.6` |
| Idle Bob Height | `0.14` |
| Idle Tilt Degrees | `7` |

4. Drag `Bird` from the Hierarchy into the `Assets/Prefabs` folder to save it as `Bird.prefab`. Delete the original from the scene (it will be re-added in Step 15).

### Why each value is what it is
- **Rigidbody2D**, not custom transform code. Letting Unity's physics engine integrate gravity and velocity gives consistent, frame-rate-independent motion and lets Unity resolve collisions with pipes and the ground. `Body Type Dynamic` means forces move it. `Freeze Rotation Z` stops physics from spinning the bird when it clips a corner — the script rotates the sprite itself.
- **Gravity Scale 3** with world gravity −9.81 gives ≈ −29.43 u/s². Rising at 6.2 u/s, the bird reaches the top of a flap in ~0.21 s and comes back to the same height in ~0.42 s — classic quick, snappy arcs.
- **Continuous collision detection** stops the bird from tunnelling through a thin pipe edge during a fast fall. **Interpolate** smooths rendering between physics steps (the physics runs at 50 Hz; the screen may run at 60–120 Hz).
- **Simulated off** in the prefab (and `_rb.simulated = false` in `ResetBird`) parks the bird during the menu and countdown, so physics cannot make it fall before the round starts. `BeginFlight()` turns simulation and gravity on.
- **Circle collider radius 0.24** is smaller than the 0.96×0.72 art and slightly offset — a forgiving hitbox makes near-misses feel fair rather than frustrating. This is a standard trick in arcade games (often called a "hurtbox").
- **Animator Culling Mode Always Animate** keeps the bird animated even while its renderer is momentarily hidden behind a UI fade.
- The **Start Position** is duplicated in the script (not read from the Transform) so `ResetBird()` always returns the bird to the exact spot even if someone dragged it in the Scene view.

### Verify
Drop the prefab into an empty scene and press Play: the bird falls slowly at first? No — because Simulated is off and no `GameManager` exists, it stays still. That is expected. You will see it fly in Step 15. Check the prefab's Inspector shows all five components and Tag `Bird`, Layer `Bird`.

---

## Step 9 — Create the Pipe prefab

### Goal
A single prefab that represents a **pair** of pipes (top + bottom) with a gap in the middle, four solid colliders and one trigger for scoring.

### Do this

1. Create an empty GameObject `Pipe`. Set **Tag** `Pipe` and **Layer** `Pipe` (layer 8).
2. With `Pipe` selected, add:
   - **Rigidbody 2D:** Body Type **Kinematic**; Gravity Scale **0**; Simulated **on**; Freeze Rotation Z on.
   - **Pipe** script (`Assets/Scripts/Pipe.cs`) with the values below.
3. Create four child objects of `Pipe` (right-click `Pipe → Create Empty` and rename), each with Tag `Pipe`, Layer `Pipe` and these components:

   | Child | Sprite Renderer | Draw Mode / Tile Mode | Material | Sorting Order | Box Collider 2D |
   | --- | --- | --- | --- | --- | --- |
   | `TopCap` | `pipe_cap` | Tiled / Continuous | SpriteUnlit | 0 | Size = sprite default (1.5 × 0.625) |
   | `TopBody` | `pipe_body` | Tiled / Continuous | SpriteUnlit | 0 | Size = sprite default (1.0 × 1.0) |
   | `BottomCap` | `pipe_cap` | Tiled / Continuous | SpriteUnlit | 0 | Size = sprite default (1.5 × 0.625) |
   | `BottomBody` | `pipe_body` | Tiled / Continuous | SpriteUnlit | 0 | Size = sprite default (1.0 × 1.0) |

   (Their positions and sizes are computed at runtime by `Pipe.Initialize`. Setting Draw Mode to Tiled with tileMode Continuous makes the single 1×1 body tile repeat to any length.)
4. Create a fifth child named `ScoreZone`, Tag `ScoreZone`, Layer `Pipe`:
   - **Box Collider 2D:** Is Trigger **on**, Size X **0.2**, Y **2.65** (will be resized to the real gap at runtime).
   - **Score Trigger** script: drag the root `Pipe` object into its `_pipe` field. (`Pipe.Awake()` also calls `SetPipe(this)` so a missed reference self-heals at runtime, but assign it in the prefab so the Inspector is self-explanatory.)
5. On the root **Pipe** script set:

   | Field | Value | Note |
   | --- | --- | --- |
   | Speed | `2.6` | Overwritten by `PipeSpawner` at spawn |
   | Destroy X | `-8` | Overwritten by `PipeSpawner` at spawn |
   | Top Exit Y | `6.6` | Top pipe body reaches 1.6 units above the camera's top edge (+5) |
   | Bottom Exit Y | `-6.6` | Bottom body reaches 1.6 units below the camera's bottom edge (−5) |
   | Cap Overlap | `0.04` | Body slides 0.04 under the cap so no seam shows |
   | Collider Width Padding | `0.06` | Solid colliders are 0.06 narrower than the sprites (fairness) |

   Wire the eight renderer/collider references (`TopCap`, `TopBody`, `BottomCap`, `BottomBody` each with its SpriteRenderer + BoxCollider2D) and `Score Trigger` → the `ScoreZone`'s `ScoreTrigger` component.
6. Drag `Pipe` into `Assets/Prefabs/` to save as `Pipe.prefab`, then delete the scene copy.

### How the layout math works (the heart of the pipe)

```
                 y = +6.6  ─────────────  top of TopBody collider (off-screen)
                            ███████████
                            ███████████   TopBody (tiled, spans from gap top + cap height − overlap upward)
                            ███████████
                            ███████████   TopBody
                            ███████████
                   gapTop → ███████████   TopCap (1.5 × 0.625)
                            ─────────────
                            ............
                   gapCenterY  ·  ✦  ·     gap opening = gapSize (2.65 by default)
                            ............   ScoreZone trigger: 0.2 wide × gapSize tall
                   gapBottom → ─────────────
                            ███████████   BottomCap
                            ███████████   BottomBody
                            ███████████
                            ███████████   BottomBody (tiled, spans from gap bottom − cap height + overlap downward)
                 y = −6.6  ─────────────  bottom of BottomBody collider (off-screen)
```

For a gap centred at `gapCenterY` with height `gapSize`:

- `gapTop = gapCenterY + gapSize / 2`, `gapBottom = gapCenterY − gapSize / 2`
- **TopCap** centre = `gapTop + capHeight / 2`; **BottomCap** centre = `gapBottom − capHeight / 2`
- **TopBody** runs from `gapTop + capHeight − capOverlap` up to `topExitY`; **BottomBody** runs from `gapBottom − capHeight + capOverlap` down to `bottomExitY`
- Every part is resized with `SetPartSize(renderer, collider, width, height)`: the tiled renderer gets `size = (width, height)` and the collider gets `size = (width − colliderWidthPadding, height)` centred on the part.
- The **ScoreZone** sits at `(0, gapCenterY)` with a trigger `size = (0.2, gapSize)` — exactly as tall as the opening, so the bird can only touch it by actually going through the gap.

**Why tiled sprites?** One 32×32 tile (1×1 unit) can be stretched by the `SpriteRenderer.size` property to any length while keeping crisp pixels. A stretched single texture would blur the 32-px tile into a smear. Unity's tiled draw mode repeats the sprite instead.

**Why `ScoreZone` is a *trigger*?** Triggers do not block the bird. They only fire `OnTriggerEnter2D` when something enters them. The zone spans the gap (not the pipes) so the bird touches it once per pipe and can never score by hitting a pipe.

**Why a Kinematic Rigidbody2D on the root?** A trigger event needs at least one collider pair where one of them has a Rigidbody2D. The root's Kinematic Rigidbody2D makes the pipe a single moving body (and children's colliders attach to it). Pipes are moved in `FixedUpdate` with `transform.position` — Kinematic bodies are meant to be moved this way, not by forces.

**Why are all five children on layer 8 and tagged `Pipe`?** `Bird.OnCollisionEnter2D` checks the collider it touched for the `Pipe` tag. Since the caps and bodies are what the bird physically hits, they must carry the `Pipe` tag. The `ScoreZone` has the `ScoreZone` tag (for clarity in the Hierarchy) but its trigger is handled by `ScoreTrigger`, not by `Bird`. Layers are set consistently for all pipe parts (8 = Pipe).

### Verify
Open `Pipe.prefab` in the Prefab Mode. You should see the four sprites stacked into a pair with a gap in the middle (their preview layout was produced by a call to `Initialize(0, 2.65, 2.6, -8)` when the builder generated the prefab; if you built by hand, the children start at local position 0 and overlap — that is fine, because `Initialize` positions them the moment the spawner creates a pipe in Step 15). Check the root has Kinematic Rigidbody2D and the `Pipe` script with all 9 references filled.

---

## Step 10 — Write the gameplay scripts

### Goal
The five scripts that make the bird fly, the pipes move, and scoring work.

### Do this
Right-click `Assets/Scripts` → **Create → C# Script**, name each file exactly as shown (the filename must match the class name for Unity to find it), and paste in the code from the matching file in this repository. Everything lives in `namespace FloppyBird`.

| File | One-line job |
| --- | --- |
| [`Assets/Scripts/Bird.cs`](../Assets/Scripts/Bird.cs) | Reads flap input, drives the Rigidbody2D, rotates the sprite, hovers while idle, raises `Flapped` and `Hit` |
| [`Assets/Scripts/ScoreTrigger.cs`](../Assets/Scripts/ScoreTrigger.cs) | Trigger inside the gap; tells its `Pipe` when the bird enters |
| [`Assets/Scripts/Pipe.cs`](../Assets/Scripts/Pipe.cs) | Positions the four pipe parts + score zone from a gap centre and slides left until destroyed |
| [`Assets/Scripts/PipeSpawner.cs`](../Assets/Scripts/PipeSpawner.cs) | Spawns pipes on a timer with random reachable gaps and forwards `PipePassed` |
| [`Assets/Scripts/ScoreManager.cs`](../Assets/Scripts/ScoreManager.cs) | Current score + best score persistence (`PlayerPrefs`) |

You will also need these two attributes at the top of classes that depend on other components:

```csharp
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(Animator))]
public class Bird : MonoBehaviour { ... }

[RequireComponent(typeof(Rigidbody2D))]
public class Pipe : MonoBehaviour { ... }

[RequireComponent(typeof(Collider2D))]
public class ScoreTrigger : MonoBehaviour { ... }
```

`[RequireComponent]` tells Unity: "if someone adds this script to an object that lacks those components, add them automatically, and never let them be removed."

### The ideas you are learning in these five scripts

**1. Input belongs in `Update`, physics belongs in `FixedUpdate`.**

```csharp
private void Update()
{
    if (_isDead) { ApplyRotation(downwardAngle, rotationSpeedDown); return; }
    if (_isIdling) { UpdateIdleHover(); return; }
    if (_controlEnabled && WasFlapPressed()) Flap();
    UpdateFlightRotation();
}

private void FixedUpdate()
{
    if (_isIdling) return;
    Vector2 v = _rb.linearVelocity;
    if (v.y < maxFallSpeed) _rb.linearVelocity = new Vector2(v.x, maxFallSpeed);
}
```

- `Update` runs once per rendered frame (input, animation-like rotation, timers).
- `FixedUpdate` runs at a fixed physics step (default 50 times per second). Rigidbody changes belong here so the result does not depend on frame rate.
- The bird's gravity is real `Rigidbody2D` gravity. `Flap()` simply **sets** the vertical velocity to `flapVelocity` (`_rb.linearVelocity = new Vector2(0, 6.2f)`), so every tap feels identical no matter how fast the bird was falling before. Giving it an *impulse* instead would make the jump weaker while falling fast.
- `maxFallSpeed = -9.5` is **terminal velocity**: in `FixedUpdate` the velocity's y is clamped so the bird can never fall faster than 9.5 units per second. It keeps the game controllable.

**2. Smooth, frame-rate-independent rotation with exponential smoothing.**

```csharp
private void ApplyRotation(float targetZ, float speed)
{
    Quaternion target = Quaternion.Euler(0f, 0f, targetZ);
    float blend = 1f - Mathf.Exp(-speed * Time.deltaTime);
    transform.rotation = Quaternion.Slerp(transform.rotation, target, blend);
}
```

- Rising (`velocity.y > 0.05`): target angle `upwardAngle` (+28°), fast speed `rotationSpeedUp` (16) → the bird snaps nose-up almost immediately after a tap.
- Falling: target = `velocity.y × fallTiltMultiplier`, clamped between `downwardAngle` (−78°) and 0 → the faster it falls, the steeper the nose-dive, easing at `rotationSpeedDown` (5.5).
- `1 - exp(-speed·dt)` is the frame-rate-independent version of "move a fraction toward the target each frame". Using a fixed `Slerp(…, 0.2f)` per frame would rotate faster at 120 fps than at 30 fps.

**3. Talking through events, not references.** None of these scripts call each other directly:

```
Bird (flaps) ──Flapped──▶ GameManager ──▶ AudioManager.PlayFlap()
Bird (collision) ──Hit(hitPoint)──▶ GameManager ──▶ camera shake + particles + death
ScoreTrigger.OnTriggerEnter2D ──▶ Pipe.NotifyPassed() ──Passed──▶ PipeSpawner ──PipePassed──▶ GameManager ──▶ ScoreManager.AddPoint() + UIManager + AudioManager
```

`Bird` does not know what a score or a UI is. `Pipe` does not know the GameManager exists. This is what makes the scripts short, reusable and easy to test one at a time. `--▶` above is an **event**; the receiver subscribes with `+=` in `Start()` and unsubscribes with `−=` in `OnDestroy()` (important: otherwise Unity leaks destroyed listeners and throws missing-reference errors the next time the event fires).

**4. Collisions in `Bird.OnCollisionEnter2D`.**

```csharp
private void OnCollisionEnter2D(Collision2D collision)
{
    if (_isDead || _isIdling) return;                 // ignore menus and double hits
    if (collision.collider.CompareTag("Pipe"))
        Die(collision.GetContact(0).point, bounce: true);
    else if (collision.collider.CompareTag("Ground"))
        Die(collision.GetContact(0).point, bounce: false);
}
```

`Die` sets `_isDead`, turns control off and raises `Hit` with the contact point. If it was a pipe, it also gives a small upward hop (`deathBounceVelocity = 2`) for the classic Flappy bounce; the ground hit does not bounce.

**5. Scoring is a trigger with a once-only guard.**

- `PipeScoreZone`'s `ScoreTrigger.OnTriggerEnter2D` runs when *any* collider enters the trigger. It ignores everything except objects tagged `Bird`.
- `Pipe.NotifyPassed()` checks `_hasPassed` so even if the bird wobbles in and out of the trigger, or the trigger fires twice, a pipe can only ever score **one** point.
- The `ScoreZone` is a thin 0.2-wide slice across the gap. Since the bird starts on the left and the pipe moves left, the bird crosses this slice roughly when the pipe's centre passes the bird.

**6. Pipe spawning: timing, randomness and screen bounds.**

```csharp
_spawnTimer -= Time.deltaTime;
while (_spawnTimer <= 0f)            // "while", not "if": keeps rhythm after a slow frame
{
    SpawnPipe();
    _spawnTimer += Mathf.Max(0.05f, spawnInterval);
}
```

```csharp
private float PickGapY()
{
    float smallest = Mathf.Max(minGapY, _lastGapY - maxGapShift);
    float largest  = Mathf.Min(maxGapY, _lastGapY + maxGapShift);
    if (smallest >= largest - 0.01f) return Mathf.Clamp(_lastGapY, minGapY, maxGapY);
    return UnityEngine.Random.Range(smallest, largest);
}
```

- `RecalculateBounds()` asks the orthographic camera for its half-width (`orthographicSize × aspect`) and computes `_spawnX = camera.x + halfWidth + spawnMargin` (`+1.7`) and `_destroyX = camera.x − halfWidth − destroyMargin` (`−2.4`). At 9:16 and size 5 that is `+4.51` and `−5.21`. Spawning slightly off-screen and destroying well past the left edge guarantees pipes never pop in or out while visible.
- `maxGapShift = 1.45` limits how far the next gap can jump from the previous one. Without it, two pipes in a row could have one gap at the very top and the next at the very bottom — physically impossible to reach in time.
- `StartSpawning()` resets `_lastGapY` to a sensible middle value (`0.4`) and sets `_spawnTimer = 0` so the first pipe spawns **immediately** on "GO!".
- `StopSpawning()` freezes every live pipe (`SetMoving(false)`); `ClearPipes()` destroys them all (used when restarting or going back to the menu).

**7. Score and high score are separate.** `ScoreManager.ResetScore()` zeroes only the round score. `AddPoint()` increments it. `CommitHighScore()` is called by the GameManager **only when a round ends**: if the round score beats `_highScore`, it updates the field, writes `PlayerPrefs.SetInt("HighScore", …)` and saves. That avoids writing to disk on every point and guarantees quitting mid-round never inflates the record.

### Why
Separating these five small classes means each has a single reason to change: want a different gap rule? Edit `PickGapY` only. Want a combo multiplier? Edit `ScoreManager`/`HandlePipePassed` only. Nothing else needs to know.

### Verify
Switch to Unity and let it compile. The Console must show **no errors** (warnings are fine for now). Open `Bird.cs` — the Inspector-defined fields are `[SerializeField] private`, so they do not appear on random objects, only on the Bird component.

---

## Step 11 — Write the support scripts

### Goal
Four small, single-purpose scripts used across the game.

### Do this
Create these files in `Assets/Scripts` from the repository:

- [`AudioManager.cs`](../Assets/Scripts/AudioManager.cs) — all sound playback and the persisted sound/music toggles.
- [`CameraShake.cs`](../Assets/Scripts/CameraShake.cs) — short camera jiggle on crash.
- [`BackgroundScroller.cs`](../Assets/Scripts/BackgroundScroller.cs) — seamless infinite scroll for clouds, city and ground.
- [`UIButtonEffects.cs`](../Assets/Scripts/UIButtonEffects.cs) — hover/press scale + tilt for every button.

### Key ideas

**AudioManager** owns two `AudioSource`s: one for sound effects (`PlayOneShot`, so multiple sounds can overlap — e.g. the hit crunch and the game-over jingle) and one looping source for music.

```csharp
private void PlayClip(AudioClip clip, float volumeScale)
{
    if (!_soundEnabled || clip == null || sfxSource == null) return;
    sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * volumeScale));
}
```

- Turning sound off stops the SFX source immediately; turning it back on plays a tiny confirmation "ding" (`pointClip`).
- `PlayerPrefs.GetInt(key, 1) == 1` makes sound and music **on by default** on first launch.
- Every change raises `SettingsChanged?.Invoke(_soundEnabled, _musicEnabled)`. The GameManager listens and asks the UIManager to swap the speaker/note icons — so the menu toggles and the pause-panel toggles always stay in sync.

**BackgroundScroller** moves its object left and wraps it by exactly one `layerWidth`:

```csharp
position.x -= speed * Time.deltaTime;
if (position.x <= _startPosition.x - layerWidth) position.x += layerWidth;
transform.localPosition = position;
```

Each scrolling layer has **two identical child sprites** side by side: `_A` at local x = 0 and `_B` at local x = `layerWidth` (15.36). While `_A` slides off the left side, `_B` slides into view and takes its place. The moment `_A` is fully off-screen, the parent jumps right by exactly one layer width, so what was `_B` is now where `_A` started — an identical image, so the jump is invisible. Because `Time.deltaTime` is multiplied by `Time.timeScale`, the scroll **freezes automatically when paused** (`timeScale = 0`).

**CameraShake** runs a coroutine on **unscaled** time: it picks a random point in the unit circle, multiplies by `magnitude` and a linear fade-out, adds that to the camera's cached rest position, and restores the rest position at the end. `OnDisable` restores it too, so a disabled camera is never left offset.

**UIButtonEffects** implements four EventSystem interfaces — `IPointerEnterHandler`, `IPointerExitHandler`, `IPointerDownHandler`, `IPointerUpHandler` — and stores a target scale and tilt:

| Pointer state | Target scale | Target tilt |
| --- | --- | --- |
| Hovered | `hoverScale` = 1.07 | `hoverTilt` = 2.2° |
| Pressed (overrides hover) | `pressScale` = 0.94 | 0° |
| Neither | 1 | 0° |

In `Update` it eases toward those targets using the same exponential blend (`1 − exp(−animationSpeed · unscaledDeltaTime)`), so the button wobbles smoothly and still animates while paused. `OnDisable` snaps back to the original scale/rotation; `OnEnable` resets the pointer flags.

### Why
These scripts are deliberately generic — nothing inside them mentions Floppy Bird specifics. `BackgroundScroller` works for any infinite 2D scroller, `CameraShake` for any camera, `UIButtonEffects` for any button. That is good architecture: small, reusable pieces.

### Verify
The project compiles with no errors.

---

## Step 12 — Write UIManager

### Goal
One script that owns every panel, every button and every UI animation, and announces player intents as events.

### Do this
Create [`Assets/Scripts/UIManager.cs`](../Assets/Scripts/UIManager.cs) from the repository.

### Key ideas

**1. UI never touches game logic.** Buttons raise events:

```csharp
public event Action PlayRequested, RestartRequested, MainMenuRequested, QuitRequested;
public event Action PauseRequested, ResumeRequested, SoundToggleRequested, MusicToggleRequested;
```

`WireButtons()` in `Awake()` attaches listeners that invoke these events:

```csharp
playButton.onClick.AddListener(() => { ClearSelection(); PlayRequested?.Invoke(); });
```

`ClearSelection()` sets `EventSystem.current.SetSelectedGameObject(null)`. Without it, a clicked button becomes the EventSystem's "selected" object, and later pressing **Space/Enter** would re-submit that button (pressing Space after clicking PLAY could re-click PLAY instead of flapping!). This is one of the classic Unity UI bugs.

**2. Panels are shown and hidden with `CanvasGroup`.** Every panel root (`MainMenu`, `HUD`, `Countdown`, `PausePanel`, `GameOverPanel`) has a `CanvasGroup`. Its three properties are animated together:

- `alpha` — fades everything inside the panel;
- `interactable` — whether buttons respond;
- `blocksRaycasts` — whether clicks are caught by the panel.

A hidden panel has all three at 0/false; a visible panel has alpha 1 and both true. This is preferable to `SetActive(false)` because coroutines and layout stay alive and fades can play.

**3. `FadePanel` — cancellable, unscaled fades.**

```csharp
private Coroutine FadePanel(CanvasGroup group, Coroutine running, float targetAlpha, float duration, bool interactiveAtEnd)
{
    if (group == null) return null;
    if (running != null) StopCoroutine(running);       // a new fade cancels the old one
    if (duration <= 0f) { ApplyImmediate(group, targetAlpha, interactiveAtEnd && targetAlpha > 0.5f); return null; }
    return StartCoroutine(FadeRoutine(group, targetAlpha, duration, interactiveAtEnd));
}
```

- The caller stores the returned handle in a per-panel field (`_mainRoutine`, `_hudRoutine`, `_pauseRoutine`, `_gameOverRoutine`, `_countdownRoutine`). If the user clicks quickly (Show → Hide → Show), the previous coroutine is stopped so two fades never fight over the same alpha.
- `FadeRoutine` uses `Time.unscaledDeltaTime` and smoothstep easing `k*k*(3−2k)`; while fading, the panel is non-interactive so you cannot click a half-visible button.
- Because it ignores `Time.timeScale`, the pause panel fades in and out while the game is frozen.

**4. Pop animations** (all unscaled time):

| Method | Effect |
| --- | --- |
| `PunchScore()` | `sin(k·π)` swell of `ScoreText` to **1.38×** over 0.3 s each time a pipe is passed |
| `CountdownPopRoutine()` | 0.14 s burst from 0.35× to 1.18×, then 0.09 s settle to 1× |
| `CardPopRoutine()` | Game Over card scales 0.86× → 1× over 0.4 s with an ease-out-back overshoot |
| `BadgePopRoutine()` | "NEW BEST!" badge scales 0.2× → 1× over 0.45 s with the same overshoot |

**5. `ShowMainMenu`** sets the best-score text to `"BEST  " + highScore`, hides the `newBestBadge` (otherwise the badge from the previous Game Over would still be visible when you return to the menu), and immediately hides all other panels. `ShowGameOver(score, best, isNewBest)` sets both numbers, activates the badge only when `isNewBest`, starts the fade + card pop, and pops the badge if earned. `HideGameOver()` hides the badge again.

### Why
A single `UIManager` means all the fiddly UI wiring (the 8 `onClick` handlers, 4 audio toggle buttons, all the references to text and images) lives in one place and is exposed to the rest of the game as a clean set of events. The GameManager never needs to know a Button exists.

### Verify
The project compiles. You cannot see anything yet — the UI objects do not exist until Step 17, where you will drag them into these fields.

---

## Step 13 — Write GameManager

### Goal
The brain: a five-state machine that turns events into the game flow.

### Do this
Create [`Assets/Scripts/GameManager.cs`](../Assets/Scripts/GameManager.cs) from the repository.

### The state machine

```
                 PLAY
  MainMenu ───────────────▶ Countdown ──── "GO!" ────▶ Playing ──── bird hit ────▶ GameOver
     ▲                        ▲                         │   ▲                         │
     │                        │                         │   │ Resume                  │
     │               Restart (from Paused or            │   │                         │
     │               GameOver)                          │   │                         │
     │                        │                   P / Esc / PauseButton                 │
     │                        │                        ▼                              │
     │                        └────────────────────── Paused                           │
     │                                                                               │
     └────────────────────────── Main Menu button (Paused or GameOver) ◀──────────────┘
```

| State | What is true |
| --- | --- |
| `MainMenu` | Bird hovers at `startPosition`; main menu visible; music plays; pipes cleared |
| `Countdown` | "3", "2", "1" with ticks (real-time); controls locked; HUD hidden; pipes cleared |
| `Playing` | Bird flies; physics on; HUD visible; pipes spawning; P/Esc or pause button pauses |
| `Paused` | `Time.timeScale = 0`; bird control disabled; pause panel visible; UI still animates (unscaled) |
| `GameOver` | Control disabled; pipes frozen; hit effects playing; after `deathDelay` the clock stops and the Game Over panel appears |

### Key ideas

**1. Singleton.** `public static GameManager Instance { get; private set; }` is set in `Awake()` (with a duplicate guard) and cleared in `OnDestroy()`. Convenience for tests/debugging; nothing in the game relies on global access.

**2. Subscribe in `Start`, unsubscribe in `OnDestroy`.** `Start()` connects `bird.Flapped`, `bird.Hit`, `pipeSpawner.PipePassed`, all eight `uiManager` events and `audioManager.SettingsChanged`. `OnDestroy()` disconnects them and nulls `Instance`. Notice `UIManager.Awake()` wires its buttons before `GameManager.Start()` runs — Unity runs all `Awake`s before any `Start`, so no event is missed.

**3. `EnterMainMenu(bool instant)`** — the "safe reset" used at startup and when leaving a round. It stops every running coroutine, resets `Time.timeScale = 1`, clears particles, clears pipes, resets the score, resets the bird to hovering (`bird.ResetBird()`), tells the UI to show the main menu with the saved best score, refreshes the audio icons and starts the music.

**4. `StartGame()` and `CountdownRoutine()`** — the "fresh round" reset. It does the same cleanup, hides pause/game-over/menu, hides the HUD instantly (`HideHud(0f)`), shows the countdown and runs:

```csharp
private IEnumerator CountdownRoutine()
{
    string[] steps = { "3", "2", "1" };
    foreach (string step in steps)
    {
        uiManager.SetCountdownText(step, false);
        audioManager.PlayCountdown();
        yield return new WaitForSecondsRealtime(countdownStep);   // 0.62 s, unaffected by timeScale
    }

    uiManager.SetCountdownText("GO!", true);
    audioManager.PlayGo();
    State = GameState.Playing;                 // round starts here
    uiManager.ShowHud();                       // HUD fades in with GO!
    bird.BeginFlight();                        // physics + gravity on
    bird.EnableControl();                      // flapping allowed
    pipeSpawner.StartSpawning();               // first pipe spawns immediately
    yield return new WaitForSecondsRealtime(0.6f);
    uiManager.HideCountdown();
}
```

Notice the order: state becomes `Playing` **before** the bird and spawner start, so the very first flap and pipe pass are accepted. `WaitForSecondsRealtime` is used so that even if `timeScale` were 0 the countdown would still advance.

**5. Event handlers.**

| Handler | When | What it does |
| --- | --- | --- |
| `HandlePlayRequested` | PLAY clicked | only in `MainMenu` → `StartGame()` |
| `HandleRestartRequested` | Restart clicked | only in `GameOver` or `Paused` → `Time.timeScale = 1; StartGame()` |
| `HandleMainMenuRequested` | Main Menu clicked | anything except already `MainMenu` → `EnterMainMenu()` |
| `HandlePauseRequested` | Pause button | only in `Playing` → `PauseGame()` |
| `HandleResumeRequested` | Resume button | only in `Paused` → `ResumeGame()` |
| `HandleSoundToggleRequested` / `HandleMusicToggleRequested` | toggle buttons | calls `audioManager.ToggleSound()` / `ToggleMusic()` |
| `HandleAudioSettingsChanged` | audio settings changed | `uiManager.RefreshAudio(soundOn, musicOn)` |
| `HandleBirdFlapped` | bird flapped | plays wing sound (only in `Playing`) |
| `HandlePipePassed` | a pipe was passed | `AddPoint`, `SetScore`, `PunchScore`, `PlayPoint` (only in `Playing`) |
| `HandleBirdHit` | bird hit pipe/ground | (only in `Playing`) → state `GameOver`, disable control, freeze pipes, shake camera, move & play hit particles at the contact point, play hit + game-over sounds, start `DeathRoutine` |

The state guards at the top of each handler (`if (State != GameState.Playing) return;`) are what make the events safe: a stray trigger after death or a double click can never corrupt the game.

**6. `HandleBirdHit` → `DeathRoutine`.**

```csharp
private IEnumerator DeathRoutine()
{
    yield return new WaitForSecondsRealtime(deathDelay);     // 0.85 s of the bird tumbling down
    Time.timeScale = 0f;                                     // freeze the scene
    bool isNewBest = scoreManager.CommitHighScore();         // save FIRST...
    int score = scoreManager.Score;
    int best  = scoreManager.HighScore;                      // ...so "best" already includes this round
    uiManager.ShowGameOver(score, best, isNewBest);
}
```

`CommitHighScore()` returns `true` only when the round beats the stored record. The order matters: committing first means the Game Over panel can show the new best immediately, and the "NEW BEST!" badge appears only for a genuine record.

**7. Pause and resume.**

```csharp
public void PauseGame()
{
    if (State != GameState.Playing) return;
    State = GameState.Paused;
    Time.timeScale = 0f;               // freezes physics, timers, particles and animations using deltaTime
    bird.DisableControl();             // no flapping while paused
    uiManager.ShowPause();             // unscaled fade
}

public void ResumeGame()
{
    if (State != GameState.Paused) return;
    Time.timeScale = 1f;
    State = GameState.Playing;
    if (bird != null && !bird.IsDead) bird.EnableControl();
    uiManager.HidePause();
}
```

`Update()` checks for **P** or **Esc** (`keyboard.pKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame`) only while `Playing` or `Paused` and calls `TogglePause()`, which simply chooses between the two methods above. Because `Pipe.FixedUpdate` and `Bird` rely on scaled time, `timeScale = 0` freezes everything exactly as it was; anything that must keep working (UI fades, pops, button hover, camera shake) uses unscaled time.

**8. `QuitGame()`** saves PlayerPrefs, then uses a preprocessor directive:

```csharp
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;   // stops Play mode in the Editor
#else
    Application.Quit();                                 // closes a built player
#endif
```

Without the `#if`, the build would fail because `UnityEditor` does not exist in a player build.

### Why a single brain?
All the interlocking rules — "you can only pause while playing", "restart works from pause and game over", "score only counts while playing", "save the record before showing the panel" — live in one readable file. The other scripts are tiny and dumb; the GameManager is the only place where the rules of the game exist.

### Verify
The project compiles with no errors. Next steps build the scene where these scripts get their references.

---

## Step 14 — Build the scene: camera and background

### Goal
A new scene `Assets/Scenes/Game.unity` with the orthographic camera, sky, scrolling clouds, city and ground.

### Do this

**Create the scene.** **File → New Scene** (use the basic/empty scene, not the template sample scene with extra world objects), then **File → Save As…** → `Assets/Scenes/Game.unity`. Delete any leftover starter objects (like a default `SampleScene` camera) if the template added any.

**1. Main Camera**

| Property | Value |
| --- | --- |
| Tag | `MainCamera` |
| Position | (0, 0, −10) |
| Rotation | (0, 0, 0) |
| Scale | (1, 1, 1) |
| Camera → Projection | **Orthographic** |
| Camera → Size | **5** |
| Camera → Near / Far | 0.1 / 100 |
| Camera → Clear Flags | Solid Color |
| Camera → Background | RGB `(0.36, 0.72, 0.93)` sky blue |
| Camera → HDR / MSAA | off |
| Other components | `AudioListener`, `UniversalAdditionalCameraData` (added automatically), `CameraShake` (`magnitude` 0.26, `duration` 0.3) |

**2. Empty parent `Background`** at position (0, 0, 0) with these children (all created with **GameObject → Create Empty** and then **Add Component → Sprite Renderer**; assign the sprite, material `SpriteUnlit`):

| Object | Local Position | Local Rotation | Local Scale | Sprite | Sorting Order | Extra component |
| --- | --- | --- | --- | --- | --- | --- |
| `Sky` | (0, 0.65, 0) | 0 | (200, 2.2, 1) | `sky_gradient` | **−100** | — |
| `Clouds` | (0, 2.35, 0) | 0 | (1, 1, 1) | — (parent) | — | `BackgroundScroller`: layerWidth **15.36**, speed **0.32** |
| `Clouds/Clouds_A` | (0, 0, 0) | 0 | 1 | `clouds` | **−80** | — |
| `Clouds/Clouds_B` | (15.36, 0, 0) | 0 | 1 | `clouds` | **−80** | — |
| `City` | (0, −2.18, 0) | 0 | (1, 1.35, 1) | — (parent) | — | `BackgroundScroller`: layerWidth **15.36**, speed **0.75** |
| `City/City_A` | (0, 0, 0) | 0 | 1 | `city` | **−60** | — |
| `City/City_B` | (15.36, 0, 0) | 0 | 1 | `city` | **−60** | — |
| `Ground` | (0, −4.45, 0) | 0 | (1, 1, 1) | — (parent) | — | `BackgroundScroller`: layerWidth **15.36**, speed **2.6**; `BoxCollider2D`: size **(44, 1.3)**, offset (0,0) |
| `Ground/Ground_A` | (0, 0, 0) | 0 | 1 | `ground` | **5** | — |
| `Ground/Ground_B` | (15.36, 0, 0) | 0 | 1 | `ground` | **5** | — |

**Tags & Layers:** `Ground` (the parent) has Tag **Ground** and Layer **Ground** (9). `Sky`, `Clouds`, `City` and all `_A`/`_B` children are Untagged on the Default layer (0). Sprite renderers on the scrolling objects keep material `SpriteUnlit`, color white.

For colour guidance when placing them at 9:16:
- Sky is stretched from y = 0.65 − 2.2·2.56 = −4.98 up to +6.28 (covers the whole screen).
- Clouds sit at y = 2.35 with a 3.2-tall strip → from 0.75 to 3.95.
- City sits at y = −2.18, 2.4 tall × 1.35 = 3.24 → from −3.80 (exactly the ground top) to −0.56.
- Ground sits at y = −4.45, 1.3 tall → from −5.10 to **−3.80**.

**3. Why the sorting orders?**

| Sorting order | Object | Reason |
| --- | --- | --- |
| −100 | Sky | Farthest back |
| −80 | Clouds | Behind city |
| −60 | City | Behind pipes |
| **5** | **Ground (in front of pipes!)** | Pipes' bottom shafts slide down behind the grass as if entering the ground |
| 10 | Bird | In front of pipes and ground |
| 20 | Hit particles | Front-most gameplay effect |

Pipes use order 0 (their prefab's default). If the ground were order −50 (behind pipes), the bottom pipe bodies would visibly sit *on top of* the grass all the way to the bottom edge of the screen, which looks wrong. Order 5 makes the ground mask the bottoms of the pipes while staying behind the bird.

**4. Camera shake.** Add `CameraShake` to `Main Camera` (magnitude 0.26, duration 0.3).

**5. Save the scene** (**Cmd/Ctrl + S**).

### Why this works
- **Orthographic projection** has no perspective (no vanishing point): a 1-unit sprite is the same size at every depth, which is exactly how 2D games work. "Size 5" means the visible half-height is 5 world units; with a 9:16 aspect the visible half-width is `5 × 9/16 = 2.8125`.
- The **parallax** comes from different scroll speeds: clouds crawl (0.32), city moves moderately (0.75), ground rushes at 2.6 — the same speed as the pipes, so the ground feels locked to the world the bird is in. Two copies of each layer at `x = 0` and `x = 15.36` make wrapping invisible.
- `BackgroundScroller` is on the **parent**, the two sprites are children. The wrap jumps the parent's `localPosition.x` by `+15.36` when it passes the start minus one width; both children jump together.
- The **Ground** collider is 44 units wide (much wider than the screen) and attached to the scrolling parent, so no matter where the parent is in its wrap cycle the visible ground always has a solid collider. A 44-wide box centred on the parent (which moves between x = −15.36 and 0) covers world x from about −37 to +22 — far beyond the visible ±2.8.

### Verify
With the scene not playing, the Scene view shows the sky, clouds, city and ground stacked. If your Game view is set to 9:16, the ground's top edge sits a little below the middle-lower area, with the city skyline just above it. Nothing moves yet until you press Play.

---

## Step 15 — Add the gameplay objects

### Goal
Put the Bird in the scene, add the pipe spawner, and create the hit particle system.

### Do this

**1. Create an empty `Gameplay`** at (0, 0, 0).

**2. `Gameplay/Bird`:**
- Drag `Assets/Prefabs/Bird.prefab` into the Hierarchy under `Gameplay` (or into the Hierarchy and then drag it onto `Gameplay` to parent it).
- Set its **Position** to **( −1.2, 0.5, 0 )**, Rotation 0, Scale 1. (The Bird prefab's Transform is at 0; the script's `startPosition` is what it resets to.)
- Verify in the Inspector: the Rigidbody2D shows Simulated **off** (from the prefab), Gravity Scale 3, Freeze Rotation Z; CircleCollider radius 0.24; Animator controller `Bird`; `Bird` script values from Step 8.

**3. `Gameplay/PipeSpawner`:**
- Create an empty child `PipeSpawner` of `Gameplay` at (0, 0, 0). Add the `PipeSpawner` script and set:

| Field | Value |
| --- | --- |
| Pipe Prefab | `Assets/Prefabs/Pipe.prefab` (drag the prefab asset — its `Pipe` component fills the field) |
| Spawn Interval | `1.35` |
| Pipe Speed | `2.6` |
| Gap Size | `2.65` |
| Min Gap Y | `-1.05` |
| Max Gap Y | `2.35` |
| Max Gap Shift | `1.45` |
| Spawn Margin | `1.7` |
| Destroy Margin | `2.4` |
| World Camera | `Main Camera` from the scene |

Why those Y limits? With `gapSize = 2.65`, a gap centred at `maxGapY = 2.35` has its bottom edge at `2.35 − 1.325 = 1.025` — high enough to force the bird up near the top of the screen (y up to ~5). A gap centred at `minGapY = −1.05` has its bottom edge at `−2.375`, which leaves only `1.425` units above the ground top (−3.8) for the bird to squeeze under the bottom cap — tight but always passable. `minGapY` could not go much lower or the bottom gap would be unreachable above the ground.

**4. `Gameplay/HitParticles`:**
- Create an empty child `HitParticles` of `Gameplay` at (0, 0, 0); add **Effects → Particle System** (or **Add Component → Particle System**).
- Configure the modules in the Inspector (in Unity 6 the Particle System component shows them as collapsible sections):

| Module | Setting | Value |
| --- | --- | --- |
| **Main** | Duration | 0.25 |
| | Looping | **off** |
| | Play On Awake | **off** |
| | Start Delay | 0 |
| | Start Lifetime | **Random Between Two Constants**: 0.28 and 0.52 |
| | Start Speed | **Random Between Two Constants**: 2.6 and 5.2 |
| | 3D Start Size / Size | **Random Between Two Constants**: 0.10 and 0.22 |
| | 3D Start Rotation | off; Start Rotation **Random Between Two Constants**: 0 and 360° (6.283 rad) |
| | Start Color | **Random Between Two Colors**: (1, 0.9, 0.35, 1) golden yellow and (1, 0.6, 0.15, 1) orange |
| | Gravity Modifier | **1.1** |
| | Simulation Space | **World** |
| | Max Particles | 60 |
| | Scaling Mode | Hierarchy |
| **Emission** | Rate over Time | **0** |
| | Bursts | **one burst: Time 0, Count 18** |
| **Shape** | Shape | **Circle** |
| | Radius | 0.08 |
| | Radius Thickness | 1 |
| **Color over Lifetime** | Gradient | alpha 1 at 0% → alpha 1 at 60% → alpha 0 at 100% (white color throughout) |
| **Size over Lifetime** | Curve | starts at 1 at t = 0 s, falls to 0.15 at t = 1 s (a shrinking curve) |
| **Renderer** | Render Mode | Billboard |
| | Material | `Assets/Materials/ParticleSpark.mat` |
| | Sorting Order | **20** |

- Leave the object at (0, 0, 0) in the scene. `GameManager.HandleBirdHit` moves it to the collision point each time before calling `Play()`.

Why a burst of 18 with zero rate? Because this system is **only** fired once per crash (`Play()`), so it should emit all its sparks at once and then stop. `Play On Awake` off means the burst must be triggered explicitly. **World** simulation space is important: if the bird's hit point is near a moving object, particles keep their world positions instead of inheriting a parent's local motion. Gravity makes the sparks arc downward, and Size over Lifetime + Color over Lifetime make them shrink and fade instead of vanishing abruptly.

**5. Save the scene.**

### Verify
Press **Play** for a moment. Even before the UI exists, you should see the background scrolling and the bird hovering at (−1.2, 0.5) — because `Bird` starts with `_isIdling`? Wait: `_isIdling` defaults to `false` until `ResetBird()` is called, and no GameManager is calling it yet. So with no GameManager, the Bird prefab's Rigidbody2D is **Simulated off** and gravityScale is forced to 0 in `Awake`, and the bird sits still at (−1.2, 0.5). Background layers scroll (they need no manager). Nothing crashes. Exit Play mode before continuing.

> (In the finished game the GameManager calls `bird.ResetBird()` on startup, which turns on the idle hover; you will see that in Step 18.)

---

## Step 16 — Add the Managers and audio sources

### Goal
The `Managers` object with two audio sources and the `AudioManager`, `ScoreManager` and `GameManager` components, ready to be wired.

### Do this

**1. Create children of an empty `Managers` at (0, 0, 0):**

| Object | Parent | Components & settings |
| --- | --- | --- |
| `MusicSource` | `Managers` | **AudioSource**: AudioClip `Assets/Audio/music.wav`; Play On Awake **off**; Loop **on**; Spatial Blend **0** (2D); Volume **0.38** |
| `SfxSource` | `Managers` | **AudioSource**: AudioClip **None**; Play On Awake **off**; Loop **off**; Spatial Blend **0**; Volume **0.85** |

**2. On `Managers` itself add three components:**

**AudioManager**

| Field | Value |
| --- | --- |
| Sfx Source | `Managers/SfxSource` |
| Music Source | `Managers/MusicSource` |
| Wing Clip | `Audio/wing.wav` |
| Point Clip | `Audio/point.wav` |
| Hit Clip | `Audio/hit.wav` |
| Game Over Clip | `Audio/gameover.wav` |
| Countdown Clip | `Audio/countdown.wav` |
| Go Clip | `Audio/go.wav` |
| Music Clip | `Audio/music.wav` |
| Sfx Volume | 0.85 |
| Music Volume | 0.38 |
| Sound Pref Key | `SoundEnabled` |
| Music Pref Key | `MusicEnabled` |

**ScoreManager**

| Field | Value |
| --- | --- |
| High Score Key | `HighScore` |

**GameManager** — add it too, but leave its reference fields to be assigned in Step 18 after the UI exists.

### Why
- **Two AudioSources**: `PlayOneShot` lets sound effects overlap (flap while scoring, hit over game-over jingle). A single looping source for music keeps the background track independent — toggling music never stops a sound effect, and vice versa.
- **Spatial Blend 0** makes the audio fully 2D so it is not attenuated by the camera distance (the AudioListener is on the Main Camera at z = −10).
- **Managers is a plain empty object**: it is just a convenient folder and the single place where the game's control scripts live. Only `AudioSource`s need to be on child GameObjects (a single GameObject should normally have only one AudioSource; separate objects are the cleanest way).
- The **MusicSource** already has the clip assigned in the prefab-like setup, but `AudioManager.Awake` also sets `musicSource.clip = musicClip`, `loop = true` and `volume = musicVolume` at runtime, so the values stay in sync even if someone edits one and forgets the other.

### Verify
The Hierarchy now has `Main Camera`, `Background` (with Sky, Clouds, City, Ground), `Gameplay` (Bird, PipeSpawner, HitParticles) and `Managers` (MusicSource, SfxSource). Nothing is running; there are no errors in the Console.

---

## Step 17 — Build the UI Canvas and panels

### Goal
The `UICanvas` with all five panels (Main Menu, HUD, Countdown, Pause, Game Over), every label, button and icon, and the `UIManager` wired to them.

This is the largest step by object count, but every element is simple. **The authoritative values for every single element are in [Part B → UI](#uicanvas-ui) below** — build from those tables. This step explains the setup order and the patterns so you understand *why* each element is configured the way it is.

### Do this

**1. EventSystem.**
Right-click in the Hierarchy → **UI → Event System** (or **GameObject → UI → Event System**). A GameObject named `EventSystem` appears at the root. It should have:
- `EventSystem`
- `InputSystemUIInputModule` (the new Input System module).

If your Unity version added a `StandaloneInputModule` instead (legacy input module), remove it and add `InputSystemUIInputModule`. (With the new Input System package installed, Unity 6 adds the correct module automatically.) Leave **Deselect On Background Click** on and **First Selected** empty.

Why: the EventSystem is the traffic controller that turns mouse/touch/keyboard events into clicks on UI Buttons. Without it, **no UI button will ever respond**.

**2. Canvas.**
Right-click the Hierarchy → **UI → Canvas** (or create an empty object and add the `Canvas` component). Rename it `UICanvas`. Configure:

| Component | Setting |
| --- | --- |
| Rect Transform | (stretches to the screen automatically) |
| **Canvas** | Render Mode **Screen Space - Overlay**; Sorting Order **100**; Pixel Perfect off |
| **Canvas Scaler** | UI Scale Mode **Scale With Screen Size**; Reference Resolution **X 1080, Y 1920**; Screen Match Mode **Match Width Or Height**; Match **0.5** |
| **Graphic Raycaster** | default |
| **UIManager** (script) | add now; fields will be assigned as you build each panel |

Why 1080×1920 reference and Match 0.5? The UI was designed in a 1080×1920 virtual canvas. On a 540×960 window, the Canvas Scaler scales everything by 0.5 uniformly. "Match 0.5" balances width and height scaling so different aspect ratios keep the UI usable. **Screen Space - Overlay** draws the UI on top of everything at a fixed sorting order (100), independent of the camera.

**3. Create each panel root as an empty child of `UICanvas`.**
Add a `CanvasGroup` to each. In Rect Transform click the grid-square anchor preset **"Stretch"** (top-left of the anchor presets, hold Alt+Shift or set Anchor Min (0,0), Anchor Max (1,1), Left/Top/Right/Bottom offsets 0, Pivot (0.5, 0.5)). Then set the initial CanvasGroup values:

| Panel root | CanvasGroup Alpha | Interactable | Blocks Raycasts |
| --- | --- | --- | --- |
| `MainMenu` | 1 | on | on |
| `HUD` | 0 | off | off |
| `Countdown` | 0 | off | off |
| `PausePanel` | 0 | off | off |
| `GameOverPanel` | 0 | off | off |

**4. Create the children using these three element techniques:**

- **Rounded panels & pills** (`Veil` is a plain Image): **UI → Image**, assign sprite `ui_round`, set **Image Type = Sliced** (because `ui_round.png` has a 40-px border, the corners stay round at any size), set the colour, set Rect Transform anchor/pivot to center (0.5, 0.5), set Anchored Position and Width/Height from Part B. For full-screen dim/veil layers use the **Stretch** preset instead of a fixed size and set **Raycast Target** on for `Dim` layers (so clicks cannot fall through to buttons behind the panel) and off for `Veil` and `Shadow`.
- **Text labels** (`TextMeshPro - Text (UI)` / **UI → Text - TextMeshPro**): set **Font Asset = LiberationSans SDF**, **Font Style = Bold**, **Font Size**, **Alignment = Center/Middle**, **Enable Wrapping = off** (Unity 6: Text Wrapping Mode = No Wrap), **Overflow = Overflow**, **Character Spacing** from Part B, **Raycast Target = off**. For the "outlined" texts (title top/bottom, tagline, hint, HUD score, countdown) also set **Material = `Assets/UI/Materials/TMP_Outline.mat`**; their colour is set on the component (`TextMeshProUGUI.color`), which tints the face while the outline stays navy.
- **Buttons**: **UI → Button - TextMeshPro** (or build from an Image + Button). For every button:
  - The root Image uses sprite `ui_round`, **Image Type = Sliced** (or `ui_circle`, Simple, for the HUD pause button), the background colour from Part B, **Raycast Target on**.
  - Button component: **Transition = None** (no built-in tint; `UIButtonEffects` handles the feedback), **Target Graphic** = root Image, **Navigation** default is fine.
  - Add **`UIButtonEffects`**: Hover Scale **1.07**, Press Scale **0.94**, Hover Tilt **2.2**, Animation Speed **16**, Effect Enabled on.
  - Replace the button's label with a TMP text child named exactly `Label` using Part B's value (the label text has Raycast Target off).
  - For the **toggle pills** (`SoundToggle`, `MusicToggle` on MainMenu and PausePanel): background colour `(0.06, 0.12, 0.24, 0.78)` on MainMenu and `(0.06, 0.12, 0.24, 0.96)` on PausePanel; child `Icon` (Image, `icon_sound_on` or `icon_music_on`, anchored position (−78, 0), size 56×56, Raycast Target off); child `Label` (font size 32, at (30, 2), size 140×50, spacing 1).

**5. Build in this order (details for every element are in Part B):**

1. `MainMenu`: `Veil`, `TitleTop`, `TitleBottom`, `Tagline`, `BestPill` → `BestText`, `PlayButton` → `Label`, `QuitButton` → `Label`, `SoundToggle` → `Icon` + `Label`, `MusicToggle` → `Icon` + `Label`, `Hint`.
2. `HUD`: `ScoreText`, `PauseButton` (anchored top-right) → `Icon`.
3. `Countdown`: `CountdownText`.
4. `PausePanel`: `Dim`, `Shadow`, `Card` → `Title`, `ResumeButton` → `Label`, `RestartButton` → `Label`, `MenuButton` → `Label`, `SoundToggle` → `Icon` + `Label`, `MusicToggle` → `Icon` + `Label`.
5. `GameOverPanel`: `Dim`, `Shadow`, `Card` → `Title`, `NewBestBadge` → `BadgeText`, `ScoreLabel`, `ScoreValue`, `BestLabel`, `BestValue`, `RestartButton` → `Label`, `MenuButton` → `Label`.

> **Naming matters for the hand-wired references.** Use the exact child names in Part B because `UIManager` has fields to drag: `mainMenuGroup` (CanvasGroup on MainMenu), `menuHighScoreText` (BestText), `playButton`, `quitButton`, `hudGroup` (CanvasGroup on HUD), `scoreText` (ScoreText), `pauseButton`, `countdownGroup` (CanvasGroup on Countdown), `countdownText` (CountdownText), `pauseGroup` (PausePanel CanvasGroup), `resumeButton`, `pauseRestartButton`, `pauseMenuButton`, `gameOverGroup` (GameOverPanel CanvasGroup), `gameOverCard` (the Card RectTransform), `gameOverScoreText` (ScoreValue), `gameOverBestText` (BestValue), `newBestBadge` (GameObject), `gameOverRestartButton`, `gameOverMenuButton`. The sound/music buttons and icons are arrays of 2 each (MainMenu's and PausePanel's): drag both `SoundToggle` buttons into `soundButtons`, both `MusicToggle` into `musicButtons`, all four `Icon` Images into `soundIcons`/`musicIcons` in the same order (element 0 = MainMenu, element 1 = PausePanel). Set `soundOnSprite` → `icon_sound_on`, `soundOffSprite` → `icon_sound_off`, `musicOnSprite` → `icon_music_on`, `musicOffSprite` → `icon_music_off`; `countdownColor` white, `goColor` RGB `(1, 0.82, 0.25)`; `panelFadeDuration` 0.3.
>
> **The Game Over badge starts inactive:** select `NewBestBadge` and untick its checkbox at the top-left of the Inspector (it is still findable by `UIManager`/the builder; `ShowGameOver` toggles it). Hidden panels remain active in the Hierarchy with CanvasGroup alpha 0.

**6. Save the scene.**

### Why these choices?
- **One Canvas** for everything avoids sorting-order bugs between multiple canvases. The panels inside it are drawn in sibling order: in the builder the order is `MainMenu`, `HUD`, `Countdown`, `PausePanel`, `GameOverPanel` (later siblings draw on top). Pause and Game Over must draw above the HUD, which they do.
- **CanvasGroup everywhere** means panels are faded, not toggled, which is what makes the menu → countdown transition smooth.
- **Anchor top-right for the pause button** (anchor and pivot (1,1), anchored position (−95, −95), size 112×112) keeps it 95 px from the top-right corner on any screen size or aspect ratio. Everything else is centred (anchor and pivot (0.5, 0.5)).
- **Buttons use `Transition = None`** rather than Unity's built-in Color Tint, because the custom `UIButtonEffects` script provides the hover/press animation and we do not want the two fighting over the Image color.
- **`Shadow` is sibling *before* `Card`** in both pause and game-over panels, so the shadow draws behind the card (shifted down 14 px).
- **`Dim` layers have Raycast Target on** so the rest of the screen cannot be clicked while a modal panel is open (the pause panel is inside the page that covers the HUD; the HUD's pause button cannot be clicked while the pause panel is open).
- **`Veil`** on the main menu is just a subtle dark-blue tint at 20% alpha over the whole screen to make white text easier to read; it is not a popup, so it does not block raycasts.

Exact colours, font sizes, spacings, positions and sizes for each element are in the UI section of [Part B](#part-b--complete-gameobject-reference). If you prefer to see how the builder creates all of this in code, read `BuildUI()` and its helpers `CreateUI`, `Stretch`, `CenterElement`, `CreateImage`, `CreateRoundedPanel`, `CreateText`, `CreateButton` and `CreateTogglePill` in `FloppyBirdProjectBuilder.cs`.

### Verify
With the scene not playing, the Game view shows only the Main Menu (the other panels have alpha 0). The title should be "FLOPPY" in white and "BIRD" in yellow with a navy outline; PLAY is a yellow rounded button; QUIT is slate; SOUND/MUSIC pills appear below; the hint sits at the bottom. If your text is tiny/misplaced, compare the Rect Transform anchor/pivot and anchored position with Part B.

---

## Step 18 — Wire everything, set up the build, test and ship

### Goal
Connect the scene's GameManager to all systems, register the scene, play it, verify it, and build it.

### Do this

**1. Wire `Managers → GameManager`.** Select `Managers` and drag the scene objects into the `GameManager` fields:

| GameManager field | Drag this object | What it grabs |
| --- | --- | --- |
| Bird | `Gameplay/Bird` | `Bird` component |
| Pipe Spawner | `Gameplay/PipeSpawner` | `PipeSpawner` component |
| Score Manager | `Managers` | `ScoreManager` component |
| Audio Manager | `Managers` | `AudioManager` component |
| UI Manager | `UICanvas` | `UIManager` component |
| Camera Shake | `Main Camera` | `CameraShake` component |
| Hit Particles | `Gameplay/HitParticles` | `ParticleSystem` component |
| Countdown Step | `0.62` | |
| Death Delay | `0.85` | |

**2. Double-check every reference in the scene** (the most common source of `NullReferenceException` is one empty slot):

- `Managers → AudioManager`: both sources, seven clips, volumes, keys.
- `Managers → ScoreManager`: key `HighScore`.
- `Gameplay/PipeSpawner → PipeSpawner`: `Pipe.prefab`, camera, numbers.
- `Gameplay/Bird`: prefab components + Bird fields.
- `UICanvas → UIManager`: every field from Step 17.
- `Main Camera`: `CameraShake` values.

**3. Save the scene.** Set the Game view to **Portrait 9:16** (540×960).

**4. Press Play ▶.** You should see:
- the main menu with the bird hovering and backgrounds scrolling;
- music (if enabled in PlayerPrefs);
- clicking **PLAY** fades the menu out, shows "3", "2", "1", "GO!", then the HUD pops in and the bird starts to fall with pipes approaching from the right.

Stop Play mode and run through **Part E — Testing guide** in full.

**5. Register the scene in the build list.**
- **File → Build Profiles** (Unity 6) or **File → Build Settings** (older layout).
- **Scene List → Add Open Scenes** — make sure only `Assets/Scenes/Game.unity` is checked. Remove the template `SampleScene` if it is still listed.

**6. Player settings worth confirming once more** (from Step 1): product `Floppy Bird`, 540×960 windowed, resizable, run in background, portrait orientation.

**7. Build a standalone player.**
- In **Build Profiles**, select your platform (e.g. **Windows/macOS/Linux → macOS** or **Windows**), choose an output folder (this repo's test build went to `Builds/macOS/`), and click **Build**.
- Run the built app. If macOS blocks it because the app is unsigned/not notarized: right-click the app → **Open**.
- Because every texture, font and clip is referenced by the scene and prefabs, they are all included in the player. The `Assets/Editor` scripts (the builder) and the `com.unity.pipeline` package are **not** included in player builds — the Unity build log even lists `com.unity.pipeline` as excluded. If you remove `com.unity.pipeline` from `Packages/manifest.json`, the game still works identically.

### Why this is the finish line
At this point the scene contains no magic: every behaviour you see traces back to one of the eleven scripts in Part C, and every number traces back to the Inspector values in Part B. If you change a value in Part B, you understand which script reads it and why.

### Verify
Run the checklist in [Part E](#part-e--testing-guide). The Console should stay clean (no red errors) for the whole session.

---

# Part B — Complete GameObject reference

This part is the **single source of truth** for every object in `Assets/Scenes/Game.unity` and the two prefabs. If your project differs from anything here, the tables below are what the finished project actually contains (every value was read back from the generated scene/prefabs).

**How to read the tables**

- **Position / Rotation / Scale** are the Transform (Rect Transform for UI) values shown in the Inspector. For children, position is the **local** position relative to the parent. Rotation is XYZ Euler degrees; scale is local XYZ.
- **RGBA colours** are written as `(R, G, B, A)` in 0–1 floats, with the hex code where helpful. Unity's colour picker accepts 0–255 values, so multiply by 255.
- **"Default"** for a component module means "everything not listed stays at Unity's default".
- Scene units are "world units": 1 unit = 100 pixels for normal sprites, 32 pixels for pipe sprites. The camera shows x ∈ [−2.8125, +2.8125], y ∈ [−5, +5] at 9:16.

## B.1 Scene hierarchy

```
Game.unity
├── Main Camera                     Camera, AudioListener, UniversalAdditionalCameraData, CameraShake
├── Background                      (empty transform)
│   ├── Sky                         SpriteRenderer
│   ├── Clouds                      BackgroundScroller
│   │   ├── Clouds_A                SpriteRenderer
│   │   └── Clouds_B                SpriteRenderer
│   ├── City                        BackgroundScroller
│   │   ├── City_A                  SpriteRenderer
│   │   └── City_B                  SpriteRenderer
│   └── Ground [Ground]             BackgroundScroller, BoxCollider2D
│       ├── Ground_A                SpriteRenderer
│       └── Ground_B                SpriteRenderer
├── Gameplay                        (empty transform)
│   ├── Bird [Bird]                 SpriteRenderer, Rigidbody2D, CircleCollider2D, Animator, Bird
│   ├── PipeSpawner                 PipeSpawner
│   └── HitParticles                ParticleSystem
├── Managers                        AudioManager, ScoreManager, GameManager
│   ├── MusicSource                 AudioSource
│   └── SfxSource                   AudioSource
├── UICanvas                        Canvas, CanvasScaler, GraphicRaycaster, UIManager
│   ├── MainMenu                    CanvasGroup
│   │   ├── Veil                    Image
│   │   ├── TitleTop                TextMeshProUGUI
│   │   ├── TitleBottom             TextMeshProUGUI
│   │   ├── Tagline                 TextMeshProUGUI
│   │   ├── BestPill                Image (sliced ui_round)
│   │   │   └── BestText            TextMeshProUGUI
│   │   ├── PlayButton              Image, Button, UIButtonEffects
│   │   │   └── Label               TextMeshProUGUI
│   │   ├── QuitButton              Image, Button, UIButtonEffects
│   │   │   └── Label               TextMeshProUGUI
│   │   ├── SoundToggle             Image, Button, UIButtonEffects
│   │   │   ├── Icon                Image
│   │   │   └── Label               TextMeshProUGUI
│   │   ├── MusicToggle             Image, Button, UIButtonEffects
│   │   │   ├── Icon                Image
│   │   │   └── Label               TextMeshProUGUI
│   │   └── Hint                    TextMeshProUGUI
│   ├── HUD                         CanvasGroup
│   │   ├── ScoreText               TextMeshProUGUI
│   │   └── PauseButton             Image, Button, UIButtonEffects
│   │       └── Icon                Image
│   ├── Countdown                   CanvasGroup
│   │   └── CountdownText           TextMeshProUGUI
│   ├── PausePanel                  CanvasGroup
│   │   ├── Dim                     Image
│   │   ├── Shadow                  Image (sliced ui_round)
│   │   └── Card                    Image (sliced ui_round)
│   │       ├── Title               TextMeshProUGUI
│   │       ├── ResumeButton        Image, Button, UIButtonEffects → Label
│   │       ├── RestartButton       Image, Button, UIButtonEffects → Label
│   │       ├── MenuButton          Image, Button, UIButtonEffects → Label
│   │       ├── SoundToggle         Image, Button, UIButtonEffects → Icon, Label
│   │       └── MusicToggle         Image, Button, UIButtonEffects → Icon, Label
│   └── GameOverPanel               CanvasGroup
│       ├── Dim                     Image
│       ├── Shadow                  Image (sliced ui_round)
│       └── Card                    Image (sliced ui_round)
│           ├── Title               TextMeshProUGUI
│           ├── NewBestBadge        Image (sliced ui_round) [inactive by default]
│           │   └── BadgeText       TextMeshProUGUI
│           ├── ScoreLabel          TextMeshProUGUI
│           ├── ScoreValue          TextMeshProUGUI
│           ├── BestLabel           TextMeshProUGUI
│           ├── BestValue           TextMeshProUGUI
│           ├── RestartButton       Image, Button, UIButtonEffects → Label
│           └── MenuButton          Image, Button, UIButtonEffects → Label
└── EventSystem                     EventSystem, InputSystemUIInputModule
```

(`[Ground]` / `[Bird]` mark the object's Tag where it differs from `Untagged`.)

## B.2 Project-wide settings

| Setting | Value |
| --- | --- |
| Unity version | 6000.7.1f1 |
| Render pipeline | Universal Render Pipeline (URP) with the 2D Renderer (`Assets/Settings/Renderer2D.asset`) |
| Color space | Linear |
| Active input handling | Input System Package (New) — `activeInputHandler: 1` |
| Product name / Company | `Floppy Bird` / `FloppyBird` |
| Default window | 540 × 960, Windowed, resizable; Run In Background on; Auto Rotation: Portrait |
| Scenes in build | `Assets/Scenes/Game.unity` only |
| Physics 2D | Gravity (0, −9.81); simulation in FixedUpdate at 0.02 s; layer collision matrix all on |
| Audio | Two AudioSources on the Managers children (2D, spatialBlend 0) |

**Tags** (`ProjectSettings/TagManager.asset`): built-ins plus `Pipe`, `Ground`, `Bird`, `ScoreZone`.

| Tag | Used on | Read by |
| --- | --- | --- |
| `Untagged` | Everything else | — |
| `MainCamera` | `Main Camera` | `Camera.main` (fallback in `PipeSpawner`) |
| `Pipe` | `Pipe` root, `TopCap`, `TopBody`, `BottomCap`, `BottomBody` | `Bird.OnCollisionEnter2D` |
| `Ground` | `Ground` | `Bird.OnCollisionEnter2D` |
| `Bird` | `Bird` prefab/scene instance | `ScoreTrigger.OnTriggerEnter2D` |
| `ScoreZone` | `ScoreZone` (child of `Pipe`) | Informational only |

**Layers:**

| Index | Name | Used on |
| --- | --- | --- |
| 0 | Default | Everything not listed below, including the entire UI |
| 8 | Pipe | `Pipe` root and its five children (prefab) |
| 9 | Ground | `Ground` (not its children) |
| 10 | Bird | `Bird` prefab/scene instance |

**Sprite sorting orders** (all sprites are on sorting layer `Default`, using one shared material `Assets/Materials/SpriteUnlit.mat`):

| Sorting order | Objects |
| --- | --- |
| −100 | `Background/Sky` |
| −80 | `Background/Clouds/Clouds_A`, `Clouds_B` |
| −60 | `Background/City/City_A`, `City_B` |
| 0 | The four pipe parts (`TopCap`, `TopBody`, `BottomCap`, `BottomBody`) |
| 5 | `Background/Ground/Ground_A`, `Ground_B` — in front of the pipes, behind the bird |
| 10 | `Bird` |
| 20 | `Gameplay/HitParticles` (ParticleSystemRenderer) |

**Named colours used by the UI** (from `FloppyBirdProjectBuilder.Hex`):

| Name | Hex | RGBA (0–1) |
| --- | --- | --- |
| Yellow | `#FFD140` | (1, 0.82, 0.25, 1) |
| DarkBrown | `#4A2E0A` | (0.290, 0.180, 0.039, 1) |
| Navy | `#22355C` | (0.133, 0.208, 0.361, 1) |
| DeepNavy | `#1A2947` | (0.102, 0.161, 0.278, 1) — also the TMP outline colour |
| Blue | `#3D8FD9` | (0.239, 0.561, 0.851, 1) |
| Slate | `#384D73` | (0.220, 0.302, 0.451, 1) |
| Cream | `#FFF7E3` | (1, 0.969, 0.890, 1) |
| Coral | `#E0503A` | (0.878, 0.314, 0.227, 1) |
| MutedLabel | `#8A7A62` | (0.541, 0.478, 0.384, 1) |

---

## B.3 Scene objects (world space)

### `Main Camera`

**Purpose:** the single orthographic 2D camera; also the audio listener and the home of the crash camera shake.

| | |
| --- | --- |
| **Position** | (0, 0, −10) |
| **Rotation** | (0, 0, 0) |
| **Scale** | (1, 1, 1) |
| **Tag / Layer** | `MainCamera` / Default (0) |

| Component | Values |
| --- | --- |
| **Camera** | Projection **Orthographic**; Size **5**; Near Clip Plane 0.1; Far Clip Plane 100; Clear Flags **Solid Color**; Background `(0.36, 0.72, 0.93, 1)` sky blue; Culling Mask Everything (−1); HDR off; MSAA off; Depth −1; Target Texture None |
| **AudioListener** | default (one listener in the scene) |
| **UniversalAdditionalCameraData** | defaults (Render Post-Processing off, Render Shadows off, etc.) |
| **CameraShake** (script) | `magnitude` **0.26**; `duration` **0.3** |

`CameraShake` has no other Inspector fields. Its rest position is cached in `Awake()` from `transform.localPosition` (the camera is a root object, so local = world position (0, 0, −10)).

**Why z = −10?** The camera looks down +Z; sprites live at z = 0; the near clip plane is 0.1 and the far plane 100, so z = −10 puts the sprites 10 units in front of the camera, comfortably inside [0.1, 100].

---

### `Background`

**Purpose:** empty parent that groups the four backdrop layers so the Hierarchy stays tidy.

| | |
| --- | --- |
| **Position / Rotation / Scale** | (0, 0, 0) / (0, 0, 0) / (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |
| **Components** | Transform only |

---

### `Background/Sky`

**Purpose:** full-screen vertical sky gradient behind everything.

| | |
| --- | --- |
| **Local Position** | (0, 0.65, 0) |
| **Local Rotation** | (0, 0, 0) |
| **Local Scale** | (200, 2.2, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Values |
| --- | --- |
| **SpriteRenderer** | Sprite `sky_gradient` (16×512 px, 100 PPU → 0.16 × 5.12 world); Material `SpriteUnlit`; Color `(1, 1, 1, 1)`; **Sorting Order −100**; Draw Mode Simple; Flip X/Y off |

Scaled size: `0.16 × 200 = 32` wide, `5.12 × 2.2 = 11.264` tall, centred at y = 0.65 → covers y from **−4.982** to **+6.282** and x from −16 to +16. That is several times bigger than the 5.625 × 10 camera view, so no matter how the window is resized the sky never runs out. It never moves (no `BackgroundScroller`).

---

### `Background/Clouds`

**Purpose:** parent + scroller for the slowest parallax layer (drifting clouds).

| | |
| --- | --- |
| **Local Position** | (0, 2.35, 0) |
| **Local Rotation** | (0, 0, 0) |
| **Local Scale** | (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Values |
| --- | --- |
| **BackgroundScroller** (script) | `layerWidth` **15.36**; `speed` **0.32** |

#### `Background/Clouds/Clouds_A` and `Clouds_B`

| | `Clouds_A` | `Clouds_B` |
| --- | --- | --- |
| **Local Position** | (0, 0, 0) | (**15.36**, 0, 0) |
| **Local Rotation** | (0, 0, 0) | (0, 0, 0) |
| **Local Scale** | (1, 1, 1) | (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) | Untagged / Default (0) |

| Component | Values (both) |
| --- | --- |
| **SpriteRenderer** | Sprite `clouds` (1536×320 px, 100 PPU → 15.36 × 3.20 world); Material `SpriteUnlit`; Color white; **Sorting Order −80**; Draw Mode Simple |

The two copies are identical and sit exactly `layerWidth` = 15.36 apart. The parent starts at x = 0 and moves left at 0.32 u/s (≈ 48 s per wrap); when its x reaches −15.36 it snaps back to 0. In world space the children (with the parent at x = 0) cover x from −7.68 to +7.68 (`_A`) and +7.68 to +23.04 (`_B`) — far more than the visible [−2.8125, +2.8125].

---

### `Background/City`

**Purpose:** parent + scroller for the mid-speed parallax layer (city skyline).

| | |
| --- | --- |
| **Local Position** | (0, −2.18, 0) |
| **Local Rotation** | (0, 0, 0) |
| **Local Scale** | (1, **1.35**, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Values |
| --- | --- |
| **BackgroundScroller** (script) | `layerWidth` **15.36**; `speed` **0.75** |

#### `Background/City/City_A` and `City_B`

| | `City_A` | `City_B` |
| --- | --- | --- |
| **Local Position** | (0, 0, 0) | (**15.36**, 0, 0) |
| **Local Rotation** | (0, 0, 0) | (0, 0, 0) |
| **Local Scale** | (1, 1, 1) | (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) | Untagged / Default (0) |

| Component | Values (both) |
| --- | --- |
| **SpriteRenderer** | Sprite `city` (1536×240 px → 15.36 × 2.40 world); Material `SpriteUnlit`; Color white; **Sorting Order −60**; Draw Mode Simple |

The parent's scale (1, 1.35, 1) stretches the skyline vertically: rendered height 2.40 × 1.35 = **3.24**, centred at y = −2.18, so it spans y from **−3.80** (the ground's top edge — the skyline grows out of the grass) to **−0.56**. Horizontal scale is 1, so `layerWidth = 15.36` is still the exact wrap distance.

---

### `Background/Ground`

**Purpose:** the scrolling grass strip; also the solid floor collider the bird dies on.

| | |
| --- | --- |
| **Local Position** | (0, −4.45, 0) |
| **Local Rotation** | (0, 0, 0) |
| **Local Scale** | (1, 1, 1) |
| **Tag / Layer** | **`Ground`** / **Ground (9)** |

| Component | Values |
| --- | --- |
| **BackgroundScroller** (script) | `layerWidth` **15.36**; `speed` **2.6** |
| **Box Collider 2D** | Size **(44, 1.3)**; Offset (0, 0); Is Trigger off; Material None; Edge Radius 0 |

#### `Background/Ground/Ground_A` and `Ground_B`

| | `Ground_A` | `Ground_B` |
| --- | --- | --- |
| **Local Position** | (0, 0, 0) | (**15.36**, 0, 0) |
| **Local Rotation** | (0, 0, 0) | (0, 0, 0) |
| **Local Scale** | (1, 1, 1) | (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) | Untagged / Default (0) |

| Component | Values (both) |
| --- | --- |
| **SpriteRenderer** | Sprite `ground` (1536×130 px → 15.36 × 1.30 world); Material `SpriteUnlit`; Color white; **Sorting Order 5**; Draw Mode Simple |

- The parent's centre is at y = −4.45 and the art is 1.30 tall, so the **top of the grass is at y = −4.45 + 0.65 = −3.80** and the bottom is at −5.10. The bird can never be seen below −3.8 except for its bottom edge during the death fall.
- The 44-wide BoxCollider2D is on the **parent**, so it travels with the scroll and snaps back with it. Because it is 44 wide (≈ 22 to each side of the parent), there is always solid floor under the visible screen at every phase of the wrap: parent x ∈ [−15.36, 0] → collider x ∈ [−37.36, +22] at its extremes.
- Scrolling at **2.6 u/s** matches the pipe speed (`PipeSpawner.pipeSpeed = 2.6`), so the grass appears glued to the same world the pipes live in.
- Sorting order **5** makes the ground draw **in front of the pipes (order 0)**. Pipe shafts extend below the screen (`bottomExitY = −6.6`), so their lower ends disappear behind the grass instead of covering it. The bird (order 10) still draws in front of the grass.

---

### `Gameplay`

**Purpose:** empty parent grouping gameplay objects.

| | |
| --- | --- |
| **Position / Rotation / Scale** | (0, 0, 0) / (0, 0, 0) / (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |
| **Components** | Transform only |

---

### `Gameplay/Bird`

**Purpose:** the player's bird. It is an instance of `Assets/Prefabs/Bird.prefab` placed in the scene.

| | |
| --- | --- |
| **Position** | (−1.2, 0.5, 0) (equals `Bird.startPosition`) |
| **Rotation** | (0, 0, 0) |
| **Scale** | (1, 1, 1) |
| **Tag / Layer** | **`Bird`** / **Bird (10)** |

| Component | Values |
| --- | --- |
| **Sprite Renderer** | Sprite `bird_mid` (96×72 px, 100 PPU → 0.96 × 0.72 world); Material `SpriteUnlit`; Color white; **Sorting Order 10**; Draw Mode Simple; Flip X/Y off |
| **Rigidbody 2D** | Body Type **Dynamic**; Mass **1**; Linear Damping **0**; Angular Damping **0**; Gravity Scale **3** (prefab value; runtime: 0 in Awake, becomes 3 at `BeginFlight()`); Constraints **Freeze Rotation Z** (`freezeRotation = true`); Collision Detection **Continuous**; Interpolate **Interpolate**; **Simulated off** until `BeginFlight()` sets it on; Sleeping Mode default (Start Awake); Info: gravity is `3 × (0, −9.81) = (0, −29.43)` units/s² while flying |
| **Circle Collider 2D** | Radius **0.24**; Offset **(0.03, −0.02)**; Is Trigger off; Material None |
| **Animator** | Controller `Assets/Animations/Bird.controller`; Avatar None; Apply Root Motion off; Update Mode Normal; Culling Mode **Always Animate** |
| **Bird** (script) | see table below |

**Bird (script) serialized fields:**

| Field | Group | Value | Meaning |
| --- | --- | --- | --- |
| `flapVelocity` | Flight | **6.2** | Upward velocity set on every flap (units/s) |
| `gravityScale` | Flight | **3** | Gravity multiplier while flying |
| `maxFallSpeed` | Flight | **−9.5** | Terminal falling velocity (units/s) |
| `deathBounceVelocity` | Flight | **2** | Upward bounce after hitting a pipe |
| `upwardAngle` | Rotation | **28** | Nose-up Z angle (degrees) while rising |
| `downwardAngle` | Rotation | **−78** | Maximum nose-down Z angle |
| `fallTiltMultiplier` | Rotation | **8.5** | Target angle = fall speed × this, clamped to `downwardAngle` |
| `rotationSpeedUp` | Rotation | **16** | Ease speed toward nose-up |
| `rotationSpeedDown` | Rotation | **5.5** | Ease speed toward nose-down |
| `startPosition` | Idle Hover | **(−1.2, 0.5)** | Hover centre used by `ResetBird` / idle hover |
| `idleBobSpeed` | Idle Hover | **3.6** | Sine speed (rad/s) of the hover bob |
| `idleBobHeight` | Idle Hover | **0.14** | Bob amplitude in units |
| `idleTiltDegrees` | Idle Hover | **7** | Idle tilt amplitude in degrees |

**How it behaves at runtime**

- On the menu/countdown: `ResetBird()` makes it hover around (−1.2, 0.5). Position y = 0.5 + sin(t × 3.6) × 0.14; rotation Z = cos(t × 3.6) × 7°. The Rigidbody2D is non-simulated during this.
- On "GO!": `BeginFlight()` enables simulation, syncs the Rigidbody's position to the Transform, sets Gravity Scale = 3 and zeroes velocity. `EnableControl()` allows flapping.
- While flying: each flap sets `linearVelocity = (0, 6.2)` and triggers the `Flap` animation. `FixedUpdate` clamps falling speed to −9.5. `Update` rotates toward +28° while rising, otherwise toward `clamp(velocity.y × 8.5, −78, 0)°`.
- On collision with `Pipe`: `Die(hitPoint, bounce: true)` → `Hit` event; if a pipe, velocity is set to `(0, 2)` for a little bounce. On collision with `Ground`: `Die(hitPoint, bounce: false)`. After death the bird keeps tumbling nose-down until the GameManager sets `Time.timeScale = 0`.
- The `Hit` event's `Vector2` payload is the first contact point (`collision.GetContact(0).point`), which the GameManager uses to position the particle burst.

---

### `Gameplay/PipeSpawner`

**Purpose:** the invisible factory that creates pipe pairs at the right edge and cleans them up on the left.

| | |
| --- | --- |
| **Position / Rotation / Scale** | (0, 0, 0) / (0, 0, 0) / (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Values |
| --- | --- |
| **PipeSpawner** (script) | see table |

| Field | Value | Meaning |
| --- | --- | --- |
| `pipePrefab` | `Assets/Prefabs/Pipe.prefab` (its `Pipe` component) | What to instantiate |
| `spawnInterval` | **1.35** | Seconds between pipe spawns |
| `pipeSpeed` | **2.6** | Leftward speed passed to each pipe (units/s) |
| `gapSize` | **2.65** | Vertical opening in the pipe pair (units) |
| `minGapY` | **−1.05** | Lowest allowed gap centre Y |
| `maxGapY` | **2.35** | Highest allowed gap centre Y |
| `maxGapShift` | **1.45** | Max difference between consecutive gap centres |
| `spawnMargin` | **1.7** | Spawn this far beyond the camera's right edge |
| `destroyMargin` | **2.4** | Destroy this far beyond the camera's left edge |
| `worldCamera` | `Main Camera` | Camera used to compute screen edges (falls back to `Camera.main` if empty) |

**Runtime-derived values** (computed by `RecalculateBounds()` from the camera; camera half-width at 9:16 is 2.8125):

- `spawnX = 0 + 2.8125 + 1.7 = 4.5125` (just right of the visible edge at +2.8125)
- `destroyX = 0 − 2.8125 − 2.4 = −5.2125` (well left of the visible edge at −2.8125)
- First pipe of a round spawns at `_spawnX` immediately when `StartSpawning()` is called (timer = 0), with the previous gap seeded at y = 0.4.
- Each spawned pipe is parented to the `PipeSpawner` object in the Hierarchy (so live pipes appear as `Gameplay/PipeSpawner/Pipe (Clone)`).

**Geometry of a gap (default values):**
- `minGapY = −1.05` → gap bottom at −2.375, i.e. 1.425 units above the ground top (−3.8).
- `maxGapY = +2.35` → gap top at +3.675, leaving 1.325 units to the top of the screen (+5).
- Every gap is thus fully reachable; `maxGapShift = 1.45` guarantees the bird never has to move more than 1.45 units (plus half a gap's width to fit through) between consecutive pipes.

---

### `Gameplay/HitParticles`

**Purpose:** a one-shot burst of sparks played at the collision point on every crash (moved there by `GameManager.HandleBirdHit`).

| | |
| --- | --- |
| **Position** | (0, 0, 0) at rest; `HandleBirdHit` sets it to `(hitPoint.x, hitPoint.y, 0)` before calling `Play()` |
| **Rotation** | (0, 0, 0) |
| **Scale** | (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |

**Particle System (Main module):**

| Setting | Value |
| --- | --- |
| Duration | 0.25 |
| Looping | **off** |
| Play On Awake | **off** |
| Start Delay | 0 |
| Start Lifetime | Random Between Two Constants: **0.28** – **0.52** s |
| Start Speed | Random Between Two Constants: **2.6** – **5.2** u/s |
| 3D Start Size | off (uses Start Size) |
| Start Size | Random Between Two Constants: **0.10** – **0.22** |
| 3D Start Rotation | off (uses Start Rotation) |
| Start Rotation | Random Between Two Constants: **0** – **6.283** rad (0–360°) |
| Flip Rotation | 0 |
| Start Color | Random Between Two Colors: **(1, 0.9, 0.35, 1)** golden and **(1, 0.6, 0.15, 1)** orange |
| Gravity Modifier | **1.1** |
| Simulation Space | **World** |
| Simulation Speed | 1 |
| Delta Time | Scaled |
| Scaling Mode | Hierarchy |
| Play On Awake / Emitter Velocity | Emitter Velocity: Rigidbody (default, irrelevant here) |
| Max Particles | **60** |
| Auto Random Seed | on |

**Emission module:** enabled; Rate over Time **0**; one **Burst** at Time **0** with Count **18** (Cycle Count 1, Interval 0.0001, Probability 1 — Unity's defaults for a burst).

**Shape module:** enabled; Shape **Circle**; Radius **0.08**; Radius Thickness **1**; Angle 25° (default, unused for Circle); Position (0,0,0); Rotation (0,0,0); Scale (1,1,1).

**Color over Lifetime module:** enabled; gradient colour keys white at 0% and 100%; alpha keys **1 at 0%**, **1 at 60%**, **0 at 100%** (not looping the gradient).

**Size over Lifetime module:** enabled; Separate Axes off; Size curve from **1** at t = 0 to **0.15** at t = 1 (reduces the particle to 15% of its start size by the end of its life).

**Other modules** (Velocity over Lifetime, Limit Velocity, Inherit Velocity, Lifetime by Emitter Speed, Force over Lifetime, External Forces, Noise, Collision, Triggers, Sub Emitters, Texture Sheet Animation, Lights, Trails, Renderer other settings): all **off / default**.

**Particle System Renderer component:**

| Setting | Value |
| --- | --- |
| Render Mode | **Billboard** |
| Material | `Assets/Materials/ParticleSpark.mat` (URP `Sprite-Unlit-Default`, white) |
| Sorting Layer | Default |
| Sorting Order / Order in Layer | **20** |
| Render Alignment | View |
| Normals | default |

---

### `Managers`

**Purpose:** hosts the three central control scripts (`AudioManager`, `ScoreManager`, `GameManager`) and parents the two AudioSources.

| | |
| --- | --- |
| **Position / Rotation / Scale** | (0, 0, 0) / (0, 0, 0) / (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Serialized values |
| --- | --- |
| **AudioManager** | `sfxSource` = `Managers/SfxSource`; `musicSource` = `Managers/MusicSource`; `wingClip` = `Audio/wing.wav`; `pointClip` = `Audio/point.wav`; `hitClip` = `Audio/hit.wav`; `gameOverClip` = `Audio/gameover.wav`; `countdownClip` = `Audio/countdown.wav`; `goClip` = `Audio/go.wav`; `musicClip` = `Audio/music.wav`; `sfxVolume` = **0.85**; `musicVolume` = **0.38**; `soundPrefKey` = `SoundEnabled`; `musicPrefKey` = `MusicEnabled` |
| **ScoreManager** | `highScoreKey` = `HighScore` |
| **GameManager** | see table |

**GameManager (script) serialized fields:**

| Field | Group | Value (object or number) |
| --- | --- | --- |
| `bird` | Systems | `Gameplay/Bird` → `Bird` |
| `pipeSpawner` | Systems | `Gameplay/PipeSpawner` → `PipeSpawner` |
| `scoreManager` | Systems | `Managers` → `ScoreManager` |
| `audioManager` | Systems | `Managers` → `AudioManager` |
| `uiManager` | Systems | `UICanvas` → `UIManager` |
| `cameraShake` | Systems | `Main Camera` → `CameraShake` |
| `hitParticles` | Effects | `Gameplay/HitParticles` → `ParticleSystem` |
| `countdownStep` | Timing | **0.62** |
| `deathDelay` | Timing | **0.85** |

---

### `Managers/MusicSource`

**Purpose:** the looping background-music player.

| | |
| --- | --- |
| **Local Position / Rotation / Scale** | (0, 0, 0) / (0, 0, 0) / (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Values |
| --- | --- |
| **Audio Source** | AudioClip `Assets/Audio/music.wav`; Play On Awake **off**; Loop **on**; Volume **0.38**; Spatial Blend **0** (2D); Mute off; Priority 128; Pitch 1; Stereo Pan 0; Reverb Zone Mix 1; Doppler Level 1; Bypass Effects/Pause/Listener **off**; Rolloff Min 1 / Max 500; Output: Master |

`AudioManager.Awake()` re-applies `playOnAwake = false`, `loop = true`, `volume = musicVolume`, `spatialBlend = 0` and `clip = musicClip` at runtime, so the script's fields are authoritative even if the AudioSource Inspector differs.

---

### `Managers/SfxSource`

**Purpose:** the shared one-shot sound-effects player (flap, point, hit, game over, countdown, go).

| | |
| --- | --- |
| **Local Position / Rotation / Scale** | (0, 0, 0) / (0, 0, 0) / (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Values |
| --- | --- |
| **Audio Source** | AudioClip **None**; Play On Awake **off**; Loop **off**; Volume **0.85**; Spatial Blend **0** (2D); Mute off; Priority 128; Pitch 1; all effects off |

---

### `EventSystem`

**Purpose:** converts pointer/keyboard events into UI events (button clicks, hovers, presses).

| | |
| --- | --- |
| **Position / Rotation / Scale** | (0, 0, 0) / (0, 0, 0) / (1, 1, 1) |
| **Tag / Layer** | Untagged / Default (0) |

| Component | Values |
| --- | --- |
| **EventSystem** | First Selected **None**; Send Navigation Events on; **Deselect On Background Click on**; Pixel Drag Threshold 10 |
| **InputSystemUIInputModule** | Default UI input actions (Point, Left Click, Middle Click, Right Click, Scroll Wheel, Submit, Cancel, Move, Tracked Device…); Move Repeat Delay 0.5; Move Repeat Rate 0.1; XR Tracking Origin default |

There must be exactly **one** EventSystem in the scene. The UIManager clears the current selection after every button click (`ClearSelection()`), so pressing Space to flap can never "click" the previously clicked button again.

---

## B.4 Prefabs

### `Assets/Prefabs/Bird.prefab`

The prefab root is `Bird`; its Transform is at position (0, 0, 0), rotation (0, 0, 0), scale (1, 1, 1). The scene instance `Gameplay/Bird` is moved to (−1.2, 0.5, 0); nothing else differs.

| | |
| --- | --- |
| **Root** | `Bird` |
| **Tag / Layer** | **`Bird`** / **Bird (10)** |
| **Components** | Transform, SpriteRenderer, Rigidbody2D, CircleCollider2D, Animator, Bird |

| Component | Values |
| --- | --- |
| **SpriteRenderer** | Sprite `Assets/Sprites/Bird/bird_mid.png` (96×72 px, 100 PPU → 0.96 × 0.72 world); Material `Assets/Materials/SpriteUnlit.mat`; Color `(1, 1, 1, 1)`; Sorting Layer Default; **Sorting Order 10**; Draw Mode Simple; Flip X/Y off; Mask Interaction None; Sprite Sort Point Center |
| **Rigidbody2D** | Body Type **Dynamic**; Mass **1**; Linear Damping **0**; Angular Damping **0**; Gravity Scale **3**; Constraints **Freeze Rotation Z**; Collision Detection **Continuous**; Interpolate **Interpolate**; **Simulated off** (set true by `Bird.BeginFlight()`); Sleeping Mode Start Awake; Collision/Contact/Island/Queries layers default |
| **CircleCollider2D** | Radius **0.24**; Offset **(0.03, −0.02)**; Is Trigger off; Material None; Used By Effector off; Used By Composite off |
| **Animator** | Controller `Assets/Animations/Bird.controller`; Avatar None; Apply Root Motion **off**; Update Mode **Normal**; Culling Mode **Always Animate**; Parameter `Flap` (Trigger) |
| **Bird** | `flapVelocity` 6.2; `gravityScale` 3; `maxFallSpeed` −9.5; `deathBounceVelocity` 2; `upwardAngle` 28; `downwardAngle` −78; `fallTiltMultiplier` 8.5; `rotationSpeedUp` 16; `rotationSpeedDown` 5.5; `startPosition` (−1.2, 0.5); `idleBobSpeed` 3.6; `idleBobHeight` 0.14; `idleTiltDegrees` 7 |

**Animation clip details (`Assets/Animations/`):**

| Asset | Type | Loop | Sample rate | Keys (`SpriteRenderer.m_Sprite`) |
| --- | --- | --- | --- | --- |
| `BirdGlide.anim` | AnimationClip | **on** | 12 fps | t = 0.000 → `bird_mid` (single key, pose held; clip length 0.0833 s) |
| `BirdFlap.anim` | AnimationClip | off | 14 fps | t = 0.0000 → `bird_up`; t = 0.0714 (1/14) → `bird_mid`; t = 0.1429 (2/14) → `bird_down` (clip length ≈ 0.2143 s) |
| `Bird.controller` | AnimatorController | — | — | Parameter `Flap` (Trigger); states `Glide` (default, `BirdGlide`) and `Flap` (`BirdFlap`); transition `Any State → Flap`: condition `Flap`, Has Exit Time off, duration 0, Can Transition To Self on; transition `Flap → Glide`: Has Exit Time on, Exit Time 0.9, duration 0.04, no conditions |

**Why isn't the Animator on "Animate Physics"?** Rotation and sprite animation are cosmetic and updated in `Update` (every rendered frame), so the Normal update mode matches the script. The Rigidbody2D is the only thing running in `FixedUpdate`.

---

### `Assets/Prefabs/Pipe.prefab`

The prefab root is `Pipe` at local position (0, 0, 0), rotation (0, 0, 0), scale (1, 1, 1).

**Root `Pipe`**

| | |
| --- | --- |
| **Tag / Layer** | **`Pipe`** / **Pipe (8)** |
| **Components** | Transform, Rigidbody2D, Pipe |

| Component | Values |
| --- | --- |
| **Rigidbody2D** | Body Type **Kinematic**; Gravity Scale **0**; Simulated **on**; Constraints **Freeze Rotation Z**; Mass 1, Linear/Angular Damping defaults (unused for Kinematic); Interpolate None; Collision Detection Discrete |
| **Pipe** (script) | `speed` **2.6**; `destroyX` **−8** (both overwritten by `PipeSpawner` at spawn: 2.6 and −5.2125); `topExitY` **6.6**; `bottomExitY` **−6.6**; `capOverlap` **0.04**; `colliderWidthPadding` **0.06**; references: `topCap` → `TopCap` SpriteRenderer, `topBody` → `TopBody` SpriteRenderer, `bottomCap` → `BottomCap` SpriteRenderer, `bottomBody` → `BottomBody` SpriteRenderer, `topCapCollider` → `TopCap` BoxCollider2D, `topBodyCollider` → `TopBody` BoxCollider2D, `bottomCapCollider` → `BottomCap` BoxCollider2D, `bottomBodyCollider` → `BottomBody` BoxCollider2D, `scoreTrigger` → `ScoreZone` ScoreTrigger |

**Children of `Pipe`** (all are Tag **`Pipe`**, Layer **Pipe (8)**, sorting order 0, material `SpriteUnlit`, SpriteRenderer Draw Mode **Tiled**, Tile Mode **Continuous**; the four pipe parts have solid `BoxCollider2D`s, Offset (0,0), Is Trigger off, no material):

| Child | Sprite (world size at 32 PPU) | Local Position as saved in prefab¹ | Renderer `size` & Collider `size` as saved in prefab¹ |
| --- | --- | --- | --- |
| `TopCap` | `pipe_cap` (1.5 × 0.625) | (0, **+1.6375**, 0) | (1.5, 0.625) / collider (1.44, 0.625) |
| `TopBody` | `pipe_body` (1.0 × 1.0) | (0, **+4.255**, 0) | (1.0, 4.69) / collider (0.94, 4.69) |
| `BottomCap` | `pipe_cap` (1.5 × 0.625) | (0, **−1.6375**, 0) | (1.5, 0.625) / collider (1.44, 0.625) |
| `BottomBody` | `pipe_body` (1.0 × 1.0) | (0, **−4.255**, 0) | (1.0, 4.69) / collider (0.94, 4.69) |
| `ScoreZone` | — | (0, **0**, 0) | BoxCollider2D: size **(0.2, 2.65)**, **Is Trigger on**; `ScoreTrigger` with `_pipe` → root `Pipe` |

¹ These are only the preview layout produced by calling `Initialize(0f, 2.65f, 2.6f, -8f)` before saving the prefab. **Every spawned pipe recomputes all five children's positions and sizes** from the actual gap: positions and lengths for the diff values of `gapCenterY`, and the ScoreZone's collider height = `gapSize`.

**Tag & Layer summary for the whole prefab:**

| Object | Tag | Layer |
| --- | --- | --- |
| `Pipe` (root) | `Pipe` | Pipe (8) |
| `TopCap`, `TopBody`, `BottomCap`, `BottomBody` | `Pipe` | Pipe (8) |
| `ScoreZone` | `ScoreZone` | Pipe (8) |

**Runtime behaviour of the prefab** (see Part C for line-by-line detail):

- `PipeSpawner` does `Instantiate(pipePrefab, new Vector3(_spawnX, 0, 0), Quaternion.identity, transform)` then immediately calls `pipe.Initialize(gapY, gapSize, pipeSpeed, _destroyX)`.
- `Pipe.Awake()` calls `scoreTrigger.SetPipe(this)` so `ScoreTrigger` always knows its owner.
- `Pipe.FixedUpdate()` slides the root left: `position.x -= speed * Time.fixedDeltaTime`, and destroys the GameObject once `position.x < destroyX`.
- `ScoreTrigger.OnTriggerEnter2D` checks `other.CompareTag("Bird")` and calls `_pipe.NotifyPassed()`, which raises `Pipe.Passed` at most once.

---

## B.5 `UICanvas` and the UI

### `UICanvas` root

| | |
| --- | --- |
| **Parent / Layer / Tag** | Scene root / Default (0) / Untagged |
| **Rect Transform** | Stretched to the screen by the Canvas. In a 540 × 960 Game view it reports position (540, 960, 0) (screen centre in reference units) and size 1080 × 1920 reference units; scale is driven by the Canvas Scaler (0.5 at this window size) |

| Component | Values |
| --- | --- |
| **Canvas** | Render Mode **Screen Space - Overlay**; Sorting Order **100**; Render Camera None; Plane Distance 100 (unused in Overlay); Pixel Perfect **off**; Additional Shader Channels TexCoord1 (default) |
| **Canvas Scaler** | UI Scale Mode **Scale With Screen Size**; Reference Resolution **1080 × 1920**; Screen Match Mode **Match Width Or Height**; Match **0.5**; Reference Pixels Per Unit 100; Physical Unit 1; Dynamic Pixels Per Unit 1 |
| **Graphic Raycaster** | Ignore Reversed Graphics **on**; Blocking Objects None; Blocking Mask Everything |
| **UIManager** (script) | see the wiring table below |

**UIManager Inspector wiring:**

| UIManager field | Inspector name | Assigned from |
| --- | --- | --- |
| `mainMenuGroup` | Main Menu Group | `MainMenu` (CanvasGroup) |
| `menuHighScoreText` | Menu High Score Text | `MainMenu/BestPill/BestText` (TMP_Text) |
| `playButton` | Play Button | `MainMenu/PlayButton` (Button) |
| `quitButton` | Quit Button | `MainMenu/QuitButton` (Button) |
| `hudGroup` | Hud Group | `HUD` (CanvasGroup) |
| `scoreText` | Score Text | `HUD/ScoreText` (TMP_Text) |
| `pauseButton` | Pause Button | `HUD/PauseButton` (Button) |
| `countdownGroup` | Countdown Group | `Countdown` (CanvasGroup) |
| `countdownText` | Countdown Text | `Countdown/CountdownText` (TMP_Text) |
| `countdownColor` | Countdown Color | white `(1, 1, 1, 1)` |
| `goColor` | Go Color | Yellow `(1, 0.82, 0.25, 1)` |
| `pauseGroup` | Pause Group | `PausePanel` (CanvasGroup) |
| `resumeButton` | Resume Button | `PausePanel/Card/ResumeButton` (Button) |
| `pauseRestartButton` | Pause Restart Button | `PausePanel/Card/RestartButton` (Button) |
| `pauseMenuButton` | Pause Menu Button | `PausePanel/Card/MenuButton` (Button) |
| `gameOverGroup` | Game Over Group | `GameOverPanel` (CanvasGroup) |
| `gameOverCard` | Game Over Card | `GameOverPanel/Card` (RectTransform) |
| `gameOverScoreText` | Game Over Score Text | `GameOverPanel/Card/ScoreValue` (TMP_Text) |
| `gameOverBestText` | Game Over Best Text | `GameOverPanel/Card/BestValue` (TMP_Text) |
| `newBestBadge` | New Best Badge | `GameOverPanel/Card/NewBestBadge` (GameObject, inactive) |
| `gameOverRestartButton` | Game Over Restart Button | `GameOverPanel/Card/RestartButton` (Button) |
| `gameOverMenuButton` | Game Over Menu Button | `GameOverPanel/Card/MenuButton` (Button) |
| `soundButtons` | Sound Buttons (size 2) | `[0]` `MainMenu/SoundToggle`; `[1]` `PausePanel/Card/SoundToggle` |
| `musicButtons` | Music Buttons (size 2) | `[0]` `MainMenu/MusicToggle`; `[1]` `PausePanel/Card/MusicToggle` |
| `soundIcons` | Sound Icons (size 2) | `[0]` `MainMenu/SoundToggle/Icon`; `[1]` `PausePanel/Card/SoundToggle/Icon` |
| `musicIcons` | Music Icons (size 2) | `[0]` `MainMenu/MusicToggle/Icon`; `[1]` `PausePanel/Card/MusicToggle/Icon` |
| `soundOnSprite` | Sound On Sprite | `Assets/UI/icon_sound_on.png` |
| `soundOffSprite` | Sound Off Sprite | `Assets/UI/icon_sound_off.png` |
| `musicOnSprite` | Music On Sprite | `Assets/UI/icon_music_on.png` |
| `musicOffSprite` | Music Off Sprite | `Assets/UI/icon_music_off.png` |
| `panelFadeDuration` | Panel Fade Duration | **0.3** |

### Shared UI conventions (apply to every panel table below)

1. **Panel roots** (`MainMenu`, `HUD`, `Countdown`, `PausePanel`, `GameOverPanel`) are direct children of `UICanvas`, in that sibling order (later = drawn on top). Each has a **Rect Transform stretched** to the full canvas: Anchor Min (0, 0), Anchor Max (1, 1), Pivot (0.5, 0.5), Left/Top/Right/Bottom 0. Each has a **CanvasGroup**; initial values:

   | Panel | Alpha | Interactable | Blocks Raycasts |
   | --- | --- | --- | --- |
   | `MainMenu` | 1 | ✔ | ✔ |
   | `HUD` | 0 | ✘ | ✘ |
   | `Countdown` | 0 | ✘ | ✘ |
   | `PausePanel` | 0 | ✘ | ✘ |
   | `GameOverPanel` | 0 | ✘ | ✘ |

   (`UIManager.Awake()` enforces these starting values at runtime as well.)

2. **Positioning of children:** unless the table says otherwise, every child uses **Anchor Min = Anchor Max = Pivot = (0.5, 0.5)** (the "center-middle" preset) and the listed **Anchored Position** is relative to its parent's centre. "Stretch" means Anchor Min (0, 0), Anchor Max (1, 1), offsets 0.
3. **Text (`TextMeshProUGUI`)** defaults for every label and text element:
   - Font Asset **LiberationSans SDF**; **Font Style Bold**; **Alignment Center / Middle**; **Text Wrapping No Wrap**; **Overflow Overflow**; **Auto Size off**; **Raycast Target off**; Color, Font Size and Character Spacing as listed.
   - **"Outline"** in the tables means the **Material** slot is set to `Assets/UI/Materials/TMP_Outline.mat` (white face, navy `#1A2947` outline, width 0.2, softness 0.05). "Plain" means the default LiberationSans SDF material with no outline. With the outline material, the text's Color tints the **face only**.
4. **Images (`UnityEngine.UI.Image`)**: Raycast Target **off** unless marked "raycast on". `ui_round` is always **Image Type Sliced**; `ui_circle` and icons are **Simple**; sprite-less images (Veil/Dim) are **Simple** with no sprite.
5. **Buttons** are Image roots (Raycast Target **on**) with:
   - **Button** component: Transition **None**, Target Graphic = its own Image, Interactable on, Navigation Automatic.
   - **UIButtonEffects** component: Hover Scale **1.07**, Press Scale **0.94**, Hover Tilt **2.2**, Animation Speed **16**, Effect Enabled **✔**.
   - A TMP text child named **`Label`** (outline not used on any button label).
6. **Layer / Tag:** all UI objects are Untagged on **Default (0)** in the generated scene (they were created as plain RectTransform objects). If you build the UI through the **GameObject → UI** menu, Unity puts them on layer **UI (5)** — both work identically here, because the Graphic Raycaster does not filter by layer.
7. **Colours** are listed as `(R, G, B, A)`; the named ones are in the colour table in [B.2](#b2-project-wide-settings).

---

### `MainMenu` (panel 1 of 5)

CanvasGroup initial: alpha **1**, interactable ✔, blocksRaycasts ✔. Stretched full screen.

| Object | Components | Anchored Position | Size | Appearance / details |
| --- | --- | --- | --- | --- |
| `Veil` | Image (no sprite) | Stretch | Stretch | Color `(0.05, 0.14, 0.28, 0.20)`; Raycast Target off. Slight navy tint over the whole screen for contrast |
| `TitleTop` | TextMeshProUGUI + **Outline** | (0, 690) | 1000 × 240 | Text **"FLOPPY"**; Font Size **180**; Color white `(1,1,1,1)`; Character Spacing **4** |
| `TitleBottom` | TextMeshProUGUI + **Outline** | (0, 500) | 1000 × 270 | Text **"BIRD"**; Font Size **235**; Color **Yellow** `(1, 0.82, 0.25, 1)`; Character Spacing **8**; **Rotation Z = −3°** (playful tilt) |
| `Tagline` | TextMeshProUGUI + **Outline** | (0, 332) | 900 × 70 | Text **"Tap. Flap. Survive."**; Font Size **44**; Color white; Character Spacing **3** |
| `BestPill` | Image `ui_round` (Sliced) | (0, 238) | 430 × 108 | Color `(0.05, 0.11, 0.22, 0.62)`; Raycast Target off. Dark translucent pill behind the best score |
| `BestPill/BestText` | TextMeshProUGUI (plain) | (0, 0) | 420 × 90 | Text **"BEST  0"** (two spaces; number filled at runtime by `ShowMainMenu`); Font Size **54**; Color white; Character Spacing **2** |
| `PlayButton` | Image `ui_round` (Sliced), Button, UIButtonEffects | (0, −70) | 560 × 168 | Color **Yellow** `(1, 0.82, 0.25, 1)`; Raycast Target **on** |
| `PlayButton/Label` | TextMeshProUGUI (plain) | (0, 2) | 500 × 130 | Text **"PLAY"**; Font Size **78**; Color **DarkBrown** `(0.29, 0.18, 0.04, 1)`; Character Spacing **4** |
| `QuitButton` | Image `ui_round` (Sliced), Button, UIButtonEffects | (0, −280) | 440 × 130 | Color **Slate** `(0.22, 0.30, 0.45, 1)` |
| `QuitButton/Label` | TextMeshProUGUI (plain) | (0, 2) | 400 × 100 | Text **"QUIT"**; Font Size **54**; Color white; Character Spacing **3** |
| `SoundToggle` | Image `ui_round` (Sliced), Button, UIButtonEffects | (−150, −480) | 270 × 100 | Color `(0.06, 0.12, 0.24, 0.78)` (dark navy pill) |
| `SoundToggle/Icon` | Image `icon_sound_on` (Simple) | (−78, 0) | 56 × 56 | Color white; Raycast Target off. Sprite swapped between on/off by `UIManager.RefreshAudio` |
| `SoundToggle/Label` | TextMeshProUGUI (plain) | (30, 2) | 140 × 50 | Text **"SOUND"**; Font Size **32**; Color white; Character Spacing **1** |
| `MusicToggle` | Image `ui_round` (Sliced), Button, UIButtonEffects | (150, −480) | 270 × 100 | Color `(0.06, 0.12, 0.24, 0.78)` |
| `MusicToggle/Icon` | Image `icon_music_on` (Simple) | (−78, 0) | 56 × 56 | Color white; Raycast Target off |
| `MusicToggle/Label` | TextMeshProUGUI (plain) | (30, 2) | 140 × 50 | Text **"MUSIC"**; Font Size **32**; Color white; Character Spacing **1** |
| `Hint` | TextMeshProUGUI + **Outline** | (0, −610) | 900 × 50 | Text **"SPACE / CLICK TO FLAP"**; Font Size **30**; Color `(1, 1, 1, 0.92)`; Character Spacing **3** |

**Notes**
- The main menu stays interactive the whole time it is visible; `UIManager.ShowMainMenu` fades it in over 0.45 s (or instantly at startup / when `instant = true`).
- `PlayButton` → raises `PlayRequested`. `QuitButton` → raises `QuitRequested`. `SoundToggle`/`MusicToggle` → raise `SoundToggleRequested`/`MusicToggleRequested`.
- Sound icons: `soundIcons[0]` is `MainMenu/SoundToggle/Icon`; `musicIcons[0]` is `MainMenu/MusicToggle/Icon`.

---

### `HUD` (panel 2 of 5)

CanvasGroup initial: alpha **0**, non-interactive. Stretched full screen. Shown only while `Playing` (fades in over 0.25 s when "GO!" fires; hidden instantly during the countdown; hidden immediately on dead/restart paths).

| Object | Components | Anchor / Pivot | Anchored Position | Size | Appearance / details |
| --- | --- | --- | --- | --- | --- |
| `ScoreText` | TextMeshProUGUI + **Outline** | center (0.5, 0.5) | (0, 760) | 500 × 220 | Text **"0"** (current score, set by `SetScore`); Font Size **150**; Color white; Character Spacing **2**; Raycast Target off. Scaled briefly to 1.38× by `PunchScore()` on every point |
| `PauseButton` | Image `ui_circle` (Simple), Button, UIButtonEffects | **Anchor (1, 1)**, Pivot (0.5, 0.5) | (−95, −95) | 112 × 112 | Color `(0.06, 0.12, 0.24, 0.66)`; Raycast Target **on**. Sits 95 px in from the top-right corner so it stays in the corner at any resolution |
| `PauseButton/Icon` | Image `icon_pause` (Simple) | center | (0, 0) | 56 × 56 | Color white; Raycast Target off |

**Notes**
- `PauseButton` → raises `PauseRequested` only while `Playing` (the GameManager ignores it otherwise).
- The HUD has no background image: the score and pause button float directly over the game.
- The `PausePanel` is a later sibling than `HUD`, so its `Dim` layer covers the HUD pause button while paused; clicks on the HUD pause button do not reach through.

---

### `Countdown` (panel 3 of 5)

CanvasGroup initial: alpha **0**, non-interactive. Stretched full screen. It has no images — only the big number in the middle of the screen.

| Object | Components | Anchored Position | Size | Appearance / details |
| --- | --- | --- | --- | --- |
| `CountdownText` | TextMeshProUGUI + **Outline** | (0, 0) | 900 × 420 | Text starts as **"3"**; runtime sets "3", "2", "1", then "GO!". Font Size **300**; Color white for numbers, **Yellow** `(1, 0.82, 0.25, 1)` for "GO!" (`UIManager.goColor`); Character Spacing **4**; Raycast Target off |

**Notes**
- `Countdown`'s CanvasGroup alpha is toggled between 0 and 1 directly (not faded) by `ShowCountdown()`/`HideCountdown()`. Each label is popped by `CountdownPopRoutine()` (0.35× → 1.18× → 1×).
- `Countdown` is behind `PausePanel`/`GameOverPanel` in sibling order; it is hidden before the pause panel could ever appear.

---

### `PausePanel` (panel 4 of 5)

CanvasGroup initial: alpha **0**, non-interactive. Stretched full screen. Shown while `Paused` (fades in over 0.2 s, unscaled time).

| Object | Components | Anchored Position | Size | Appearance / details |
| --- | --- | --- | --- | --- |
| `Dim` | Image (no sprite) | Stretch | Stretch | Color `(0.04, 0.08, 0.16, 0.62)`; **Raycast Target on** — darkens the frozen game and blocks clicks to everything behind the panel |
| `Shadow` | Image `ui_round` (Sliced) | (0, −14) | 800 × 960 | Color `(0.03, 0.06, 0.14, 0.35)`; Raycast Target off. A soft dark plate peeking out below the card |
| `Card` | Image `ui_round` (Sliced) | (0, 0) | 780 × 940 | Color **Cream** `(1, 0.969, 0.89, 1)`; **Raycast Target on** |
| `Card/Title` | TextMeshProUGUI (plain) | (0, 325) | 700 × 140 | Text **"PAUSED"**; Font Size **100**; Color **Navy** `(0.13, 0.21, 0.36, 1)`; Character Spacing **4** |
| `Card/ResumeButton` | Image `ui_round` (Sliced), Button, UIButtonEffects | (0, 120) | 580 × 150 | Color **Yellow** `(1, 0.82, 0.25, 1)`; Raycast Target on |
| `Card/ResumeButton/Label` | TextMeshProUGUI (plain) | (0, 2) | 520 × 115 | Text **"RESUME"**; Font Size **68**; Color **DarkBrown**; Character Spacing **3** |
| `Card/RestartButton` | Image `ui_round` (Sliced), Button, UIButtonEffects | (0, −60) | 580 × 150 | Color **Blue** `(0.24, 0.56, 0.85, 1)`; Raycast Target on |
| `Card/RestartButton/Label` | TextMeshProUGUI (plain) | (0, 2) | 520 × 115 | Text **"RESTART"**; Font Size **64**; Color white; Character Spacing **3** |
| `Card/MenuButton` | Image `ui_round` (Sliced), Button, UIButtonEffects | (0, −225) | 580 × 124 | Color **Slate** `(0.22, 0.30, 0.45, 1)`; Raycast Target on |
| `Card/MenuButton/Label` | TextMeshProUGUI (plain) | (0, 2) | 520 × 95 | Text **"MAIN MENU"**; Font Size **48**; Color white; Character Spacing **2** |
| `Card/SoundToggle` | Image `ui_round` (Sliced), Button, UIButtonEffects | (−145, −380) | 260 × 96 | Color `(0.06, 0.12, 0.24, 0.96)`; Raycast Target on |
| `Card/SoundToggle/Icon` | Image `icon_sound_on` (Simple) | (−78, 0) | 56 × 56 | Color white; Raycast Target off; sprite swapped by `RefreshAudio` |
| `Card/SoundToggle/Label` | TextMeshProUGUI (plain) | (30, 2) | 140 × 50 | Text **"SOUND"**; Font Size **32**; Color white; Character Spacing **1** |
| `Card/MusicToggle` | Image `ui_round` (Sliced), Button, UIButtonEffects | (145, −380) | 260 × 96 | Color `(0.06, 0.12, 0.24, 0.96)`; Raycast Target on |
| `Card/MusicToggle/Icon` | Image `icon_music_on` (Simple) | (−78, 0) | 56 × 56 | Color white; Raycast Target off; sprite swapped by `RefreshAudio` |
| `Card/MusicToggle/Label` | TextMeshProUGUI (plain) | (30, 2) | 140 × 50 | Text **"MUSIC"**; Font Size **32**; Color white; Character Spacing **1** |

**Notes**
- The toggle pill backgrounds are slightly more opaque on the pause card (alpha 0.96) than on the main menu (0.78), so they read clearly against the cream card.
- `ResumeButton` → `ResumeRequested`; `RestartButton` → `RestartRequested`; `MenuButton` → `MainMenuRequested`; toggles → `SoundToggleRequested` / `MusicToggleRequested`.
- The pause panel has **no pop animation** — only the panel fade (0.2 s in, 0.15 s out). The card pop belongs to the Game Over panel.
- Sound icons: `soundIcons[1]` is `PausePanel/Card/SoundToggle/Icon`; `musicIcons[1]` is `PausePanel/Card/MusicToggle/Icon`.

---

### `GameOverPanel` (panel 5 of 5)

CanvasGroup initial: alpha **0**, non-interactive. Stretched full screen. Shown 0.85 s after the fatal hit (`deathDelay`), with `Time.timeScale = 0`.

| Object | Components | Anchor / Pivot | Anchored Position | Size | Appearance / details |
| --- | --- | --- | --- | --- | --- |
| `Dim` | Image (no sprite) | Stretch | Stretch | — | Color `(0.04, 0.08, 0.16, 0.58)`; **Raycast Target on** |
| `Shadow` | Image `ui_round` (Sliced) | center | (0, −14) | 840 × 1030 | Color `(0.03, 0.06, 0.14, 0.35)`; Raycast Target off |
| `Card` | Image `ui_round` (Sliced) | center | (0, 0) | 820 × 1010 | Color **Cream** `(1, 0.969, 0.89, 1)`; **Raycast Target on**. This is `gameOverCard`; it pops 0.86× → 1× with overshoot over 0.4 s every time the panel appears |
| `Card/Title` | TextMeshProUGUI (plain) | center | (0, 385) | 760 × 140 | Text **"GAME OVER"**; Font Size **96**; Color **Coral** `(0.878, 0.314, 0.227, 1)`; Character Spacing **3** |
| `Card/NewBestBadge` | RectTransform, Image `ui_round` (Sliced) | center, **Rotation Z = +5°** | (0, 268) | 310 × 74 | Color **Yellow** `(1, 0.82, 0.25, 1)`; Raycast Target off. **GameObject inactive by default** (`SetActive(false)`); `ShowGameOver` activates it only when `isNewBest` is true and pops it 0.2× → 1× over 0.45 s |
| `Card/NewBestBadge/BadgeText` | TextMeshProUGUI (plain) | center | (0, 0) | 300 × 60 | Text **"NEW BEST!"**; Font Size **38**; Color **DarkBrown** `(0.29, 0.18, 0.04, 1)`; Character Spacing **1** |
| `Card/ScoreLabel` | TextMeshProUGUI (plain) | center | (0, 190) | 400 × 54 | Text **"SCORE"**; Font Size **36**; Color **MutedLabel** `(0.541, 0.478, 0.384, 1)`; Character Spacing **8** |
| `Card/ScoreValue` | TextMeshProUGUI (plain) | center | (0, 92) | 500 × 130 | Text **"0"** (filled at runtime with the round score); Font Size **112**; Color **Navy** `(0.13, 0.21, 0.36, 1)`; Character Spacing **2** |
| `Card/BestLabel` | TextMeshProUGUI (plain) | center | (0, −5) | 400 × 50 | Text **"BEST"**; Font Size **34**; Color **MutedLabel**; Character Spacing **8** |
| `Card/BestValue` | TextMeshProUGUI (plain) | center | (0, −78) | 500 × 110 | Text **"0"** (filled at runtime with the best score, already including this round); Font Size **84**; Color **Navy**; Character Spacing **2** |
| `Card/RestartButton` | Image `ui_round` (Sliced), Button, UIButtonEffects | center | (0, −215) | 580 × 145 | Color **Yellow** `(1, 0.82, 0.25, 1)`; Raycast Target on |
| `Card/RestartButton/Label` | TextMeshProUGUI (plain) | center | (0, 2) | 520 × 110 | Text **"RESTART"**; Font Size **66**; Color **DarkBrown**; Character Spacing **3** |
| `Card/MenuButton` | Image `ui_round` (Sliced), Button, UIButtonEffects | center | (0, −363) | 540 × 116 | Color **Blue** `(0.24, 0.56, 0.85, 1)`; Raycast Target on |
| `Card/MenuButton/Label` | TextMeshProUGUI (plain) | center | (0, 2) | 480 × 90 | Text **"MAIN MENU"**; Font Size **50**; Color white; Character Spacing **2** |

**Notes**
- Unlike the pause card, the Game Over card uses **Blue** for its Main Menu button (the pause card uses Slate) and the buttons are slightly wider/taller — the two cards are intentionally distinct layouts.
- `NewBestBadge` sits at y = +268, between the title (baseline y = 385) and the "SCORE" label (y = 190); rotated 5° and animated with an ease-out-back overshoot so it feels like a sticker slapped onto the card.
- `RestartButton` → `RestartRequested`; `MenuButton` → `MainMenuRequested`.
- The badge is hidden by `HideGameOver()` (when a new round starts) and by `ShowMainMenu()` (when returning to the main menu).

---

**Game Over vs. Pause card (small but deliberate differences):** the pause card's `RestartButton` is **Blue** and its `MenuButton` is **Slate**; the Game Over card's `RestartButton` is **Yellow** and its `MenuButton` is **Blue**. The pause card's buttons are slightly taller (150 and 124) than the Game Over card's (145 and 116).

---

# Part C — Script-by-script reference

Every script lives in `Assets/Scripts` and in `namespace FloppyBird`. All scripts are `MonoBehaviour`s except the plain-data-ish helpers noted otherwise. This part lists **every variable and every method**.

**Reading the tables**

- **Inspector field** — the name Unity shows in the Inspector (Unity inserts spaces in camelCase); the C# name is in `code font`.
- **Default** — the value written in the source code; the value actually used in the scene/prefabs is in Part B (differences are noted).
- `[SerializeField] private` fields are shown in the Inspector but still encapsulated — no other script can write to them directly, only the Inspector (or `SerializedObject` in editor code).
- **Runtime-only fields** are plain `private` variables: invisible in the Inspector, reset when the component is created.

---

## C.1 `Bird.cs` — player flight, input, rotation, collisions

**File:** `Assets/Scripts/Bird.cs` · **Attached to:** `Bird.prefab` / `Gameplay/Bird` · **Requires:** `Rigidbody2D`, `CircleCollider2D`, `Animator`

**Role in one sentence:** everything about *being the bird* — read the flap input, push the Rigidbody2D, rotate the transform, animate the wings, hover idly before a round, and announce `Flapped` and `Hit` events. It knows nothing about scores, UI or game states.

### Inspector fields

| Inspector field | C# | Type | Default (scene) | What it does |
| --- | --- | --- | --- | --- |
| **Flap Velocity** | `flapVelocity` | float | 6.2 | Upward velocity (units/s) assigned on every flap. Changing it changes how high each tap lifts the bird |
| **Gravity Scale** | `gravityScale` | float | 3 | Gravity multiplier used while flying (`BeginFlight` copies it into `Rigidbody2D.gravityScale`). Effective acceleration = `gravityScale × 9.81` |
| **Max Fall Speed** | `maxFallSpeed` | float | −9.5 | Terminal velocity: in `FixedUpdate`, if `linearVelocity.y` is below this, it is clamped up to it. Lower magnitude = slower, floatier falls |
| **Death Bounce Velocity** | `deathBounceVelocity` | float | 2 | Upward velocity given when the bird collides with a pipe (the classic little hop). Ground hits do not bounce |
| **Upward Angle** | `upwardAngle` | float | 28 | Target Z rotation (degrees) while rising |
| **Downward Angle** | `downwardAngle` | float | −78 | Maximum nose-down Z rotation while falling (and the target while dead) |
| **Fall Tilt Multiplier** | `fallTiltMultiplier` | float | 8.5 | Target nose-down angle while falling = `fallSpeed × fallTiltMultiplier`, clamped between `downwardAngle` and 0 |
| **Rotation Speed Up** | `rotationSpeedUp` | float | 16 | Easing speed toward `upwardAngle` (higher = snappier nose-up) |
| **Rotation Speed Down** | `rotationSpeedDown` | float | 5.5 | Easing speed toward the falling angle (lower = more gradual nose-down) |
| **Start Position** | `startPosition` | Vector2 | (−1.2, 0.5) | Centre of the idle hover and the position `ResetBird()` places the bird at |
| **Idle Bob Speed** | `idleBobSpeed` | float | 3.6 | Angular speed (rad/s) of the sine bob while hovering |
| **Idle Bob Height** | `idleBobHeight` | float | 0.14 | Vertical bob amplitude (units) while hovering |
| **Idle Tilt Degrees** | `idleTiltDegrees` | float | 7 | Tilt amplitude (degrees) while hovering |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_rb` | Rigidbody2D | Cached in `Awake` (`GetComponent`) — avoids a lookup every frame |
| `_animator` | Animator | Cached in `Awake` |
| `FlapTrigger` | static readonly int | `Animator.StringToHash("Flap")` — the Trigger parameter |
| `GlideState` | static readonly int | `Animator.StringToHash("Glide")` — the default state's full path hash |
| `_isIdling` | bool | True while hovering on the menu/countdown (physics off, idle bob on) |
| `_controlEnabled` | bool | True only during `Playing`; gates `Flap()` from input |
| `_isDead` | bool | True after `Die()`; blocks flapping and further collisions |
| `_idleCenter` | Vector2 | Hover centre, set from `startPosition` in `ResetBird` |
| `_idleTime` | float | Accumulated time for the idle sine/cosine bob |

### Events and properties

| Member | Signature | Meaning |
| --- | --- | --- |
| `Flapped` | `event Action` | Raised inside `Flap()` after the velocity is applied. `GameManager` plays the wing sound |
| `Hit` | `event Action<Vector2>` | Raised once inside `Die()` with the world-space contact point. `GameManager` starts the death sequence |
| `ControlEnabled` | `bool` (get) | True when the player may flap |
| `IsDead` | `bool` (get) | True after a collision ended the round for this bird |

### Methods

| Method | Access | When it runs / who calls it | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | On scene load | Caches `_rb` and `_animator`; forces `_rb.gravityScale = 0` and `_rb.freezeRotation = true` so the prefab can never misbehave |
| `Update()` | Unity message | Every rendered frame | If dead → rotate toward `downwardAngle` at `rotationSpeedDown` (the tumble) and return. If idling → `UpdateIdleHover()` and return. If control enabled and `WasFlapPressed()` → `Flap()`. Then `UpdateFlightRotation()` |
| `FixedUpdate()` | Unity message | Every physics step (50 Hz) | If idling → do nothing. Otherwise clamp falling speed: if `velocity.y < maxFallSpeed`, set `velocity.y = maxFallSpeed` |
| `ResetBird()` | **public** | `GameManager.EnterMainMenu`, `StartGame` | Clears `_isDead/_controlEnabled`, sets `_isIdling = true`, resets `_idleTime`, `_idleCenter = startPosition`; turns `_rb.simulated` off; zeroes linear and angular velocity; moves to `(startPosition.x, startPosition.y, 0)` with identity rotation; `ResetTrigger(Flap)` and `Play(GlideState, layer 0, normalizedTime 0)` |
| `BeginFlight()` | **public** | `GameManager.CountdownRoutine` at "GO!" | Returns if dead; `_isIdling = false`; `_rb.simulated = true`; `_rb.position = transform.position` (syncs physics to the hovered position); `_rb.gravityScale = gravityScale`; zeroes velocity so the bird starts falling gently from rest |
| `EnableControl()` | **public** | `GameManager` at "GO!" and on `ResumeGame` | Sets `_controlEnabled = true` unless dead |
| `DisableControl()` | **public** | `GameManager.PauseGame`, `HandleBirdHit` | Sets `_controlEnabled = false` (the bird still falls/rotates — used while paused where time is frozen, and after death) |
| `Flap()` | **public** | `Update` (input), also callable by tests/tools | Returns if dead. If idling, calls `BeginFlight()` first (so a flap on the menu starts flight too). Sets `linearVelocity = (0, flapVelocity)` (x reset to 0 ensures no drift), triggers the `Flap` animation, raises `Flapped` |
| `WasFlapPressed()` | private static | Inside `Update` | Returns true if: `Keyboard.current.spaceKey.wasPressedThisFrame`; OR `Mouse.current.leftButton.wasPressedThisFrame` **and** `!IsPointerOverUI()`; OR `Touchscreen.current.primaryTouch.press.wasPressedThisFrame`. Null-checks each device, so a machine without a touchscreen/keyboard/mouse simply skips that branch |
| `IsPointerOverUI()` | private static | Inside `WasFlapPressed` | `EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()` — true when the mouse is over any Graphic that is a raycast target (buttons, the pause Dim layer, etc.) so clicking a button does **not** also flap |
| `UpdateIdleHover()` | private | From `Update` while idling | `_idleTime += Time.deltaTime`; x fixed at `_idleCenter.x`; `y = _idleCenter.y + sin(_idleTime × idleBobSpeed) × idleBobHeight`; rotation Z = `cos(_idleTime × idleBobSpeed) × idleTiltDegrees` |
| `UpdateFlightRotation()` | private | From `Update` while flying | Reads `verticalSpeed = _rb.linearVelocity.y`. If `> 0.05` → `ApplyRotation(upwardAngle, rotationSpeedUp)`. Else target = `Mathf.Max(downwardAngle, verticalSpeed × fallTiltMultiplier)` and `ApplyRotation(target, rotationSpeedDown)` |
| `ApplyRotation(targetZ, speed)` | private | `Update` paths | Frame-rate-independent easing: `blend = 1 − exp(−speed × Time.deltaTime)`; `transform.rotation = Quaternion.Slerp(current, Euler(0,0,targetZ), blend)`. At `Time.timeScale = 0`, `deltaTime` is 0 → blend 0 → nothing moves |
| `OnCollisionEnter2D(collision)` | Unity message | Physics collision with a non-trigger collider | Ignores if `_isDead` or `_isIdling`. If the other collider has tag `Pipe` → `Die(contact point, bounce: true)`. If tag `Ground` → `Die(contact point, bounce: false)`. Anything else is ignored |
| `Die(hitPoint, bounce)` | private | `OnCollisionEnter2D` | Sets `_isDead = true`, `_controlEnabled = false`, `_isIdling = false`; if `bounce`, sets `linearVelocity = (0, deathBounceVelocity)`; raises `Hit?.Invoke(hitPoint)` |
| `OnDrawGizmosSelected()` | private | Editor only, when selected | Draws a yellow wire sphere of radius 0.25 at `startPosition` so you can see where the bird will start |

### Notes & gotchas

- **The Rigidbody doesn't rotate the sprite.** `freezeRotation = true` keeps physics from spinning it, and the script writes `transform.rotation` directly. Both systems never fight.
- **`linearVelocity`, not `velocity`.** Unity 6 renamed `Rigidbody2D.velocity` to `linearVelocity` and `angularVelocity` stays `angularVelocity`. If you copy older tutorials using `.velocity`, Unity 6 will warn/error.
- **Why set velocity instead of `AddForce`?** A force adds to the current velocity, so tapping while falling fast would barely slow the fall; setting velocity makes every tap identical.
- **`Flap()` works while idling** by calling `BeginFlight()` first. This means a stray call to `Flap()` outside a round will start falling; input in `Update` is already gated by `_controlEnabled`, which is false until "GO!".
- **Touches are not checked against UI.** A tap that starts on a button is still processed by the Input System UI module; if you add mobile buttons, mirror the `IsPointerOverUI` idea using `EventSystem.current.IsPointerOverGameObject(touch.fingerId)`.
- **`Flap` and `Hit` are C# events.** Subscribers must unsubscribe in `OnDestroy` (as `GameManager` does), otherwise a destroyed object can leave a dangling delegate.

---

## C.2 `ScoreTrigger.cs` — the gap's scoring trigger

**File:** `Assets/Scripts/ScoreTrigger.cs` · **Attached to:** `Pipe.prefab/ScoreZone` · **Requires:** `Collider2D`

**Role:** a tiny forwarder. When the bird enters the trigger box in a pipe's gap, it tells that pipe.

### Inspector fields

| Inspector field | C# | Type | Default | What it does |
| --- | --- | --- | --- | --- |
| **Pipe** | `_pipe` | Pipe | assigned to the root `Pipe` | The pipe this trigger belongs to. Wired in the prefab, re-wired in `Pipe.Awake()` via `SetPipe(this)` |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `SetPipe(pipe)` | **public** | `Pipe.Awake()` (and the builder) | Stores the pipe reference |
| `Reset()` | private (editor message) | When the component is first added in the Editor | Forces `GetComponent<Collider2D>().isTrigger = true` |
| `OnTriggerEnter2D(other)` | Unity message | When any collider starts overlapping the trigger | If `_pipe != null` and `other.CompareTag("Bird")` → `_pipe.NotifyPassed()`. All other colliders are ignored |

### Notes

- The trigger collider itself (size, position) is set up by `Pipe.Initialize`: a 0.2-wide, `gapSize`-tall box centred on the gap.
- A trigger only produces `OnTriggerEnter2D` when at least one of the two objects has a `Rigidbody2D`. The Bird has a Dynamic one and the Pipe root has a Kinematic one, so everything works regardless of which collider Unity picks as the "trigger side".
- The `Bird` tag is essential; without it the trigger never fires. (The tag also tells `Bird` which object hit it — here it's the *other* object's tag being read.)

---

## C.3 `Pipe.cs` — one pipe pair

**File:** `Assets/Scripts/Pipe.cs` · **Attached to:** `Pipe.prefab` (root) · **Requires:** `Rigidbody2D`

**Role:** lay out one top and one bottom pipe around a gap, slide left at a constant speed, count as passed once, and destroy itself off-screen.

### Inspector fields

| Inspector field | C# | Type | Default (prefab) | What it does |
| --- | --- | --- | --- | --- |
| **Speed** | `speed` | float | 2.6 (2.6) | Leftward movement in units/s. Overwritten by `PipeSpawner`'s `pipeSpeed` in `Initialize` |
| **Destroy X** | `destroyX` | float | −6 in code, **−8** in prefab | World X at which the GameObject destroys itself. Overwritten by the spawner's computed `_destroyX` (−5.2125 at 9:16) |
| **Top Exit Y** | `topExitY` | float | 6.6 | Local Y the top pipe body must reach upward. Must be above the camera's top edge (+5) so the pipe never ends on-screen |
| **Bottom Exit Y** | `bottomExitY` | float | −6.6 | Local Y the bottom pipe body must reach downward |
| **Cap Overlap** | `capOverlap` | float | 0.04 | How far the body tucks under the cap so there is no visible or collider gap between cap and body |
| **Collider Width Padding** | `colliderWidthPadding` | float | 0.06 | Colliders are this much narrower than the sprites (0.03 per side) — near-misses feel fair |
| **Top Cap / Top Body / Bottom Cap / Bottom Body** | `topCap`, `topBody`, `bottomCap`, `bottomBody` | SpriteRenderer | the four children | Renderers to resize and position |
| **Top Cap Collider / Top Body Collider / Bottom Cap Collider / Bottom Body Collider** | `topCapCollider`, `topBodyCollider`, `bottomCapCollider`, `bottomBodyCollider` | BoxCollider2D | the four children | Colliders to resize together with the renderers |
| **Score Trigger** | `scoreTrigger` | ScoreTrigger | `ScoreZone`'s component | Score trigger to position and size |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_moving` | bool (starts `true`) | When false, `FixedUpdate` leaves the pipe still (set by `SetMoving`) |
| `_hasPassed` | bool | Once-only guard so a pipe can score at most one point |

### Events and properties

| Member | Signature | Meaning |
| --- | --- | --- |
| `Passed` | `event Action<Pipe>` | Raised once when `NotifyPassed()` is called the first time |
| `Speed` | `float` get | Current `speed` |
| `GapCenterY` | `float` get, private set | World Y of the gap centre (set in `Initialize`) |
| `GapSize` | `float` get, private set | Height of the opening (set in `Initialize`) |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | On spawn | Calls `scoreTrigger.SetPipe(this)` if a trigger is assigned |
| `Initialize(gapCenterY, gapSize, moveSpeed, destroyPositionX)` | **public** | Right after `Instantiate`, by `PipeSpawner.SpawnPipe` (also called once when the prefab is built, with `(0, 2.65, 2.6, -8)`) | Stores speed, destroyX, gap centre/size; resets `_hasPassed = false`, `_moving = true`. Reads the actual cap/body sizes from the sprites (`bounds.size`). Computes `gapBottom = gapCenterY − gapSize/2`, `gapTop = gapCenterY + gapSize/2`. **Bottom half:** places `BottomCap` at `y = gapBottom − capHeight/2`, sizes it; sets body top = `gapBottom − capHeight + capOverlap`, body length = `max(0.1, bodyTop − bottomExitY)`, places `BottomBody` centred between its top and `bottomExitY`, sizes it. **Top half:** mirror image using `gapTop`, `capHeight − capOverlap`, `topExitY`. **Score trigger:** positions it at `(0, gapCenterY)`, sizes its BoxCollider2D to `(0.2, gapSize)` and ensures `isTrigger = true` |
| `SetMoving(moving)` | **public** | `PipeSpawner.StopSpawning` (death); also usable at runtime | Enables/disables sliding |
| `NotifyPassed()` | **public** | `ScoreTrigger.OnTriggerEnter2D` | If `_hasPassed` already true → return. Otherwise set true and raise `Passed?.Invoke(this)` |
| `FixedUpdate()` | Unity message | Every physics step | If not moving → return. Moves the root: `position.x -= speed × Time.fixedDeltaTime`. If `position.x < destroyX` → `Destroy(gameObject)` |
| `SetPartSize(renderer, collider, width, height)` | private | Called from `Initialize` for each of the 4 parts | Sets renderer `drawMode = Tiled`, `tileMode = Continuous`, `size = (width, height)`; sets `collider.size = (width − colliderWidthPadding, height)`, `collider.offset = Vector2.zero` |
| `OnDrawGizmosSelected()` | private | Editor only, when selected | Draws an orange line from `(0, topExitY)` to `(0, bottomExitY)` — visualises how far the shafts reach |

**Worked example (defaults: `gapCenterY = 0`, `gapSize = 2.65`, cap 1.5 × 0.625, body 1.0 wide):**

- `gapBottom = −1.325`, `gapTop = +1.325`
- `BottomCap`: local y = −1.325 − 0.3125 = **−1.6375**, renderer size (1.5, 0.625), collider (1.44, 0.625)
- `BottomBody`: top = −1.325 − 0.625 + 0.04 = **−1.91**; length = −1.91 − (−6.6) = **4.69**; local y = −1.91 − 2.345 = **−4.255**; renderer size (1.0, 4.69), collider (0.94, 4.69)
- `TopCap`: local y = +1.6375; `TopBody`: bottom = +1.91, length 4.69, local y = +4.255
- `ScoreZone`: local (0, 0), trigger collider (0.2, 2.65)

### Notes & gotchas

- `topExitY`/`bottomExitY` are **above and below the camera edges** (+5/−5) by 1.6 units. If you make the camera bigger or add screen shake at a tiny camera size, keep these reach beyond the visible area.
- The parts' child-local positions are in the parent pipe's space, so moving the root left moves all five children together. Because `topCapColllider` etc. are plain `BoxCollider2D` on the children, changing `size` keeps them attached to the Rigidbody2D automatically.
- Pipes are moved in `FixedUpdate` with `transform.position` on a **Kinematic** Rigidbody2D. That is the intended way to move Kinematic bodies; moving a Dynamic body this way would teleport through collisions and cause jitter.
- Destroying the GameObject in `FixedUpdate` is safe: `PipeSpawner` removes the null entry from its list on the next `Update`.

---

## C.4 `PipeSpawner.cs` — the pipe factory

**File:** `Assets/Scripts/PipeSpawner.cs` · **Attached to:** `Gameplay/PipeSpawner`

**Role:** every `spawnInterval` seconds create a `Pipe` at the right edge with a fair random gap; keep track of live pipes; freeze them on death; destroy them on restart/menu; forward `PipePassed`.

### Inspector fields

| Inspector field | C# | Type | Default (scene) | What it does |
| --- | --- | --- | --- | --- |
| **Pipe Prefab** | `pipePrefab` | Pipe | `Pipe.prefab` | The pipe component to instantiate |
| **Spawn Interval** | `spawnInterval` | float | 1.35 | Seconds between spawns. **Lower = harder.** Minimum enforced in `Update` is 0.05 s |
| **Pipe Speed** | `pipeSpeed` | float | 2.6 | Speed passed to each pipe's `Initialize` |
| **Gap Size** | `gapSize` | float | 2.65 | Vertical opening passed to `Initialize` |
| **Min Gap Y** | `minGapY` | float | −1.05 | Lowest allowed gap centre Y |
| **Max Gap Y** | `maxGapY` | float | 2.35 | Highest allowed gap centre Y |
| **Max Gap Shift** | `maxGapShift` | float | 1.45 | Maximum vertical distance between consecutive gap centres |
| **Spawn Margin** | `spawnMargin` | float | 1.7 | How far past the right camera edge pipes appear |
| **Destroy Margin** | `destroyMargin` | float | 2.4 | How far past the left camera edge pipes are destroyed |
| **World Camera** | `worldCamera` | Camera | `Main Camera` | Camera whose size/aspect define the screen edges (falls back to `Camera.main` in `Awake` if empty) |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_activePipes` | `List<Pipe>` | All live pipes, for freezing and clearing |
| `_spawning` | bool | True while the round is running |
| `_spawnTimer` | float | Counts down to the next spawn |
| `_spawnX` | float | World X where pipes are created |
| `_destroyX` | float | World X passed to each pipe as its destroy position |
| `_lastGapY` | float | Gap centre of the most recent pipe (limits the next shift) |

### Events and properties

| Member | Signature | Meaning |
| --- | --- | --- |
| `PipePassed` | `event Action<Pipe>` | Raised once for every pipe the bird flies through |
| `ActivePipeCount` | `int` get | Number of pipes currently tracked (debugging/tests) |
| `IsSpawning` | `bool` get | True while pipes are being spawned |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | On scene load | `worldCamera ??= Camera.main`; calls `RecalculateBounds()` |
| `RecalculateBounds()` | **public** | `Awake`, `StartSpawning` | If no camera: `_spawnX = 4.5`, `_destroyX = −5.2`. Otherwise: `halfHeight = camera.orthographicSize`; `halfWidth = halfHeight × camera.aspect`; `_spawnX = camera.x + halfWidth + spawnMargin`; `_destroyX = camera.x − halfWidth − destroyMargin` |
| `StartSpawning()` | **public** | `GameManager.CountdownRoutine` at "GO!" | Recomputes bounds, `_spawning = true`, `_spawnTimer = 0` (spawn immediately this frame), `_lastGapY = clamp(0.4, minGapY, maxGapY)` |
| `StopSpawning()` | **public** | `GameManager.HandleBirdHit` | `_spawning = false`; calls `SetMoving(false)` on every live pipe (freezes them on screen) |
| `ClearPipes()` | **public** | `GameManager.EnterMainMenu`, `StartGame` | `_spawning = false`; `Destroy`s every live pipe; clears the list |
| `Update()` | Unity message | Every frame | Removes null entries from `_activePipes` (pipes that destroyed themselves). If not spawning → return. `_spawnTimer -= Time.deltaTime`. `while (_spawnTimer <= 0)` → `SpawnPipe(); _spawnTimer += max(0.05, spawnInterval)`. A `while` (not `if`) keeps the average spawn rate correct even after a long frame |
| `SpawnPipe()` | private | From `Update` | Warns and returns if no prefab. `gapY = PickGapY()`, `_lastGapY = gapY`. `Instantiate(pipePrefab, (spawnX, 0, 0), identity, transform)`. `pipe.Initialize(gapY, gapSize, pipeSpeed, _destroyX)`. `pipe.Passed += HandlePipePassed`. Adds to `_activePipes` |
| `PickGapY()` | private | From `SpawnPipe` | `smallest = max(minGapY, _lastGapY − maxGapShift)`, `largest = min(maxGapY, _lastGapY + maxGapShift)`. If `smallest >= largest − 0.01` returns `clamp(_lastGapY, minGapY, maxGapY)` (range collapsed — stay put). Otherwise returns `UnityEngine.Random.Range(smallest, largest)` |
| `HandlePipePassed(pipe)` | private | Subscribed to each pipe's `Passed` | Re-raises `PipePassed?.Invoke(pipe)` |

### Notes & gotchas

- `UnityEngine.Random` is written fully qualified because `System` (imported for `Action`) also contains a `Random` class — writing `Random.Range` unqualified would be ambiguous and fail to compile.
- `_spawnTimer = 0` in `StartSpawning` means the **first pipe appears on the same frame as "GO!"** at `_spawnX` (off-screen right), giving the player a couple of seconds before it arrives.
- `StopSpawning` keeps the pipes visible but frozen so the player sees the pipe they crashed into while the bird tumbles.
- `ClearPipes()` runs on a restart while an old pipe may already be scheduled for destruction — `Destroy` on an already destroyed object is harmless because of the null check.
- Pipes are parented to the `PipeSpawner` transform, so they appear in the Hierarchy as children of `Gameplay/PipeSpawner`.
- `pause` does not call `StopSpawning`; `Time.timeScale = 0` already freezes `Update` timing (`deltaTime` = 0) and `FixedUpdate` (no physics steps while time is stopped).

---

## C.5 `ScoreManager.cs` — score and high score

**File:** `Assets/Scripts/ScoreManager.cs` · **Attached to:** `Managers`

**Role:** hold the current round score, load the saved best score at startup, and persist a new best only when a round finishes.

### Inspector fields

| Inspector field | C# | Type | Default | What it does |
| --- | --- | --- | --- | --- |
| **High Score Key** | `highScoreKey` | string | `"HighScore"` | `PlayerPrefs` key under which the best score is stored |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_score` | int | Points in the current round |
| `_highScore` | int | Best score loaded at startup, updated on `CommitHighScore` |

### Events and properties

| Member | Signature | Meaning |
| --- | --- | --- |
| `Score` | `int` get | Current round score |
| `HighScore` | `int` get | Best score (includes a committed round after `CommitHighScore`) |
| `ScoreChanged` | `event Action<int>` | Raised by `ResetScore` and `AddPoint` with the new score. Available for other listeners; the scene's `GameManager` currently updates the UI directly instead of subscribing |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | Scene load | `_highScore = PlayerPrefs.GetInt(highScoreKey, 0)` — defaults to 0 on a first run |
| `ResetScore()` | **public** | `EnterMainMenu`, `StartGame` | `_score = 0`; raises `ScoreChanged(0)`. Does not touch `_highScore` |
| `AddPoint(amount = 1)` | **public** | `GameManager.HandlePipePassed` | `_score += amount`; raises `ScoreChanged(_score)` |
| `CommitHighScore()` | **public** → bool | `GameManager.DeathRoutine`, before showing the Game Over panel | If `_score <= _highScore` → returns `false` (not a record). Else `_highScore = _score`, `PlayerPrefs.SetInt(highScoreKey, _highScore)`, `PlayerPrefs.Save()`, returns `true` |
| `ResetHighScore()` | **public** | Not called by the game; for tests / a future "reset progress" button | `_highScore = 0`, `PlayerPrefs.DeleteKey(highScoreKey)`, `PlayerPrefs.Save()` |

### Notes & gotchas

- **A tie is not a new best:** `_score <= _highScore` returns false. To get the "NEW BEST!" badge you must beat the record strictly.
- **Persistence timing:** writing only in `CommitHighScore` avoids a disk write on every pipe and means the stored best can never be a half-finished run. `PlayerPrefs.Save()` flushes to disk immediately so a crash or force-quit right after the Game Over panel does not lose the record.
- `ResetHighScore()` clears the key but the main menu's "BEST" label only refreshes the next time `ShowMainMenu` runs (enter the menu again or restart Play mode).
- On macOS, `PlayerPrefs` are stored in `~/Library/Preferences/<company>.<product>.plist`; in the Editor they survive between Play sessions unless you use Edit → Clear All PlayerPrefs.

---

## C.6 `AudioManager.cs` — sound effects, music and audio preferences

**File:** `Assets/Scripts/AudioManager.cs` · **Attached to:** `Managers`

**Role:** one central audio hub. All sound effects play through `sfxSource.PlayOneShot`; the looping track plays through `musicSource`. Sound and music can be turned off independently and the choices persist via `PlayerPrefs`.

### Inspector fields

| Inspector field | C# | Type | Default (scene) | What it does |
| --- | --- | --- | --- | --- |
| **Sfx Source** | `sfxSource` | AudioSource | `Managers/SfxSource` | 2D, non-looping source used for one-shots |
| **Music Source** | `musicSource` | AudioSource | `Managers/MusicSource` | 2D looping source for the background track |
| **Wing Clip** | `wingClip` | AudioClip | `Audio/wing.wav` | Flap whoosh |
| **Point Clip** | `pointClip` | AudioClip | `Audio/point.wav` | Score ding; also the "sound back on" confirmation |
| **Hit Clip** | `hitClip` | AudioClip | `Audio/hit.wav` | Crash crunch |
| **Game Over Clip** | `gameOverClip` | AudioClip | `Audio/gameover.wav` | Descending jingle |
| **Countdown Clip** | `countdownClip` | AudioClip | `Audio/countdown.wav` | Tick for "3", "2", "1" |
| **Go Clip** | `goClip` | AudioClip | `Audio/go.wav` | "GO!" chime |
| **Music Clip** | `musicClip` | AudioClip | `Audio/music.wav` | Looping music |
| **Sfx Volume** | `sfxVolume` | float [0–1] | 0.85 | Master volume multiplied into every `PlayClip` call |
| **Music Volume** | `musicVolume` | float [0–1] | 0.38 | Volume applied to `musicSource` |
| **Sound Pref Key** | `soundPrefKey` | string | `"SoundEnabled"` | `PlayerPrefs` key (1 = on, 0 = off) |
| **Music Pref Key** | `musicPrefKey` | string | `"MusicEnabled"` | `PlayerPrefs` key (1 = on, 0 = off) |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_soundEnabled` | bool (starts `true`) | Loaded from `PlayerPrefs` in `Awake` |
| `_musicEnabled` | bool (starts `true`) | Loaded from `PlayerPrefs` in `Awake` |

### Events and properties

| Member | Signature | Meaning |
| --- | --- | --- |
| `SoundEnabled` | `bool` get | True when sound effects are allowed |
| `MusicEnabled` | `bool` get | True when music is allowed |
| `SettingsChanged` | `event Action<bool, bool>` | Raised with `(soundEnabled, musicEnabled)` after any change; `GameManager` listens and calls `UIManager.RefreshAudio` |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | Scene load | Loads both prefs with default 1 (`PlayerPrefs.GetInt(key, 1) == 1`). Forces the SFX source: `playOnAwake = false`, `loop = false`, `volume = sfxVolume`, `spatialBlend = 0`. Forces the music source: `playOnAwake = false`, `loop = true`, `volume = musicVolume`, `spatialBlend = 0`, `clip = musicClip` |
| `Start()` | private | Before first frame | If `_musicEnabled`, calls `StartMusic()` |
| `ToggleSound()` | **public** | `GameManager.HandleSoundToggleRequested` | `SetSoundEnabled(!_soundEnabled, playConfirmSound: true)` |
| `ToggleMusic()` | **public** | `GameManager.HandleMusicToggleRequested` | `SetMusicEnabled(!_musicEnabled)` |
| `SetSoundEnabled(enabled, playConfirmSound = false)` | **public** | `ToggleSound` (and callable directly) | Stores the flag, `PlayerPrefs.SetInt(soundPrefKey, enabled ? 1 : 0)`, `PlayerPrefs.Save()`. If turning **off**: `sfxSource.Stop()` (cuts any playing effect). If turning **on** with `playConfirmSound`: plays `pointClip` at volume 1. Raises `SettingsChanged` |
| `SetMusicEnabled(enabled)` | **public** | `ToggleMusic` | Stores the flag, saves the pref, calls `StartMusic()` if enabled else `StopMusic()`, raises `SettingsChanged` |
| `StartMusic()` | **public** | `Start`, `EnterMainMenu`, `SetMusicEnabled(true)` | Returns if music is disabled or the source/clip is missing. Sets clip, `loop = true`, `volume = musicVolume`; if not already playing → `Play()` |
| `StopMusic()` | **public** | `SetMusicEnabled(false)` | Stops the music source if it is playing |
| `PlayFlap()` | **public** | `GameManager.HandleBirdFlapped` | `PlayClip(wingClip, 0.9f)` |
| `PlayPoint()` | **public** | `GameManager.HandlePipePassed` | `PlayClip(pointClip, 0.9f)` |
| `PlayHit()` | **public** | `GameManager.HandleBirdHit` | `PlayClip(hitClip, 1f)` |
| `PlayGameOver()` | **public** | `GameManager.HandleBirdHit` | `PlayClip(gameOverClip, 0.95f)` |
| `PlayCountdown()` | **public** | `GameManager.CountdownRoutine` | `PlayClip(countdownClip, 0.85f)` |
| `PlayGo()` | **public** | `GameManager.CountdownRoutine` | `PlayClip(goClip, 0.9f)` |
| `PlayClip(clip, volumeScale)` | private | All `Play*` methods | If sound is disabled, or clip/source is null → return. Otherwise `sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume × volumeScale))` |

### Notes & gotchas

- **`PlayOneShot` allows overlap.** The hit crunch and the game-over jingle are both triggered in `HandleBirdHit`; the second does not cut off the first.
- **Music restarts from the beginning** when toggled off and on again, because `Stop()` resets playback position. If you want it to resume where it left off, replace `Stop/Play` with `Pause/UnPause` in `SetMusicEnabled`/`StartMusic`.
- **Two separate preference keys** mean turning sound off never disables music and vice versa.
- `PlayerPrefs.Save()` is called on every toggle so a crash right after clicking a toggle does not lose the preference.
- `AudioManager.Start()` runs before `GameManager.Start()` in practice? Unity does not guarantee the order of `Start()` between different objects; it does not matter here, because `GameManager.Start()` calls `EnterMainMenu()` → `audioManager.StartMusic()`, and `StartMusic` is idempotent (`if (!musicSource.isPlaying) Play()`), so whichever runs first, the music starts exactly once.

---

## C.7 `CameraShake.cs` — crash screen shake

**File:** `Assets/Scripts/CameraShake.cs` · **Attached to:** `Main Camera`

**Role:** briefly moves the camera to a random offset around its rest position and settles it back. Uses unscaled time so it would still play if the game were frozen.

### Inspector fields

| Inspector field | C# | Type | Default (scene) | What it does |
| --- | --- | --- | --- | --- |
| **Magnitude** | `magnitude` | float | 0.26 | Maximum offset radius in world units (random point inside a unit circle × magnitude × fade) |
| **Duration** | `duration` | float | 0.3 | Shake length in real seconds |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_restPosition` | Vector3 | Cached local position to return to |
| `_shakeRoutine` | Coroutine | Handle of the running shake so a new shake can cancel it |
| `_hasRestPosition` | bool | Guards caching so the resting position is captured only once |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | Scene load | `CacheRestPosition()` |
| `CacheRestPosition()` | private | `Awake`, `Shake` | If not cached yet: `_restPosition = transform.localPosition`; mark cached. (Caching once is important: if cached during a shake it would capture a shaken position as the "rest" position and drift) |
| `Shake()` | **public** | `GameManager.HandleBirdHit` | `Shake(magnitude, duration)` |
| `Shake(strength, length)` | **public** | `Shake()`, or directly for a bigger/smaller shake | Caches rest position; stops the previous `_shakeRoutine` if any; starts `ShakeRoutine(strength, length)` |
| `ShakeRoutine(strength, length)` | private coroutine | From `Shake` | While `elapsed < length`: `elapsed += Time.unscaledDeltaTime`; `fade = 1 − Clamp01(elapsed / length)`; `offset = Random.insideUnitCircle × (strength × fade)`; `localPosition = _restPosition + (offset.x, offset.y, 0)`. After the loop: restore `_restPosition`, clear the routine handle |
| `OnDisable()` | Unity message | Component/camera disabled | Restores `_restPosition` if it was cached, so the camera is never left offset |

### Notes & gotchas

- `Random.insideUnitCircle` returns a random `Vector2` with length ≤ 1, so the maximum displacement is `magnitude` and the shake is not biased toward the diagonals like a random square would be.
- Because fade goes linearly from 1 to 0, the jolt is strongest on the first frame and calms down smoothly.
- **Do not cache the rest position in `Start()`** or after the first shake — `Awake()` is correct because the camera starts at (0, 0, −10).

---

## C.8 `BackgroundScroller.cs` — seamless parallax scrolling

**File:** `Assets/Scripts/BackgroundScroller.cs` · **Attached to:** `Background/Clouds`, `Background/City`, `Background/Ground`

**Role:** slide a layer to the left and snap it back by exactly one layer width so the two identical child sprites loop invisibly.

### Inspector fields

| Inspector field | C# | Type | Default (scene) | What it does |
| --- | --- | --- | --- | --- |
| **Layer Width** | `layerWidth` | float | 15.36 (all three) | Width of **one** copy of the layer in world units; also the distance the second copy sits to the right and the exact wrap distance |
| **Speed** | `speed` | float | 0.32 (Clouds), 0.75 (City), 2.6 (Ground) | Leftward scroll speed in units/s. Different speeds between layers create the parallax depth |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_startPosition` | Vector3 | Local position captured in `Awake` (the wrap reference) |
| `_hasStartPosition` | bool | Guard so nothing moves before the start position is known |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | Scene load | Records `transform.localPosition` as `_startPosition`; sets `_hasStartPosition = true` |
| `Update()` | Unity message | Every frame | Returns if not initialised or `speed ≈ 0`. Subtracts `speed × Time.deltaTime` from `localPosition.x`. If `position.x <= _startPosition.x − layerWidth`, adds `layerWidth` back (snap). Writes `localPosition` |
| `SetSpeed(newSpeed)` | **public** | Nothing in this game calls it; available for a future speed ramp | Changes `speed` at runtime |

### Notes & gotchas

- **Why the jump is invisible:** the parent has two children with the same sprite at local x = 0 and x = +`layerWidth`. When the parent has moved left by exactly `layerWidth`, child B now sits exactly where child A was at the start — and both show the same image at the same y. Shifting the parent right by `layerWidth` therefore changes nothing on screen. (Because the wrap uses `<=` and adds one `layerWidth` per frame, even a huge frame hitch leaves it at most one width behind.)
- **`layerWidth` must equal the real width of one copy** (15.36 units for the 1536-px backgrounds at 100 PPU) or the snap will visibly jump. `City` is scaled (1, 1.35, 1) — only Y is scaled, so 15.36 is still correct for X.
- **Pausing is automatic:** `Time.deltaTime` is 0 when `Time.timeScale = 0`, so all three layers freeze during pause and Game Over without any extra code.
- The scrolling layers move even on the main menu and countdown — that is intended ambience. They do **not** move while the Game Over panel is showing, because time is frozen at 0.

---

## C.9 `UIButtonEffects.cs` — hover / press animation for buttons

**File:** `Assets/Scripts/UIButtonEffects.cs` · **Attached to:** every Button (11 buttons: Play, Quit, MainMenu Sound/Music, HUD Pause, Pause Resume/Restart/MainMenu/Sound/Music, GameOver Restart/MainMenu)

**Role:** a tiny juice script that scales and tilts its own RectTransform smoothly on pointer hover/press. Replaces Unity's built-in Button transitions. Implements Unity's pointer event interfaces (`IPointerEnterHandler`, `IPointerExitHandler`, `IPointerDownHandler`, `IPointerUpHandler`), which the EventSystem calls automatically because a `Graphic` (the button Image) with `raycastTarget` is on the same object.

### Inspector fields

| Inspector field | C# | Type | Default (scene) | What it does |
| --- | --- | --- | --- | --- |
| **Hover Scale** | `hoverScale` | float | 1.07 | Scale multiplier while hovered |
| **Press Scale** | `pressScale` | float | 0.94 | Scale multiplier while pressed (takes priority over hover) |
| **Hover Tilt** | `hoverTilt` | float | 2.5 in code, **2.2** in every scene button | Extra Z rotation (degrees) while hovered |
| **Animation Speed** | `animationSpeed` | float | 16 | Easing rate; higher = snappier, lower = lazier |
| **Effect Enabled** | `effectEnabled` | bool | true | When false, targets are forced to scale 1 / tilt 0 (useful to disable the effect on a button without removing the component) |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_baseScale` | Vector3 | The transform's localScale at init — the animation works relative to this |
| `_baseRotation` | Quaternion | The transform's localRotation at init |
| `_targetScale` | float | Current target multiplier (1, 1.07 or 0.94) |
| `_targetTilt` | float | Current target tilt in degrees (0 or 2.2) |
| `_hovered` | bool | Pointer is inside the button |
| `_pressed` | bool | Pointer button is held down on the button |
| `_initialised` | bool | Whether the base scale/rotation have been captured |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | Scene load | `EnsureInitialised()` |
| `EnsureInitialised()` | private | `Awake` | If not initialised: capture `_baseScale`, `_baseRotation`, reset target scale to 1, mark initialised |
| `OnEnable()` | Unity message | Component enabled | Resets hovered/pressed flags and targets (so a panel shown again never starts in a stale hover state). Note: the visual transform is not snapped back here if it was disabled mid-hover; `OnDisable` already restored it |
| `OnDisable()` | Unity message | Component disabled | Restores `_baseScale` and `_baseRotation` |
| `OnPointerEnter(PointerEventData)` | interface | Pointer enters the button | `_hovered = true; RefreshTargets();` |
| `OnPointerExit(PointerEventData)` | interface | Pointer leaves | `_hovered = false; _pressed = false; RefreshTargets();` |
| `OnPointerDown(PointerEventData)` | interface | Left mouse/touch pressed on the button | `_pressed = true; RefreshTargets();` |
| `OnPointerUp(PointerEventData)` | interface | Pointer released | `_pressed = false; RefreshTargets();` (even if released off the button, `OnPointerExit` will also fire) |
| `RefreshTargets()` | private | Pointer callbacks | If `!effectEnabled` → target scale 1, tilt 0. Else if `_pressed` → `pressScale`, tilt 0. Else if `_hovered` → `hoverScale`, `hoverTilt`. Else → 1, 0 |
| `Update()` | Unity message | Every rendered frame (unscaled time) | `blend = 1 − exp(−animationSpeed × Time.unscaledDeltaTime)`. Scale: `current = localScale.x / max(0.0001, baseScale.x)`; `next = Lerp(current, _targetScale, blend)`; `localScale = _baseScale × next`. Tilt: reads `localEulerAngles.z` normalised to (−180, 180]; `nextTilt = Lerp(currentTilt, _targetTilt, blend)`; `localRotation = _baseRotation × Quaternion.Euler(0, 0, nextTilt)` |

### Notes & gotchas

- **`unscaledDeltaTime`** is what keeps buttons bouncy while paused (`timeScale = 0`).
- **Scale is applied to the whole button object**, so its label and icon children scale with it.
- Buttons must have **`Transition = None`** on the `Button` component. If the built-in Color Tint is left on, the Image colour will change on hover while the scale animates, which fights the custom look.
- **Every button is identical in its effect values** (hover scale 1.07, press scale 0.94, hover tilt 2.2, speed 16) — the builder's `CreateButton` helper configures them all the same way.
- The hover/press interfaces only fire if the EventSystem's `GraphicRaycaster` on the Canvas has `raycastTarget = true` on the same object as the `UIButtonEffects` component (the Button's Image is the raycast target).

---

## C.10 `UIManager.cs` — every panel, button and UI animation

**File:** `Assets/Scripts/UIManager.cs` · **Attached to:** `UICanvas`

**Role:** own the five panels (Main Menu, HUD, Countdown, Pause, Game Over), fade and pop them with unscaled-time coroutines, wire every `Button.onClick` to an event, and swap the audio toggle icons. It **never changes game state directly** — it just raises events.

### Inspector fields

| Group | Inspector field | C# | Type | Scene value | What it does |
| --- | --- | --- | --- | --- | --- |
| Main Menu | **Main Menu Group** | `mainMenuGroup` | CanvasGroup | `MainMenu` | Fades the whole main menu |
| | **Menu High Score Text** | `menuHighScoreText` | TMP_Text | `MainMenu/BestPill/BestText` | Shows `"BEST  N"` |
| | **Play Button** | `playButton` | Button | `MainMenu/PlayButton` | Raises `PlayRequested` |
| | **Quit Button** | `quitButton` | Button | `MainMenu/QuitButton` | Raises `QuitRequested` |
| HUD | **Hud Group** | `hudGroup` | CanvasGroup | `HUD` | Fades the score + pause button |
| | **Score Text** | `scoreText` | TMP_Text | `HUD/ScoreText` | In-game score number |
| | **Pause Button** | `pauseButton` | Button | `HUD/PauseButton` | Raises `PauseRequested` |
| Countdown | **Countdown Group** | `countdownGroup` | CanvasGroup | `Countdown` | Visibility of the big number |
| | **Countdown Text** | `countdownText` | TMP_Text | `Countdown/CountdownText` | "3", "2", "1", "GO!" |
| | **Countdown Color** | `countdownColor` | Color | white | Label colour for numbers |
| | **Go Color** | `goColor` | Color | Yellow (1, 0.82, 0.25) | Label colour for "GO!" (script default was (1, 0.86, 0.2)) |
| Pause | **Pause Group** | `pauseGroup` | CanvasGroup | `PausePanel` | Fades the pause panel |
| | **Resume Button** | `resumeButton` | Button | `PausePanel/Card/ResumeButton` | Raises `ResumeRequested` |
| | **Pause Restart Button** | `pauseRestartButton` | Button | `PausePanel/Card/RestartButton` | Raises `RestartRequested` |
| | **Pause Menu Button** | `pauseMenuButton` | Button | `PausePanel/Card/MenuButton` | Raises `MainMenuRequested` |
| Game Over | **Game Over Group** | `gameOverGroup` | CanvasGroup | `GameOverPanel` | Fades the Game Over panel |
| | **Game Over Card** | `gameOverCard` | RectTransform | `GameOverPanel/Card` | Scaled by the card pop animation |
| | **Game Over Score Text** | `gameOverScoreText` | TMP_Text | `GameOverPanel/Card/ScoreValue` | Final round score |
| | **Game Over Best Text** | `gameOverBestText` | TMP_Text | `GameOverPanel/Card/BestValue` | Best score after commit |
| | **New Best Badge** | `newBestBadge` | GameObject | `GameOverPanel/Card/NewBestBadge` | Activated only on a new record |
| | **Game Over Restart Button** | `gameOverRestartButton` | Button | `GameOverPanel/Card/RestartButton` | Raises `RestartRequested` |
| | **Game Over Menu Button** | `gameOverMenuButton` | Button | `GameOverPanel/Card/MenuButton` | Raises `MainMenuRequested` |
| Audio Toggles | **Sound Buttons** | `soundButtons` | Button[] | 2: MainMenu + Pause SoundToggle | Each raises `SoundToggleRequested` |
| | **Music Buttons** | `musicButtons` | Button[] | 2: MainMenu + Pause MusicToggle | Each raises `MusicToggleRequested` |
| | **Sound Icons** | `soundIcons` | Image[] | 2: the matching `Icon` Images | Sprites swapped by `RefreshAudio` |
| | **Music Icons** | `musicIcons` | Image[] | 2 | Sprites swapped by `RefreshAudio` |
| | **Sound On Sprite** | `soundOnSprite` | Sprite | `icon_sound_on` | |
| | **Sound Off Sprite** | `soundOffSprite` | Sprite | `icon_sound_off` | |
| | **Music On Sprite** | `musicOnSprite` | Sprite | `icon_music_on` | |
| | **Music Off Sprite** | `musicOffSprite` | Sprite | `icon_music_off` | |
| Animation | **Panel Fade Duration** | `panelFadeDuration` | float | 0.3 | Only used by `ShowGameOver`'s fade (`panelFadeDuration + 0.05`); other fades use their own constants |

### Events (all raised from button clicks)

| Event | Raised when | Listened to by `GameManager` as |
| --- | --- | --- |
| `PlayRequested` | PLAY clicked | `HandlePlayRequested` → `StartGame()` (only from MainMenu) |
| `RestartRequested` | Restart clicked on Pause **or** Game Over | `HandleRestartRequested` → `Time.timeScale = 1; StartGame()` (only from Paused/GameOver) |
| `MainMenuRequested` | Main Menu clicked on Pause **or** Game Over | `HandleMainMenuRequested` → `EnterMainMenu()` |
| `QuitRequested` | QUIT clicked (main menu) | `QuitGame` |
| `PauseRequested` | HUD pause button | `HandlePauseRequested` → `PauseGame()` (only while Playing) |
| `ResumeRequested` | RESUME clicked | `HandleResumeRequested` → `ResumeGame()` (only while Paused) |
| `SoundToggleRequested` | either SOUND pill | `HandleSoundToggleRequested` → `audioManager.ToggleSound()` |
| `MusicToggleRequested` | either MUSIC pill | `HandleMusicToggleRequested` → `audioManager.ToggleMusic()` |

### Runtime-only fields

| Field | Type | Purpose |
| --- | --- | --- |
| `_mainRoutine`, `_hudRoutine`, `_pauseRoutine`, `_gameOverRoutine`, `_countdownRoutine` | Coroutine | Handle of each panel's current fade, so a new fade can cancel the previous one |
| `_scorePunchRoutine` | Coroutine | The score pop animation |
| `_countdownPopRoutine` | Coroutine | The countdown number pop |
| `_badgePopRoutine` | Coroutine | The "NEW BEST!" badge pop |
| `_scoreBaseScale` | Vector3 | Resting localScale of `scoreText.rectTransform` |
| `_countdownBaseScale` | Vector3 | Resting localScale of `countdownText.rectTransform` |
| `_gameOverCardBaseScale` | Vector3 | Resting localScale of `gameOverCard` |
| `_badgeBaseScale` | Vector3 | Resting localScale of the badge (remember the badge also has a 5° rotation — only scale is animated) |

### Methods

| Method | Access | When | What it does |
| --- | --- | --- | --- |
| `Awake()` | private | Scene load | Caches the four base scales; calls `WireButtons()`; sets initial panel states: main menu alpha 1 interactive, the other four alpha 0 non-interactive |
| `WireButtons()` | private | `Awake` | Adds an `onClick` listener to every button. Each listener first calls `ClearSelection()` then invokes the matching event with `?.Invoke()` (safe if nobody is listening). Arrays (`soundButtons`, `musicButtons`) loop over every button |
| `ShowMainMenu(highScore, instant = false)` | **public** | `GameManager.EnterMainMenu` | Sets `menuHighScoreText.text = "BEST  " + highScore`; **`newBestBadge.SetActive(false)`**; fades `mainMenuGroup` to 1 over 0.45 s (or immediately when `instant`); fades the other four groups to 0 with duration 0 (immediate), non-interactive |
| `HideMainMenu(duration = 0.22f)` | **public** | `GameManager.StartGame` (default 0.22) | Fades `mainMenuGroup` to 0 over `duration`, non-interactive |
| `ShowHud()` | **public** | `GameManager.CountdownRoutine` at "GO!" | `SetScore(0)`; fades `hudGroup` to 1 over 0.25 s; becomes interactive at the end |
| `HideHud(duration = 0.15f)` | **public** | `GameManager.StartGame` (passes `0f`) | Fades `hudGroup` to 0 over `duration`; non-interactive |
| `SetScore(score)` | **public** | `ShowHud`, `GameManager.HandlePipePassed` | Sets `scoreText.text = score.ToString()` |
| `PunchScore()` | **public** | `GameManager.HandlePipePassed` | Stops a running punch; starts `PunchRoutine(scoreText.rectTransform, _scoreBaseScale, 1.38f, 0.3f)` |
| `ShowCountdown()` | **public** | `GameManager.StartGame` | Fades `countdownGroup` to alpha 1 with duration 0 and `interactiveAtEnd = false` (numbers don't need clicks) |
| `SetCountdownText(text, isGo = false)` | **public** | `GameManager.CountdownRoutine` | Sets text, colour (`goColor` if `isGo` else `countdownColor`), forces `countdownGroup.alpha = 1`; stops the previous pop; starts `CountdownPopRoutine()` |
| `HideCountdown()` | **public** | `GameManager.CountdownRoutine` (0.6 s after "GO!") | Fades `countdownGroup` to 0 over 0.25 s |
| `CountdownPopRoutine()` | private coroutine | `SetCountdownText` | Phase 1 (0.14 s): scale from 0.35× to 1.18× with ease-out `1 − (1−k)²`. Phase 2 (0.09 s): scale from 1.18× back to 1×. Ends on `_countdownBaseScale`, clears the handle. Unscaled time |
| `ShowPause()` | **public** | `GameManager.PauseGame` | Fades `pauseGroup` to 1 over 0.2 s; becomes interactive at the end |
| `HidePause()` | **public** | `GameManager.StartGame`, `ResumeGame` | Fades `pauseGroup` to 0 over 0.15 s |
| `ShowGameOver(score, bestScore, isNewBest)` | **public** | `GameManager.DeathRoutine` | Sets score/best texts; `newBestBadge.SetActive(isNewBest)`; fades `gameOverGroup` to 1 over `panelFadeDuration + 0.05` (0.35 s); stops any score punch; starts `CardPopRoutine()`; if `isNewBest` stops any old badge pop and starts `BadgePopRoutine()` |
| `HideGameOver()` | **public** | `GameManager.StartGame` | Fades `gameOverGroup` to 0 over 0.15 s; hides `newBestBadge` |
| `CardPopRoutine()` | private coroutine | `ShowGameOver` | 0.4 s; `gameOverCard.localScale = base × LerpUnclamped(0.86, 1, easeOutBack(k))`; ends exactly on `_gameOverCardBaseScale` |
| `BadgePopRoutine()` | private coroutine | `ShowGameOver` when `isNewBest` | 0.45 s; `badge.localScale = base × LerpUnclamped(0.2, 1, easeOutBack(k))`; ends on `_badgeBaseScale`. (Badge missing → `yield break`) |
| `RefreshAudio(soundOn, musicOn)` | **public** | `GameManager.HandleAudioSettingsChanged`, `EnterMainMenu` | For each Image in `soundIcons`: `sprite = soundOn ? soundOnSprite : soundOffSprite`. Same for `musicIcons` with the music sprites |
| `ApplyImmediate(group, alpha, interactive)` | private static | `Awake`, `FadePanel` with duration ≤ 0 | Sets `alpha`, `interactable`, `blocksRaycasts` in one go |
| `FadePanel(group, running, targetAlpha, duration, interactiveAtEnd)` | private | Every show/hide method | If `group == null` → return null. Stops `running` if not null. If `duration <= 0`: `ApplyImmediate(group, targetAlpha, interactiveAtEnd && targetAlpha > 0.5f)` and return null. Else returns `StartCoroutine(FadeRoutine(...))` |
| `FadeRoutine(group, targetAlpha, duration, interactiveAtEnd)` | private coroutine | `FadePanel` | Reads `startAlpha`; during the fade forces `interactable = false` and `blocksRaycasts = false`; each frame (unscaled) advances `k` and applies smoothstep `k²(3 − 2k)` between start and target; at the end sets exact `targetAlpha`, then `visible = targetAlpha > 0.5`; `interactable = blocksRaycasts = interactiveAtEnd && visible` |
| `PunchRoutine(rect, baseScale, punchScale, duration)` | private static coroutine | `PunchScore` | For `k` 0→1 in unscaled time: `rect.localScale = baseScale × (1 + (punchScale − 1) × sin(k × π))` — up to `punchScale` (1.38) and back; ends at `baseScale` |
| `ClearSelection()` | private static | Every button onClick listener | If there is a selected object, `EventSystem.current.SetSelectedGameObject(null)`. Prevents Space/Enter from re-triggering the last clicked button |

### Ease-out-back (the pop overshoot)

Both `CardPopRoutine` and `BadgePopRoutine` use the classic "ease out back" formula:

```csharp
const float c1 = 1.70158f;
const float c3 = c1 + 1f;
float eased = 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
localScale = baseScale * Mathf.LerpUnclamped(0.86f, 1f, eased);
```

`eased` rises past 1 around 70% of the way and then settles back to exactly 1 — the "boing" overshoot. `LerpUnclamped` (not `Lerp`) is required so the overshoot above 1 is not clamped away.

### Notes & gotchas

- **Stopping old coroutines is essential.** If a fade were interrupted by another fade without stopping the old one, both would write `group.alpha` every frame and the result would flicker. Each panel stores its own handle and passes it into `FadePanel`.
- **Every button's listener calls `ClearSelection()`** — this is the fix for "pressing Space flaps AND re-clicks the last button" bug.
- **`ShowMainMenu` hides the badge.** Without that line, returning to the main menu after a record round would leave the yellow "NEW BEST!" sticker floating over the menu (it would only disappear at the next Game Over, invisible behind the panels).
- **While a panel is fading it cannot be clicked** (`blocksRaycasts = false`), which prevents double-clicks during the 0.2–0.45 s transitions.
- **`ShowCountdown()` intentionally uses `interactiveAtEnd = false`**, so the Countdown CanvasGroup shows alpha 1 but is never clickable — there is nothing to click anyway, and it avoids blocking raycasts.
- **`panelFadeDuration` only drives the Game Over fade.** The other durations (0.45, 0.25, 0.2, 0.15, 0.22, 0.35) are hard-coded in each method — a fine thing to parameterise later if you want.
- **`Awake` runs before `GameManager.Start`.** `GameManager.EnterMainMenu(true)` is what first calls `ShowMainMenu(highScore, instant: true)`, refreshing the "BEST" number from `PlayerPrefs`.

---

## C.11 `GameManager.cs` — the state machine and the glue

**File:** `Assets/Scripts/GameManager.cs` · **Attached to:** `Managers`

**Role:** the brain. It owns the five-state game flow, subscribes to every gameplay and UI event, resets everything between rounds, runs the countdown and death coroutines, handles pause/resume and quitting. Class attribute: `[NoAutoStaticsCleanup]` (Unity 6 lifecycle-management hint that tells Unity not to auto-clean the static `Instance` — `OnDestroy` clears it manually; it also silences a Unity.Analyzers warning).

### Nested type: `GameState` enum

| Value | Meaning |
| --- | --- |
| `MainMenu` | Start state; `EnterMainMenu(true)` is called in `Start()` |
| `Countdown` | 3-2-1 running; controls locked; HUD hidden |
| `Playing` | Active round; bird control enabled; pipes spawning; score counting |
| `Paused` | `Time.timeScale = 0`; bird control disabled; pause panel shown |
| `GameOver` | From the fatal hit until Restart/MainMenu; during `deathDelay` time still runs (bird tumbles), then time freezes and the panel shows |

### Inspector fields

| Group | Inspector field | C# | Type | Scene value | What it does |
| --- | --- | --- | --- | --- | --- |
| Systems | **Bird** | `bird` | Bird | `Gameplay/Bird` | For resets, enabling/disabling control, flight start, and its `Flapped`/`Hit` events |
| | **Pipe Spawner** | `pipeSpawner` | PipeSpawner | `Gameplay/PipeSpawner` | Clear/start/stop pipes and `PipePassed` event |
| | **Score Manager** | `scoreManager` | ScoreManager | `Managers` | Reset score, add points, commit high score, read score/best |
| | **Audio Manager** | `audioManager` | AudioManager | `Managers` | Play sounds/music, toggle audio, read toggles, `SettingsChanged` event |
| | **Ui Manager** | `uiManager` | UIManager | `UICanvas` | Show/hide panels, set texts, refresh icons, subscribe to UI events |
| | **Camera Shake** | `cameraShake` | CameraShake | `Main Camera` | `Shake()` on crash |
| Effects | **Hit Particles** | `hitParticles` | ParticleSystem | `Gameplay/HitParticles` | Moved to the hit point and `Play()`ed on crash |
| Timing | **Countdown Step** | `countdownStep` | float | 0.62 | Real seconds each of "3", "2", "1" stays on screen (total 1.86 s before "GO!") |
| | **Death Delay** | `deathDelay` | float | 0.85 | Real seconds between the fatal collision and the Game Over panel / time freeze |

### Runtime-only / static members

| Member | Type | Purpose |
| --- | --- | --- |
| `Instance` | `public static GameManager { get; private set; }` | The single GameManager. Set in `Awake`, nulled in `OnDestroy` |
| `State` | `public GameState { get; private set; }` (starts `MainMenu`) | Current state; only the GameManager changes it |

### Unity messages

| Method | What it does |
| --- | --- |
| `Awake()` | Singleton duplicate guard (`if (Instance != null && Instance != this) { Destroy(gameObject); return; }`), sets `Instance = this`, forces `Time.timeScale = 1f` |
| `Start()` | Subscribes: `bird.Flapped += HandleBirdFlapped`, `bird.Hit += HandleBirdHit`, `pipeSpawner.PipePassed += HandlePipePassed`, all 8 `uiManager` events, `audioManager.SettingsChanged += HandleAudioSettingsChanged`. Then `EnterMainMenu(true)` (instant, no fade) |
| `OnDestroy()` | Unsubscribes all of the above with `-=`; nulls `Instance` if it is this |
| `Update()` | If `State` is neither `Playing` nor `Paused` → return. Reads `Keyboard.current`; if null → return. If `escapeKey.wasPressedThisFrame || pKey.wasPressedThisFrame` → `TogglePause()` |

### Public methods (the state transitions)

| Method | Called by | What it does, step by step |
| --- | --- | --- |
| `EnterMainMenu(bool instant = false)` | `Start(true)`, `HandleMainMenuRequested` | 1. `StopAllCoroutines()` (cancels countdown/death routines). 2. `Time.timeScale = 1`. 3. `State = MainMenu`. 4. Stop and clear `hitParticles`. 5. `pipeSpawner.ClearPipes()`. 6. `scoreManager.ResetScore()`. 7. `bird.ResetBird()` (hovering). 8. `uiManager.ShowMainMenu(scoreManager.HighScore, instant)` and `uiManager.RefreshAudio(audioManager.SoundEnabled, audioManager.MusicEnabled)`. 9. `audioManager.StartMusic()` |
| `StartGame()` | `HandlePlayRequested`, `HandleRestartRequested` | 1. `StopAllCoroutines()`. 2. `Time.timeScale = 1` (critical when Restart is clicked from a paused state). 3. `State = Countdown`. 4. Clear hit particles. 5. `pipeSpawner.ClearPipes()`. 6. `scoreManager.ResetScore()`. 7. `bird.ResetBird()`. 8. `uiManager.HidePause()`, `HideGameOver()`, `HideMainMenu()` (0.22 s fade), `HideHud(0f)` (instant), `ShowCountdown()`. 9. `StartCoroutine(CountdownRoutine())` |
| `TogglePause()` | `Update` (P/Esc) | If `Playing` → `PauseGame()`; else if `Paused` → `ResumeGame()`; otherwise nothing |
| `PauseGame()` | `HandlePauseRequested`, `TogglePause` | Only if `Playing`: `State = Paused`; `Time.timeScale = 0f`; `bird.DisableControl()`; `uiManager.ShowPause()` |
| `ResumeGame()` | `HandleResumeRequested`, `TogglePause` | Only if `Paused`: `Time.timeScale = 1f`; `State = Playing`; `bird.EnableControl()` if the bird is not dead; `uiManager.HidePause()` |
| `QuitGame()` | `HandleQuitRequested` (subscribed as `uiManager.QuitRequested += QuitGame`) | `PlayerPrefs.Save()`; in the Editor `EditorApplication.isPlaying = false`; in a build `Application.Quit()` (selected with `#if UNITY_EDITOR`) |

### Private coroutines

| Coroutine | Started by | Sequence |
| --- | --- | --- |
| `CountdownRoutine()` | `StartGame` | Sets `State = Countdown`. For each of `"3"`, `"2"`, `"1"`: `uiManager.SetCountdownText(step, false)`, `audioManager.PlayCountdown()`, wait `countdownStep` real seconds (`WaitForSecondsRealtime`). Then: `SetCountdownText("GO!", true)`, `PlayGo()`, **`State = Playing`**, `uiManager.ShowHud()`, `bird.BeginFlight()`, `bird.EnableControl()`, `pipeSpawner.StartSpawning()`. Wait 0.6 real seconds; `uiManager.HideCountdown()` |
| `DeathRoutine()` | `HandleBirdHit` | Waits `deathDelay` real seconds (the bird keeps tumbling, physics running). Then `Time.timeScale = 0f`. Then `bool isNewBest = scoreManager.CommitHighScore();` **first**, then reads `score` and `best`, then `uiManager.ShowGameOver(score, best, isNewBest)` |

### Private event handlers

| Handler | Trigger | Behaviour |
| --- | --- | --- |
| `HandlePlayRequested()` | `uiManager.PlayRequested` | Only in `MainMenu` → `StartGame()`. Ignored in every other state (so a stale click cannot restart a round) |
| `HandleRestartRequested()` | `uiManager.RestartRequested` | Only in `GameOver` or `Paused` → `Time.timeScale = 1f; StartGame()` |
| `HandleMainMenuRequested()` | `uiManager.MainMenuRequested` | If already in `MainMenu` → return; else `EnterMainMenu()` (fades the menu back in) |
| `HandlePauseRequested()` | `uiManager.PauseRequested` | Only in `Playing` → `PauseGame()` |
| `HandleResumeRequested()` | `uiManager.ResumeRequested` | Only in `Paused` → `ResumeGame()` |
| `HandleSoundToggleRequested()` | `uiManager.SoundToggleRequested` | `audioManager.ToggleSound()` |
| `HandleMusicToggleRequested()` | `uiManager.MusicToggleRequested` | `audioManager.ToggleMusic()` |
| `HandleAudioSettingsChanged(soundOn, musicOn)` | `audioManager.SettingsChanged` | `uiManager.RefreshAudio(soundOn, musicOn)` |
| `HandleBirdFlapped()` | `bird.Flapped` | If `State == Playing` → `audioManager.PlayFlap()` |
| `HandlePipePassed(pipe)` | `pipeSpawner.PipePassed` | If `State == Playing`: `scoreManager.AddPoint()`; `uiManager.SetScore(scoreManager.Score)`; `uiManager.PunchScore()`; `audioManager.PlayPoint()` |
| `HandleBirdHit(hitPoint)` | `bird.Hit` | If `State != Playing` → ignore. Else: `State = GameOver`; `bird.DisableControl()`; `pipeSpawner.StopSpawning()`; `cameraShake.Shake()`; `hitParticles.transform.position = (hitPoint.x, hitPoint.y, 0)` and `hitParticles.Play()`; `audioManager.PlayHit()`; `audioManager.PlayGameOver()`; `StartCoroutine(DeathRoutine())` |

### Notes & gotchas

- **State is assigned *before* the things it guards.** For example `State = Playing` comes before `ShowHud`, `BeginFlight`, `EnableControl`, `StartSpawning`, so anything that reacts synchronously is already allowed. Likewise `State = GameOver` comes before the effects so a second collision during the death tumble is ignored (`State != Playing`).
- **`StopAllCoroutines()` in both `EnterMainMenu` and `StartGame`** is what makes rapid flows safe: if Restart is clicked while `DeathRoutine` is still waiting (impossible via UI, possible from code), or Main Menu during a countdown, the old coroutine never fires later.
- **`WaitForSecondsRealtime`** is used for BOTH the countdown and the death delay. For the countdown, `timeScale` is 1 anyway, but realtime makes it robust if the game were paused during it. For the death delay, `timeScale` is still 1 (so the bird visibly falls), and the realtime wait keeps working once `timeScale` is set to 0 at the end.
- **Pause is checked in `Update` of the GameManager, not of Bird**, so it works even when the bird's control is disabled (it is still `Playing` until pause happens — and while `Paused`, `TogglePause` calls `ResumeGame`).
- **`GameManager` is an event hub; nothing else holds a reference to it.** Bird, PipeSpawner, UIManager and AudioManager have no idea the GameManager exists. That is why `PlayTestDriver`-style tests or a future replay system can subscribe to the same events.
- **Quit from the Editor stops Play mode** via `EditorApplication.isPlaying = false`; in a build, `Application.Quit()` does nothing in the Editor but closes a standalone player. (It has no effect on WebGL, where you cannot programmatically close a browser tab.)

---

# Part D — Common mistakes & fixes

These are the problems that trip up almost every first-time Unity 2D project — and several of them actually happened while building this one. Each row is: the **symptom** you see, the **cause**, and the **fix**.

## D.1 Visuals

| # | Symptom | Cause | Fix |
| --- | --- | --- | --- |
| 1 | Everything is **bright pink / magenta** | The sprite/particle material uses a shader that URP cannot render (e.g. the Built-in "Sprites/Default" shader), or the URP 2D Renderer is missing. | Assign `Assets/Materials/SpriteUnlit.mat` (shader `Universal Render Pipeline/2D/Sprite-Unlit-Default`) to every SpriteRenderer and `ParticleSpark.mat` to the particle renderer. Make sure **Project Settings → Graphics** has the URP asset with the **2D Renderer** assigned. |
| 2 | Pipes look stretched/blurry or are the wrong size | Wrong **Pixels Per Unit** (PPU) on the pipe textures. `pipe_body.png` is 32×32 and must be **32 PPU** to become exactly 1×1 world unit; the other art uses **100 PPU**. | Select the files under `Assets/Sprites/Pipes/` → Pixels Per Unit **32**. Select every other sprite → **100**. |
| 3 | Tiled pipes or sliced UI buttons look broken (only the middle of the image shows, or the rounded corners are cut) | Mesh Type is **Tight**. Tiled and Sliced rendering requires the full quad. | Set **Mesh Type = Full Rect** on every sprite (all of ours are). Re-import with Apply. |
| 4 | Rounded UI panels have square/distorted corners | `ui_round.png` has no Sprite Border, or the Image Type is Simple. | Set `ui_round.png`'s Sprite Border to **L 40, R 40, T 40, B 40** and set every pill/panel Image to **Type = Sliced**. |
| 5 | A pipe shaft shows a seam between the cap and the body | `capOverlap` is 0 or negative. | Keep `capOverlap = 0.04` so the body tucks slightly under the cap. |
| 6 | The bottom of a pipe draws **over** the grass | Sorting order. Pipes are order 0 and the ground must be **higher** than the pipes to cover them. | Set the ground sprites (`Ground_A`, `Ground_B`) to Sorting Order **5** (pipes 0, bird 10). |
| 7 | Outlined text is missing its outline, or changing the text colour turns the whole text navy | Text uses the plain font material, or someone edited the shared material's face colour instead of the component colour. | Assign `Assets/UI/Materials/TMP_Outline.mat` to the Material slot of TitleTop, TitleBottom, Tagline, Hint, ScoreText and CountdownText. Set the colour on the **component's Color** (it tints the face only; the outline stays navy). If TMP says "missing TMP Essentials", run **Window → TextMeshPro → Import TMP Essential Resources**. |
| 8 | The background layers visibly **jump** every few seconds while scrolling | `layerWidth` does not match the real world width of one copy, or the `_B` child is not exactly `layerWidth` to the right of `_A`. | With the 1536-px art at 100 PPU one copy is exactly **15.36** world units: `layerWidth = 15.36`, `Clouds_B/City_B/Ground_B` local X = **15.36**. (If you scale a layer on X, scale `layerWidth` by the same amount.) |
| 9 | The music loops with a tiny gap/click every cycle | The clip was imported as Vorbis/MP3 (encoder padding adds silence) or with Load Type Streaming. | Import `music.wav` as **PCM**, **Decompress On Load**, **Force To Mono** on (as in Step 5). |

## D.2 Physics & gameplay

| # | Symptom | Cause | Fix |
| --- | --- | --- | --- |
| 10 | `NullReferenceException` in the Console as soon as you press Play | A field left empty in the Inspector (most often `Bird`, `PipeSpawner`, `UIManager`, `HitParticles`, or the `Pipe` script's 9 child references). | Check Step 18's reference list, or every row of Part B. The Builder wires all of them; a manual scene must too. |
| 11 | The bird falls through the floor, or never dies when it touches a pipe | Missing / mis-sized tags. `Bird.OnCollisionEnter2D` only reacts to colliders tagged **`Pipe`** or **`Ground`**. The four pipe parts (caps and bodies) must carry the **`Pipe`** tag; the `Ground` parent must carry **`Ground`**. | Set tags on the *colliders'* GameObjects (Step 4 and Step 9). Remember the Pipe root's colliders are on its children, so tagging only the root is not enough. |
| 12 | Score never increases when passing a pipe | (a) Bird is not tagged `Bird`; (b) `ScoreTrigger._pipe` is empty; (c) the ScoreZone collider is not a trigger, or is not tall/wide enough; (d) there is no Rigidbody2D on the Pipe root. | Tag Bird `Bird`; wire `ScoreTrigger.Pipe → Pipe` (Make sure `Pipe.Awake()` calls `scoreTrigger.SetPipe(this)`); ScoreZone collider Is Trigger **on**, size (0.2, gapSize); Pipe root needs any Rigidbody2D (Kinematic here). |
| 13 | Passing one pipe awards **more than one point** (or points keep coming from one pipe) | The trigger fires more than once (bird wobbles across the 0.2-wide trigger) or a pipe re-enters. | `Pipe.NotifyPassed()` guards with `_hasPassed`. If you rewrite the script, keep the guard and reset it in `Initialize`. |
| 14 | Score rises **after** dying, or sound plays after Game Over | Event handlers are not guarded by state. | `GameManager.HandlePipePassed` and `HandleBirdFlapped` return unless `State == Playing`. If you add listeners, do the same. |
| 15 | Bird spins like a pinwheel when it clips a pipe | Rigidbody2D **Freeze Rotation Z** is off and the script also sets rotation. | Tick **Constraints → Freeze Rotation Z** (the script sets `freezeRotation = true` in `Awake` too). |
| 16 | Bird tunnels through a pipe when falling fast | Discrete collision detection on a small collider and high speed. | Set Collision Detection **Continuous** on the Bird's Rigidbody2D (and keep `maxFallSpeed` clamped in `FixedUpdate`). |
| 17 | Bird flapping feels frame-rate dependent, jitters, or ignores the tap when falling fast | Velocity applied in `Update` / via `AddForce`. | The finished `Bird` sets `linearVelocity` directly in `Flap()` and clamps it in `FixedUpdate`; keep physics edits in `FixedUpdate`. |
| 18 | Bird moves sideways / drifts | `Flap()` only sets Y? Actually `Flap()` sets `new Vector2(0f, flapVelocity)` — x is explicitly zeroed. | If you change `Flap()`, keep X at 0. |
| 19 | The bird falls or starts flying during the menu / countdown | Rigidbody2D **Simulated** left on, or `ResetBird` not called. | Leave Simulated **off** in the prefab; `Bird.Awake` forces `gravityScale = 0`; `GameManager.Start()` calls `EnterMainMenu(true)` → `bird.ResetBird()`; `BeginFlight()` turns simulation on at "GO!". |
| 20 | Pipes are impossible to reach (one near the ceiling, next near the floor) | Consecutive gaps are fully random. | Keep `maxGapShift = 1.45`, `minGapY = −1.05`, `maxGapY = 2.35` and `gapSize = 2.65` — the next gap is always within 1.45 units of the previous one. |
| 21 | Pipes pop into view or vanish on screen | Spawn/destroy positions are inside the camera's visible width. | `PipeSpawner.RecalculateBounds()` computes `_spawnX = cam.x + halfWidth + spawnMargin` and `_destroyX = cam.x − halfWidth − destroyMargin` from the real camera. Make sure `worldCamera` is set (or `Camera.main` finds the MainCamera-tagged camera). |
| 22 | Pipes spawn at a huge distance or immediately vanish after changing the Game view aspect | The bounds are cached at `Awake` and recomputed at `StartSpawning`. Fine as long as the aspect does not change mid-round. | Do not change camera size/aspect during play; if you must, call `RecalculateBounds()`. |
| 23 | First pipe takes ages to appear (or never) | `_spawnTimer` starts at 0 and `_spawning` only turns true in `StartSpawning()` at "GO!". | Expected: the first pipe spawns on the frame of "GO!" and needs ~2 s to cross the screen. |

## D.3 UI & input

| # | Symptom | Cause | Fix |
| --- | --- | --- | --- |
| 24 | **No button responds to clicks at all** | No EventSystem in the scene, or an EventSystem with the legacy `StandaloneInputModule` while the project uses the new Input System (Console shows an error about the legacy module). | Create `EventSystem` with **`InputSystemUIInputModule`** (Step 17.1). With `activeInputHandler: 1` (Input System only) the legacy module cannot read input. |
| 25 | Clicking a button also makes the bird flap | The flap check only tests `Mouse.current.leftButton.wasPressedThisFrame`. | `Bird.WasFlapPressed()` checks `!IsPointerOverUI()` (`EventSystem.current.IsPointerOverGameObject()`) for mouse clicks. A button Image has `raycastTarget = true`, so the EventSystem reports the pointer over UI. (Touches are not excluded in this project — see C.1 notes.) |
| 26 | Pressing **Space** after clicking PLAY re-triggers PLAY (or the last clicked button) instead of flapping | The clicked button stays the EventSystem's selected object; Space submits the selected UI element. | `UIManager.ClearSelection()` calls `EventSystem.current.SetSelectedGameObject(null)` in every button listener (Step 12). Also keep **First Selected** empty on the EventSystem. |
| 27 | `InvalidOperationException` / "InputSystemUIInputModule ... has no actions" or UI does nothing after switching to the new Input System | The Input System package is installed but the module has no default actions assigned, or `activeInputHandler` is still 0 (old) while code uses `UnityEngine.InputSystem`. | Import the default UI actions on the module (the "Assign Default Actions" button) or recreate the EventSystem with **UI → Event System**. Set **Project Settings → Player → Active Input Handling = Input System Package (New)**. |
| 28 | UI fades or button bounces **stop** while the pause menu is open | A coroutine uses `WaitForSeconds` / `Time.deltaTime`. With `Time.timeScale = 0`, scaled time is frozen. | All UI animations and camera shake must use **unscaled** time: `Time.unscaledDeltaTime` and `WaitForSecondsRealtime` (already done in `UIManager`, `UIButtonEffects`, `CameraShake`, and the GameManager's countdown/death routines). |
| 29 | After restarting from the Pause menu, the new round is frozen immediately | `Time.timeScale` stayed 0 from the pause. | `HandleRestartRequested` sets `Time.timeScale = 1f` **before** `StartGame()` and `StartGame()` sets it to 1 again (Step 13). Any new "restart" path must reset it. |
| 30 | Pressing Space during the countdown starts the bird early, or the bird falls during "3-2-1" | Input is processed before control is enabled. | `Bird._controlEnabled` is false until `EnableControl()` is called at "GO!" (`Update` checks `_controlEnabled && WasFlapPressed()` before calling `Flap()`). Keep the order in `CountdownRoutine`: `State = Playing` → `ShowHud` → `BeginFlight` → `EnableControl` → `StartSpawning`. |
| 31 | After dying, Restart shows the **old** score or **old** best (not including this round) | Reading the score/best before committing. | `DeathRoutine` calls `bool isNewBest = scoreManager.CommitHighScore();` **first**, then reads `Score` and `HighScore`. `CommitHighScore` updates `_highScore` before writing PlayerPrefs. |
| 32 | "NEW BEST!" badge stays visible on the Main Menu after returning from a record round | `ShowMainMenu` does not deactivate the badge. | `UIManager.ShowMainMenu` calls `newBestBadge.SetActive(false)` (and `HideGameOver` does too). `ShowGameOver` sets `SetActive(isNewBest)`. |
| 33 | `Time.timeScale` is 0 the very first time you press Play, or after a script reload | It is never reset at startup, or left at 0 by a previous session. | `GameManager.Awake()` sets `Time.timeScale = 1f`; `EnterMainMenu` and `StartGame` also set it to 1. |
| 34 | The bird hovers but **flaps** while on the menu; or pressing P/Esc in menus pauses nothing | `Flap()` is public and will start flight; pause only works in Playing/Paused. | Expected behaviour by design: input only flaps when `_controlEnabled`; `GameManager.Update` ignores P/Esc outside Playing/Paused. |
| 35 | PlayerPrefs not updated after a record / toggling sound | Forgot `PlayerPrefs.Save()`. | `CommitHighScore`, `SetSoundEnabled`, `SetMusicEnabled` all call `PlayerPrefs.Save()`. (PlayerPrefs also saves on quit, but saving immediately is safer.) |
| 36 | Sound plays twice after clicking the sound toggle, or sound cannot be turned off | Turning sound on plays the confirm ding only once in `SetSoundEnabled(true, playConfirmSound: true)`; turning off calls `sfxSource.Stop()`. | Keep `ToggleSound` → `SetSoundEnabled(!_soundEnabled, playConfirmSound: true)`; do not also call `PlayPoint` from the GameManager. |

## D.4 Editor & builder workflow

| # | Symptom | Cause | Fix |
| --- | --- | --- | --- |
| 37 | Running **Tools → Floppy Bird → Rebuild Everything** wipes your hand-made scene changes | By design: the builder deletes and recreates `Assets/Scenes/Game.unity`, both prefabs, the animator, materials and textures' import settings. | Do not run it to "fix one thing" unless you accept regenerating everything. Close/stop Play mode first (the menu is disabled in Play mode). Make a copy of `Assets/Scenes/Game.unity` if you want to keep a hand edit. |
| 38 | Rebuild fails with "it looks like another Unity instance is running" or file-in-use errors | The editor holds the scene/prefab open, or a build is running. | Exit Play mode, let any compile finish, then run the menu item again. |
| 39 | The builder menu item is greyed out | You are in Play mode (`EditorApplication.isPlaying`). | Stop Play mode. |
| 40 | `dotnet ef`-style lock error when building scripts: "Could not copy Core.dll / Access denied" (mostly a postigo note, but also applies to any running player) | A previous standalone player is still running and locking the data folder. | Close the running `Floppy Bird.app` before rebuilding; in Unity, stop Play mode before rebuilding scripts. |
| 41 | Double-clicking a `Pipe.prefab` and pressing Play shows all five children stacked at 0,0 | Prefab Mode hides the spawner; `Initialize` only runs when a pipe is spawned in the scene (or when the builder saves the preview layout). | That is expected in Prefab Mode. To preview the layout, temporarily call `Initialize(0, 2.65, 2.6, -8)` — the builder does this when it saves the prefab. |
| 42 | Your change in `Bird.cs` has no effect | You forgot to save the file (Unity does not compile unsaved edits), or the Console shows compile errors so Unity keeps running the last good assembly. | Save the file (`Cmd/Ctrl + S`), look at the Console, fix the first error, wait for the spinner to finish. |
| 43 | The standalone build fails with `UnityEditor does not exist in the current context` | An editor-only API is used outside `#if UNITY_EDITOR` in a runtime script, or a script using `UnityEditor` is placed outside an `Editor/` folder. | Put editor scripts under `Assets/Editor/` (like `FloppyBirdProjectBuilder.cs`), and guard `UnityEditor` calls with `#if UNITY_EDITOR` (as `GameManager.QuitGame` does). |
| 44 | The build succeeds but the game is empty / just a blue screen | The build's Scene List does not include `Game.unity` (e.g. it only has the template `SampleScene`). | **File → Build Profiles → Scene List → Add Open Scenes** with `Game.unity` open; remove `SampleScene`. |
| 45 | "Missing script" on an object after opening the project on another machine | A `.cs` file was moved/renamed without its `.meta`, or the class name no longer matches the filename. | Keep the class name equal to the file name, keep `.meta` files in version control. |
| 46 | The Game view looks squashed or the UI is tiny | Game view aspect is not 9:16. | Set the Game view aspect to **Portrait 9:16 (540×960)** (top-left dropdown of the Game tab). The Canvas Scaler was authored for 1080×1920 at match 0.5 and handles other ratios gracefully, but 9:16 is the intended layout. |

## D.5 Builder-specific gotchas (from building this project)

| Symptom | Cause | Fix |
| --- | --- | --- |
| Clicking a shifted SOUND/MUSIC pill doesn't flip the icon on the Pause card | The two toggle sets are separate arrays (`soundButtons[0]`/`[1]` etc.) and the icons are synced only through `AudioManager.SettingsChanged` → `GameManager` → `UIManager.RefreshAudio`. If the arrays are mis-sized or the icons not wired, the pause pill appears dead. | Wire both elements of `soundButtons`, `musicButtons`, `soundIcons`, `musicIcons` (index 0 = MainMenu, index 1 = PausePanel). |
| The pause toggles look washed out on the cream pause card | The MainMenu pills use alpha 0.78 for a dark background; the pause card is cream. | Pause pill background alpha is **0.96** (`CreateTogglePill(..., backgroundAlpha: 0.96f)`), MainMenu stays 0.78. |
| `NewBestBadge` cannot be found by `Find` at runtime | An **inactive** GameObject is skipped by `GameObject.Find` / `Transform.Find`? (`Transform.Find` still works on inactive children; `GameObject.Find` does not.) | `UIManager` holds a direct serialized reference to `newBestBadge` — never look it up by name. |
| Rebuilding fails on the `Sprite` import because `Pipes` textures keep their old PPU | Import settings are applied per asset path; `AssetImporter.SaveAndReimport` is needed after changing. | The builder's `ConfigureTextureImporters()` sets `Pipes → 32` and others `→ 100` and reimports; if you add a new sprite folder, add it to that method. |
| Hover tilt differs from what you see in code | Code default `hoverTilt` is 2.5; the builder's `CreateButton` sets every scene button to **2.2**. | 2.2 in the scene is the intended value; the 2.5 default only applies to a brand-new component. |
| "GO!" is a slightly different yellow than the script default | `UIManager.goColor` default is (1, 0.86, 0.2); the scene sets Yellow (1, 0.82, 0.25). | The scene value (Yellow) is intended; both come from the same palette constant. |

---

# Part E — Testing guide

## E.1 Before you press Play

| Check | How | Expected |
| --- | --- | --- |
| Console clean | Open the Console tab | 0 errors, 0 warnings on load (a first-time import may warn once; a second reload is clean) |
| Scene saved | Title bar shows `Game*`? | No asterisk — save with `Cmd/Ctrl + S` |
| Play mode stopped | Play button in the toolbar is blue-highlighted only when playing | Grey/black = stopped |
| Game view aspect | Game tab → aspect dropdown | **Portrait 9:16** (540×960) — the layout is designed for this |
| All references wired | Click `Managers`, `UICanvas`, `Gameplay/Bird`, `Gameplay/PipeSpawner` | Every field in Part B has its object; none say `None (…)` |
| Tags and layers | **Edit → Project Settings → Tags and Layers** | Tags `Pipe, Ground, Bird, ScoreZone`; layers 8 Pipe, 9 Ground, 10 Bird |
| Build scene list | **File → Build Profiles → Scene List** | Only `Assets/Scenes/Game.unity` checked |
| Fresh PlayerPrefs (optional) | **Edit → Clear All PlayerPrefs** (Editor menu; or delete the key in `~/Library/Preferences` on macOS) | Starts from BEST 0 and sound/music on |

## E.2 Manual test checklist

Play in the Editor, working down the table. Every row is independently repeatable.

### Main Menu

| # | Do | Expect |
| --- | --- | --- |
| M1 | Press Play ▶ | The menu fades in from black? No — the scene's MainMenu starts at alpha 1 and `EnterMainMenu(true)` shows it instantly. You see: `FLOPPY` (white, navy outline), `BIRD` (yellow, tilted −3°, navy outline), tagline, `BEST  N` pill, yellow PLAY, slate QUIT, SOUND and MUSIC pills, hint at the bottom. |
| M2 | Watch the bird | It hovers around (−1.2, 0.5), bobbing ±0.14 up/down and tilting ±7°, wings in the middle pose. It never falls. |
| M3 | Watch the background | Clouds drift slowly (0.32 u/s), city slides (0.75), grass rushes (2.6). None of them jump when they wrap (≈ every 48 s for clouds, 20 s for city, 5.9 s for ground). |
| M4 | Move the mouse over **PLAY** | Button grows smoothly to 1.07× and tilts 2.2°; cursor over label/edge still counts (whole button image is the raycast target). |
| M5 | Press the mouse on PLAY and hold | Button shrinks to 0.94× and straightens to 0°; release outside → returns to hover state and does **not** start the game. |
| M6 | Hover PLAY and press **Space** | Nothing happens to PLAY (first selected is empty) — Space does not click hovered buttons anyway; and the bird does not flap (control is off). |
| M7 | Click the **SOUND** pill | Icon swaps from speaker-with-waves to speaker-without-waves; SFX stop; the pause-panel pill (once you open pause) also shows the off icon. Clicking again turns it on and plays a short ding. |
| M8 | Click the **MUSIC** pill | Music stops; icon swaps to the note without wave. Clicking again restarts the music from the beginning (StartMusic → Play). |
| M9 | Click **QUIT** | In the Editor Play mode stops (Play button un-highlights). In a standalone build the app closes. |
| M10 | Look at the **BEST** pill after a record round | Shows the record from PlayerPrefs (e.g. `BEST  11`), two spaces between `BEST` and the number. |

### Starting a round

| # | Do | Expect |
| --- | --- | --- |
| S1 | Click **PLAY** | Menu fades out over 0.22 s. The HUD is **not** visible yet. |
| S2 | Watch the countdown | "3" → "2" → "1", each for 0.62 s, each popping from 0.35× to 1.18× to 1×; each with a tick sound. The numbers are white with the navy outline. |
| S3 | Press **Space**, click, or press **P** during the countdown | Nothing happens: the bird keeps hovering, control is disabled, and pause does not trigger (state is Countdown). |
| S4 | At the end of the countdown | "GO!" in yellow pops in with a chime; the HUD (score `0` at the top, pause button in the top-right) fades in over 0.25 s; the bird begins to fall under gravity; the first pipe spawns just off the right edge. |
| S5 | Press **Space** repeatedly | Each press sets the bird's vertical velocity to 6.2 units/s; the wing plays a 3-frame flap (up → mid → down) and the wing whoosh plays; each press re-triggers the animation from the beginning. |
| S6 | Stop pressing Space | The bird decelerates, peaks, falls faster and faster up to −9.5 units/s. Nose tilts up to +28° while rising, then dives gradually down to −78° as the fall speed increases. |
| S7 | Click the left mouse button in the **game area** (not on the pause button or the score) | Same flap as Space. Clicking on the pause button does **not** flap (the click is over UI). |
| S8 | Click the top-right **Pause** button | It performs its press animation; the pause panel is covered in the Pause section below. |

### Pipes and scoring

| # | Do | Expect |
| --- | --- | --- |
| P1 | Fly through a gap | A `+1` — actually the score number increments by 1 with a quick 1.38× punch, a "ding" sound, and the new score is shown in the HUD. |
| P2 | Fly through the *same* pipe and wiggle back into the gap | No second point: the pipe's `_hasPassed` guard blocks it. |
| P3 | Watch pipe gaps | Each pipe is a top pair and a bottom pair with a 2.65-unit opening. The opening is always in y ∈ [−1.05, 2.35] and never jumps more than 1.45 units from the previous gap. |
| P4 | Let pipes leave the left edge | They disappear once their x < −5.21 and never disappear while visible. |
| P5 | Fly very high (near y = +4) | No ceiling: you can fly above the screen top and come back. A top pipe always extends to y = +6.6, so you cannot clear a pipe over its top. |
| P6 | Look at the bottom of a pipe near the ground | The bottom pipe shaft disappears behind the grass (ground order 5 > pipe order 0); the bird stays in front of both (order 10). |

### Collisions, death and Game Over

| # | Do | Expect |
| --- | --- | --- |
| D1 | Fly into a pipe | That frame: an 18-spark yellow/orange burst at the contact point (particles arc down, shrink and fade over ~0.3–0.5 s); the camera shakes up to 0.26 units for 0.3 s, fading out; hit crunch + game-over jingle play together (overlapping via PlayOneShot); pipes freeze in place; the bird disables control, gives a small upward hop (2 u/s) and tumbles toward −78°. |
| D2 | Wait ~0.85 s after the hit | `Time.timeScale` becomes 0 (scene freezes: sparks stop, pipes stop, the bird freezes mid-fall). The Game Over panel fades in over 0.35 s while the card pops from 0.86× to 1× with a slight overshoot over 0.4 s. |
| D3 | Hit the **ground** instead | Same sequence, except the bird does **not** hop upward first. |
| D4 | Score 0 this round | The Game Over card shows SCORE `0`. If the old best is 0 too, BEST `0` and **no** NEW BEST badge. If the old best was higher, BEST shows the old best, no badge. |
| D5 | Beat your best score | The card shows the new score; BEST shows the same new number (because `CommitHighScore` ran **before** reading it); the yellow **NEW BEST!** sticker at (0, 268), tilted 5°, pops from 0.2× to 1× over 0.45 s with an overshoot. |
| D6 | Tie your best score | No badge (`_score <= _highScore` returns false), BEST and SCORE are equal. |
| D7 | Hit a pipe and immediately hit the ground during the death tumble | Only one hit effect and one Game Over panel: `Bird.Die` ignores further collisions once `_isDead`, and `HandleBirdHit` ignores anything that is not `Playing`. |
| D8 | Look at the HUD while the Game Over panel is visible | The HUD is still behind the dim layer (the score at the top and pause button are dimmed and not clickable). |
| D9 | Click **RESTART** on the Game Over panel | Panel fades out 0.15 s; `Time.timeScale` is 1; a fresh countdown 3-2-1-GO runs; score is reset to `0`; pipes are cleared; the bird resets to the hover; the NEW BEST badge is hidden; the HUD is hidden during the countdown and fades in at GO again. |
| D10 | Click **MAIN MENU** on the Game Over panel | Panel fades out; the main menu fades in over 0.45 s; its BEST pill shows the updated record; the badge is hidden even if you just set a record; pipes are cleared; the bird returns to (−1.2, 0.5) hovering. |
| D11 | Press Space / click during the 0.85 s death tumble | No extra flap, no extra effect: control is disabled and state is `GameOver`. |
| D12 | Press **P** or **Esc** while the Game Over panel is up | Nothing — pause only responds in `Playing` and `Paused`. |

### Pause

| # | Do | Expect |
| --- | --- | --- |
| U1 | During play press **P**, **Esc**, or click the top-right pause button | `Time.timeScale = 0`: pipes freeze, sparks freeze, the bird freezes mid-air, no future spawn happens; the Pause panel fades in over 0.2 s (fade still animates — unscaled time) with a dim layer, a shadow, and a cream card showing PAUSED, yellow RESUME, blue RESTART, slate MAIN MENU, SOUND and MUSIC toggles at alpha 0.96 navy pills. |
| U2 | While paused, hover and press the buttons | The hover/press scale & tilt still animate (unscaled). |
| U3 | While paused, press **Space** or click on the game area (outside the card) | No flap, no click-through: control is disabled and the Dim image has Raycast Target on and blocks clicks to everything behind it. Clicking on the dim does nothing (no handler). |
| U4 | While paused, press **P** or **Esc** | The panel fades out over 0.15 s; `Time.timeScale = 1`; the bird continues exactly where it was (control re-enabled); state back to `Playing`. |
| U5 | While paused, click **RESUME** | Same as U4. |
| U6 | While paused, toggle **SOUND** / **MUSIC** | The icons flip on both the pause card and the main menu pills (they are kept in sync via `AudioManager.SettingsChanged`); music stops/starts (music is unaffected by `Time.timeScale`). |
| U7 | While paused, click **RESTART** | `Time.timeScale = 1` then `StartGame()`: pause panel hidden, countdown runs, all pipes cleared, score reset, fresh round. |
| U8 | While paused, click **MAIN MENU** | `Time.timeScale = 1`, `EnterMainMenu()` runs; the main menu fades in; BEST shows the stored record; the round score was **not** committed (only completed death commits). |
| U9 | Click the HUD **PauseButton** while paused | Not possible: the pause panel (later sibling) and its Dim layer cover it. |
| U10 | Press Pause at score 3, wait 10 s, resume | Score stays 3, nothing moved for those 10 s except UI animations and the audio toggles. |

### After the round

| # | Do | Expect |
| --- | --- | --- |
| R1 | Quit Play mode and press Play again | The main menu shows `BEST  N` with the record you set: it came from PlayerPrefs (`HighScore`). |
| R2 | Toggle sound and music off, quit Play mode, Play again | The menu shows the off icons; music does not start; SFX are muted. `PlayerPrefs` keys `SoundEnabled` and `MusicEnabled` are 0. |
| R3 | **Edit → Clear All PlayerPrefs** then Play | BEST 0, sound & music on again. |
| R4 | Open the standalone build and repeat a round | Same behaviour as in the Editor; quitting closes the app cleanly. |

## E.3 Where PlayerPrefs live

The game writes three integer keys through Unity's `PlayerPrefs` API:

| Key | Written by | Values |
| --- | --- | --- |
| `HighScore` | `ScoreManager.CommitHighScore()` | best score (default 0) |
| `SoundEnabled` | `AudioManager.SetSoundEnabled()` | 1 = on (default), 0 = off |
| `MusicEnabled` | `AudioManager.SetMusicEnabled()` | 1 = on (default), 0 = off |

- **macOS Editor & player:** `~/Library/Preferences/<company>.<product>.plist` → here `com.FloppyBird.FloppyBird.plist`? Actually the file is named after the bundle identifier (`com.DefaultCompany.FloppyBird` or whatever the Player Settings bunde identifier is; the project did not customise it, so it is the Unity default `com.DefaultCompany.FloppyBird`). Use the Editor menu **Edit → Clear All PlayerPrefs** to reset without hunting for the file.
- **Windows:** registry `HKCU\Software\<company>\<product>` (e.g. `HKCU\Software\FloppyBird\Floppy Bird`).
- **Linux:** `~/.config/unity3d/<company>/<product>/prefs`.
- The `HighScore` key is committed only when a round ends in death; quitting mid-round with "Main Menu" never saves the partial score.

## E.4 Building and running a standalone player

1. Open **File → Build Profiles** (Unity 6) and select **Windows/macOS/Linux**.
2. Confirm the Scene List contains **only** `Assets/Scenes/Game.unity`. (If it is empty, click **Add Open Scenes**.)
3. Set the build output path, e.g. `Builds/macOS/` (or `Builds/Windows/`). Click **Build**.
4. When it finishes:
   - **macOS:** open `Builds/macOS/Floppy Bird.app`. If Gatekeeper blocks an unsigned build, right-click the app → **Open** → **Open**.
   - **Windows:** run `Floppy Bird.exe` inside the output folder.
   - **Linux:** run the executable next to `Floppy Bird_Data/`.
5. Test in the player: the window opens at 540×960, Space / left-click / P / Esc all work, the console log (if launched from a terminal with `-logFile -` for macOS: `"Floppy Bird.app/Contents/MacOS/Floppy Bird" -logFile -`) shows no exceptions.

The reference build for this project is `Builds/macOS/Floppy Bird.app` (macOS Apple Silicon, built with `BuildPipeline.BuildPlayer` to `StandaloneOSX`, 0 errors and 0 warnings). It was launched and ran cleanly with the Metal renderer at a 540×960 window. `Builds/` is git-ignored, so it is not committed; rebuild it with the steps above.

> **About `com.unity.pipeline`:** the package in `Packages/manifest.json` is an editor automation tool used only by the development tooling — the game itself never references it, and the Unity build log lists it as excluded from the player. If you remove it from `Packages/manifest.json`, the project still compiles, plays and builds identically.

## E.5 How this project was verified (automated)

Several flows were exercised programmatically through Unity's editor CLI (Pipeline package) in addition to the manual checks above:

| Area | What was checked |
| --- | --- |
| Compilation | All 11 runtime scripts + the editor builder compile with 0 errors (clean recompile twice, including after removing the temporary `PlayTestDriver` test script). |
| Main menu → countdown → play | Menu alpha 1 at start; PLAY click fades the menu, hides HUD instantly, shows countdown; at "GO!" state becomes `Playing`, HUD fades in, first pipe spawns. |
| Flap input | Space and left mouse both flap through the real Input System (queued state events); over-UI clicks do not flap; flaps are ignored while control is disabled (countdown / pause / dead). |
| Scoring | Flying through a pipe increments the score once, raises `PipePassed`, plays the point sound and punches the score; second trigger on the same pipe ignored. |
| Pause / resume | `P` and `Esc` and the HUD pause button: `Time.timeScale` 1 → 0 → 1, bird control off → on, pause panel alpha 0 → 1 → 0, pipes frozen, Space does not flap while paused, pause toggles flip icons and persist, pause Main Menu returns to menu with BEST intact and pipes cleared. |
| Collision & Game Over | Pipe hit: 1 hit event, particles playing, camera offset ≈ 0.234 (within magnitude 0.26), `GameOver` state, Game Over panel after the death delay; NEW BEST badge active only when the score strictly beat the record; PlayerPrefs `HighScore` updated; non-best round leaves the badge inactive. |
| Restart paths | Game Over Restart and Pause Restart both run Countdown → Playing with score reset to 0, HUD hidden then shown, timeScale restored to 1. |
| Standalone build | `BuildPipeline.BuildPlayer` → `Builds/macOS/Floppy Bird.app` succeeded; launched for 9 s, log shows Metal on Apple M2, a 540×960 surface and no errors or exceptions. |
| Screenshots | Five real captures from the running game are in [`docs/screenshots/`](screenshots/): [`01-main-menu.png`](screenshots/01-main-menu.png), [`02-countdown.png`](screenshots/02-countdown.png), [`03-gameplay.png`](screenshots/03-gameplay.png), [`04-pause.png`](screenshots/04-pause.png), [`05-gameover.png`](screenshots/05-gameover.png). |

**Limitations of the automated pass:** real touch-screen input on a phone was not tested (desktop mouse/touch emulation only); the real mouse click was verified through the Input System's state events, not a physical click on the camera-captured game view; and hover/press tilt animations on every button were verified by code reading, not frame-by-frame capture.

---

# Appendix — Cheat sheet

## Key numbers at a glance

| Thing | Value |
| --- | --- |
| Camera | Orthographic, size 5, at (0, 0, −10), background (0.36, 0.72, 0.93) |
| Visible world (9:16) | x ∈ [−2.8125, 2.8125], y ∈ [−5, 5] |
| Ground | parent y = −4.45, 1.30 tall → top at y = −3.80; scroll speed 2.6; collider 44 × 1.3 |
| Bird | start (−1.2, 0.5); flap 6.2; gravityScale 3; max fall −9.5; angles +28° / −78°; tilt 8.5; rot speeds 16 / 5.5; hover bob speed 3.6, height 0.14, tilt 7° |
| Bird collider | Circle radius 0.24 at offset (0.03, −0.02) |
| Pipe | speed 2.6; interval 1.35; gap 2.65; minY −1.05; maxY 2.35; maxShift 1.45; spawnMargin 1.7; destroyMargin 2.4; topExitY 6.6; bottomExitY −6.6; capOverlap 0.04; colliderPadding 0.06 |
| Pipe parts (32 PPU) | cap 1.5 × 0.625, body tile 1.0 × 1.0; runtime gaps in y ∈ [−2.375, +3.675] |
| Derived spawn/destroy X | +4.5125 / −5.2125 |
| Timing | countdown step 0.62 s × 3 + GO 0.6 s fade; death delay 0.85 s; fades: menu in 0.45, menu out 0.22, HUD in 0.25, HUD out 0.15 (0 on start), pause in 0.2, pause out 0.15, game over in 0.35, game over out 0.15; pops: score 0.3 s to 1.38×, countdown 0.14 s to 1.18× + 0.09 s settle, card 0.4 s from 0.86×, badge 0.45 s from 0.2× |
| Camera shake | magnitude 0.26, duration 0.3 s, unscaled |
| Hit particles | burst 18 at t = 0, lifetime 0.28–0.52, speed 2.6–5.2, size 0.10–0.22, random rotation, colors gold→orange, gravity 1.1, World, circle r 0.08, fade 1→1→0, size 1→0.15, sorting 20 |
| Canvas | Screen Space Overlay, order 100, 1080×1920 reference, match 0.5 |
| Audio | SFX volume 0.85, music 0.38; clips: wing 0.9, point 0.9, hit 1.0, gameover 0.95, countdown 0.85, go 0.9 |
| PlayerPrefs | `HighScore`, `SoundEnabled` (1), `MusicEnabled` (1) |

## Tuning: "I want to change X" → where to change it

| I want to… | Change | Where | Watch out for |
| --- | --- | --- | --- |
| Make the game harder | lower `spawnInterval` (e.g. 1.15) or `gapSize` (2.35) | `PipeSpawner` | smaller gap leaves less margin; the bird collider is 0.48 wide/tall |
| Make the bird floatier | raise `flapVelocity` (6.9) or lower `gravityScale` (2.6) | `Bird` | also lower `maxFallSpeed` magnitude (−8) if it dives too fast |
| Change pipe speed | `pipeSpeed` (and optionally ground `BackgroundScroller.speed` to match) | `PipeSpawner`, `Background/Ground` | faster pipes = less reaction time |
| Make gaps range wider | `minGapY` / `maxGapY` | `PipeSpawner` | keep gaps reachable: minGapY must leave room above the ground (bottom of gap > −3.8 + bird half-height), maxGapY must leave room below the screen top (+5) |
| Change countdown pace | `countdownStep` | `Managers` (GameManager) | it is real-time so pauses do not affect it |
| Change the death stumble length | `deathDelay` | `Managers` (GameManager) | timeScale freezes after this delay |
| Change how hard the screen shakes | `magnitude` / `duration` | `Main Camera` (CameraShake) | 0.26/0.3 is already quite strong |
| Start with no music | toggle MUSIC off on the menu; it persists via PlayerPrefs | runtime | to change the default, change `PlayerPrefs.GetInt(..., 1)` default in `AudioManager.Awake` |
| Change the palette | `FloppyBirdProjectBuilder.Hex(...)` constants, then rebuild | editor script | colours are baked into the scene/prefabs |
| Change the title text | `TitleTop`/`TitleBottom` TMP text in the scene, or the builder's `SetText` calls | scene / builder | — |

## File map

| Path | What it is |
| --- | --- |
| `Assets/Scenes/Game.unity` | the only scene (menu, game, UI, managers) |
| `Assets/Prefabs/Bird.prefab`, `Pipe.prefab` | the two prefabs |
| `Assets/Scripts/*.cs` | 11 runtime scripts (Part C) |
| `Assets/Editor/FloppyBirdProjectBuilder.cs` | menu `Tools → Floppy Bird → Rebuild Everything` — regenerates the whole project from code |
| `Assets/Animations/BirdGlide.anim`, `BirdFlap.anim`, `Bird.controller` | sprite-swap wing animation |
| `Assets/Sprites/**`, `Assets/UI/*.png` | generated art (imported per Step 5) |
| `Assets/Audio/*.wav` | generated sound |
| `Assets/Materials/SpriteUnlit.mat`, `ParticleSpark.mat`, `Assets/UI/Materials/TMP_Outline.mat` | shared materials |
| `Tools/generate_sprites.py`, `Tools/generate_audio.py` | deterministic generators for all art and audio |
| `Packages/manifest.json` | includes `com.unity.pipeline` 1.2.0 (editor automation only, excluded from builds) |
| `README.md` | project overview, quick start, architecture |
| `docs/TUTORIAL.md` | this document |
| `docs/screenshots/*.png` | five real captures of the running game |
| `LICENSE` | MIT |

## Glossary

- **Sprite:** a 2D image rendered by a `SpriteRenderer` (or an `Image` in UI).
- **PPU (Pixels Per Unit):** how many image pixels make one world unit. 100 PPU → a 96-px bird is 0.96 units wide.
- **Prefab:** a saved GameObject template that can be instanced many times (the `Pipe.prefab` is instantiated once per pipe pair).
- **Rigidbody2D:** the component that makes an object participate in 2D physics. **Dynamic** is moved by gravity/velocity; **Kinematic** is moved only by code and pushes dynamic bodies; **Static** never moves.
- **Collider2D / Trigger:** colliders block and report collisions; triggers only report when something overlaps them (`OnTriggerEnter2D`).
- **Tag / Layer:** a string label / a numbered channel used for filtering and sorting logic; neither affects rendering order (that's **Sorting Order**).
- **Sorting Order:** integer deciding which sprite draws on top (higher = in front).
- **CanvasGroup:** a component that controls a whole UI panel's alpha, interactability and raycast blocking at once.
- **EventSystem:** the object that turns pointer/keyboard events into Unity UI events (clicks, hovers, submits).
- **Coroutine:** a method that can pause and resume over frames (`IEnumerator` + `yield return`), used for fades, the countdown and the death delay.
- **Unscaled time:** `Time.unscaledDeltaTime` / `WaitForSecondsRealtime` — real time that keeps running while `Time.timeScale = 0`.
- **PlayerPrefs:** Unity's small key/value store for settings and records (registry on Windows, plist on macOS, config file on Linux).
- **ease-out-back:** an easing curve that overshoots its target slightly and settles back — the "pop/boing" used on the card and the NEW BEST badge.

---

*End of tutorial. If something in the project disagrees with this document, the project is canonical — compare `Assets/Editor/FloppyBirdProjectBuilder.cs` (which generated the scene) with Part B and open an update to keep this guide honest.*
