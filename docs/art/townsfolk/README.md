# The Keykeeper · drawn motion study

Owen requested a human trying to act normal, rendered in the same pixel-art style as the player. The current study starts with [the original shopkeeper turnaround](shopkeeper.png), generated using the project's traveller turnaround as a style reference. [Gameplay size comparison](match.png) uses the actual traveller play atlases. The player thread identified those as the current detailed artwork. Display size remains provisional.

[Idle and walk](drawn-pairs.gif) · [Eight walking facings](drawn-turns.gif) · [Godot capture](godot-drawn.png)

Open project.godot in Godot 4.5.1 and run drawn.tscn. Each panel shows idle on the left and walking on the right. Left and right arrows turn by 45 degrees, Space enables automatic turning and Tab cycles the stage groups. The viewer displays four stages and loads their sheets for the active direction. Stage labels belong to this comparison only.

The sheet name drawn-D-S.png uses D = S, SE, E, NE, N, NW, W, SW numbered 0–7 and S = gesture 0–7 (ordinary, glance, double shrug, bow, hand to chest, recoil, both elbows raised, neck snap). Each sheet is 12 columns by 8 rows with 160 × 200 cells, foot pivot (80,190), 48 idle frames then 48 walking frames, idle at 12.5 fps and walking at 25 fps. Playback uses nearest filtering. Timing differs slightly from the hero's 12 fps. The GIF uses a shared indexed palette. The PNG sheets preserve full color.

From this directory with Node 22.15+ run SHEETS=yes node drawn.mjs to rebuild. Optionally append the path to the traveller idle/godot/play directory to update match.png. texture.cjs comes from the traveller's idle/png.cjs. Run godot --headless --import then godot -- --verify-drawn or godot -- --capture-drawn.

[Eastward walk](stride.gif) uses a 24-frame cycle and 72 pixels of lateral travel per stride. The preview restarts at the left edge after four cycles. The player's jog/rig.cjs informed the two-bone knee solve, smooth foot return, separate shin cuffs, opposing arms and depth ordering in gait.mjs and drawn.mjs. The shopkeeper walks with overlapping stance phases. The upper body pitches forward about 9° in profile, reaching 12° late. Shoulders and neck follow the hip rotation. Head pivots use integer translations and stepped angles. Stance lasts from heel strike at frame 0 through 13, with recovery from 14 through 23 and the other foot offset by 12 frames.

[Profile comparison](profile-walk.gif) shows the same stride under each performance. Godot shuffles a fresh 11.52-second sequence at each loop. The first stride is quiet. Each later stride can contain one gesture, offset by its own anticipation. Stage N draws from gestures 1 through N without replacement. Stages 0, 2, 5 and 7 still have 0, 1, 3 and 5 interruptions. Both actions use the same draw and continue at the original gait phase. Idle references 144 frames and walk references 288 frames. Arrow keys preserve the current sequence when turning.

The GIF and stills use the saved draw in beats.json. Run godot --headless -- --preview-plan 92 before baking to reproduce that draw, or change the seed for a new preview. Normal interactive playback ignores that file. [Gesture contact sheet](gestures.png) shows the eight poses in sheet order.

Run HANDS=1 node drawn.mjs for the hand masks above each corresponding reference. The masks trace the fingers separately from the apron, belt and hanging keys in each view.

[Street capture](street.png) shows all four pairs left to right at 960 × 540. Reproduce with godot -- --street PATH_TO_WEATHER_SAMPLE using the separate city-square.png and joined-north.png files. No rain layer in this still. The active direction can reference up to eight sheets, about 94 MiB decoded RGBA8. All 64 would use 750 MiB. Keep this review layout separate from production loading.

The baker checks both projected ground paths through 14 stance samples per foot in all directions. The shin check samples the composited leg centre, so another overlapping leg can mask a gap. Run godot -- --inspect-contact with the Compatibility renderer to compare an actual near-boot sole strip in 14 eastbound frames and a fixed background strip for 24 frames. This checks one direction in the standalone sample. The simple ground shadow in the panel stays fixed.

The drawing is split into head, torso, sleeves, boots and a front key ring. The source has a duplicate key bunch at SE, covered with adjacent leather for playback. Some poses hide the keys. The side views reuse the visible boot for the far leg. Cutout edges, changes in direction, rendered contacts outside the east profile, weather and the final scale still need playtesting. This is a standalone study. It does not modify the campaign. All previous procedural studies are superseded.

## Earlier prototypes (historical)

# Shopkeeper returns

Owen approved the pass 3 proportions. The evolving gestures and new angles are studies. [Idle and walk pairs](pairs.gif) show arrival and returns 2, 5 and 7 in reading order. [Patrol](patrol.gif) compares arrival and return 7. [Facing chart](turns.png) shows the front, diagonals, profiles and rear. All art is original. The traveller sheet supplied direction order only.

Run returns.tscn separately for the earlier prototype. Left and right rotate by 45 degrees. Space toggles automatic turning after each stride. Tab cycles the selected comparison, 0–3 and 4–7. Labels are for this standalone viewer only. No gameplay or campaign stage logic is included.

Each return-N.png is a transparent 3072 × 640 sheet with 64 × 80 cells anchored at (32, 69). Rows follow S, SE, E, NE, N, NW, W, SW. Columns 0–35 contain idle and 36–47 walk at 12.5 fps. Use nearest sampling and no mipmaps. The viewer builds SpriteFrames from each sheet in returns.gd. The player has different cell dimensions and timing. Keep separate resources. The demo preloads all stages for comparison.

Run node returns.mjs with Node 22.15+ to regenerate the sheets and previews. Run godot --headless --import and then godot --headless returns.tscn -- --verify-returns in the source project for the debug checks. The check reads original PNGs to compare visible pixels and alpha, so it is development only. Use godot returns.tscn -- --capture-returns for a rendered still.

The fixed step cadence supports comparisons. As the shopkeeper stoops, his glance, hand movement and key swing change. Feet and limbs are drawn per angle. Turns switch facing on a stride boundary. No intermediate turn blends, gameplay integration, other cast members or postgame recovery pass yet.

# Keykeeper motion study

Owen chose A from [the first comparison](comparison.png). This revision tests a leaner build and a more overhead view. The new proportions and motion await review.

[Idle on the left and walking on the right](keykeeper.gif). The top row uses 2× pixels and the lower row uses 4×. The street moves under the walking pose at 25 native pixels per second. One facing only, walking down with a slight leftward glance.

For the earlier single-facing study run sample.tscn in Godot 4.5.1. The isolated GDScript viewer has no gameplay code. The reusable SpriteFrames resource keykeeper.tres references res://keeper.png. Update that path if relocating both files. Use nearest filtering, lossless import, no mipmaps, centered off and offset (-32, -69). Rain, ground and contact shadows stay separate.

The transparent 12-column sheet uses 64×80 cells. Rows 1–3 contain the 2.88 s idle including holds. Row 4 contains the 0.96 s stride. Both loop at 12.5 fps. Scale and timing are provisional.

Run from this directory with Node 22.15+ and Godot on PATH.

```sh
node keykeeper.mjs
godot --headless --import
godot --headless sample.tscn -- --check
```

The check uses source PNG access in the project directory and debug assertions. It compares alpha and visible colors, checks clip settings and waits for four playback loops. It is intended for local development only. All drawings are original pixel geometry in keykeeper.mjs. The draw order is boots, far sleeve, coat and apron, near sleeve, key ring, head and cap. The initial comparison uses study.mjs separately.

## Pass 3

[Proportion comparison](proportions.gif) pairs the previous and revised idle, then the previous and revised walk. The 2× and 4× views use the same anchor. [Pass 2](pass2.gif) is preserved. The Godot resource and [current preview](keykeeper.gif) use the smaller cap, raised shoulder and waist, and longer legs. The traveller turnaround informed the proportions. The shopkeeper keeps a larger head including the cap and beard to preserve readability.
