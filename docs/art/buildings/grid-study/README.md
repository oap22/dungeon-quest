# Street backgrounds for the animation comparison

| Frame | Native dimensions | Scale for 960 × 540 playback |
| --- | --- | --- |
| [A](a.png) | 960 × 540 | 1× |
| [B](b.png) | 480 × 270 | 2× nearest |
| [C](c.png) | 320 × 180 | 3× nearest |
| [B with straight smithy roof](straight-b.png) | 480 × 270 | 2× nearest |
| [B with joined roofs](joined-b.png) | 480 × 270 | 2× nearest |
| [B with trade details](shops-b.png) | 480 × 270 | 2× nearest |
| [B with larger pixel clusters](chunky.png) | 480 × 270 | 2× nearest |
| [B with the row redrawn at half resolution](bold.png) | 480 × 270 | 2× nearest |

The backgrounds share one camera frame. The tavern stair ends at about y=360 in the 960 × 540 frame. The wet paving and lamp reflections are baked into the backgrounds. The comparison scene can add its own rain and actors.

[export.py](export.py) composites the scene with Pillow. It averages pixels into coarser clusters and limits B to 80 colors and C to 52, with dithering disabled. These are comparison exports from the same artwork rather than independently drawn backgrounds.

Run `python3 -B export.py --straight` to rebuild the B background with the straight smithy roof. The 30-pixel setback, shared wall and rest of the street are carried over from the comparison.

Run `python3 -B join_roofs.py` to rebuild the joined roof plate from the straight-roof plate. This pass extends the courses at both joins and adds flashing and connected eave shadows on the 480 × 270 grid.

Run `python3 -B decorate_shops.py` to paint the smithy forge and ironwork, the tavern tankard and barrels, and the apothecary display on the joined plate. This adds storefront details for the same animation framing.

Run `python3 -B chunky.py` to redraw the roofs, some facade trim, and the trade details with fewer shades and larger shapes. The pavement comes directly from the trade-details plate.

Run `python3 -B bold.py` to redraw the entire building row on a 240 × 135 grid before nearest-neighbor export. The street below the tavern steps stays on the medium grid for the animation.
