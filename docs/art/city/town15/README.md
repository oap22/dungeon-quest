# Town 15 street art

The 1160 × 940 RGB ground uses the same native pixel scale as V5's storefronts and traveller. Use whole-pixel placement and nearest sampling. The two sets of facade contact shadows are aligned to x=80–559 and x=720–1039 at y=180, 480, and 780. The paving runs continuously under the building footprints and through the side lanes and central street. Wet stone and shallow puddles are baked into the texture. Scene lighting is left to integration.

| Asset | Dimensions | Suggested bottom-center anchor |
| --- | --- | --- |
| [Ground](ground.png) | 1160 × 940 | use top left at (0, 0) |
| [Fountain](fountain.png) | 80 × 72 | (40, 72) |
| [Tree](tree.png) | 64 × 80 | (32, 80) |
| [Cart](cart.png) | 64 × 48 | (32, 48) |

Anchor coordinates are distances from the sprite's top left. The prop PNGs are RGBA and include their own ground-contact shadows. Placement, draw order, interactions and collision are owned by game integration.

The ground texture includes a concentric cut-stone plaza with a double inlay at the fountain’s fixed anchor `(640, 523)`. Shaded soil, exposed roots, stone edging and grass sit under all 12 fixed trees. `FOUNTAIN_FEET` and `TREE_FEET` in the generator mirror the bottom-center prop anchors in `game/core/Rules/Town.cs`. Beds at shop thresholds are shallower on their south side so the storefront footprints stay clear.

To regenerate, run `python3 docs/art/city/town15/render.py` from the repository root with Pillow installed. The generator uses fixed seeds and requires no reference textures. For placement review, composite each prop over the ground at `(X - width // 2, Y - height)` and view with 2× nearest sampling. The plaza pass was checked against all six shop footprints and previewed with the current town panels and props. The three prop PNGs regenerate byte for byte as before.
