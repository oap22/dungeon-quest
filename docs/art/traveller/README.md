# The traveller

**Default movement is a light run.** [Watch the Godot crossing](jog/motion.mp4) · [Turns in town](jog/town.mp4) · [Eight directions](jog/directions.png) · [Jog assets and verification](jog/README.md) · [Interactive comparison](index.html)

## Idle

[Compare the animation with the original sheet](index.html) · [Eight directions](idle/directions.png) · [Godot capture](idle/in-engine.png) · [Front and back](idle/idle.png)

Open the local HTML file in a browser. Use the arrow keys to turn, pause to scrub, and compare the full-size and smaller sheets against midnight and parchment. The left panel shows the [source](turnaround.png) with its painted shadow. The right panel reads the transparent atlases used in Godot.

### What moves

The red cloak carries the identity of the traveller in [Lantern Rain](../../specs/assets/lantern-rain.png). The idle uses the eight original drawings as textures. Two small breaths lift the shoulders over four seconds. A ripple travels down the loose cloth with a delayed curl at the torn hem. The baker projects cloth strips with fixed segment lengths and varies their light as they turn. The clasp stays attached and the boots remain planted. All motion is baked offline.

The drawing moves the satchel between hips on opposite profiles. In the animated version the bag travels around the right hip toward the back. The east-facing drawing supplies the side panel. The cape and jacket hide the bag from the opposite side. Both idle and movement use [the shared rig](jog/rig.cjs). The cloth follows its original wind direction for each facing. See [the motion preview](jog/README.md) for starts and stops.

## Use the idle in Godot 4

Open [the standalone project](idle/godot/project.godot) and run it. Left and right change the facing. Space pauses. The preview loads both resolutions. Only the preview and test use GDScript. The two sprite scenes are script-free.

Copy **one complete folder** from the table anywhere under your project's res:// and instantiate its traveller.tscn at the foot position. Keep its eight PNGs and idle.tres beside it. The scene uses nearest filtering. Keep lossless import and mipmaps off. No custom shader, plugin, simulation code or runtime cloth physics is needed.

| Folder | Cell | Foot pivot | Atlas per facing | RGBA8 for eight sheets |
| --- | --- | --- | --- | --- |
| [play](idle/godot/play/traveller.tscn) | 160 × 200 | 80, 190 | 1280 × 1200 | 46.9 MiB |
| [full](idle/godot/full/traveller.tscn) | 320 × 400 | 160, 380 | 2560 × 2400 | 187.5 MiB |

These are decoded texture estimates before engine overhead. The gameplay export is for testing scale. Profile memory before extending this format to every action. Each clip has 48 frames at 12 fps in eight columns and six rows, read left to right. The scene starts on idle_n. The remaining suffixes are ne, e, se, s, sw, w and nw. The preview preserves frame and phase when turning.

## Rebuild and verify

Run from this directory with Node 22.15+ and a Godot 4 executable on PATH.

```sh
node idle/bake.cjs
godot --headless --path idle/godot --import
godot --path idle/godot --fixed-fps 60 --script res://check.gd -- --capture
```

The baker checks frame 48 against frame zero, fixed boot pixels, unclipped silhouettes and changing hems. The Godot check validates resources, timing and synchronized playback. It then saves the 48 rendered frames to the user data directory printed in the log. Run `node idle/capture.cjs "<printed directory>"` to rebuild the lossless Godot animation. [The GIF](idle/in-engine.gif) is a smaller preview with a limited palette.

Checked on Godot 4.5.1 for macOS with the Compatibility renderer. All 16 clips and 768 atlas regions passed. The two north-facing loops returned to frame zero after 240 ticks at 60 Hz. A second import under actors/hero in a temporary project passed the same playback check. Integration with the full Godot .NET game and hands-on playtesting are pending.

## Earlier motion studies

[The 18-action viewer](studies.html), idle.gif and sprites/ are the early procedural prototypes. Their style and pivot differ from the detailed idle. Run `node export.cjs` to regenerate those studies independently. Use the detailed jog for normal movement. The earlier walk and run sheets remain historical studies. Keep campaign references and captures out of model training.

### Walk contact check

The weather crossing study exposed sliding in the placeholder east walk. In traveller.js the planted boot moves forward relative to the hips during contact. At 32 pixels of travel per 24-frame cycle, the formula gives 32 pixels of world-space drift over the planted half-cycle. Reversing playback in the weather study reduces the predicted excursion to 3.31 pixels but also reverses the cloth motion.

For the detailed jog, move the planted boot backward relative to the hips at the ground speed. Keep the cloth playing forward. Compare both boots against a fixed ground mark for all eight directions in Godot, subtracting camera movement. Check the transition to idle and test again with rain on. The travel distance above is a diagnostic example. Owen has yet to choose a gameplay stride.
