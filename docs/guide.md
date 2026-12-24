# Dungeon Quest

Open Play.command on Apple Silicon macOS. Choose New Game, or Continue to resume the most recent readable campaign save. This build includes the chapters listed in game/chapters/order.txt. Earlier areas stay open for backtracking.

| Action | Keyboard and mouse | Xbox |
| --- | --- | --- |
| Move or tap to face | WASD or arrows | Left stick |
| Act, talk, choose | E or Enter | A |
| Sword | Space or left click | B or RT |
| Special move, hold and release to charge | R | Y |
| Guard with a shield, and face the nearest foe | Hold Shift or right click | Hold LT |
| Change the foe you face | Press guard again | Push the right stick toward it, or press LT again |
| Heal | H | X |
| Quick weapons | 1, 2, 3, 4 | D-pad |
| Weapon before or after, among the four | Q or F | LB or RB |
| Map, or leave a postgame memory | M | View |
| Open or close the pack | I, Tab or Escape | Menu |

You can change every button on the System page, under Controls. Pick a place, then press the new button. If another action had it, the two actions change places. The signs in the game show your own buttons for the device you touched last. Escape always opens and closes the pack.

While you hold guard, you face the nearest foe and four gold corners mark it. Walk around it and your eyes stay on it. This also works with a weapon for two hands, which still cannot block. If no other foe stands where you push the right stick, the stick turns your shield by hand. A foe that hides gets no mark. Lock on can be turned off on the System page, under Comfort.

In the pack:

| Action | Keyboard and mouse | Xbox |
| --- | --- | --- |
| Turn the page | Q or F, or click a page | LB or RB |
| Equip, take off, use, open | Enter, E, Space or left click | A |
| Give a weapon a quick place | X and an arrow, or 1 to 4 | X and a direction |
| Go back or close | Backspace or right click | B |
| Quicksave | F5 | Y |

The pages are Gear, Relics, Map, Journal and System. The Relics page also shows your blessings and which two you carry. You choose them at an inn. Every item has its own place, and a dark place is something you have not found. The pack has no limit. Things from the inn chest of an older save move into it. A two-handed weapon puts your shield away, and your next one-handed weapon brings it back.

In the Journal, open a row and scroll with the mouse wheel, the arrows or the D-pad. Left and Right move a page at a time. The System page has saves, sound levels, the screen, the controls, comfort settings (guard by one press, lock on, screen shake, bright flashes, vibration, stick dead zone) and the way back to the title.

Save between scenes. Load Game offers three manual saves, quicksave, area checkpoints and autosave. New Game replaces the autosave after arrival and replaces each checkpoint when you enter its area. The first write over an original Chapter One slot keeps a .v1.bak copy alongside it. Older builds cannot load campaign v2 saves. Practice saves are separate.

## Playtest a guardian

Run `./Playtest.command` to fight Old Hollow again and again. Add `trunk` to start at the second part, `copy` for the last copy, or `late` for the harder fight. Run `./Playtest.command aldren` for the man at the door in the mill. Add `door` to start at his second part or `hold` for the third.

A guardian remembers you between fights. Add `fresh` to make it forget. Your story saves are not touched. Notes on each fight are in `fights.txt` in `.local/playtest` or `.local/playtest-aldren`.

Run `./LastFight.command` to play the last fight and the ending. Add `1` for the walk in, `2` for your reflection or `3` for the seven hearts. It saves nothing.

Run `./TryWeapon.command winter`, or `starfall`, `dawnbringer`, `needle`, `sword` or `rapier`, to fight with one weapon. Each weapon has a row of four fights, one after another. Add the name of a fight, such as `troll` or `guards`, to start there. It saves nothing.

## Try lock-on

Run `./Lockon.command` and pick Continue. You start on the mill road, just before the first strawman, with a sword and a shield. To try it with a weapon for two hands, load Slot I. It starts in the mines with the hammer. Your story saves are not touched.

## Developer checks

### Build a cumulative Mac playable

Put the Godot .NET app and .NET 8 SDK under `runtime/Godot_mono.app` and `runtime/sdk`. From the repository root, run the following with a fresh destination.

```sh
python3 -m unittest discover tools
python3 tools/package.py --through 1 "/tmp/Dungeon Quest"
```

Omit `--through` to include all listed chapters. Each build compiles an isolated copy containing the selected prefix of [order.txt](../game/chapters/order.txt). The package carries the runtime, compiled game, scene files and art. The SDK build tools, developer captures and saves stay out. Keep local builds outside Git.

### Add a chapter

1. Add the next two-digit folder beside [01](../game/chapters/01). Give it a Room.tscn entry, a uniquely named Godot script, plain C# in Rules, and local art. Use a distinct namespace for new types. Put code that several chapters use in [core](../game/core). Core must compile without a later chapter, so it calls one only through a `partial void` hook. Keep extension work inside the new section until it is ready.
2. Append the next number to order.txt. At the previous chapter's completion trigger, use `Campaign.Scene(current + 1)` to resolve the next scene. A null result keeps the previous endpoint playable. Keep dependencies one-way so older builds compile without later code. The first prefix covers the mill and first homecoming. The final prefix includes all five chapters.
3. Test both cutoffs from fresh output folders. Exercise the previous save, transfer inventory and story progress using the previous section's save reader, and verify return travel where applicable. Preserve the existing chapter-1 save filenames.

### Run the checks

With Godot mono 4.5.1 and .NET 8 in runtime, run from the repository root.

```sh
source env.sh
dotnet build game
dotnet run --project checks
# Or in parts at the same time: QUEST_PART="1/3" dotnet run --project checks, then 2/3 and 3/3.
python3 tools/package.py --check
tools/prove.sh shots/chapter
QUEST_TITLE_TEST=yes ./Play.command --headless --quit-after 3
```

Check the PASS lines. `tools/prove.sh` plays the whole story and runs the six orders of Chapter III at the same time. It should print 36 checks passed and no exception. It stops with BUILD FAILED if the game does not compile. `package.py --check` compiles chapter 1 alone, then 1 to 2, up to the full game. Each line should say PASS. The chapter check verifies the first fight, forest road, shut doors, the looping road, the offer, the last bread and the sword in the mud in order, then the puddle, bar wave, walk-up and window pan on the first return. `Opening.command` plays the opening with its own saves. It also drives shared movement through the route, attempts to bypass the map, saves in the gallery and returns to the green. Both checks use temporary saves. Keep the campaign and its captures outside training.

## Separate town practice scene

Use `./Play.command res://playground/Street.tscn` for the original practice controls below.

Tap to face, hold to run, release to idle. Explore Bell Street, Lantern Row and Dock Street. Use Fountain Lane or the outer alleys to cross between them. Walk close to a resident to talk. Eight keep their posts and nine roam, including four children. Restart to vary their routes. The first launch uses seed 47 for repeatable comparisons. Buildings are exteriors only.

Press View or Tab twice from town to enter the Lantern Vault. The cycle is town, V5, vault, gallery, town. Switching resets the scene and keeps equipped gear.

## Lantern Vault

Defeat the Mudbell mini-boss (12 hits, gold meter) and its two smaller crabs (three hits each). Press RT or Space to swing. Each swing can hit every crab inside its arc once. The sword reaches farther and swings in 0.30 seconds. The axe sweeps wider in 0.55 seconds and knocks a small crab back 16 pixels versus 6 for the sword. Mudbell moves half as far. Press again in the last 0.10 seconds to queue one follow-up. A warm flash and brief contact pause mark a hit. A blue arc marks a block. Watch the Mudbell’s claw to time a sidestep, or equip a shield, face the attack and hold LT or Shift. Guarding moves at 55% speed. Face your target before raising the shield. Hold guard to backpedal or strafe while keeping the same aim for blocks, reflections and swings. While holding LT, point the right stick to turn your guard in eight directions. Center it to keep the last aim. Release LT to face your movement again. You can attack while holding guard. The swing briefly interrupts protection and guard resumes after recovery. The oak shield lets through ⅛ of melee damage and slides back 24 pixels. The buckler lets through ¼ and slides back 40. Both prevent all damage from guarded projectiles. The vault currently has melee enemies only. An unblocked claw costs one heart and pushes you 52 pixels. Walls limit travel. The player pulses during the 0.32-second protection window, which prevents overlapping attacks from stacking damage or knockback. Defeat returns you to the entrance after a short pause. Use Y or R for an immediate rematch. Save slots preserve all three enemies, swing timing and recoil. A saved solo encounter stays solo until a retry. Y or R resets the full room.

Tune reach, windup, recovery and knockback in [Encounter](../game/core/Rules/Encounter.cs). [VaultView](../game/playground/VaultView.cs) draws the fixed room and the original Mudbell atlas. This is a single encounter for testing combat.

## Gloam Gallery

Press View or Tab three times from town or once from the vault. Equip a shield and face right for the first shot. After the opening shot, the Gloamwing chooses one of four other firing positions. It usually aims in motion, with a one-in-three chance of hovering for 0.46 seconds. Watch its sideways drift as you line up your shield. It keeps flying through reflections. Hold LT or Shift to guard without swinging. A shot within 45° of your facing turns blue and flies where you face at contact. Try turning diagonally to redirect it. Both shields prevent all damage on a successful block. The buckler returns 1 damage and oak returns 1.5 against the Gloamwing’s 6 health. That takes six or four successful returns, respectively. Changing gear after contact leaves the shot unchanged. Press Y or R to retry.

Tune FlightSpeed, GlideSpeed, Drift, PauseEvery, PauseSeconds and FiringPoints in [Encounter](../game/core/Rules/Encounter.cs). Tune shield damage in [Bolt](../game/core/Rules/Bolt.cs). In [EnemyStats](../game/core/Rules/Foe.cs), set Knockback and ReflectedDamage independently for each enemy. A value of 1 gives full effect, 0.5 halves it and 0 gives immunity. Mudbell halves both effects and takes normal melee damage. For larger enemies, check how many successful returns each shield needs before tuning health. Adjust ReflectedDamage to change that count independently of melee durability. The vault has no shooter, so the reflection check supplies a test shot there.

## V5

Switch maps to play the V5 course. Get the key from the chest on the left, open the gate on the right and reach the pennant. Try rolling the stick between diagonals, brushing the chest, stopping at the lock and speaking to the Keykeeper.

| Action | Xbox | Keyboard |
| --- | --- | --- |
| Move | Left stick or D-pad | WASD or arrows |
| Interact | A | E |
| Hold shield | LT | Shift |
| Retarget while guarding | Right stick | Release Shift, turn and guard again |
| Swing weapon | RT (B also works) | Space |
| Cycle main hand | LB / RB | Q / F |
| Use healing potion | X | H |
| Switch maps and reset position | View | Tab |
| Restart | Y | R |
| Adjust speed | — | Minus or equals |
| Toggle rain | — | T |
| Pause | Menu | Escape |
| Resume | B or Menu | Backspace or Escape |

At 100%, straight travel is 105 native pixels per second and diagonal travel is 89.25. Stick angles in between ease smoothly between those speeds. Minus and equals span 70% to 180%. The minimum straight speed matches the original maximum. Movement follows a normalized stick angle with short rounded turns. A direct reversal changes travel immediately while the sprite turns. A 50 ms tap turns in place. Stick movement starts at 0.27 and stops below 0.20. The camera allows three pixels of correction before tracking. Reruns preserve the selected speed. Saving is manual.

## Pack and saves

Press Menu or Escape to pause. Use the left stick, D-pad, arrows or mouse to select an item. Press A or Enter, or click, to equip it or take it off. X and a direction gives a weapon a quick place. B or Backspace closes the board.

While paused, click Gear, Saves or Map, or turn the page with LB/RB or Q/F. The map shows your position across the full town or V5 street. The vault shows its single room. Without a dungeon map you see the current and visited rooms. Collecting the map reveals ordinary rooms and passages. Undiscovered secrets stay hidden. On Saves, use up and down to select a row. Choose one of three manual slots or Quicksave. A or Enter saves, X loads. Y or F5 targets Quicksave. Repeat the action to confirm a load or overwrite. Saves live under Godot user://saves and persist across launches. Load manually after launching. The equipped weapon, shield and clothing appear on the player. Occupied slots preview saved gear. Three hearts show health. Older saves start at full health. Swings deal damage in the vault and gallery. X or H during play consumes a potion and restores up to one heart. Full health and defeat prevent consumption. Weapon cycling steps through the four quick weapons and is disabled during a swing.

## Checking the weapon poses

Set QUEST_POSES to an existing absolute directory and launch headless to export the synchronized carry and attack previews and to check every grip. SwordFrames contains individual sword and shield poses. Sword.png and Axe.png each hold 24 frames across and eight directions down, clockwise from east. A cell is 136 by 92 pixels with feet at (68, 71). The sizes live in Outfit.

[WeaponRig](../game/core/WeaponRig.cs) moves each weapon in space around the body and then projects it, so one set of keys serves all eight directions. Pick the attack in Style (cut, sweep, slam, thrust, stab or lash), the resting hold in OneHand or TwoHand, and the timing in the key tables. A blade must cross the target during frames 8 to 14 of 23, or 10 to 14 for the axe and hammer, because StreetRun.Hits decides damage then. [HeldArt](../game/core/HeldArt.cs) holds the shapes and shares them with the bag icons. [KiteShield](../game/core/KiteShield.cs) controls the shield angle and rim. Set QUEST_REFERENCE to an earlier Sword.png when exporting poses to compare the old and new swings side by side.

To review weapons, run `tools/look.sh SAVE.json OUTDIR arms`. It draws all of them standing, swinging, running and using their signature moves. Use `armsfilm` for every frame. Add names such as `axe trident` to draw only those.

The art is original. [SLYNYRD’s movement study](https://www.slynyrd.com/blog/2025/10/2/pixelblog-58-top-down-character-animation-part-3) informed the reduced arm travel. [The attack study](https://www.slynyrd.com/blog/2025/5/23/pixelblog-56-top-down-character-attack-animation) informed the different holds for each weapon.

## Where to tweak the game

| Change | Source |
| --- | --- |
| Run speed, turning, tap threshold and diagonal penalty | [StreetRun](../game/core/Rules/StreetRun.cs) constants, UpdateHeading and Move |
| Residents, home positions, patrol radius, dialogue, pace | [Town](../game/core/Rules/Town.cs) People and UpdateResident |
| Item labels, legal equipment, starter loadout | [Inventory](../game/core/Rules/Inventory.cs) Catalog, Fits and StarterSlots |
| Saved fields and version | [SaveGame](../game/core/Rules/SaveGame.cs) Snapshot and Session |
| Usual buttons and their names, quick weapon cross | [Controls](../game/core/Controls.cs), rules in [Buttons](../game/core/Rules/Buttons.cs) |
| Settings, saves and the controls list | [SystemPage](../game/core/SystemPage.cs) |
| Input and overwrite confirmation | [Satchel](../game/core/Satchel.cs) MenuInput and StateAction |
| Board slide times, layout, materials | [SatchelView](../game/core/SatchelView.cs), [BoardArt](../game/core/BoardArt.cs) |
| Stick filtering and camera | [StickFilter](../game/core/Rules/StickFilter.cs), [TownView](../game/playground/TownView.cs) Follow |
| Health and speech | [StreetRun](../game/core/Rules/StreetRun.cs), [GameHud](../game/playground/GameHud.cs) |
| Grips and weapon angles | [Outfit](../game/core/Outfit.cs), [AxeHead](../game/core/AxeHead.cs) |
| Walk cadence, prop depth, fountain loop | [TownView](../game/playground/TownView.cs) |
| Town art pipeline | [Workflow and style profile](art/town-workflow.md) |

For example, to slow the courier, lower Ren’s pace from 32 pixels per second in Town.People. Leave the stride alone. The renderer uses distance traveled, so the feet automatically slow down. A zero radius keeps a resident at their post. Keep resident names and order stable for existing save files. Change CurrentVersion when making incompatible changes.

## Local development

Run from the repository root. The local runtime symlink points to a sibling runtime directory with the SDK, dotnet host and Godot_mono.app. Use source env.sh, dotnet build game, dotnet run --project checks and QUEST_TEST=yes ./Play.command --headless --quit-after 5 res://playground/Street.tscn. Check for the PASS line. The smoke check directly supplies button events and drives directional simulation inputs. It does not exercise physical hardware. To capture, set QUEST_CAPTURE to an existing absolute folder, run Play.command headless, and use tools/art/preview.swift on shots/ with the desired destination directory as its first argument.

## Rebuild the playtest from a checkout

Use Godot .NET 4.5.1 and .NET 8 on macOS. The runtime and recordings are intentionally local. Place the extracted Godot_mono.app at runtime/Godot_mono.app and the SDK directory containing dotnet at runtime/sdk, or symlink those paths. Run the commands above from the repository root before starting Play.command. The game reads the committed PNGs directly.

The art studies in docs/art are source material. Some study notes link to locally generated videos. The playable game does not need them. The street generators live in tools/art. The sequence is masonry.cjs with dormer.cjs, paving.cjs, then verge.cjs. Each takes the absolute path to docs/art/traveller/idle/png.cjs, input PNG and output PNG. Start at docs/art/buildings/grid-study/bold.png. The character strip cleanup is face.cjs with the traveller grid-study directory as its argument.

Town source art and generators live under docs/art/{buildings,city,townsfolk}/town15. Copy the five panels, ground, props and numbered sheets to game/art/town after regeneration. The town capture also writes Town.png, a view of the full map without the HUD or moving rain.
