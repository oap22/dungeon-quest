# Arrival Square · Working baseline

[Arrival at 960 × 540](arrival.png) · [Overhead blockout](godot/art/overhead.png) · [Godot art viewer](godot/project.godot)

Enter through South Gate and follow the amber light up the tavern steps. The well marks the turn onto North Lane. Market stalls sit along the east edge with a lane continuing past them toward the canal bridge. West Lane loops behind the block through North Court. The plan shows reserved footprints beyond the frame and where those paths rejoin.

Owen chose this pass as the baseline for further city work. The square's width and the placement of the market stalls are open for a later design review.

## Editable files

- [Layout](layout.json) holds the plaza polygons, street centerlines and widths, footprint reserves, furnishing positions and route checkpoints. World coordinates are in native pixels with the preview's top left at `(0, 0)`. Negative positions are outside that camera frame. A prop's position is its foot pivot.
- [Raster source](render.py) draws the stone textures, placeholder architecture, props, light, rain and map with seeded detail. Run `python3 docs/art/city/render.py` from the repository root with Pillow installed. The source samples the repo's existing northward [traveller atlas](../traveller/jog/godot/pixel/n.png) for the static pose. The city assets are original to this study.
- [Props](godot/art/props/) are individual transparent PNGs. [Pivot and footprint data](godot/art/props/pivots.json) gives each asset's local pixel anchor and provisional blocking dimensions. The art viewer also uses a composite prop export. For movement, scene integration needs to anchor objects at their feet, sort by foot depth and tune collision independently of each texture's silhouette.
- The Godot art viewer stacks paving, contact shadows, wet reflections, building massing, furnishings, the traveller, lamp glow and rain. Import the project in Godot 4 and press F5. **R** toggles rain, **M** switches between the arrival and overhead views, and **Esc** closes the viewer. The nearest filter, pixel snapping and 960 × 540 canvas are explicit in the project.

## Evidence and limits

The traveller measures 86 visible pixels at the `(446, 449)` foot anchor and uses the near-70° art framing. The overhead clearance check connects all eight checkpoints from the south approach with an approximately 12 px clearance radius on a quarter-resolution mask. It checks fixed footprints and the open approach to the tavern steps. Godot 4.5.1 imported the assets and passed the headless viewport, texture, anchor and toggle checks. The graphical capture failed in this session. The displayed PNG is the art export.

The building silhouettes are temporary. The bridge and outlying streets are blockout only. Rain, lighting and the traveller are static in this pass. Player movement, collision, occlusion during movement and controller playtesting remain open.
