# Willowbrook · The Failing Harvest

Open Play Tavern.command on the development Mac. It uses the existing temporary .NET 8 runtime and restored packages. This Godot 4.5.1 .NET study reads Lantern sprites from the checkout and uses meadow.png, the arrival plate from the village study at 2effc04 rendered without the town/tree stamp. Outside.cs draws those same trees separately at the trunk anchors in Visit.cs. Keep the hand-authored study out of training.

| Action | Keyboard | Xbox |
| --- | --- | --- |
| Move | WASD or arrows | Left stick |
| Talk, enter, inspect, advance, confirm | E, Space or Enter | A |
| Pick a reply | W/S or up/down | Left stick or D-pad up/down |
| Journal during exploration | J | Y |
| Restart at the bridge | R | View |

Cross the bridge and hear Nella and Bram. Walk up to the inn door, or keep going right past the inn to the green. Nella is beside the bakery. Follow the path north between buildings and cross the channel for the farmer and wheat. Return west to the inn. Gold outlines identify conversation partners. The bartender's wave and pan only happen on the first visit. After the pan, go around the long table to the right window. The stranger leaves on foot and the journal points toward the shopkeeper. Exit down the runner to revisit the village. The shopkeeper handoff and later gameplay are outside the study. Progress resets on restart.

[Nella greets the traveller](proof/greeting.png) · [East slide](proof/East.png) · [West slide](proof/West.png) · [Door fade](proof/Door.png) · [Mage exit](proof/mage.png) · [Canopy](proof/Leaves.png) · [Delivery](proof/Outside.png) · [Direct](proof/Direct.png) · [All clues](proof/Informed.png) · [Booth](proof/Outline.png) · [Journal](proof/Journal.png) · [Direct tavern preview](proof/entrance.png)

## Checks

Run node paint.cjs to redraw the interior and costume. Build using dotnet build with the Godot .NET 4.5.1 packages. Run the engine with `--headless --quit-after 2 -- --proof` and verify the PASS line. Run node proof.cjs for the 156-frame entrance and 135-frame mage exit. Proof.cs drives the engine-independent Visit.cs and Story.cs using real movement and dialogue actions. It checks direct, bakery-only and fully informed visits, the hood, camera, departure, journal, reentry and lower-left seating. Room.cs, Outside.cs and Dialogue.cs handle presentation and input. Automated checks do not assess physical controller feel.

The booth and departure use the same 48 by 54 mantle cells scaled to 58 by 65. The cloak pivots at (29,56) in the displayed cell. Its five rows are seated, west, south, turn west and turn south. The 24 columns cycle wind or advance the turn. The 11 cached opacity steps for both willows and the village tree total about 3.6 MiB of RGBA pixels. The stranger's portrait shares the opaque hood. The room's extra patrons borrow existing sprites. The bridge and green slide together over 0.56 seconds. Other transfers fade through black over 0.72 seconds. The cloak train samples the preceding 0.55 seconds of the glide path. This study is separate from the main campaign, with no persistent saves.
