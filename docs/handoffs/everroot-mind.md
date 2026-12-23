# The Everroot's mind

The Everroot chooses its attacks with a small neural net. It reads a habit profile that all foes share.

## Where things are

- `game/core/Rules/Mind.cs`: the net, the shared `Habit` profile and the `Grudge` that one foe keeps in the save.
- `game/chapters/02/Rules/EverrootMind.cs`: inputs, choices and results. `RiverTrial.cs` keeps every choice fair.
- `game/chapters/02/Rules/EverrootWeights.cs`: the trained weights. It is still empty, so the choices are random.
- `checks/EverrootSpar.cs`: practice opponents. `checks/EverrootSchool.cs`: training and the arena.
- `tools/train_everroot.sh`: trains, writes the weights and prints the arena table.

Score of one attack: hit 1, miss 0, shot sent back -2, shot withheld 0.

## Checked

- All rule checks pass with empty weights. They also passed with weights from a small run (6 rounds, 1000 opponents, cost -2).
- The scripted story ran in headless Godot with empty weights: 36 checks passed.
- Nobody has played this fight by hand or looked at it on screen.

## Open problem: lessons add nothing

Lessons are the small updates to the last layer after each attack. With the small-run weights and 600 opponents
(hits per minute, fights 2 to 8, error about 0.17):

| Opponents | No lessons | Size .015 (now) | Size .04 | Size .1 |
| --- | --- | --- | --- | --- |
| Known kind | 12.03 | 12.14 | 11.90 | 11.33 |
| Strangers, with habits the profile cannot describe | 12.09 | 12.02 | 11.84 | 11.42 |

600 lessons in place of 120, and a reach of 3 in place of .6, did not help. So the cap is not the cause.
Larger lessons do harm. A likely reason is noise: one attack gives one hit-or-miss result, and few attacks repeat the
same situation. That is a guess. Ideas not yet tried: count results per choice and situation and shrink toward the net,
train the base so that a few lessons help (meta-learning), or add more habits to the profile.

Repeat the measurement with `QUEST_ARENA=600 QUEST_SWEEP=1 dotnet run -c Release --project checks`.

## Next

1. Put in the weights from the full training run. Run every check without changing a limit.
2. Make the lessons useful, or replace them.
3. Play the fight on screen.
4. The new Weald dialogue waits on branch `feature/weald-voice` until the story revamp is settled.
