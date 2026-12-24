# Playtest watch list

Things to look for while playing. Each one is a suspicion until a hand playtest confirms it. Mark the result and the date.

| Look for | Where | Why | Result |
|---|---|---|---|
| Far corners may be too safe | Azhar's fight and Eirik's fight | The view grew to 640 × 360 and the rooms grew with it. The attacks were tuned for smaller rooms. | Open, logged 2026-12-21 |
| Short pause on first entry | Every Chapter III area | The look tool measured about 0.1 to 0.2 seconds for the first drawing of an area. | Open, logged 2026-12-21 |
| Rock pattern repeats | The largest cliffs in the Old Mines and Mountain Pass | One ledge pattern covers the whole cliff. | Open, logged 2026-12-21 |
| Walking and fighting with real keys | Whole game | Automated checks send these inputs in code. The real window was only checked for the title, one area and Enter. | Open, logged 2026-12-21 |

## Playtest by Owen, 2026-12-21

Praised: the stag fight and its ending, the Gloamwing fight, the Rootling art and movement, the push, the map, the secret area. Keep these.

| Problem | Where | Status |
|---|---|---|
| Grass too green, and the change into the mill area does not look real. The building needs more character. | Mill approach | Fixed in code 2026-12-21, replay to confirm. Dry riverside grass, the river beside the road, a chimney, lanterns, sacks and millstones. |
| Rooms too wide. A taller, squarer room would read better. Some objects look usable and are not. | Mill rooms | Open, design choice |
| The puzzle needs a clear payoff, such as the chest coming down. | Wheel room | Fixed in code 2026-12-21, replay to confirm. The chest hangs on chains and comes down when all three wheels run. |
| The hero can walk on top of the wheels. | Wheel room | Fixed in code 2026-12-21, replay to confirm. |
| Chests and pickups do not show what they give. Gold should circle the hero for gold, red for hearts. | Everywhere | Fixed in code 2026-12-21, replay to confirm. Gold, red or blue light circles the hero and a label names the gift. |
| The cage on the door is plain. | Gloamwing fight | Fixed in code 2026-12-21, replay to confirm. An iron gate with a glowing emblem. |
| The circles are unclear, and it is unclear why they take turns. | Rootling fight | Fixed in code 2026-12-21, replay to confirm. The floor cracks along the line of the attack. The second Rootling closes in and may start while the first recovers. Watch the difficulty. |
| Charging into an object should show an effect. | Stag fight | Fixed in code 2026-12-21, replay to confirm. A flash, a short shake, falling stone, and cracks that stay on the pillar. |
| The wheel turns before the fight is won. It should look corrupted or held by magic, then repaired. | Mill approach | Fixed in code 2026-12-21, replay to confirm. Glowing roots hold the wheel still until Aldren falls. |
| The town looks almost the same after the fight. | Willowbrook | Fixed in code 2026-12-21, replay to confirm. Before: a dry channel and thin, grey crops. After: water, full wheat, sheaves, flags and more villagers. |
| The drawbridge and the way to the next area are hard to find. Owen suggests going east. | Willowbrook | Fixed in code 2026-12-21, replay to confirm. The drawbridge now stands at the east end of the market road. It comes down after the first dream. A signpost and Bram point to it. |

## Second playtest by Owen, 2026-12-21: Chapter I and the Weald

Played on commit `e1a3100`. Praised: the Briar Knight fight. Keep it.

### Decided by Owen

- More items, with clear explanations. About one item and one buff per dungeon, two pickups at most.
- After the first dungeon, the merchant (Oswin) takes back the rusty sword and shield and gives a warrior sword and shield. The new sword does 2 damage where the old one did 1.
- The drawbridge goes directly east, off the right side of town. It visibly comes down. It must not look like a wall.
- Merge `art/bigger-world` into `main` locally only after Owen plays and approves. No push.

### Problems

| Problem | Where | Area | Status |
|---|---|---|---|
| It is unclear when sleep starts, and the dream comes too fast. Show the stairs, the room and lying down, or say it in dialogue. Fade the dream in. | Willow & Wheat | Town | Fixed in code 2026-12-21, replay to confirm |
| Resting at an inn is unclear. Go in and come out, or fade and show the day. | Every inn | Town | Fixed in code 2026-12-21, replay to confirm |
| The drawbridge looks like a wall. | Willowbrook | Town | Fixed in code 2026-12-21, replay to confirm |
| Something like a fence is attached to the well. | Willowbrook | Town | Fixed in code 2026-12-21, replay to confirm |
| The groceries on the street look wrong. | Willowbrook, Elderhollow | Town | Fixed in code 2026-12-21, replay to confirm |
| The barrier to the Peaks looks poor and the hero can walk past it. | Trade Road | Weald | Fixed in code 2026-12-21, replay to confirm |
| The upper road looks open but is blocked. | Trade Road | Weald | Fixed in code 2026-12-21, replay to confirm |
| The question marks in the talk with Elowen look wrong. | Elderhollow | Weald | Fixed in code 2026-12-21, replay to confirm |
| The map shows only the current view. Show a wider area. | Map page | Weald | Fixed in code 2026-12-21, replay to confirm |
| Rowan does not say what Tobin planted. | Deepwood | Weald | Fixed in code 2026-12-21, replay to confirm |
| The eyes in the tree should talk and give ominous hints. | Weald | Weald | Fixed in code 2026-12-21, replay to confirm |
| Trees overlap the stump with the eyes. | Weald | Weald | Fixed in code 2026-12-21, replay to confirm |
| The stair in the ground gives no reply. It is the shut entrance to the Court of Thorns. | Deepwood | Weald | Fixed in code 2026-12-21, replay to confirm |
| Few people to talk to, so the next goal is unclear. | Weald | Weald | Fixed in code 2026-12-21, replay to confirm |
| Equal potions do not stack. | Inventory | Items | Fixed in code 2026-12-21, replay to confirm |
| The map does not show over the head when taken. | Elder Sanctum | Items | Fixed in code 2026-12-21, replay to confirm |
| Gold and chests are absent or hard to see. | Elder Sanctum | Items | Fixed in code 2026-12-21, replay to confirm |
| Fountain, Ember Lantern, Thorns, braziers and Inscription explain nothing. All use the same green gem. | Elder Sanctum | Items | Fixed in code 2026-12-21, replay to confirm |
| The inventory does not describe items and buffs well. | Inventory | Items | Fixed in code 2026-12-21, replay to confirm |
| The Ember Lantern is too strong. Enemies back away and do nothing. | Elder Sanctum | Items | Fixed in code 2026-12-21, replay to confirm |
| Enemies drop nothing. Some should drop health. | Elder Sanctum | Items | Fixed in code 2026-12-21, replay to confirm |
| The archer shoots fireballs and does not face the hero. Use arrows. | Archive | Items | Fixed in code 2026-12-21, replay to confirm |
| The inscription stand has no collision. | Archive | Items | Fixed in code 2026-12-21, replay to confirm |

### Watch in the next playtest

| Look for | Where | Why |
|---|---|---|
| The lantern may now feel too weak or too slow | Elder Sanctum | It stuns for 1.2 seconds and needs 6 seconds to recharge. The Briar Knight fight keeps its old timing. |
| Potions may be too easy to buy | Weald and Peaks | Hall enemies and two gold chests now give coins. |
| The sleep scene may feel slow after the first time | Willow & Wheat | It takes about 9 seconds before the dream. The action button skips ahead. |
| Damage 2 may make early fights too short | Old Mines and Elder Sanctum | The warrior sword doubles the rusty sword. |
| Relics after Growth and Flame give no power yet | Chapter III and later | Only the two Chapter II relics have a buff. |

## Third playtest by Owen, 2026-12-21

"This looks so much better."

| Problem | Where | Status |
|---|---|---|
| The font is hard to read everywhere. | All text | Fixed in code 2026-12-21, replay to confirm. New letters with thicker strokes on every screen, sign and the title. |
| The stag gets caught in the pillars, and the fight is too easy. It should move more. | Sanctuary | Fixed in code 2026-12-21, replay to confirm. It could stun itself again on the same pillar. It now walks to open ground between attacks, and in the second half it can charge twice. Watch the difficulty. |
| Dialogue should be simpler and say more about where to go. The Stranger must stay ambiguous. | All chapters | Changed 2026-12-21, replay to confirm. Short, plain lines for the villagers. Bram names the next place after the first dream. The first journal note is the current goal. The Stranger's lines did not change. |
| The hitbox of the elk is confusing. | Sanctuary | Fixed in code 2026-12-21, replay to confirm. The sword now counts against the whole body, not only its middle. A gold ring shows when it can be hurt. Pale sparks show a blocked hit. The neck and back are solid when it stands still. |
| Hearts and coins on the ground survive a death. | Everywhere | Fixed in code 2026-12-21, replay to confirm. All drops are lost. A regular enemy that returns can drop its coin again. |
| A room full of enemies should lock the player in. | Every dungeon and the mill | Changed 2026-12-21, replay to confirm. All doors shut until the fight ends. Puzzle rooms stay open. |
| A beaten miniboss should empty its room forever. Rooms with only regular enemies should fill again after a death. | Every dungeon and the mill | Changed 2026-12-21, replay to confirm. The minibosses are listed in `game/core/Rules/Rooms.cs`. |

## The Weald and the Elder Sanctum, 2026-12-21

Owen approved Chapter I and asked for a fuller Weald, a clearer route and a better dungeon. He chose enemies on the Mossroad and Deepwood roads. Elderhollow and the Silent Grove stay safe.

| Change | Where | Status |
|---|---|---|
| Signposts at each junction. Two blind lanes are closed by the forest. | Mossroad to Silent Grove | Done in code, replay to confirm |
| Each person sends the traveller to the next one. The first journal note changes at each step, and it shows at the bottom of the screen for 7 seconds. | Weald and Elder Sanctum | Done in code, replay to confirm |
| Six new people, broken houses, roots, hens, ducks and birds. | Weald | Done in code, replay to confirm |
| Two wolves on Mossroad. Two rootlings and a sporecap in the Deepwood. They return after a death, until Sylvaran falls. | Weald | Done in code, replay to confirm |
| Every room has its own shape. The Thorn Labyrinth is a maze with two brambles to burn. Shelves stop arrows. | Elder Sanctum | Done in code, replay to confirm |
| The great door in the Atrium has two fire bowls. Each one lights with its brazier. | Elder Sanctum | Done in code, replay to confirm |
| Groups of three wolves, three rootlings, two archers and three sporecaps. The Briar Knight and Sylvaran did not change. | Elder Sanctum | Done in code, replay to confirm |

### Watch in the next playtest

| Look for | Where | Why |
|---|---|---|
| Road packs may be too hard with three hearts, or dull on a second walk | Mossroad, Deepwood | A bite costs half a heart. They return after each death. |
| Rootlings may be hard to read | Deepwood, Thorn Labyrinth | They dig under hedges and break out where the ground cracks. |
| Poison dust may feel unfair | Deepwood, Hanging Gardens | It hurts after half a second inside the ring. |
| The goal note may stay too long or say too much | Chapter II | It hides during talks and locked fights. |
| The maze may be slow to cross again | Thorn Labyrinth | The brambles stay burned once the west door is free. |

## Fourth playtest by Owen, 2026-12-21

Played on commit `7ee452f`. Praised: the sporecaps, the Everroot fight, and the look of the details. "That needs a revamp for the ages": the Sanctum was much too easy and too straight.

Owen wants to design dungeons on a shared whiteboard from now on. The Elder Sanctum map is the first one.

| Problem | Where | Status |
|---|---|---|
| The enemy past the Memorial Steps cannot be beaten. | Court of Thorns | Fixed in code, replay to confirm. It hit everything within 75 pixels with no warning. Every hidden dungeon had the same fault. A ring now shows the exact ground, and it can be left in time. The lantern works there. |
| Rootlings lock you in. | Deepwood, Elder Sanctum | Fixed in code, replay to confirm. The game kept the hero 20 pixels from a foe that was still under the ground. The warning now lasts 1.1 seconds. |
| Sleep starts at the sign. | Every inn | Fixed in code, replay to confirm. Walk into the door and the innkeeper asks. In Elderhollow the sign stands behind the barrels. |
| The eyes in the tree should be more sinister. | Deepwood | Changed, replay to confirm. |
| The Relic of Spring says nothing. | Inventory | Changed, replay to confirm. It gives a heart back for each room you clear. |
| Only one boon at a time. More room for tools and boons. The text box belongs below the object. | Inventory | Changed, replay to confirm. |
| It is unclear how to use the Ember Lantern. It does not take 6 seconds. | Elder Sanctum | Fixed in code, replay to confirm. It took 2.8 seconds in the knight's room. The key and the action now show beside the lantern. |
| The last brambles are hard to burn. | Thorn Labyrinth | Fixed in code, replay to confirm. |
| Enemies stand on the bookshelves. | Archive | Fixed in code, replay to confirm. They stood behind the shelves but were drawn in front. |
| Quest notes are disorganized. | Journal | Changed, replay to confirm. Pages: Next step, Places, Dangers, Mysteries, My story, then people. |
| Bigger poison cloud. Tougher enemies. The miniboss falls too fast. | Elder Sanctum | Changed, replay to confirm. Three hits for a regular foe. The knight has 7 life in place of 4, Sylvaran 11 in place of 8. |
| The projectile in the Everroot fight is confusing. | Crown of Roots | Changed, replay to confirm. A short line says what to do in the first turns. |
| Too few rooms, too symmetrical, no secrets. No way to teleport out. | Elder Sanctum | Changed, replay to confirm. 15 rooms in place of 9, two hidden rooms, a hidden weapon, and a light that leads out. |
| It is unclear where the Court of Thorns lets you out. | Court of Thorns | Fixed in code, replay to confirm. The stair leads straight in and out. A sign names the place outside. |

### Watch in the next playtest

| Look for | Where | Why |
|---|---|---|
| The knight may now take too long | Western Shrine | He heals once every seven seconds if no light falls on him. |
| The Briar Blade may make the Foundry too easy | Hunter's Rest | It does 2.5 damage where the warrior sword does 2. |
| The Seed Vault wall may be too easy or too hard to notice | Hanging Gardens | The dry roots have the colour of the brambles. The carved stone gives a hint. |
| The weapon room may be too well hidden | Root Gallery | Owen asked for a big secret. Three small marks on the west wall are the only sign. Marta in Elderhollow hints at them. |

## Elder Sanctum finished, 2026-12-21

Owen asked to build the Sanctum out fully. No playtest yet.

| Change | Where | Status |
|---|---|---|
| Four floor stones hold the last door shut after the fight. They wake in the order a tree grows: seed, root, leaf, flower. The stone in the Archive tells the order, and the journal keeps it. A wrong stone puts them all to sleep. | Heart Stair, Archive | Done in code, play to confirm |
| Bare rooms got their own things: stag statues and a runner, old weapons, petals, shallow water, a broken shelf, seed drawers and glowing sprouts, a hunter's bed and trophies. | Seven rooms | Done in code, play to confirm |

| Look for | Where | Why |
|---|---|---|
| The stone puzzle may be too easy or too hard to connect with its clue | Heart Stair | The clue is one line of the Archive stone. |
| New statues, beds and drawers may block a fight | Silent Threshold, Drowned Cloister, Hunter's Rest, Seed Vault | They are solid. |

## Life blessings, 2026-12-23

Owen chose the heart in a gold setting and the growing boss blows. No playtest yet.

| Change | Where | Status |
|---|---|---|
| Each guardian gives a Life Blessing and one more heart. Older saves receive the hearts they earned. | Seven guardians | Done in code, play to confirm |
| The traveller faces you and holds every find up in both hands. A step, a swing or a guard ends the pose. | Everywhere | Done in code, play to confirm |
| Guardians, Auren and hidden dungeon bosses hit harder after each victory. | Boss rooms | Done in code, play to confirm |

| Look for | Where | Why |
|---|---|---|
| Boss blows may be too heavy or too light | Every boss from the second guardian on | The table is `blows` in Blessings.cs. |
| Warnings may be too short | Nerath, Azhar, Ylvara, Caelan, Auren | Code can dodge them. A person may need longer. |
| Regular enemies and minibosses may feel weak late in the game | Chapters III to V | They still cost half a heart or one heart. |
| A potion still heals two hearts, which is little of ten | Chapters III to V | Not changed. |

## Playtest by Owen, 2026-12-23: the Weald

| Problem | Where | Status |
|---|---|---|
| The Everroot is far too easy. It needs harder mechanics, more health and more damage. | Crown of Roots | Changed 2026-12-23, replay to confirm. Life 11 to 20. A root burst costs 2 hearts, not 1.5. The safe strip is narrower and moves. Each third of his life adds one burst. Below two thirds, roots seize the ground under a traveller who stands still. His mouth stays open 1.9 seconds, not 2.95. |
| Signs stand everywhere. Remove them all. | All roads | Done 2026-12-23, replay to confirm. All road signs and the exit label in dungeon entrances are gone. The INN boards stay, because they mark a door. |
| The bar at the bottom gives away the next step. | All roads and the Everroot fight | Done 2026-12-23, replay to confirm. The goal banner and the boss tips are gone. The journal still names the next step. |
| Nothing builds up to the dungeon. A small quest and a boss in the open world should earn the key. | Elder Sanctum | Design on the shared whiteboard. No code yet. |

A dungeon opens after a small quest from now on. The Elder Sanctum is the first one.
