# Mudbell • proposed ordinary melee foe

Original south-facing study. Owen chose branching veins over exposed bronze,
a pulse toward the claw and a rising body with attached legs.

Open project.godot in Godot 4.5.1 and run the main scene. Space pauses,
left and right step 20 ms, S toggles quarter speed and R toggles rain.
The floor and static rain are comparison aids. The shadow follows the feet.
comparison.gif shows a 3× nearest-neighbor enlargement of the rendered viewport.
bursts.gif preserves the equal-pause comparison. godot.gif preserves the original steady scuttle for comparison.
attack.gif is a separate source preview with enlarged detail.

## Reproduction

Run each command separately from this directory with Godot on PATH and
Python with Pillow available. The first command regenerates the art and
SpriteFrames. The last command takes the comparison path printed by Godot.

```sh
python3 study.py
godot --headless --import
godot --headless -- --check
python3 verify.py --imported
godot --rendering-method gl_compatibility --fixed-fps 50 -- --capture
python3 capture.py "/path/to/comparison"
```

verify.py checks leg attachment, attack contacts, pulse alpha, timing and
the lossless WebP payloads from Godot 4.5. Omit --imported for source only.
capture.py checks both actors against the source composites at 50 Hz with
a two-level per-channel tolerance for alpha blending before GIF encoding.

## Asset layout

- attack.png uses 96 × 88 cells. Rows 0 and 1 contain 21 attack poses
  each for early and late. Rows 2 and 3 contain eight scuttle poses each.
  Foot anchor (48, 64) from top left. Use nearest filtering, integer
  positions, lossless compression and no mipmaps.
- mudbell.tres is a SpriteFrames resource for AnimatedSprite2D. Adjust
  res://attack.png if moving both files into a subfolder. The standalone
  80 × 64 stills omit the attack margin.
- The 5.02 s sample follows a fixed sequence. Move 24 pixels, hesitate,
  back up 8, then advance 32 and 16 in two bursts. Retreat in three
  uneven bursts after attacking. Motion runs at 67–80 native pixels/s
  during bursts. The preview indexes walk frames by distance, two pixels
  per pose, and holds at full foot contact for 100–200 ms between bursts on the left. The corrupted form on the right
  pauses for 120, 80 and 140 ms on approach and 100 and 140 ms on retreat.
  It reaches the attack 100 ms earlier and returns 200 ms earlier.
  Both wait at the start until the shared loop resets.
  The standalone walk clips retain their original 40 ms base timing.
  Each attack has 680 ms rest, 500 ms windup, 210 ms strike and 610 ms
  recovery. The shell rises five pixels. Feet hold their ground while the
  knees flex. The large pincer temporarily hides some left legs.
- preview.gd drives the two animations on a shared clock for comparison.
  No gameplay logic. Scale, timing and hit windows remain provisional.
  Other facings, intermediate corruption and campaign integration are open.

Godot 4.5.1 Compatibility capture verified on Apple M4 Pro. The sample is
isolated from the main project. Owen's playtest remains open.
