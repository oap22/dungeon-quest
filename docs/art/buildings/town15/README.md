# Town storefront panels

| Panel | Dimensions | West to east |
| --- | --- | --- |
| `north-west.png` | 480 × 180 | Scribe, chapel, school |
| `north-east.png` | 320 × 180 | Manor, guardhouse |
| `middle-east.png` | 320 × 180 | Bakery, tailor |
| `south-west.png` | 480 × 180 | Carpenter, homes, inn |
| `south-east.png` | 320 × 180 | Fishmonger, cooper |

Each RGB panel has an upper-left origin and contiguous 160-pixel bays. Doors face south. From the left, door centers are at x = 80, 240, and 400 where applicable. The outer step reaches y = 178–179. The panels end at the facade so the map can place its street directly below them.

Run `python3 -B render.py` from this folder with Pillow installed. The generator draws 80 × 90 pixels per bay and exports at 2× with nearest-neighbor sampling. Use nearest filtering in game. `--output-dir` lets you render to a separate folder for comparison.

`siding` and `stonework` draw the weathered plank grain, chipped edges, and staggered masonry. `wall` sets the material and beams per building. `add_facade_details` casts short shadows behind the existing signs and entrances. Each shop has a fixed texture seed so repeated exports produce the same pixels.

Window, lantern, and sign colors are baked into the art. Street paving, rain, actors, collision, and scene lighting belong to the map.
