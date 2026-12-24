# Boss minds

Every boss that learns uses the same parts. A new boss needs a rules file, a plan and a line in the school.

| Part | File | What it does |
| --- | --- | --- |
| `MindPlan` | `game/core/Rules/FoeMind.cs` | Names the boss, its model folder, its own inputs and its choices |
| `FoeMind` | `game/core/Rules/FoeMind.cs` | Makes a choice, scores it, and keeps the lessons in the save |
| `Habit`, `Grudge` | `game/core/Rules/Mind.cs` | What all foes know about the player, and the counted surprises of one foe |
| `Brain` | `game/core/Rules/Brain.cs` | The net. Models are JSON files in `game/models/<boss>/` |
| `IBossFight`, `Threat`, `Footwork` | `game/core/Rules/BossFight.cs` | Shows the exact ground of each warning, so that simulated players can read any boss |
| `BossSpar`, `BossSchool` | `checks/` | Practice opponents and the trainer |

## Train

```sh
tools/train_boss.sh old-hollow          # writes game/models/old-hollow/standard.json
tools/train_boss.sh old-hollow bigger   # writes another model beside it
```

The story uses `standard.json`. Without it the boss has a blank net: all its choices look equal, and only its lessons about the player change them.

`QUEST_ROUNDS`, `QUEST_PEOPLE`, `QUEST_PASSES`, `QUEST_HIDDEN`, `QUEST_KEEP` and `QUEST_SEED` change the size of a run. `QUEST_BOSS=old-hollow QUEST_CENSUS=1 QUEST_ARENA=300 dotnet run -c Release --project checks` shows how often each choice is made and how much it hurts.

## Rules

- A choice may change where, which or in what order. It may never shorten a warning or make two hits that cannot both be avoided.
- Marked ground may follow the player at first. It stands still before the blow, and from then on its edge flashes.
- One chapter allows 120 lessons for each foe, and they move a score by at most .4. A net's own memory stops at the same limit.
- A foe may not learn in the practice room with `Learns` off.

## Old Hollow

Rules: `HollowTrial.cs` and `WoodenCopy.cs` in `game/chapters/02/Rules`. He chooses five things: his next turn, where each loop comes up, where the branch sweeps, where the splinters fall, and which side the copy aims at. A hit scores +1, a miss 0. Splinters turned with a shield score -2.
