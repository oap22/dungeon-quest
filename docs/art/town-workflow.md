# Pixel-art towns and resident casts

## Record the town's style

Keep the style profile with the project art. Link the approved assembled scene, editable building sample and source character rig with their revisions. Record the authored pixel grids, native viewport, display scaling, camera angle, visible reference heights and ground anchors. Describe the local palette, light direction, materials, wear, and distinctive roof and shop cues. Show one accepted material crop in neutral light and in the scene's weather. A different town can choose its own style profile and use the same workflow below.

## Extend the storefronts and street

- Derive one new facade from the approved assembled row. Compare the siding and eaves at native size for the same density of pixel clusters, material depth and weathering. Use staggered chipped edges and cracks, lit faces and shadow faces. Group wear around plausible edges and recesses, and preserve the readable silhouette of the door, sign, and trade display. Check glass, roof tiles and masonry by how they catch the same light.
- Place the facade next to an approved neighbor before drawing the full row. Share the panel grid, footprint, door and step anchors, and ground baseline with level art. At both joins, inspect ridge and eave perspective, roof and siding edges, overlapping shadows and gaps while the camera moves. Check the street strip against the actual step line.
- Anchor scenery to its contact point and align its collision footprint, shadow and draw order there. Give planted trees a trunk base in a soil bed or paving cutout. Use cleaner, bounded paving around a maintained fountain and carry its perimeter into the adjoining street. Compare props in the same scene as buildings and actors to check their size and contact.

## Derive a resident cast

- Use the approved player and resident sheets for proportions, lighting and pixel scale, and reuse the accepted resident rig and layers where they fit. Show an adult of a different build and a child beside the anchors at the same ground line before producing the roster. Vary body width, limb proportions, posture and occupation cues in silhouette. Give children shorter limbs and a proportionally larger head, adapting contact points to their new anatomy.
- Keep each variant's exported foot pivot aligned with the engine's ground anchor. Adjust stance, step length and arm swing to fit the build, and vary idle poses and timing where the character calls for it. Match walk phase to distance traveled, then check planted contacts and accessory layering through a loop and a turn. Compare several residents together so walkers and stationary characters read clearly in the same street.

## Prove the assembled scene

Use the [shared gameplay scene check](motion-checks.md#shared-gameplay-scenes) with a joined facade, an entrance, a planted prop and representative residents. Walk through door approaches and across panel joins, then pass both in front of and behind a resident and a prop. Repeat with scene weather toggled and the same camera. Look for contact and shadow drift, abrupt lighting changes, ornaments that hide trade cues, identical silhouettes, and synchronized idles across the cast. Hand off the style profile, editable sources or generators, export sizes, anchors, and a native gameplay capture with any remaining visual checks.

## Lantern Rain style profile

Use [the first three shops](../../Lantern/game/art/shops.png) from tag v5, the [original Shopkeeper](townsfolk/grid-study/b.png) and the [player](../../Lantern/game/art/idle-s.png) as control images. This profile belongs to Lantern Rain. Give the next town its own reference row, light direction, roof vocabulary, materials, aging and colors.

- The camera uses 640 × 360 pixels with integer scaling. Draw each new 160 × 180 bay on an 80 × 90 grid. Keep the ridge straight, let the eaves cast a dark band, vary tile and plank lengths, chip a few corners and reserve bright ochre for lamps, windows and trade cues. Use the [panel generator](buildings/town15/render.py) and fixed shop seeds. Check the connected row before adding another material.
- Match the [paving generator](city/town15/render.py) to Town.Props. Keep tree soil under the roots, stone inlay around the fountain, damp moss near thresholds and the entire entrance open. Compare all fixed prop anchors after map changes. Animate water in fountain-local coordinates before drawing nearer actors.
- Use [build profiles](townsfolk/town15/builds.cjs) for body proportions, the four painted Shopkeeper views as source, and [chores](townsfolk/town15/chores.cjs) for held objects. Inspect the foot line, near hand and far hand at a turn. A resident sheet decodes to 1.42 MiB, about 22.8 MiB for all 16 before engine overhead.
- Run the three generators per their folder READMEs. Copy only the numbered sheets, panels, ground and props to Lantern/game/art/town. Run the [game checks and capture](../../Lantern/README.md). Inspect the wet and dry scenes at game scale, check for detached props, shifting eyes, sliding feet, blocked approaches and seams at each join.
