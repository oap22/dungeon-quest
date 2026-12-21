# Gloamwing • ordinary ranged proposal

Open the parent Godot project and run study.tscn with F6. Space pauses,
arrows step at 20 ms, R toggles rain. The main scene remains Mudbell.
The left moth hovers for 960 ms and the right for 800 ms. Each spreads
its wings and gathers light for 720 ms before firing south at 200 px/s.

Original pixel source in draw.py. wings.png uses 96 × 72 cells, eight
columns, four rows per form, thorax pivot (48,36). The hover repeats
the first eight cells with a 40 ms damaged-wing delay. The corrupted
form uses cells 8–15 for a missed beat and dips seven native pixels. Cells 16–27 charge and 28–31 recoil. seed.png
uses a (10,16) anchor. Wing spots, mask, partial infection, shot and
glow are separate drawing steps. Region, other directions, gameplay,
deflection and intermediate corruption are open.

To regenerate from docs/art/enemies with Python, Pillow 13 and Godot 4.5.1,
run each command separately. Replace the final argument with the local
Godot application data path for this project.
 
```sh
python3 gloamwing/draw.py
godot --headless --import
godot --rendering-method gl_compatibility --fixed-fps 50 res://gloamwing/study.tscn -- --capture
python3 gloamwing/capture.py "/path/to/app_userdata/Mudbell • attack study/gloamwing-injury"
```

injury.gif shows the revised loop at 3× nearest scale. dip.png is frame 26.
flight.gif and comparison.png retain the previous symmetric wingbeat study.
Pass the original gloamwing capture directory as a second argument to
capture.py to compare the normal form, dip distance and firing poses. The GIF palette is reduced. The capture check tests the
gold projectile core below the moth and the encoded loop duration.
