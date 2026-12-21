# Town 15 street art

The 1160 × 940 RGB ground uses the same native pixel scale as V5's storefronts and traveller. Use whole-pixel placement and nearest sampling. The two sets of facade contact shadows are aligned to x=80–559 and x=720–1039 at y=180, 480, and 780. The paving runs continuously under the building footprints and through the side lanes and central street. Wet stone and shallow puddles are baked into the texture. Scene lighting is left to integration.

| Asset | Dimensions | Suggested bottom-center anchor |
| --- | --- | --- |
| [Ground](ground.png) | 1160 × 940 | use top left at (0, 0) |
| [Fountain](fountain.png) | 80 × 72 | (40, 72) |
| [Tree](tree.png) | 64 × 80 | (32, 80) |
| [Cart](cart.png) | 64 × 48 | (32, 48) |

Anchor coordinates are distances from the sprite's top left. The prop PNGs are RGBA and include their own ground-contact shadows. Placement, draw order, interactions and collision are owned by game integration.

To regenerate, run `python3 docs/art/city/town15/render.py` from the repository root with Pillow installed. The generator uses fixed seeds and requires no reference textures. V5's storefronts, keeper and eastbound jog were inspected for scale, color and detail. The output was checked as PNGs and as native-pixel crops. The assembled town was outside this pass.
