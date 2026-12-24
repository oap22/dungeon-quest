# The practice room

`./Practice.command` opens one menu. Pick a foe, its model, its level, where the fight starts, how many foes there are, your hearts, your blessings and your gear. Then fight. The result shows how long it took and how often you were hit.

The room has its own memory in `.local/practice`. It never reads or writes a story save. `fights.txt` there has one line for each fight. "Make them all forget me" clears what the foes learned in this room.

## Add a foe

Do nothing for a new hall, chamber or road fight. The list reads the game's own rooms. In [Practice.cs](../game/core/Rules/Practice.cs) you can add:

- a clearer name, in `Names`
- the parts of a fight to start at, through `Parts` and `SkipTo` on its `Trial`
- a foe that learns, in `Learners`. Its chapter registers it, as [TradeRoad.cs](../game/chapters/02/Rules/TradeRoad.cs) does
  - The small foes of the mill, the river and every later area share one shape: 21 inputs and 4 outputs (`PracticeRoom.Teach`). `Enemy` in the model file is the kind: `Strawman`, `Neighbour`, `Plough Horse`, `Mower`, `Rootling`, `Briarwolf`, `Archer`, `Sporecap`, `Spitter`, `Miner`, `Slime`, `Hollow Star`, `Star Eye`, or one of those in the other `PracticeRoom.Teach` lines (`grep -rn "Teach(" game`). In a mixed band, only the kind of the model uses it, and the others keep their rules
  - The bosses of the hidden dungeons have 19 inputs. Their names and outputs are in `Cunning.Choices` ([Cunning.cs](../game/core/Rules/Cunning.cs))


## Add a model

Put a file at `game/models/<enemy>/<model>.json`. The menu finds it at the next start.

```json
{"Format":1, "Enemy":"Old Hollow", "Name":"Small net", "Kind":"dense", "About":"One plain sentence.",
 "Inputs":16, "Outputs":11, "Shape":{"Hidden":24},
 "Levels":[{"Name":"Full", "Fights":48000, "HitsPerMinute":11.7, "Error":0.1, "Weights":"base64"}]}
```

- `Enemy`, `Inputs` and `Outputs` must match the learner, or the menu does not offer the file.
- `Weights` are little-endian 32-bit floats in base64.
- `Kind` names an entry in `Brain.Kinds` in [Brain.cs](../game/core/Rules/Brain.cs). A new kind of net is one class and one line there.
- The menu sorts the levels by `Fights`, and by `HitsPerMinute` where those are equal. The story uses the last one. Measure them all against the same new simulated players.
- `Heat` is optional, from 0.001 to 1. It says how often a boss takes a choice that looks a little worse. Without it the game's 0.07 counts. Only bosses with a `FoeMind` read it.
- Keep machine names and paths out of the file. The repo is public.

The rule checks load each file in `game/models`. The habit profile and the lessons work on top of any net, and the menu can turn them off.
