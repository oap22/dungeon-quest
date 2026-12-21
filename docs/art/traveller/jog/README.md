# Traveller · Light run and turns

[Start, turn and stop](motion.mp4) · [At town scale](town.mp4) · [Close-up](motion.gif) · [Eight directions](directions.png) · [Compare with the source](../index.html)

Open [the Godot project](godot/project.godot) and press F5. The first push-off is at 0.75 s, the turn starts at 2.81 s and the second push-off is at 4.91 s. The street repeats after 7.5 s. The camera resets between passes. Use J to interrupt a transition or toggle the jog. Left and right select the adjacent facing, Space pauses, R toggles the rain and Home restarts the demonstration. Manual movement is limited to the test patch. Open [town.tscn](godot/town.tscn) and press F6 for the moving turn in the 960 × 540 square. The environment, light spill and rain are copies from the Lantern Rain weather study.

## Animation

A held direction starts the light run directly. A tap turns in place. When the traveller stops, the loose cloak continues to move. The preview eases the stride, lean, arm bend and bag movement over five ticks at 32 Hz, about 156 ms. It keeps the phase through reversals. Each intermediate frame is a single pose drawn from the turnaround. Inspect [rig.cjs](rig.cjs) for the continuous elbow joint, hip projection, profile leather panel and overlapping boot cuff. The toe pivots independently of the cuff. The front view foreshortens the lift to keep the toe visible below the knee.

The bag sits behind the right hip. It passes behind the jacket on the far side. The eight drawings still change direction in 45° steps, including a change in which side the loose cape falls on. Watch the moving turn for the instant the bag disappears.

## Godot integration

The detailed [play folder](godot/play/traveller.tscn) is the review default. Keep its PNGs, jog.tres, traveller.tscn and [motion.gd](godot/play/motion.gd) together. Instantiate the AnimatedSprite2D at the feet. Use nearest filtering, lossless import and no mipmaps. The sample driver runs at 32 ticks per second. Call advance with the movement state, then display with the sprite and facing. Use step in place of advance only for the art preview, where the planted boot drives travel. The shared C# simulation owns real movement, collisions and speed. Preserve phase and use actual travel to time the stride in the game.

| Steady jog | Frame | Foot pivot | Eastward travel per cycle | Decoded RGBA8 for eight facings |
| --- | --- | --- | --- | --- |
| [Full](godot/full/traveller.tscn) | 320 × 432 | 160, 380 | 288 px | 101.25 MiB |
| [Detailed play](godot/play/traveller.tscn) | 160 × 216 | 80, 190 | 144 px | 25.31 MiB |
| [Earlier coarse comparison](godot/pixel/traveller.tscn) | 80 × 108 | 40, 95 | 72 px | 6.33 MiB |

The jog has 24 frames in six columns and four rows. Names are jog_n, jog_ne, jog_e, jog_se, jog_s, jog_sw, jog_w and jog_nw. Heel strikes fall on frames 0 and 12. Contact ends after frames 8 and 20. The other six frames are airborne. [Contacts](contacts.json) use full-size coordinates, null for flight and 3/8 depth projection. Play forward.

The transition sheets are exclusive to the detailed play size. Each blend PNG has 12 × 12 cells. The first 48 hold the four-second idle. Four groups of 24 follow, with increasing jog intensity. The test driver holds the current facing's transition sheet, about 19 MiB decoded. Keeping all eight would cost about 152 MiB on top of the jog. Profile loading on turns before using this format across a roster. The PNG paths are resolved at runtime, so include all blend files in an exported build.

## Reproduce

Run from this folder with Node 22.15+, Godot 4.5.1 and FFmpeg. The final command uses a fresh prefix.

    node ../idle/bake.cjs
    node limbs.cjs
    node bake.cjs
    node transitions.cjs
    node verify.cjs
    godot --headless --path godot --import
    godot --headless --path godot --script res://check.gd
    godot --path godot -- --capture
    node verify-motion.cjs
    godot --path godot res://town.tscn -- --capture
    sh encode-motion.sh review-

The rig tests cover skinning, bounds, flight, planted positions, all 384 idle matches, 50,688 cuff samples and front toe clearance. The Godot check covers 576 steady cells, 1,152 idle and transition cells and 192 interrupted starts. The street test reconstructs the planted points from the recorded Godot positions and the source skeleton. Its largest error after rounding was one play pixel. This measures the scripted straight-line pass. Turning, arbitrary reversals and real controller input still need hands-on review.

The [earlier street capture](lantern.mp4) and [coarse comparison](pixel.mp4) predate the joint fixes. For a fresh steady pass use --capture --steady, then node verify.cjs --capture and sh encode.sh with a new prefix. Use --coarse for the historical resolution comparison.
