# Willowbrook green

Owen chose Nella setting out bread as the first draw across the green. She is Willowbrook’s unofficial mother figure. She and Bram grew up together in Willowbrook and have been best friends since childhood.

The farmer the traveller meets in the wheat fields is Nella’s father. He supplies the bakery with grain.

Pip and Nella are unrelated. Nella has a soft spot for Pip and sometimes saves her a pastry.

Keep the speaking cast small and relationships easy to follow. Reuse existing villagers for multiple roles. People in the background can make the market feel busy without introductions, dialogue or errands.

## Art direction

Owen wants very detailed pixel art even in a room that offers one simple service. Check each room at the 480 × 270 game camera and 2× nearest display. Show the materials through edge wear, lighting, reflected color and contact shadows. Give each resident personal details that read at that scale. Keep the interaction area clear.

## Nella at the bakery

Owen chose one enterable room with an oven, bread shelves and a counter. The traveller can buy bread. Eating a loaf restores one heart. Limit how many loaves the traveller can carry. Bread will also have a future side quest use. The exact cap, price and quest remain open. The study previews the purchase only.

Corn and wheat each need a nearby inspection cue. The study uses the conversation outline gold (#ffdd78) in a pulsing ring. Bent brown stalks and gaps show the damage before the player gets close. Keep both inspections optional.

The following scenes, routines and dialogue are proposals for review.

Nella can tell whose loaf it is by how dark they like the crust. She counts out loud when she is worried. Bram takes the heels for stew and saves the empty basket. Pip insists the end with the most crust counts as a whole loaf.

* Morning. Nella drops bread at the Willow & Wheat before opening the shutters.
* Arrival. She brings a tray to the rack. The window is full. Ask about tomorrow and she starts counting again. “Six for Bram, two for the boat, three for… Can you give me a moment?”
* Afternoon. She meets the flour delivery at the docks. At closing she chalks tomorrow’s order inside the shutter.
* First return. She hands out bread under the awning while the children cheer the grain cart. Rain fills the wheel tracks.
* Later. “I always count yours twice. In case you come back.” The grain conversation stays available.

No new errand. If Bram’s basket idea survives review, returning it opens the same conversation as asking about bread. No forced stop or marker. The baker uses the existing tray idle. Relationships, lines and routines await review.

## Apothecary

Marigold goes by Mari. She is a curious, slightly eccentric young herbalist determined to find out why Willowbrook’s crops are failing. Nella brings her meals when she forgets to eat. Nella’s father brings samples from his fields and humors her odd requests.

On arrival Mari sells only a healing potion refill. Each refill needs one empty reusable bottle. Stock can grow later. The price, exact number of hearts restored and location of the permanent bottle upgrade remain open.

Keep the stock on the back shelf behind Mari. The bare mat is centered between her and the traveller. The journal, candle and equipment sit off to the sides.

The merchandise cabinet has three bays from left to right. A sword marks attack, a heart marks health and a shield marks defense. Only health has stock. Leave the other two shelves completely empty until the traveller helps Mari source the missing ingredients in an optional side quest. Clearing the first dungeon alone does not stock them. Ingredients, timing and potion effects are still open. Keep her crop research in the journal on the counter.

## Oswin’s general store

Oswin is a retired travelling merchant and an avid collector. Bram is his closest friend and knows how much his stories grow with each telling. The blacksmith is his business partner. She identifies and repairs his finds, including the occasional “royal” door hinge.

The [merchant study](proof/merchant.png) places the old sword and map on a blue felt mat under Oswin’s travel chart. The chart is decorative and gives no directions. The [first return](proof/return-merchant.png) assumes the traveller took the sword and map. Keep the approach down the worn runner open. The two side displays, chest and globe are proposed set dressing. No new collection quest or merchandise is implied.

Compare the [early room](proof/merchant-before.png) with the [finished study](proof/merchant.png) at tick 8. The chest latch shows handling, the runner frays at the door and dust catches the light near each lamp. The [four-second loop](proof/merchant-loop.png) uses the existing keeper sheet at 12 fps. These are fixed poses, with no walking, collision or item transfers.

## Layout

North is up. The west lane passes the bakery fork and continues east to the future shop. The clear channel enters at (0,71), bends south at (273,71), then east at (273,157). Follow it west toward the upstream connection. Place both damaged strips beside the crossing on arrival. The farm track passes between the two roofs at x=387. The southern path skirts a cottage and reaches two piers. Other background residents are scale references pending individual review. The market cart and pennants mark local relief while rain worsens.

## Reproduce

Run from this folder with Node 22+ and Godot 4.5.1.

```sh
node draw.cjs
godot --headless --quit-after 3 -- --proof
node preview.cjs
godot
```

Left and right cycle eight fixed cameras. Space switches visits.

* At [Mari’s counter](proof/apothecary.png), E previews a refill and E confirms. Close the message and try again to see the full-bottle response. Escape resets the mock transaction. Check the same shelf availability on [first return](proof/return-apothecary.png).
* At Oswin’s counter, E previews his joke about the hinge next to the magnifier. Space compares the opening offer with the empty mat after the handoff.
* At the [bakery](proof/bakery.png), E opens the [counter](proof/counter.png). Press E to preview buying a loaf and E again to see the [handoff](proof/handoff.png). Escape cancels or resets the preview. No money or inventory changes.
* In the [fields](proof/fields.png), A and D step between [corn](proof/corn.png), the neutral track and [wheat](proof/wheat.png). E inspects or closes the text. Compare the [recovered fields](proof/return-fields.png).
* The proof checks the two clues, neutral position, ring loop and counter confirmation. Captures omit the separate prompt label.

The proof saves the same Godot Image buffers used for playback, sampled at tick 8 and enlarged with nearest filtering. The APNG uses the 480 × 270 native frames. Check the tray and doorway in [bakery](proof/bakery.png), then compare [arrival](proof/market.png) with [return](proof/return-market.png).

Editable scenery is in draw.cjs and oswin.cjs. It samples Lantern’s existing storefront panels and town props. Rebuild local PNGs after a fresh checkout. Two 800 × 640 backgrounds, eight resident sheets, the keeper, three traveller sheets and four room plates use about 19.2 MiB RGBA before working buffers. Cells are 48 × 54 with feet at (24,47). Resident idle rows 0, 3, 6, 9 face south, east, north, west at 3 fps. The traveller uses 12 fps idle poses facing east, west or north. Four seconds per loop. No gameplay events.

This standalone GDScript art preview follows the opening bridge study. Keep it outside campaign and training. No collision, navigation, dialogue system, quest state or simulated recovery timing. Check moving camera clearance at the cottage roof and market poles in campaign before adopting positions.

## Service signs across villages

Owen wants one identical indicator per service everywhere. Reuse the same pixels, palette and scale even when the building or proprietor changes. Keep local character in the building, stock and people. Omit personal monograms such as the Willow & Wheat crest.

This study reuses the loaf from the first bay of Lantern/game/art/town/middle-east.png and the potion display from the right bay of Lantern/game/art/shops.png. Both are baked into their source façades. A tankard for inns and a coin purse for general merchants are candidates. Confirm the symbols before extracting a shared campaign atlas. The two striped produce stalls here are scenery, not general shops.
