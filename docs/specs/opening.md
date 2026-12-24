# Willowbrook · Title screen and arrival

## The approved opening

Owen approved this scene on 24 December 2026. It replaces the first arrival, the tavern welcome, the water clue and Oswin's loan below. The older notes stay for the title screen and the first return.

1. **Already fighting.** New Game fades up in the middle of a fight. Black wet stone, rain, seven far lights, full armor. No hearts and no name. `chapters/01/Rules/FirstFight.cs` holds the rules, `chapters/01/DarkView.cs` the picture.
2. **It learns you.** Something never seen whole puts the lights out one by one. The strike comes from the last light to go. First it strikes slowly. Then it reaches for the side you dodge to most. Then your reflection moves before you do, and one guess in four is wrong. The fight always ends after about a minute, or sooner if you lose all health.
3. **"Again."** The reflection stops and lowers its sword. The lights go out, the rain stops, one word, then the title over the lantern and the sword.
4. **The famine.** Empty hands on a forest road. Tall gold wheat with nothing in it, all of it leaning up the river. The rain falls straight, so no wind can explain it. A farmer, a door that shuts, the house with the blue door, empty bowls.
5. **"You came back."** Pip sits by the puddle. Bram takes him inside. The inn stays shut until Aldren falls.
6. **The offer.** The hooded man stands on the green. Nobody reaches the mill road without hearing him. The road out of the village leads back over the same bridge, every time.
7. **The sword in the mud.** Nella gives her last bread. The rusty sword and shield are by the lantern and the sign for Corben's mill. Oswin's shop is the only open door.

`chapters/01/Rules/Arrival.cs` holds beats 4 to 7 and `chapters/01/RoadView.cs` draws them. After the first fight has been seen once, the action button skips to the title.

**Never explain in the game:** the warrior was you, the thing below sent you back, the stranger does not know why he said "something you once held", and the hearts are hidden on purpose.

**Ask in a playtest:** Can you tell where each strike comes from? Did you notice that it learned your dodge? Does the loss feel planned? Is the famine clear without a word of explanation? The walk from the title to the first creature should take less than five minutes.

## Owen's direction

Combine a quiet, minimal foreground with a living view of the starting town. Show the town as it was at the saved point in the story. A player who saves elsewhere still sees the starting town.

On New Game, fade fully to black. Fade back in with the adventurer already walking down a forest road. The trees open onto a stone bridge. The adventurer crosses the river and enters town, where the player takes control.

Pip and Bram are the first NPCs we meet. Bram calls out from the tavern as Pip gets ready to splash the customers. Pip obligingly turns around and jumps into the same puddle facing the other way. The player can watch, talk or keep moving.

### The Willow & Wheat

Bram raises and lowers his hand once behind the back counter. The traveller walks to him automatically. Bram mentions a hooded stranger with news of an adventure. Pan to the corner booth and back before releasing control. Keep the stranger at the same scale as the villagers. His face stays hidden. See the [standalone tavern study](../art/willowbrook/tavern/README.md).

### The village and the first return

Willowbrook is a sleepy riverside farming village. Willows hang over the river on either side of the stone bridge. See the [village plan and tavern study](../art/willowbrook/README.md). Keep it open and green, with room between buildings to see the fields. Farmers come and go along paths between corn and wheat. Children run past the tavern, apothecary and bakery. The docks connect the village to river trade.

Only a light drizzle falls on arrival. The harvest has been getting worse. Give the traveller a personal reason to help the people who depend on it. Clearing the first dungeon brings real relief. On the first return the marketplace thrives, merchants thank the traveller and children celebrate in noticeably heavier rain.

### The abandoned watermill

The first dungeon lies beneath an abandoned watermill upstream. Something is wrong with the village’s irrigation supply. Below the mill, an ancient sanctuary drains life from the soil. Clearing the dungeon lifts that local burden. Keep the guardian’s larger purpose hidden.

The village should look prosperous at first glance. Give the player daylight, waving grain, children at play and the ordinary bustle of farm work. The first signs of trouble reward a closer look. Someone crossing the bridge should be able to miss them entirely.

## Storyboard proposal for review

1. **Title.** A lantern hangs from a leaning post beside the road. A rusty sword stands in the mud beneath it. Leave room for the title in the dark on that side. Across the road, a bright tavern door opens and a figure runs out into the rain. The sword is title imagery. The traveller arrives unarmed and earns the sword at the shop.
2. **Blackout.** Fade the entire picture, including the menu. Keep the rain audible. Bring in footsteps just before the picture returns.
3. **Forest road.** Fade up at gameplay scale. Hear the river before the trees part. The last branches frame the first warm window across the water.
4. **Stone bridge.** Footsteps change from mud to stone. Pass the lantern from the title. The view opens onto green fields in a fine drizzle. A farmer crosses a gap in the hedges with a handcart. As the river recedes, the first sound from the village is a splash.
5. **Handoff.** At the last stone of the bridge, let a held direction carry straight through. With no input, settle into idle. Keep the camera following.
6. **First encounter.** Pip backs up for another jump. Bram calls, “Pip! Other way. You're soaking my customers.” Leave a beat for the turn before the splash. Keep the route clear and the conversation optional.

### Staging to try

Bring the bridge in from the west onto Lantern Row. Bram already stands near the tavern and Pip roams nearby. Hold Pip by the puddle for the opening, then resume roaming. Check the camera framing before locking the route. If the pair are outside the arrival view, move the puddle closer to the bridge and have Bram step out to meet Pip.

### A harvest story to try

Let the bridge open onto a grassy common with the tavern beside it. Leave a clear view between the bakery and apothecary to the farm track beyond. A short path along the river leads to the docks. Try this as a change to the existing dense street layout before placing more buildings.

| Place | Arrival | First return |
| --- | --- | --- |
| Farm track | A farmer rubs a plump-looking wheat head between their palms. Only two grains fall out. | The same farmer rolls a full cart toward market. Water runs in the wheel tracks. |
| Nella’s bakery stall | The front shelf is full. Nella quietly sets aside a smaller flour order for tomorrow. | Nella hands the traveller a warm loaf in thanks. Rain drums on the crowded stall’s awning. |
| Village green | Pip jumps in a puddle while Bram minds the tavern door. | Pip and the other children cheer as the cart arrives. This time Bram joins the splash. |
| Docks | A boatman waits beside empty flour crates. | Merchants thank the traveller as they cover the shipment against the rain. |

Keep the tavern stranger and the shopkeeper’s offer as the main story route. Let the farm and market encounters explain why the traveller might accept. The timing of the recovery is open.

### An optional clue to try

Two strips of wheat grow side by side. The strip watered by the old mill channel yields almost nothing. The other, watered from a spring, is fine. A farmer can show the difference by opening two heads of wheat. Let the dialogue carry the detail even if the grains are too small to read at gameplay scale.

> “Same seed. Sowed both before lunch. Only difference is where I get the water.”

Try having the sanctuary draw life through the irrigation channels. The water looks slightly cloudy in Willowbrook and visibly worse nearer the mill. It clears after Aldren falls. Following the channel upstream reveals the mill. The journal records only what the traveller has learned. Keep the connection to the sanctuary a discovery underground.

## Returning to the title

Proposed default without a save is the town on arrival. Keep the composition fixed so changes are easy to spot. As corruption advances, let the rain intensify and the figure in the doorway linger longer. Preserve visible signs of local recovery too. After the ending, show the first clear sky. Never preview a later story state. Which save drives the initial view with multiple slots remains open.

## First playtest

- Compare a fresh launch, two saves at different stages and a completed story. Check that New Game always opens in the original rain and Continue resumes the save.
- Watch the transition with the sound off. Can the player tell when they can move? Repeat with a direction held and with no input.
- Stop at the bridge exit. Can the player see Pip turn and jump, Bram react and the tavern entrance in the same shot?
- Walk away immediately. Check that the street stays open and the tavern encounter remains available later.
- Ask what seemed unusual from the bridge, then again after visiting the fields. Look for a welcoming first impression and a specific reason to investigate the water on closer inspection.
- Compare arrival and first return without dialogue. Can the player spot the harvest recovery and the worsening rain in the same view?
