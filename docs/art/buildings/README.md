# Tavern row

An art study for the denser starting city. The row places a raised, open tavern between a stone smithy and a plaster apothecary. The smithy sits 30 native pixels back and reveals the tavern's side wall. The three roofs use a two-pixel drawing grid with broad courses, stepped edges and clear ridge lines. The trades and building details are provisional. The distant roofs are part of this preview's backdrop.

[Godot capture in rain](previews/street.png) · [Same frame with rain disabled](previews/street-rain-off.png)

## Inspect and edit

Open [the Godot 4 project](project.godot) and run the main scene. **R** toggles the rain overlay while the paving stays wet. The camera holds at 960 × 540 with nearest sampling and whole-pixel placement. The traveller faces the tavern, measures 90 visible pixels and is placed by the source sprite's feet pivot. The steeper overhead angle is matched by eye to the approved reference.

Each OpenRaster master opens as separate facade, roof, light and fixture layers in an editor with OpenRaster support. The PNG is its transparent runtime export. The table gives the placement pivot relative to each PNG's top-left. Place this pivot at the foot of the entrance steps.

| Building | Layers | Runtime PNG | Entrance pivot |
| --- | --- | --- | --- |
| Smithy | [smithy.ora](modules/smithy.ora) | [smithy.png](modules/smithy.png) | (191, 313) |
| Tavern | [tavern.ora](modules/tavern.ora) | [tavern.png](modules/tavern.png) | (227, 324) |
| Apothecary | [apothecary.ora](modules/apothecary.ora) | [apothecary.png](modules/apothecary.png) | (203, 316) |

[draw.py](draw.py) contains the pixel drawing source and rebuilds the masters and preview textures with Python and Pillow. It uses the project's existing north-facing traveller frame. Rebuilding replaces these outputs, so export any later painted edits directly from the OpenRaster master. The building art is original to this study. The project references informed perspective and palette. The existing traveller sprite is the only reused artwork.

The Godot scene is an art review with a fixed character and camera. Entering buildings, collision, roof occlusion in motion and gameplay integration are future checks.
