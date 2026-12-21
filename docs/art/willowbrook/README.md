# Willowbrook | Bridge and tavern

[Village plan](layout.svg) · [Wide study](proof/wide9.png) · [Camera](proof/view9.png) · [Four-second APNG](proof/arrival.png)

Proposed layout, north up. The river turns east below the cottages. A single lane takes the player from the bridge past the tavern to the green, market and shop. The fork north between bakery and apothecary opens onto the fields. A quieter river path leads south to the docks. Leave the common clear for the return celebration. The mill label is for designers only.

## Building 1 · Tavern

Bram runs the inn and doubles as its cook. His dry humor comes out when he is busy. He knows which villagers need breakfast on credit. Pip is a regular visitor who treats Bram’s rules very literally. Leave kinship open. Nella delivers bread before the morning rush.

| Beat | Bram | Pip |
| --- | --- | --- |
| Morning | Counts loaves with Nella and puts the stew on. | Races leaves down the gutter outside. |
| Arrival override | Steps out to warn Pip about splashing guests. | Turns around and splashes the other side. |
| Afternoon | Serves lunch and points newcomers toward the bar. | Chases Kit across the green, away from the main path. |
| Evening | Lights the lamps and serves the dock workers. | Heads home past the bakery. |
| First return | Rolls up his trousers and joins the splash. | Leads the children cheering the first cart. |
| Later corruption | Still offers a room. “I leave your bed made. You always end up back here.” | Still plays outside, counting thunder instead of jumps. |
| Clear skies | Moves the benches outdoors. | Discovers the puddle has dried up and asks Bram for a bucket. |

These are staging proposals, not a requirement for a day clock. Keep the first street to two speaking faces. The traveller can enter the tavern without talking to either. Inside, the stranger has the main scene. No automatic tasks, overhead markers or dialogue interruptions.

**One optional favor to test after the stranger leaves.** Bram has Nella’s empty bread basket. Take it back if you’re heading that way. Nella thanks you and offers a closer look at the poor grain. The same clue remains available by asking about the bread. No deadline, return trip, equipment or progress gate. Keep it available through later stages with updated dialogue. Hold other errands until a playtest shows room for them.

## Reproduction

From this folder run `node draw.cjs`, then `godot --headless --quit-after 3 -- --proof` using Godot 4.5.1, then `node proof.cjs`. Open project.godot for playback. This is a stand-alone art study. No gameplay code, input, quest logic or collision lives here.

World plates are 720×360 RGBA, top left origin. The 480×270 viewport starts at (155,36), nearest 2×. The bridge exit is (361,236). Actors use the existing 48×54 cells, feet (24,47), resident directions S/E/N/W in groups of three rows, first row idle. Bram and Pip use the existing 02 and 08 sheets. The traveller uses idle-e. The study samples idle poses at 3 and 12 fps respectively. The 48-frame loop has no gameplay events. Nine plates plus three actor sheets take about 12.2 MiB decoded before mipmaps and working buffers. Generated PNGs are local study copies. Rebuild after changing source art. For campaign integration reference the original sheets directly.

Review the bridge arch in the wide plate and the doorway at gameplay size. Idle poses stand in for the future puddle performance. Test camera motion, branches, walking clearance and talk range in the actual campaign before accepting placement.
