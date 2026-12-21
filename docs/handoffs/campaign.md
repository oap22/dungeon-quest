# Campaign implementation handoff

For Owen’s chosen implementation agent. Contains spoilers. This is a local design handoff, with no transfer of credentials or authorization. Read the live [workspace rules](../../AGENTS.md) and confirm the assignment in the acting session. Owen owns the design and hands-on playtests. No PR, push, merge, removal, overnight scheduler or onward delegation follows from this file.

## Start here

1. [Campaign loop Q1–22](../specs/2026-12-21-campaign-loop.md) sets the accepted progression and the 48 numbered behaviors. [Scene direction](../specs/campaign-scenes.md) and [hidden adventures](../specs/hidden-dungeons.md) are parts of that spec. Read all three before scoping. The [glossary](../../GLOSSARY.md) distinguishes encounters from permanent progress.
2. Retain the [original decisions](../specs/2026-12-20-dungeon-quest.md), [opening](../specs/opening.md) and [art direction](../specs/art-direction.md). Later specific choices replace earlier pitches. Use the [live game guide](../../Lantern/README.md) for build facts. The older [build handoff](build.md) and [art handoff](art.md) predate Chapter One.
3. Base inspected at `a9daa1a`. Use a commit containing this entire set. Inspect status, ownership, worktrees and chapter order again. Confirm the environment. The ignored Lantern/runtime directory was absent in the spec worktree. Copying a Git checkout alone does not establish a working Mac build. Check for the supported local Godot .NET 4.5.1 and .NET 8 setup before promising a playable.
4. The goal is a continuous playable scaffold from title and New Game to credits and Continue. The detailed design describes the full target. Exact first-build fidelity and scope have not been set. Get the separate build go after agreement. Keep any simplifications visible to Owen. A scene list, scripted victory or mock menu cannot demonstrate a playable campaign.

## Baseline and implementation judgment

The existing campaign is chapter 01, through a sealed Gloam Gallery gate. Combat practice is separate. Preserve existing local work, story and learned controls. Keep the simulation in shared C#, Godot .NET handling input and rendering, and procedural training separate in Python. Both human devices and replay use shared actions. Never train, tune or select on campaign recordings, maps, captures or traces, including automated play. Keep private saves and captures outside tracked files.

| Inspect under Lantern | Reason |
|---|---|
| game/chapters/order.txt and package.py | Prefix packages must compile without later sections. Group peers within the appropriate chapter. A missing next scene leaves a usable endpoint |
| game/chapters/01/Rules/Visit.cs and Story.cs | Current Mill road transfers directly to the mill and return lands on the green. Route both through the riverside path. Armed checks for the rusty sword, including in the bag. Do not let later equipment changes strand a return |
| game/chapters/01/Rules/ChapterSave.cs | Preserve existing chapter filenames, manual slots, quicksave, checkpoints, autosave and older gallery progress. Verify old positions and chart grants |
| Shared/Inventory.cs and Story.cs | Twenty bag slots and three gear slots. Pack assumes a free slot. Handle full bags and one-time grants without exceptions, lost gear or soft locks |
| Shared/Encounter.cs, Foe.cs, Bolt.cs, StreetRun.cs, SaveGame.cs | Reuse tested combat and inspect weapon-specific branching and validation. Carry over tells, diagonal aim, shield interruption and reflected projectile ownership |
| game/GalleryView.cs, VaultView.cs, Street.cs and game/chapters/01 | Practice art and test drivers are precedents. Prove the actual campaign traverses real encounters |

Recommended first proof after a go is Mill road → earned chart → combat → Aldren → changed Willowbrook → drawbridge → either peer → save, quit and reload. Then prove both orders, all three next peers and the path through credits. Use this order to catch state errors early. Keep building through the agreed scope. Preserve the existing cumulative chapter workflow and include a terminal playable when a later chapter is omitted.

Resolve reversible details such as coordinates, layout polish, hit timings, readable warnings and internal test organization independently. Tune with original pixel art at gameplay scale. Keep interaction surfaces clear, show shop stock behind the counter, preserve rain, light, shadows, wear, foliage, depth, feet pivots, and keep attack cues legible. Eight-way light run, tap to face, smooth outdoor following, fixed dungeon rooms and deliberate transitions. No automatic destination markers.

## State the player must be able to rely on

These are observable outcomes. Storage schema, APIs and new dependencies remain Owen’s decisions.

- Remember ordered unique main victories independently of relic possession and local relief. The final relic return cannot close gates, undo memories or reorder the epilogue. Keep independent regional pickups and progress, shortcuts, optional clears, trial results, NPC events, homecomings, learned clues, current and last settlement, map fog and markers, gear, upgrades, containers and the permanent drawing. Preserve recovery and ending states across restart.
- Handle reload at room transitions, boss defeat and reward collection without duplicate grants, permanently missed dialogue or repeated compulsory scenes. Reject invalid saves safely. Never test on Owen’s actual slots. Title state follows the saved town even when the player is elsewhere. Preserve the existing overwrite confirmations and most recent readable Continue.
- In each of the 15 dungeons count the entrance as zero. Require an encounter or puzzle and manual pickup by room three before a major branch, using guaranteed arrival equipment. Show ordinary topology, position and visits. Reveal locks and obstacles only after discovery, and hidden rooms and connections only after discovery. Conceal hidden threats and treasure from the map, structured observation and rendered frames. Any required chart must be obtainable without a later tool.
- Use hearts and accomplishments, no XP levels. Hearts heal one. Potions heal multiple hearts from reusable bottles. Begin with one bottle, gain one each from a specialty shop, main dungeon and hidden dungeon exactly once, cap four. Inns fully heal. No default regeneration. One buff, one complete outfit, one weapon, compatible shield and separate tools. Test every reward with a full pack.
- Settlement entry changes overworld respawn to its inn. Ordinary dungeon defeat returns to the entrance, restoring regular enemies and resetting undefeated bosses. Keep gear, money, discovered map, opened chests, solved puzzles, unlocked paths and defeated bosses. Do not count Veyron’s spar as death. Handle Auren’s ritual failure separately. After victory the blessing preserves locations with new effects.
- Keep original fight memories, major encounters including Auren and optional awakened guardians. Awakened fights require changed attack patterns and responses. Loading or leaving a memory, winning or losing, cannot reset the world, spend real key items or mint rewards. Physical keepsakes survive memory loss. Switch postgame travel to the blessing or lasting progress when the relics dissolve.

## Decisions still open

- Exact overnight scaffold scope, production assets versus interim representations, precise awakened patterns, outfit and buff catalogue, upgrade costs and paths, original axe source and defense numbers for new shields. No extra abilities are approved by implication.
- Reconcile passive frontal guarding in original decision 17 with the current held LT / Shift and independent aim implementation before changing input behavior. Preserve the accepted 90° arc including ±45°, facing-based projectile return, knockback, melee fractions and attack interruption. Test keyboard and Xbox.
- The approved branch order requires a way through the Chapter III roads after the letter and dream. Exact obstacle and map geometry remain open. Do not require gear from a peer or hidden dungeon. Exact Sunmirror pickup, bottle sources, the main foundry miniboss if any, pirate ranged weapon, secret entrance puzzles beyond those specified, and any further named cast are unsettled.
- The opening story has Oswin and a chart of waterways. Verify whether the current mill chart satisfies the physical map challenge before changing it. Avoid turning a late offer into a second sword quest. Confirm save migration and any consequential changes to inventory capacity, public contracts, architecture or libraries with Owen, one at a time.

## Proof required when built

Run isolated temporary saves. Preserve failing seeds and route traces locally. Report build, automated simulation, automated engine, packaged Mac runtime and physical-device results separately. Do not assert that a player has tested feel from synthetic input. Exercise the same controls players receive. No debug unlocks or invulnerability in the full route proof.

| Area | Acceptance evidence |
|---|---|
| Opening and platform | New game, old gallery save, original title/chapter proofs, practice regression, keyboard and injected Xbox actions through menus, retry and save. Verify packaged launch and rendering on target hardware where available |
| Order | Enumerate Weald/Peaks and Peaks/Weald crossed with all six permutations of Coast, Expanse and Reach. For all 12, exclude every optional area, verify 1/3/6/7 homecomings, rewards, no sibling dependencies, all 15 visual/mechanical variants and matching spirit sequence |
| Early visits | Enter and leave each peer before clearing another. Return after save and restart. Check stronger unresolved boss, preserved regional relief, old and new quests, no corruption meter or early confirmation |
| Encounters | Prove safe paths in every root pattern, cooling window, moving tide, resurrection cap, Absolute Winter and Auren arena. Both twins can fall first. Assert no leftover magic in Caelan’s sword phase. Compare damage windows and collision cues at gameplay scale |
| Secrets | For all seven, test first discovery late and postgame, sole-source weapon, backtracking, retained map and repeat visits. Verify rat belongings, Veyron armor line and safe loss, cloak at seven only. Include all 15 physical map challenges and bypass attempts |
| Story | Compare saved Willowbrook at every return. Check Zahra, Pip, the drawing, dream clues, optional lighthouse and deathless/death dialogue. Exercise each Auren phase defeat and retry, both physical and supernatural revival cues, credits, Continue, replay exit and natural weather |
| Equipment | Check hand conflicts, every signature action, blocked and unblocked hits, pickup at capacity, bottle limits, upgrades, no reward duplication. Win with an upgraded starting sword and no secret gear |
| Final demonstration | Launch a fresh cumulative Mac package. Through gameplay actions reach every chapter, exit and reload, defeat Auren, return the relics, pour and jump, reach credits, Continue, clear a previously untouched secret and leave a memory with the world still restored |

Baseline commands from [Lantern](../../Lantern/README.md), run separately there after verifying runtime prerequisites. Use fresh output directories for packaging, including prefix 01 and the full list. Confirm PASS messages, not just exit codes. Add coverage for later chapters. The baseline scripts alone cover only existing features.

```sh
source env.sh
python3 -m unittest test_package
dotnet build game
dotnet run --project checks
mkdir -p shots/chapter
LANTERN_CHAPTER_TEST="$PWD/shots/chapter" ./Play.command --headless --quit-after 3
LANTERN_TITLE_TEST=yes ./Play.command --headless --quit-after 3
python3 package.py --through 1 "/tmp/Dungeon Quest Chapter One"
python3 package.py "/tmp/Dungeon Quest Campaign"
```

Hand back the checkout and base, reviewed commit IDs, exact launch path, controls, changed files, coverage by feature, repeatable commands, captures, untested targets and known compromises. Keep local build products out of Git. Label self-review. Owen handles hands-on playtesting.
