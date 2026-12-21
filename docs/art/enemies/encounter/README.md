# Paired courtyard study

Open ../project.godot in Godot 4.5.1, select encounter/pair.tscn and run
the current scene with F6. Space pauses, arrows step 20 ms, S toggles
quarter speed and R toggles rain. The normal pair is on the left.

This 4.8 s art test reuses the Mudbell pose player and Gloamwing drawing
code. Two flight cycles overlap one scuttle and snap. The last part of
the Mudbell reset is trimmed. The shot keeps its release position as the
moth flies away. The seven-pixel recovery dip and earlier corrupted attacks
are preserved. The paths are staged. No AI, collision, damage or shield
response is implemented here.

From docs/art/enemies, with Pillow 13 and Godot on PATH, use these
commands separately. Supply the Godot user data folder for the last step.

```sh
python3 encounter/court.py
godot --headless --import
godot --rendering-method gl_compatibility --fixed-fps 50 res://encounter/pair.tscn -- --capture
python3 encounter/capture.py "/path/to/app_userdata/Mudbell • attack study/pair"
```

The capture check samples wing and claw colors, contact poses and gold
projectile cores before encoding. courtyard.gif uses a shared 256-color
palette and integer 2× enlargement of the 544 × 180 viewport.
