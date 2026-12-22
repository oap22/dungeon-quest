# Campaign art pass · the Old Mill standard

Owen selected Chapter One Playtest 02 at `944a044`. Start with [the art direction](../specs/art-direction.md) and the actual game camera. The mill entrance sets the standard for materials. The revised sanctuary shows how to leave space for play. Match their care without carrying their props into another region.

## Work one scene at a time

1. **Capture the existing scene.** At the 640 × 360 gameplay frame, mark the player's feet, paths, service points, exits, enemy reach and the brightest object. Take a second frame after the player moves. Keep both camera positions for comparison.
2. **Simplify the composition.** Decide what the player should recognize first. Remove anything that competes with it. Keep the middle quiet during combat. A painted rail across open floor implies a collision. A doorway at a dead end promises a route. Fix those mismatches before detailing.
3. **Give the place an identity.** Draw each building for its site and use. Change its footprint, roof profile, construction, entrance and relationship to the land. Recognize the location in silhouette and grayscale. Share drawing tools and material techniques. Never paste a finished facade into another location or pass off a recolor as a new building. Keep a landmark recognizable on return visits.
4. **Work into the surfaces.** Establish shadow, body color and a narrow lit edge. Put wear where feet travel, damp at the waterline and weight under eaves. Break repetition with varied seams and a few repairs. Keep contrast strongest near the action. Look at `Mill.cs`, `MillDecor.cs` and `SpringShrine.cs` in game/chapters/01.
5. **Animate cause and effect.** Water drives a wheel, a valve changes flow, a strike lifts grit. Anchor effects to the world and animate them from elapsed time. Check a loop with a still camera and while walking. Bake static work once. Keep moving parts, actors and foreground occlusion separate.
6. **Give characters readable timing.** Establish a distinctive silhouette and grounded feet. Show preparation, contact and recovery at game speed. Trace the real hit radius and target. Check that effects leave the player visible. Study `GroveCreatures.cs` and `SpringEffects.cs`. Give a major victory room to breathe without repeating its story on reload.
7. **Review and subtract.** Compare the same view before and after at native scale. Hide the extra details mentally. If the scene gets easier to read, soften or remove them. Check rain, corruption, restoration and revisits where available. Review at least one full motion cycle and every unique building, not only the best screenshot.

## Architecture studies

These are starting points. Fit the art to the established map and story.

| Place | Silhouette and material | Detail tied to local life |
| --- | --- | --- |
| Elderhollow | Steep split cedar roofs, sheltered timber galleries | Rain tracking down mossy shingles |
| Ironhaven | Low masonry workshops, stepped flues and iron straps | Furnace light under soot-dark lintels |
| Salthaven | Raised quay warehouses and pitched sail lofts | Tide stains on pilings and salt-worn trim |
| Sunhaven | Terraced plaster courts with deep shade | Woven awnings and reflected sand light |
| Greyhold | Snow-shedding roofs, thick stone and sheltered doors | Snow caught on leeward ledges |
| Hollow Kingdom | District-specific civic, domestic, military and sacred buildings | A shutter, book arcade or broken stall reveals what was lost |
| Last Keep | Monumental royal architecture with a distinct depth progression | Carved stone, inset light and signs of the final confrontation |

## Verification and handoff

From the repository root with the local runtime available, run these checks in the assigned worktree. Keep generated evidence and saves outside Git.

```sh
source env.sh
mkdir -p shots/art
dotnet build game
dotnet run --project checks
QUEST_CHAPTER_TEST="$PWD/shots/art" ./Play.command --headless --quit-after 3
```

Read the log for errors and completion markers. Include a capture for each district and building, combat at windup and impact, and a changed world state. Compare adjacent locations side by side. Document untested areas, frame cost, files, base and commit. The integration pass checks ordered partial builds, campaign routes, save continuation and the packaged Mac runtime. Separate automated checks from hands-on judgement.
