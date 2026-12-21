# Lantern Rain • Medium pixel study

Owen selected B for characters and environments on December 21, 2026 UTC. Keep the view framed like the 960 × 540 street and draw at 480 × 270, with nearest 2× display. Use about 45 visible pixels for the traveller. Preserve fluid motion. Keep the roof ridges parallel to the street, particularly on the left smithy.

## Scope

This is an isolated Godot 4.5.1 art study. The original comparison uses the street supplied before the roof correction. Review the revised medium separately. No campaign code or movement tuning changed.

The three owners supplied native PNGs in their respective grid-study folders. The input folder holds a snapshot. To refresh it, copy the strips to input as hero-{a,b,c}.png and npc-{a,b,c}.png and the streets as street-{a,b,c}.png. Keep straight-b.png alongside the original street-b.png. Append `-- --straight` to the Godot command to use the initial straight roof or `-- --joined` for the connected row.

Run Godot headlessly with --script capture.gd in this directory. The script writes frames/000.png through frames/127.png. Open review.html beside frames for the original study. For the revised study export the medium loop. To create GIFs on macOS, build with swiftc loops.swift -o loops and run ./loops OUTPUT mode with an existing output folder and mode wide, medium or close. Use separate folders for the original and revised runs.

Each four-second shot resets after the crossing. The traveller moves 3 world pixels per tick at 32 Hz, cycling through 24 poses over 72 world pixels. The shopkeeper cycles through 48 idle poses at 12 Hz. B rounds the traveller to the nearest 2 world pixels each tick. This can alternate between 2 and 4 pixels of travel. The study compares visual density and pose readability. Real collision, controller feel, turns, moving camera and foot drift still require testing.
