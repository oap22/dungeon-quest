# Residents based on the V5 Shopkeeper

Run `node cast.cjs` here with Node 22 or later. The input is the four cardinal Shopkeeper sheets in the parent directory, using the neutral gesture. Sample at the same 4×4 resolution and coverage threshold as grid-study/b.png. Each resident retains the painted lighting, boots, sleeve motion and gait. Costume, face and hair accents are drawn on the medium grid. Children have shorter bodies with a separate head scale.

Each 576 × 648 atlas contains 48 × 54 cells with foot pivot (24, 47). There are three rows per direction, ordered south, east, north and west. Play the first row at each resident’s idle rate of 2.4 to 3.76 fps. Advance the next two rows by distance, 24 frames per 20 world pixels for adults or 15 for children. Some accessories only appear from the front.

| Sheet | Resident |
|---|---|
| 01 | Woman smith with topknot and hammer |
| 02 | Male innkeeper with moustache and light apron |
| 03 | Woman herbalist with copper braid |
| 04 | Male guard with gold trim |
| 05 | Woman baker with cream bonnet |
| 06 | Male carpenter with red beard |
| 07 | Woman scribe with curls and a pen |
| 08 | Girl with copper pigtails |
| 09 | Boy with cropped hair and satchel |
| 10 | Girl with dark bob |
| 11 | Boy with blue coat and cap |
| 12 | Woman tailor with pins |
| 13 | Male fisherman in ochre hat |
| 14 | Elderly woman with silver bun |
| 15 | Male courier in teal cap |
| 16 | Woman guard with teal plume |
| 17 | Rowan, watcher of the young oak: oilskin cowl, dead-branch crook with red berries, grey skin, one green eye |

The smith strikes on idle poses 5 and 10. The baker lifts her tray, the courier cradles a package and the fisherman carries a pail. These are visual actions with no gameplay events. Rebuild all sheets after changing builds.cjs or chores.cjs. The script writes only the sheets whose pixels changed. Copy a new sheet to `game/art/town`.
