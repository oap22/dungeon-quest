# Eight-way enemy motion

Run profile.tscn with F6 for the side-view comparison. Top faces east,
bottom faces west. Normal forms occupy the left column. P pauses and
the left and right arrows step by one animation frame. The near wing
crosses the abdomen during its downstroke. The far wing is shaded, and
the injured wing belongs to the same shoulder through each turn.

Open the parent Godot project and run compass.tscn with F6.
The top pair are Mudbells and the bottom pair are Gloamwings. Normal
forms are on the left. The automatic loop starts north and turns clockwise.

- Steer the four samples with arrow keys. Combine two arrows for diagonals.
- Space plays a facing-locked attack. P pauses. Escape returns to the loop.
- V toggles the 960 × 540 world-scale view with one pixel per source pixel.
- A toggles the attack gallery, ordered N, NE, E, SE, S, SW, W, NW.
  Rows show normal and late Mudbells followed by normal and late Gloamwings.

All sheets use 128 × 128 cells. turn0 and turn1 (normal and corrupted)
contain eight Mudbell steps across 32 headings. hover0 and hover1 have
16 poses per beat plus 16 for the interrupted beat. Each of the eight
directions has three intermediate poses on the way to the next direction.
The Godot movement and profile captures sample at 50 Hz. turns.gif crops
the movement capture around each Mudbell and enlarges the pixels 4×.

For the original mudbell.png and gloamwing.png attack sheets, rows 0–7 are normal and 8–15 are late.
The center is the shell or thorax pivot. Shadows and height are separate.
Mudbell columns 0–7 are forward steps, 8–28 use the attack timing from
mudbell.tres. Its existing sidestep is still in the original preview.
Gloamwing columns 0–7 are regular flight, 8–15 include the damaged beat,
16–27 cover the charge and 28–31 recoil. The compass scene uses the revised
upright moth. The previous standalone and paired flight studies retain
the earlier posture for comparison. Only the compass shot is cropped
to a short preview distance. These are animation studies without AI,
gameplay collision, damage, shield behavior or player integration.

From docs/art/enemies with Pillow 13 and Godot 4.5.1, run separately.
The capture script takes the project user data directory containing
directions, attacks, enemy-scale and profile.
 
```sh
python3 study.py
python3 compass/bake.py
godot --headless --import
godot --headless res://compass/compass.tscn -- --check
godot --rendering-method gl_compatibility --fixed-fps 50 res://compass/compass.tscn -- --capture
godot --rendering-method gl_compatibility --fixed-fps 50 res://compass/compass.tscn -- --capture --attacks
godot --rendering-method gl_compatibility --fixed-fps 50 res://compass/compass.tscn -- --capture --world
godot --rendering-method gl_compatibility --fixed-fps 50 res://compass/profile.tscn -- --capture
python3 compass/capture.py "/path/to/app_userdata/Mudbell • attack study"
```
