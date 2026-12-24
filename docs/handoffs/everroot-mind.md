# The Everroot's mind

The Everroot chooses its attacks with a small neural net. It reads a habit profile that all foes share.

## Where things are

- `game/core/Rules/Mind.cs`: the net, the shared `Habit` profile and the `Grudge` that one foe keeps in the save. Nothing in it knows the Everroot, so another boss can use all three.
- `game/chapters/02/Rules/EverrootMind.cs`: inputs, choices and results. `RiverTrial.cs` keeps every choice fair.
- `game/chapters/02/Rules/EverrootWeights.cs`: the trained weights, from the default run on the training machine (SHA-256 of the file `85b94470…`).
- `checks/EverrootSpar.cs`: practice opponents. `checks/EverrootSchool.cs`: training and the arena.
- `tools/train_everroot.sh`: trains, writes the weights and prints the arena table.
- `Playtest.command` and `game/core/Playtest.cs`: the fight again and again, with the memory kept in `.local/playtest`.

Score of one attack: hit 1, miss 0, shot sent back -2, shot withheld 0.

## Checked

- With the trained weights: all rule checks pass with unchanged limits, and the scripted story in headless Godot passes 36 checks.
- The playtest launcher ran on a virtual screen in Linux. Scripted key presses played it. Nobody has played this fight by hand yet.

## Lessons

A lesson compares the result of an attack with the net's guess. The `Grudge` counts these surprises for each choice, apart for a
traveller in the west and in the east half of the room. The net's guess counts as 4 lessons (`Trust`), so one lucky hit changes little.
This replaced small updates to the last layer, which added nothing.

Same 1200 new opponents with and without lessons, hits per minute in fights 2 to 8:

| Opponents | No lessons | With lessons | Gain |
| --- | --- | --- | --- |
| Known kind | 11.67 | 11.75 | 0.08 ± 0.05 |
| Strangers, with habits the profile cannot describe | 11.72 | 12.07 | 0.35 ± 0.06 |

± is one standard error. Trust 2, 8 and 16 give nearly the same. Repeat with
`QUEST_ARENA=1200 QUEST_SWEEP=1 dotnet run -c Release --project checks` (about 3 minutes on 4 cores).

## Training runs

Five more runs on the training machine (more rounds, opponents, samples or passes) did not beat the default size. Runs near that size already differ
by 0.5 hits per minute, and every bigger run fell inside that range. Compare several values of `QUEST_SEED` before calling a run better.
The weights in the game come from commit 99c26cf. The trainer has a new exam split since then, so it now writes another file.

## What limits it now

The choices themselves. For each opponent, 40 random fights showed which option works best. The tree with lessons already gets about as
much from each kind of choice as that best option gives, or more. The choice of quiet ground is 42% of all attacks and hits about 10% of
the time whatever the tree picks. A tree that must get clearly smarter needs attacks where the choice matters more, for example a choice
of rhythm or a feint, each with a fair warning.

## Next

1. Owen plays the fight: `./Playtest.command`.
2. The boss revamp decides which choices a boss gets. Give each choice a different answer from the player.
3. The new Weald dialogue waits on branch `feature/weald-voice` until the story revamp is settled.
