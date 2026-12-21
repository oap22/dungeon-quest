# Lantern Rain town playtest

Launch Play.command on the Mac. The prepared playtest includes Godot .NET 4.5.1 and the arm64 .NET 8 runtime. Connect the Xbox controller before or after launching. The bottom hint switches when Godot detects a controller.

Tap to face, hold to run, release to idle. Explore Bell Street, Lantern Row and Dock Street. Use Fountain Lane or the outer alleys to cross between them. Walk close to a resident to talk. Eight keep their posts and nine roam, including four children. Restart to vary their routes. The first launch uses seed 47 for repeatable comparisons. Buildings are exteriors only.

Switch maps to play the V5 course. Get the key from the chest on the left, open the gate on the right and reach the pennant. Try rolling the stick between diagonals, brushing the chest, stopping at the lock and speaking to the Keykeeper.

| Action | Xbox | Keyboard |
| --- | --- | --- |
| Move | Left stick or D-pad | WASD or arrows |
| Interact | A | E |
| Switch maps and reset position | View | Tab |
| Restart | Y | R |
| Adjust speed | LB or RB | Minus or equals |
| Toggle rain | X | T |
| Pause | Menu | Escape |
| Resume | B or Menu | Backspace or Escape |

At 100%, straight travel is 105 native pixels per second and diagonal travel is 89.25. Stick angles in between ease smoothly between those speeds. LB and RB span 70% to 180%. The minimum straight speed matches the original maximum. Movement follows a normalized stick angle with short rounded turns. A direct reversal changes travel immediately while the sprite turns. The 50 ms tap threshold and radial dead zone near 0.245 remain experimental. Reruns preserve the selected speed. Nothing is recorded.

## Local development

Run from the source Lantern directory. The local runtime symlink points to a sibling runtime directory with the SDK, dotnet host and Godot_mono.app. Use source env.sh, dotnet build game, dotnet run --project checks and LANTERN_TEST=yes ./Play.command --headless --quit-after 5. Check for the PASS line. The smoke check directly supplies button events and drives directional simulation inputs. It does not exercise physical hardware. To capture, set LANTERN_CAPTURE to an existing absolute folder, run Play.command headless, and use preview.swift on shots/ with the desired destination directory as its first argument.

## Rebuild the playtest from a checkout

Use Godot .NET 4.5.1 and .NET 8 on macOS. The runtime and recordings are intentionally local. Place the extracted Godot_mono.app at runtime/Godot_mono.app and the SDK directory containing dotnet at runtime/sdk, or symlink those paths. Run the commands above from Lantern before starting Play.command. The game reads the committed PNGs directly.

The art studies in docs/art are source material. Some study notes link to locally generated videos. The playable game does not need them. The street generator sequence is masonry.cjs with dormer.cjs, paving.cjs, then verge.cjs. Each takes the absolute path to docs/art/traveller/idle/png.cjs, input PNG and output PNG. Start at docs/art/buildings/grid-study/bold.png. The character strip cleanup is face.cjs with the traveller grid-study directory as its argument.

Town source art and generators live under docs/art/{buildings,city,townsfolk}/town15. Copy the five panels, ground, props and numbered sheets to Lantern/game/art/town after regeneration. The town capture also writes Town.png, a view of the full map without the HUD or moving rain.
