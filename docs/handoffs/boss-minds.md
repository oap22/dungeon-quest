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
tools/train_boss.sh aldren
tools/train_boss.sh old-hollow          # writes game/models/old-hollow/standard.json
tools/train_boss.sh old-hollow bigger   # writes another model beside it
tools/train_boss.sh varkun
tools/train_boss.sh nerath
tools/train_boss.sh azhar
tools/train_boss.sh ylvara
tools/train_boss.sh caelan
tools/train_boss.sh auren
```

The story uses `standard.json`. Without it the boss has a blank net: all its choices look equal, and only its lessons about the player change them.

### The nets of the story

`tools/train_story.sh WORKDIR` trains a small net (`dense`, 24 hidden) for each of the eight bosses, three seeds each, against opponents from ordinary to skilled. It then measures them with learning on, as in the game. The best seed goes to `game/models/<boss>/standard.json` only when all of this is true:

- the boss passes all of his rule checks with it: among others, a careful player beats him with every weapon in four minutes, and standing still is not safe
- on opponents that did not pick it, it lands more hits a minute than the blank net, by more than three standard errors
- that gain is also more than the gap between the best and the worst seed

`QUEST_MODELS=FOLDER` writes the winners somewhere else, to look first. Add names to train only some bosses.

These nets do not see the habit profile. Their weights for the habits are 0 (`BossSchool.Blind`), and `BrainChecks` refuses a `standard.json` that breaks this. The lessons still learn the player. The profile was tested with nets that had learned to use it: it helped in the first fight against a boss, and over five fights with learning on it gave nothing.

Before `standard.json` goes into `main`, Owen plays it.

`QUEST_ROUNDS`, `QUEST_PEOPLE`, `QUEST_PASSES`, `QUEST_HIDDEN`, `QUEST_KEEP` and `QUEST_SEED` change the size of a run. `QUEST_BOSS=old-hollow QUEST_CENSUS=1 QUEST_ARENA=300 dotnet run -c Release --project checks` shows how often each choice is made and how much it hurts.

## Compare designs

`tools/train_designs.sh old-hollow WORKDIR` trains 11 models of nine designs, five seeds each, and writes the best run of each to `WORKDIR/models`. Copy the good ones to `game/models/<boss>/`. Each run also writes `loss.csv`: the training error of every step, and after every reading the error on fights the net did not train on. `hits.csv` has the hits a minute after every level, against ordinary and against skilled opponents. `QUEST_SKILL=0-100` trains against opponents from ordinary to skilled, and `QUEST_ROUNDS` and `QUEST_PEOPLE` make the training longer.

| Part | File | What it does |
| --- | --- | --- |
| `Design` | `game/core/Rules/Designs.cs` | The shapes: linear, dense, deep, split, experts, recurrent, attention, ensemble, council |
| `Graph` | `game/core/Rules/Graph.cs` | The arithmetic. Training runs the same code backwards, so play and training cannot drift apart |
| `NetBrain` | `game/core/Rules/NetBrain.cs` | A `Brain` around a design, with its memory of the player |
| `NetSchool` | `checks/NetSchool.cs` | Records practice fights with random choices, trains, and measures each level |

Recurrent, attention and council remember how each attack ended. Recurrent and attention never see the habit profile. The council has a dense net too, and a gate that gives each of its three nets a probability.

`QUEST_HEAT=3` measures with a heat of .03 in place of the .07 in `FoeMind`.

## Many runs at once

`tools/train_queue.py` is one queue for all training on a machine. `serve` starts the runs, `add OWNER NAME --cores 4 -- COMMAND` puts one in the list, and the top of the file explains the rest. Owners take turns.

`tools/gpu_school.py CHECKS.dll BOSS WORKDIR` trains all designs, seeds and learning rates together on a graphics card. It needs Python with PyTorch and CUDA. C# still does every fight, through `checks/FightJobs.cs`, so there is one copy of the rules. Run it with `--test` first: it gives random nets to both sides and compares every answer. The graphics card only does the learning, so it helps most for attention, recurrent, council and ensemble, and when many nets train together. A build with the corrected `Council.Observe` needs `--council-own`.

## Practice opponents

Before a long run, compare random choices, the net without memory, and the net with memory. If memory adds nothing, look at the opponents first. An opponent who always reads the ground before it moves has no personal weakness. Half of the opponents in `BossSpar` therefore have a reflex: a short dash to their usual side, before they look. Then they need a new look. This is a guess about people. Only a playtest can confirm it.

Some opponents must stand still, and some of those must strike back. Without them the nets aimed beside everybody, and standing still became safe. The checks for Mudbell and for the pack in the deepwood found that. For the main bosses, one practice player in six stops at some moment and stands still for 20 seconds to 4 minutes. With `QUEST_SKILL` that becomes rarer: at skill 50 half of them keep moving, and at 100 all of them do. `QUEST_MOVING=1` trains without anybody who stops, whatever the skill. The final table of `tools/train_designs.sh` counts those who keep moving and those who stop apart, because a boss beats those who stop with any net. `BossFair.Level` checks every level of every model against a player who always stands still, and against one who moves for four fights and then stops. It takes the blessings off, because The Hush hides a player who stands still on purpose.

## Regular enemies and hidden bosses

`tools/train_foes.sh WORKDIR` trains one dense net for each regular enemy, five seeds each. `tools/train_foes.sh WORKDIR bosses` does it for the bosses of the hidden dungeons. The best seed is measured on new players, against the same enemy without a net and the same players. It goes to `game/models/<enemy>/dense.json` only if its score is better by more than three standard errors and more than 3 %.

`dense.json` is for the practice room. The story uses the fixed rule until a file is called `standard.json`, and that waits until Owen has played it. `QUEST_NETS=dense dotnet run -c Release --project checks` runs all rule checks with these nets in the place of the fixed rules. The first level of Mudbell, after 20 fights, is left out: standing still was safe from it.

- Score: +1 for a hit, 0 for a miss, -2 for a shot that the player sends back.
- `Wit.Heat` is how often a net takes a choice that looks a little worse. It is .04. At .12 most nets lost to the fixed rule.
- `FoeSparring` and `BoutSpar` in `checks` are the practice players.

## Rules

- A choice may change where, which or in what order. It may never shorten a warning or make two hits that cannot both be avoided.
- Marked ground may follow the player at first. It stands still before the blow, and from then on its edge flashes.
- One chapter allows 120 lessons for each foe, and they move a score by at most .4. A net's own memory stops at the same limit.
- A foe may not learn in the practice room with `Learns` off.

Someone who does not walk at all during an aimed attack gets the next one at their feet. `FoeMind.Choose` does this for each question that is called `Lead`, whose first answer must be the feet. It changes no input, answer or score. After one walk the net chooses again. Without it, a boss with all 120 lessons of a chapter used could aim beside a player who just stands there, for ever.

## Aldren

Rules: `Sanctuary.cs` in `game/chapters/01/Rules`; the lines are in `LongReach.cs`. He is the first boss, so his net is small. It works only in the second part, while the door is open a crack. He chooses three things: his next turn (never one of the last two), whether the second line of a false reach goes to the feet or a step to the player's usual side, and whether a sweep goes to that side or the other one. A hit scores +1, a miss 0.

He sees eight things about the room and one habit: the side the player steps to. `Knows` in his `MindPlan` hides all other habits, and any boss can use it. He notes that side from the first part on. In the first part and while he holds the door he uses no net.

A cut name works on all his hands at once. If the plain reach is cut in the first part, he pulls down a pillar early.

## Old Hollow

Rules: `HollowTrial.cs` and `WoodenCopy.cs` in `game/chapters/02/Rules`. He chooses five things: his next turn, where each loop comes up, where the branch sweeps, where the splinters fall, and which side the copy aims at. A hit scores +1, a miss 0. Splinters turned with a shield score -2.

## Varkun

Rules: `HeartTrial.cs` in `game/chapters/02/Rules`; the ground is in `HeartRing.cs`. He chooses six things: his next turn, which lane he dives through, how far ahead of the player he aims, which side of the ring closes, how long he waits in the dark, and which corner his head comes from. A hit scores +1, a miss 0.

## Nerath

Rules: `DeepTrial.cs` in `game/chapters/03/Rules`; the ground is in `DeepArms.cs`. He chooses five things: his next turn, how far beside the player he aims, which side the arm comes from, how long the breath is held, and how long he waits between turns. A hit scores +1, a miss 0. A held breath scores +1 when the player moves before it ends, so the net learns how long this player can stand still. When the player does not move, a long breath costs him: his arms lie open for longer, and the choice scores up to -0.5. So a short breath is best against a patient player.

## Azhar

Rules: `TombTrial.cs` in `game/chapters/03/Rules`; the doors and the stones are in `TombDoors.cs`. He chooses six things: his next turn, which door he uses (the nearest to the player, another close one or a far one), how far beside the player he aims, whether his arm goes in near the player or farther off, how long he waits, and how long a blow hangs over marked ground before it falls. That last one can learn who steps back too soon. A hit scores +1, a miss 0. Reading a name scores +1 if the dead one who comes out hits the player before it lies down. When he knows how the player drinks, he does not wait after a drink. The warnings stay as long.

## Ylvara

Rules: `LakeTrial.cs` in `game/chapters/03/Rules`; the ground is in `LakeIce.cs`. She chooses six things: her next turn, where she aims (at the feet, a step to one side, or a step ahead), how soon the next blow begins, where on the lake she stands (near the player or far away), how long she waits, and how long a blow hangs over ground that is already marked. A hit scores +1, a miss 0. She learns which way a player leaves when the ice shows a strike, and where they look for shelter from the wind. There is always time to reach one shelter.

## Sir Caelan

Rules: `DinnerTrial.cs` in `game/chapters/04/Rules`; the tables, plates and candles are in `SetTables.cs`. He chooses six things: his next turn, where he aims (at the feet, or a step to one side), which candle he puts out (the nearest, the second or the farthest), on which side he waits in the dark, how long he waits, and how long a blow hangs over ground that is already marked. A hit scores +1, a miss 0. In the third part he stops fighting like the player, so he uses no net and learns nothing there: two hard swings take turns. A blade that goes through a plate always brings him. That is a rule, not a choice of the net, and it teaches him nothing.

## Auren

Rules: `MemoryTrial.cs` in `game/chapters/05/Rules`; the pictures and the blows are in `MemoryRoom.cs`. He chooses six things: his next turn, where he aims (at the feet, or a step to one side), where the chairs fall (round the player, between the two of them, or where the player is going), which younger king strikes first, how long he waits, and how long a blow hangs over ground that is already marked. A hit scores +1, a miss 0. Two of his twelve inputs say whether the player is nearly beaten, and which way that player ran the last times. The younger kings always strike one after the other, at least a second apart. That is a rule, not a choice of the net.

A great blow or a turn of the room costs a picture. When both pictures of a move have burned, he looks at an empty frame and does nothing. He pays for one last blow with the picture of his mother.

## The practice players have the hearts of the game

A practice opponent stands at the door with the hearts that its victories give (`BossFair.Fill`), and its potion heals as much as the real one (`Visit.PotionHearts`). `BrainChecks.SameAsTheGame` compares both with the practice room of the game, for every boss, early and late. Until this was fixed everyone had 4 hearts at most bosses, while the blows already cost what they cost late in the story, and one potion filled all of them. So late bosses won too often. Do not compare a number from before that with one from after it.

## Check a boss

`checks/BossFair.cs` asks the same questions of every boss that can be read through `IBossFight`: does each blow land only on marked ground, was the mark there for the whole warning, can a careful traveller win with every weapon, and does a careless one get hurt? A new boss needs one line with its door and the names of its attacks. `QUEST_ONLY=varkun dotnet run -c Release --project checks` runs one boss. `QUEST_WHY=1` prints every hit.

## When to strike and when to step away

`Poise` (`game/core/Rules/Poise.cs`) is a second small net beside the one that chooses how to strike. It works for every regular enemy with a net except the Rootling, for Mudbell and for the 13 bosses that are a `Bout`. The main bosses choose their pauses with their own `Pause` choice. Without `game/models/<enemy>/timing.json` an enemy strikes as soon as it can and never steps, as before.

- Eight enemies have such a file: the Scarab, the King's Guard, the Archer, the Mad Sailor, the Rat King, the Perfect Knight, and Rosethorn and Khepra, who only wait and strike. All were trained with `QUEST_SKILL=0-100 QUEST_ROUNDS=160` and the score below, for 320,000 fights. The best of five seeds went in: 2, 1, 2, 0, 1, 2, 1 and 1. The other 36 kinds gained less than 1.5 wins in 100 after the same training, so they stay as before. On 2,000 new players each (`QUEST_FIRST=90000000`), wins in 100 without and with the net:

| Enemy | Ordinary players | Skilled players |
| --- | --- | --- |
| Rosethorn | 59.6, 63.6 | 47.6, 56.6 |
| King's Guard | 7.5, 14.5 | 0.5, 8.7 |
| Scarab (three at once) | 9.5, 15.6 | 4.6, 12.4 |
| Mad Sailor | 16.0, 21.2 | 8.5, 11.6 |
| Khepra | 67.7, 68.7 | 51.2, 53.2 |
| Archer | 37.7, 41.9 | 39.2, 40.6 |
| Rat King | 28.9, 31.4 | 3.9, 5.4 |
| Perfect Knight | 9.2, 10.2 | 5.7, 6.3 |

- In the practice room the line "When it strikes" switches the net off, to compare with the old way.
- Choices: strike, wait, step west, step east, step back. It decides ten times a second while it walks freely, never in its own blow or in the rest after it. It holds back a strike for 1.6 seconds at most.
- A step is 32 pixels in .15 seconds, then none for 3 seconds. Only the quick ones can step: Briarwolf, Archer, Mad Sailor, Scarab, Star Eye, Watchman, King's Guard, Rat King, Sir Veyron, Eirik, Lyra and the Perfect Knight. Caelan can't be hurt outside his openings, so he has nothing to step away from.
- It sees the player's swing, charge and special .2 seconds late. The other inputs: the way to the player, whether they come closer, their weapon, guard and hearts, its own life, whether it could strike and how long it has waited, the room on each side, and the habit profile.
- Score: hit +1, its whole life lost -3, player falls +5, step -.05, second -.01. A later event counts half after 10 seconds. `QUEST_REWARD` changes all six numbers. The 10 seconds matter most: with .5 or 3 seconds the Scarab and the King's Guard hardly learn anything. The other numbers can change a lot without a clear difference.
- The practice players have the hearts of the story point where the enemy first stands (3 to 10). Before that fix all had 3 or 4. Do not compare numbers from before and after it.
- `checks/RewardSchool.cs` compares rewards. `QUEST_REWARDS=list.txt` with `QUEST_BOSS` and `QUEST_OUT` trains and judges a boss with each reward in the list, on the same players. For five bosses the best was `blows=1 open=1`: +1 for each blow that lands before the next choice of the same kind, minus up to 1 for a full opening. `QUEST_JUDGE` judges runs of `tools/train_timing.sh`. Judge on players who keep moving (`QUEST_TRAITS` lists the others).

`tools/train_timing.sh WORKDIR [ENEMIES]` trains it with PPO in whole fights. `QUEST_SKILL=0-100` adds skilled players and a second exam against the best ones. `QUEST_ONLY=poise` runs its rule checks.
