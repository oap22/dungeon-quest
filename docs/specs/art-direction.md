# Art direction · A town worth coming back to

[Design record](2026-12-20-dungeon-quest.md) · [Art handoff](../handoffs/art.md) · [Courtyard tests](playground.md)

## Agreed direction

Detailed hand-pixelled 2D with convincing three-dimensional volume from a top-down viewpoint. Owen cites Stardew Valley for the spatial feel. Create original proportions, silhouettes, buildings, palette and animation. The Zelda reference concerns combat. Neither reference supplies assets. Spend time proving depth before producing a full set.

The traveller arrives in the rain as an ordinary person without armor. The first town should feel worth rescuing. Its streets must remain recognizable through seven guardian victories and the return of sunlight. The player should sense the change without seeing a meter. One town can recover from a local crisis while the whole kingdom darkens.

## Approved opening reference · Lantern Rain

![Traveller approaching the raised tavern through a rain-soaked town square](assets/lantern-rain.png)

Owen selected camera study C (approximately 70° down from horizontal). Match the image by eye in 2D. The roof dominates the tavern, but the doorway, glowing steps and traveller’s facing direction remain clear. Preserve the open lane around the well, deep blue wet stones, warm pools of light and grounded silhouettes. This generated concept guides the artwork. Its pixel dimensions do not set the game’s native resolution.

## Cosmic horror pass · Everroot and Rowan approved, rules still open

Old Hollow has since taken the place of the Everroot in the game. The lines below keep the old name where they tell what was approved then.

Owen asked on 2026-12-23 for a more Lovecraftian game with revamped assets and the same story. The rules below are Claude's proposal, tried on the Everroot and Rowan. Owen approved those two pieces on 2026-12-24. The rules stay open until Owen rules on them, and the hall below still needs Owen's review.

1. **Familiar first, wrong second.** Keep the old silhouette and break one rule of nature in it. The Everroot is still a tree, but roots grow where the crown was, and eyes grow in the bark.
2. **Gold and amber mean gameplay.** Amber marks ground that is about to hurt. Gold in a mouth means strike now. A corrupted body uses bone, bruise violet and one cold eye colour, and never amber.
3. **One eye colour for each power.** The Everroot looks out in green, and in violet once the kingdom has fallen further. A person it has touched carries the same green. This hints at a link and does not explain it.
4. **More wrong with each victory.** A later form opens more eyes. It does not only change colour.
5. **The true form stays gentle.** The freed Everroot keeps its green crown and closed, smiling eyes, so the short glimpse after the fight still hurts.
6. **People stay people.** Show the strain in posture, skin and one odd detail. Rowan must still look like someone who would help.

Sources: [OldHollowArt.cs](../../game/chapters/02/OldHollowArt.cs) and sheet 17 of the [townsfolk](../art/townsfolk/town15/README.md). Cell sizes and foot points did not change.

Old Hollow's hall is a village carved in wood, in [CarvedVillage.cs](../../game/chapters/02/CarvedVillage.cs). Its floor stays calm so that amber lines stay clear.

### Settled enemies · 2026-12-24

Owen settled the regular enemies one by one, and those designs win over the rules above. This pass draws the 25 that already have a place in the game. Their fights did not change.

- Mill road and mill: [Strawman](../../game/chapters/01/Strawman.cs), [Gloamwing](../../game/chapters/01/HuskWing.cs), [Rootling](../../game/chapters/01/Visitor.cs), [Mower, Corn Doll, Plough Horse and Neighbour](../../game/chapters/01/HarvestFolk.cs)
- Weald: [Briarwolf, Sporecap, Spitter, Archer](../../game/chapters/02/WoodCopies.cs)
- Peaks: [Slime, Hollow Star, Star Eye](../../game/chapters/02/MineStars.cs) and the Miner. The code still calls the last two stars Beetle and Bat.
- Chapter III: [coast](../../game/chapters/03/CoastFolk.cs), [desert](../../game/chapters/03/ExpanseFolk.cs), [north](../../game/chapters/03/ReachFolk.cs)
- Castle: [King's Guard, Binder, Unwritten, Horror](../../game/chapters/05/VeilFolk.cs)

### Hidden dungeon bosses · 2026-12-24

Each boss of a hidden dungeon gets its own body, hall and fight. [Bout.cs](../../game/core/Rules/Bout.cs) holds the shared fight rules and [BoutView.cs](../../game/core/BoutView.cs) the shared drawing. A blow marks its exact ground in amber before it lands. To see one, use `tools/look.sh SAVE.json OUTDIR bout burrow/6 Roll Bow:0.5 After:2`.

- [Rat King](../../game/core/RatKingArt.cs): everything he wears is stolen. The moon behind his throne is a cheese, and the sky in the broken wall has no moon.
- [Sir Veyron](../../game/core/SirVeyronArt.cs): an old teacher with five weapons and a clean hall. The only wrong thing is the crack in the pale wall. He never looks at it, and the game never explains it.
- [Rosethorn](../../game/core/RosethornArt.cs): a porcelain mask that needs a flower to be somebody. Each flower holds its own night sky, because the forest above has no stars. At the end the mask sleeps on a grave without a name.
- [Iron Colossus](../../game/core/IronColossusArt.cs): the lamps around the sun are its life. The line from the eye and the glow on the floor always point at the same place. When the machine is cold, the sun still looks at you, and that is not an attack.
- [Silas Blackwake](../../game/core/SilasArt.cs): nothing on him moves while he waits. One star over his hat for each step of the wait. There is no sea around the ship and none under the deck, only sky.
- [Mudbell](../../game/core/MudbellArt.cs): a toad as large as a cart, in mud that the old vault now holds. The full throat turns to bell metal. Its mouth holds a night sky, and the stars go out before the tongue comes.
- [Khepra](../../game/core/KhepraArt.cs): gold plates over a purple-black body, and pale blue light where blood should be. The crowns have grown into the shell. Broken parts turn to grey stone and the sand takes them. The stars over the open roof draw its shape.
- [Abyssal Lancer](../../game/chapters/03/LancerArt.cs): a diver in brass and lead who hangs on a line in the fog. The hook goes through the helmet. Behind the fog something holds the line, and the room shows one eye of it. It never attacks and has no name.
- [Commander Eirik](../../game/chapters/03/EirikArt.cs): a knight with silver wings on the collar, frozen at the last post, with old arrows in his back. First he fights somebody that nobody else can see. Behind him his soldiers stand in the ice, and one block holds only the shape of a man.
- [Golden Executioner](../../game/chapters/03/ExecutionerArt.cs): a giant with a gold mask and no face, only one bright line. The wall behind him holds name plates, and some have been cut blank. Every cut hangs in the air as gold lines before it comes back. Behind the mask there is nothing.
- [Twin Wardens](../../game/core/WardenArt.cs): Aldric has the shield and Lyra has the saber. They have one shadow between them, with hands and eyes. When one falls, the shadow still shows two.
- [Perfect Knight](../../game/core/GlassArt.cs): your reflection in new glass gear, with no face. Where a piece breaks off there is only night sky. It looks like glass and gear, so that it doesn't blur with the last boss.
- [Castellan](../../game/core/CastellanArt.cs): a tall coat with no head. A small black star hangs above the collar and bends its own light. A spear, an axe and a shield go round it.
- [Astraea](../../game/core/AstraeaArt.cs): cut stone, never soft. Each thread runs from a star to a peg in the floor. A hole without its star is dark. After the fight she is whole again and back at work, and she does not look at you.

Hidden dungeons keep the older creatures under their own names. Settled enemies do not grow pink horns later in the game.

## World framing and motion review

Owen chose a **640 × 360 view** on 2026-12-21. It replaces the 480 × 270 stage and the earlier 960 × 540 proposal. Characters look 25% smaller, the window shows 78% more world, and whole-number scaling fits 720p, 1080p, 1440p and 4K. Keep sprite sizes. Compare each boss body against the traveller at the same depth and make it visibly larger, even without effects or weapons. Check UI legibility separately.

### Stage and window

- Rooms, boss patterns and saves keep the old stage coordinates. The stage centre is (240, 145). [View](../../game/core/Rules/View.cs) shows stage x from -80 to 560 and y from -45 to 315. Grow a scene outward. Never scale it.
- `Arena` in the same file is the walkable floor of a dungeon chamber. Walls and doors sit on its edges.
- The game opens in fullscreen and grows until it meets two edges of the screen, also by a fraction. The System page can switch to a window, which opens at the largest whole multiple of 640 × 360 that the screen can hold.
- Area names hang in the top right corner, away from every road.
- `Head(y)` and `Foot(y)` move an interface row from the old stage edge to the window edge.

### Light and shadow

One light comes from the **upper left** in every scene. Highlights sit on upper and left edges. Shadows fall down and to the right, in night blue, never in pure black. [Canvas](../../game/core/Canvas.cs) and [Shade](../../game/core/Shade.cs) hold the shared tools.

| Tool | Use |
| --- | --- |
| `Contact` | Dark ellipse where a body or prop touches the ground |
| `Cast` | Sprite outline laid on the ground, for people, trees and props |
| `CastBlock` | Shadow of a house, wall or tall block |
| `Glow` | Stepped pool of light around fire, windows and relics |
| `Vignette` | Slightly darker window corners |

Give volume with a lit top face, a mid front face and a dark foot. Use three to five flat tones per material and a dark outline tinted by the material. Break long straight borders between materials with an irregular edge of grass, rubble or drift. Do not use smooth gradients, blur or single-pixel noise over a large area. Bake static scenery once and draw only moving parts in each frame.

### Look tool

`tools/look.sh SAVE.json OUTDIR place ...` draws any place in about two seconds and writes one sheet. See [Looks](../../game/core/Looks.cs) for the place names. `roster` draws every creature. `wardrobe` draws every outfit in eight directions, standing and mid swing. Add `@x,y` to put the hero at an edge, because the centre hides faults such as a sign over a doorway.

Use the [town camera pass](../art/traveller/jog/town.mp4) for scale and the [closer street pass](../art/traveller/jog/motion.mp4) to inspect the animation. The traveller always moves at a light run. Match the red cloak, visible leather and detailed pixel shading through eight facings. The street and square are art studies. The shared simulation still owns the speed and collision footprint.

## First production study

1. Rebuild one walkable patch beside the tavern with separate terrain, terrace, door, traveller, lighting and weather layers. Compare two native pixel scales at the same display size before committing to sprite sizes.
2. Test modular animation with a shared foot anchor and synchronized body, outfit, cape and equipment frames. Check all eight directions. Give a pose its own drawing where reuse would compromise the silhouette or weapon grip.
3. Establish one light direction, contact shadows under feet and eaves, warm window spill, wet stone and restrained reflected light. Test front, beside and behind the same tree and doorway. Match the contact shadow to the walkable foot position. Separate canopy and trunk for occlusion. Show a short moving pass to catch shimmer, sliding and sorting errors.
4. Take the approved composition through arrival, a middle return, late corruption and postgame sunshine. Hold framing steady. Compare with rain disabled to see whether the buildings and bodies still have volume. Ask Owen which view feels spatially convincing and where he expects to be able to walk. Iterate on that evidence.

### Proposed visual motifs

| Return | Familiar landmark | People and threat | Weather and light |
| --- | --- | --- | --- |
| Arrival | Warm tavern, empty wet bench | Villagers hurry inside, creatures read clearly on the road | Cool rain, amber interiors |
| Middle | Same shop, relieved villagers have reopened the well | Shopkeeper pauses mid-task, familiar enemies grow asymmetrical | Long shadows, heavier rain and thunder |
| Late | Shutters close, entry remains legible | Neighbors turn together, hostile poses tighten | Lightning briefly exposes warped forms |
| Recovery | Two people finally sit on the bench | Relaxed postures, dangerous remnants farther afield | First sun after the final battle, then ordinary weather |

These are comparison frames. The production plan must cover every main victory, preserve all interactions and avoid repetitive full redraws. Test changes in silhouette, gesture and material as well as color. Keep the mage’s identity ambiguous. The guardian’s brief original form should invite a second look without explaining the ritual.

## Full visual coverage

Maintain a roster with one row per actual creature, including optional and training encounters. Record region, combat role, silhouette, scale, attack cue, vulnerable state, corruption changes, recovery fate, needed poses, source file, exported asset and approval state. The roster is open. Do not promote examples from earlier discussions to canon.

| Set | Required design work |
| --- | --- |
| Traveller and people | Unarmored start, outfit and hand configurations, eight facing directions, usable shield angles, townsfolk and merchants across corruption, cloaked stranger and mage reveal |
| Ordinary enemies | Inventory all regional and dungeon families. Start with contrasting melee and ranged silhouettes. Compare uncorrupted, intermediate and severe forms under rain and in dark rooms. Preserve readable windups while the threat grows. |
| Guardians 1–7 | Seven distinct designs tied to region, protective duty, local crisis and relic. For each show corrupted encounter, original spirit on defeat and full-strength awakened memory with legible new attack patterns. |
| Other threats | Every optional boss, castle enemy, mage ritual and final fight, postgame remnants, training variants and their projectile, hit, defeat and reflection effects |
| Environments | Starting town, tavern, shop, inn, courtyard, wilderness, each guardian region, hidden routes, optional dungeons and castle. Contrast smooth outdoor scrolling with fixed dungeon rooms. |
| Objects and interfaces | Rusty sword, gear, relics, bottles, hearts, chests, keys, map, journal, unobtrusive prompts, Xbox and keyboard glyphs, secrets hidden before discovery |
| Narrative effects | Rain, thunder, dreams, whispers, ambiguous revivals, blessing after victory and the first clear sky. Preserve readable attacks and the ability to navigate in every state. |

## Ready for integration

Deliver editable sources and a test export with agreed scale, palette, frame layout, direction order, timing, feet pivot, draw order and effect layers. Track provenance and usage rights. Verify the art in a real Godot camera pass when available. Distinguish a concept frame from an imported and tested asset. Keep an open list of missing views and untested animations.
