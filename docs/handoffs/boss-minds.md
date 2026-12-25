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

`QUEST_HEAT=3` measures with a heat of .03 in place of those in `FoeMind`.

Azhar, Varkun, Auren and Caelan choose more sharply (`Sharp` in their `MindPlan`). Their heat is .02, not .07, and a lesson counts only as far as it differs from the other lessons about the same question. In the old way, a skilled player made every answer that the boss tried look bad, and the boss ran from its best answers to those it had never tried. Each allowed answer still comes at least 4 times in 100 (`Least`). Without that, Caelan stopped after a miss in only 1 of 100 cases, and it costs about half of the gain.

What it does, on the same 2,000 new skilled and 1,666 ordinary players who keep moving, as wins in 100 in the old way and now, all with trained nets: Azhar 3.4 to 4.4 and 59.6 to 60.0, Varkun 9.6 to 10.4 and 55.5 to 57.1, Auren 4.4 to 4.9 and 51.4 to 52.4, Caelan 5.0 to 5.5 and 58.8 to 60.1. Ylvara hit skilled players a little less often with it, Nerath and Aldren did not change clearly, and Old Hollow hit more without more wins, so those four choose as before.

`QUEST_SHARP=all` or `QUEST_SHARP=none` measures the other way, and `QUEST_LEAST=0` takes the least share away. In `QUEST_PROVE` the boss before always chooses in the old way.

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

Rules: `Sanctuary.cs` in `game/chapters/01/Rules`; the lines are in `LongReach.cs`. He is the first boss, so his net is small. It works only in the second part, while the door is open a crack. He chooses four things: his next turn (never one of the last two), whether the second line of a false reach goes to the feet or a step to the player's usual side, and whether a sweep goes to that side or the other one. A hit scores +1, a miss 0.

The fourth is the covering hand. When one hand is stuck and the traveller comes to strike it, a hand leaves the door and wipes the floor around both, 50 pixels to each side. The net chooses when, and from where: as soon as the traveller is near, at their first blow and from their usual side, or at that blow and toward their usual side. The floor is marked for the full warning of 1.12 s and does not move. One edge of it is always at most 64 pixels away, with free floor behind it. From a place without such a way out he does not wipe. A miss drives the stuck hand deeper, and it stays open for one more full opening. He never covers two openings that follow each other. If nobody comes to strike, the choice scores 0. An earlier version fell on one spot. Skilled players left it 98 times in 100, so the choice was worth nothing.

He sees eight things about the room and one habit: the side the player steps to. `Knows` in his `MindPlan` hides all other habits, and any boss can use it. He notes that side from the first part on. In the first part and while he holds the door he uses no net.

His `Suite` in `checks/AldrenChecks.cs` has its own fairness checks. They fail when the warning is short, the shadow moves, the hand comes for someone far away or before the blow, it comes twice in a row or in part 1, it hurts outside its shadow or not at all, nobody can leave in time, or no opening follows.

`QUEST_ONLY=aldren-wins dotnet run -c Release --project checks` counts how many real fights he wins against ordinary and skilled players.

A cut name works on all his hands at once. If the plain reach is cut in the first part, he pulls down a pillar early.

## Old Hollow

Rules: `HollowTrial.cs` and `WoodenCopy.cs` in `game/chapters/02/Rules`. He chooses seven things: his next turn, where each loop comes up, where the branch sweeps, where the splinters fall, which side the copy aims at, whether he draws his thread, and how the thread lies. A hit scores +1, a miss 0. Splinters turned with a shield score -2.

The splinters: each chosen one falls a step to the west, a step to the east, or on the way to the open trunk (behind the traveller, if they are already at the trunk). The first answer used to be the feet. A raised shield turned nearly all of those, so every trained net gave that answer up, and then nobody who stood at the trunk was ever in danger. Now that is a rule: whoever stands still while the first splinters fall gets the second ones at the feet, with the full warning. A shield still turns them. The rule teaches the net nothing.

The thread: when every loop of a run has missed, he may pull it tight. The root then comes up along a line from the hole of the last loop, under the player who stepped away from it, to the wall, and along a second line that crosses the first one under the feet: a cross-stitch. The four corners between the lines are safe. The cross follows the player at first and stands still for the last .6 s. The warning is as long as for a loop. The cross always covers the feet, but its first line can lie more to one side, so one way out is shorter. Letting it go scores 0. A thread that misses keeps the last stitch open for .7 s longer. There is one thread for each run, and none after a hit. The Cut Name can take it away as "Thread".

`QUEST_BOSS=old-hollow QUEST_CLIMB="random;FILE" QUEST_CENSUS=1 dotnet run -c Release --project checks` plays real fights with one potion. It shows hits a minute and wins against ordinary and against skilled players, apart for those who keep moving and those who stop at some moment, and how often each answer hurts. `FILE@16` always gives answer 16 where it is allowed. It works for every boss.

## Varkun

Rules: `HeartTrial.cs` in `game/chapters/02/Rules`; the ground is in `HeartRing.cs`. He chooses seven things: his next turn, which lane he dives through, how far ahead of the player he aims, which side of the ring closes, how long he waits in the dark, and which corner his head comes from. A hit scores +1, a miss 0.

After a dive, a squeeze or a breath in that missed, he answers a seventh question: lie open at once, or first follow the warm steps (`Again`). Then the player's own footprints burn, and he strikes along them. `WarmSteps.cs` holds the line. Lying open at once scores 0, following scores its own hit. `Lead` says how his jaws end: straight on, or bent to the left or right of the walk.

- The warning is as long as for his other attacks. The ground stands still for the last 0.85 s, and a straight walk of at most 46 pixels leads off it.
- Each of these three attacks ends with an open star. If he follows, that star opens after the steps and not before, so there are as many openings as without the move. A first version followed bites and cold breaths, which gave the player extra openings: he hit more often in a minute, but won no more fights against ordinary players.
- He never follows twice, and never after a hit. Afterwards he lies on the steps with a warm star in his neck for 2 s (1.8 s late in the story).
- The question comes only when ten steps of 6 pixels are on the floor. Whoever walks back on their own steps makes the way shorter.
- `QUEST_LOOK="outdir varkun PART RATE"` draws it.

## Nerath

Rules: `DeepTrial.cs` in `game/chapters/03/Rules`; the ground is in `DeepArms.cs`. He chooses seven things: his next turn, how far beside the player he aims, which side the arm comes from, how long the breath is held, how long he waits between turns, and the two questions of the grasp. A hit scores +1, a miss 0. A held breath scores +1 when the player moves before it ends, so the net learns how long this player can stand still. When the player does not move, a long breath costs him: his arms lie open for longer, and the choice scores up to -0.5. So a short breath is best against a patient player.

The grasp: when nobody moved during a held breath, he knows where the player stood. He may press on the chest as before (score 0), or bring all his arms down on that place. The arms close every side but one, with the corners between them, and he chooses which side stays free. In the third part two arms are left, so they close only one side. The marked ground never follows the player, and the warning is 1.45 s (1.25 s late in the story). Then the arms go back to the chest, and he lies open there as after every breath, for as long as always. A hit scores +1, a miss 0. There is no grasp after a breath that the player broke.

In the suite below the grasp is a follow-up, but it comes after a held breath that nobody broke, not after a miss. There the breath lands when he begins to count. `NerathChecks.Grasp` checks that a player who was hit in the breath gets no grasp, and that one side always leads out.

## Azhar

Rules: `TombTrial.cs` in `game/chapters/03/Rules`; the doors and the stones are in `TombDoors.cs`. He chooses six things: his next turn, which door he uses (the nearest to the player, another close one or a far one), how far beside the player he aims, whether his arm goes in near the player or farther off, how long he waits, and how long a blow hangs over marked ground before it falls. That last one can learn who steps back too soon. A hit scores +1, a miss 0. Reading a name scores +1 if the dead one who comes out hits the player before it lies down. When he knows how the player drinks, he does not wait after a drink. The warnings stay as long.

## Ylvara

Rules: `LakeTrial.cs` in `game/chapters/03/Rules`; the ground is in `LakeIce.cs`. She chooses seven things: her next turn, where she aims (at the feet, a step to one side, or a step ahead), how soon the next blow begins, where on the lake she stands (near the player or far away), how long she waits, and how long a blow hangs over ground that is already marked. A hit scores +1, a miss 0. She learns which way a player leaves when the ice shows a strike, and where they look for shelter from the wind. There is always time to reach one shelter.

Her follow-up is the seventh choice. When the last hand of a turn has missed, it rests, or it slides on under the ice: straight through the traveller, or in a curl that crosses their way. Whoever runs on is caught by the first, and whoever turns aside by the second. The reflection goes first and marks the ground, with a warning as long as that of a reach. One hand slides once, and then she lies open. Broken ice stops the slide, so it is rare in the second part. A slide that hits scores +1, a miss and a rest score 0.

`QUEST_CLIMB=pull` forces each of her answers in turn, and `QUEST_CLIMB=where` shows how long each turn lasts and how often it hits (`checks/YlvaraClimb.cs`). Before the slide no forced answer changed how often she won. The net learned to hit more often in each turn, but it chose slower turns, and the two gains cancelled out.

## Sir Caelan

Rules: `DinnerTrial.cs` in `game/chapters/04/Rules`; the tables, plates and candles are in `SetTables.cs`. He chooses seven things: his next turn, where he aims (at the feet, or a step to one side), which candle he puts out (the nearest, the second or the farthest), on which side he waits in the dark, how long he waits, how long a blow hangs over ground that is already marked, and what he does when the last blow of an attack misses: he stops, or he turns on his heel with a near cut or a far cut. The near cut is for a player who stays close: the way out is behind his back or away from him. The far cut is for a player who backs off: the way out is toward him. After a turn he is always open, also in the second part. While he turns, the player can walk through him. Without that, a player who stood right against him was trapped. A hit scores +1, a miss 0. In the third part he stops fighting like the player, so he uses no net and learns nothing there: two hard swings take turns. A blade that goes through a plate always brings him. That is a rule, not a choice of the net, and it teaches him nothing.

## Auren

Rules: `MemoryTrial.cs` in `game/chapters/05/Rules`; the pictures and the blows are in `MemoryRoom.cs`. He chooses seven things: his next turn, where he aims (at the feet, or a step to one side), where the chairs fall (round the player, between the two of them, or where the player is going), which younger king strikes first, how long he waits, how long a blow hangs over ground that is already marked, and whether he takes a missed light back. His next turn scores +1 for each blow of it that hits, and loses up to .15 for the wounds he takes until the turn is over: .15 for a full opening of six. At .3 he is as strong, but he hardly ever chooses the great blow. At 0 he gives his life away. All other choices score +1 for a hit and 0 for a miss. Two of his twelve inputs say whether the player is nearly beaten, and which way that player ran the last times. The younger kings always strike one after the other, at least a second apart. That is a rule, not a choice of the net.

When the last hand of light of an attack misses, he lets it go, or he pays with the moment itself. Then the light swings from its old line to the side where the player went. It swings once, or there and back over the other side. Each stroke has a warning of 1.5 s, the two fall a second apart, and the ground of the way back never moves. The way out is over the old line. Then he has forgotten what he was doing, and he is open for 3 s, for half the wounds of his other openings. Letting go scores 0. A swing scores +1 if one of its strokes hits. Letting go more often does not make him stronger. `QUEST_LOOK="outdir auren 1 2 30"` films it.

In his second part, after two attacks without an opening the third is always a turn of the room. That is a rule. The net may turn it earlier, but it does so in only about 1 % of its free choices, because the turn gives an opening and hardly ever hits. So a count of free choices makes the turn look rare. It is more than a quarter of his attacks there.

A great blow or a turn of the room costs a picture. When both pictures of a move have burned, he looks at an empty frame and does nothing. He pays for one last blow with the picture of his mother.

## The practice players have the hearts of the game

A practice opponent stands at the door with the hearts that its victories give (`BossFair.Fill`), and its potion heals as much as the real one (`Visit.PotionHearts`). `BrainChecks.SameAsTheGame` compares both with the practice room of the game, for every boss, early and late. Until this was fixed everyone had 4 hearts at most bosses, while the blows already cost what they cost late in the story, and one potion filled all of them. So late bosses won too often. Do not compare a number from before that with one from after it.

## Check a boss

`checks/BossFair.cs` asks the same questions of every boss that can be read through `IBossFight`: does each blow land only on marked ground, was the mark there for the whole warning, can a careful traveller win with every weapon, and does a careless one get hurt? A new boss needs one line with its door and the names of its attacks. `QUEST_ONLY=varkun dotnet run -c Release --project checks` runs one boss. `QUEST_WHY=1` prints every hit.

## Follow-ups and their suite

A boss may answer a miss with one follow-up. Azhar was the first: after a cut through two doors misses, the blade may come once more from another door, on the side where the traveller went. The net picks "stop" or "go on" after the miss. After the second blow his arm sticks for as long as the traveller needs to walk there, and 1.1 seconds more (`StrikeSeconds`). Without that, about one opening in three was too far away to use, and some fights took four minutes.

[BossSuite.cs](../../checks/BossSuite.cs) asks the same questions of every boss that has one. To add a boss:

1. Put the new question at the end of its `MindPlan`, so that older saves keep their lessons (`Grudge.Grow`).
2. Before you change anything, copy the last level of its best net to `checks/before/<boss>.json`. That is "the boss before".
3. Make a static field `Suite` of type `BossSuite` in the boss's own checks. The suite finds it by that name. It needs the boss's `BossFair`, a function that reads the running combination, and the outputs for "go on" and "stop". `AzharChecks.Suite` is the example.
   If one blow of the traveller ends the opening, also give `Life`. Varkun is the example. If the boss opens far from the traveller, give `Walk`: the seconds that must be left after the walk to it. Azhar is the example.
4. Break each rule once on purpose and see that the suite fails: a third blow, a short warning, ground that moves late, a follow-up after a hit, no opening.

A move that does not follow a miss brings its own fairness checks (`Fairly`) for the same things: the full warning, still ground, an end and an opening. A boss whose net has no "stop" answer brings a `Switch` that turns the new move off for "the boss before". Aldren is the example. No other boss may use them.

| Command | What it asks | Time |
| --- | --- | --- |
| `QUEST_ONLY=suites dotnet run -c Release --project checks` | Is it fair? A full warning, still ground, only after a miss, never a third blow, then an opening. A careful traveller answers each stubborn choice. Nobody gets stuck on an obstacle. It is part of the rule checks | seconds |
| `QUEST_PROVE=azhar dotnet run -c Release --project checks` | Is it good? On 2,000 skilled and 2,000 ordinary simulated players, with one potion: the net hits players who keep moving more often than random choices and the boss before, uses every answer where it is allowed, and no forced answer wins by itself | minutes |

One simulated player in six stops at some moment and stands still for a while (`BossSpar.Stops`). A boss beats most of those, so they give most of its wins. That is why the score of `QUEST_PROVE` counts players who keep moving: a net must hit skilled ones more often than random choices and than the boss before, and may not win fewer of their fights. It counts hits a minute and also hits in a whole fight, and both must go up. A move that gives the traveller one more opening makes the fight shorter, and then the hits a minute rise without one more hit.

Ordinary players who keep moving have another rule. Against them the net must still beat random choices in both kinds of hits, but compared with the boss before it only may not get weaker, and its wins decide that: they may not drop by more than two standard errors, and never by more than 2 points in 100. If the boss before wins under 10 or over 90 of 100 fights, wins hardly move, so hits in a whole fight may not drop by more than two standard errors either. Both hit counts are always printed. Until 2026-12-24 it had to hit them more often a minute too. That asked for the wrong thing, because the goal is a boss that is harder for skilled players and not much harder for ordinary ones. Azhar failed the old rule, and the new one holds for every boss. Hits in a whole fight counted there too until later that day. That changed because of Varkun: on five training seeds he won 1 to 2 points more of the ordinary fights, but about 6 seconds sooner, and so with 0.1 fewer hits in a whole fight. A boss who wins more is not weaker. The change came after his result was known, with simulated players who still had the wrong hearts, and before any proof with the right ones. An opening too many cannot hide behind it, because the traveller then wins sooner and the boss loses wins. The rule for skilled players did not change.

If a boss wins over 10 points more of the ordinary fights than before, `QUEST_PROVE` prints a warning and Owen judges.

Players who stop have a line of their own, and nothing passes or fails because of them. The best players may never stop, and then that line says "nobody".

The line about forced answers counts all players, also those who stop, on a quarter of `QUEST_PEOPLE`. Do not compare it with the lines above it. The line after it compares each fixed answer with the net on the same players who keep moving. It names those that beat the net by more than three standard errors: a question that the net answers badly. Nothing fails because of it. Do not fix the answer by hand, because a boss who always does the same is easy to read. Look for the cause.

`QUEST_PEOPLE` changes the number of players. `QUEST_FORCED=no` leaves out the forced answers. `QUEST_MODELS=a.json:b.json` measures the nets of several training seeds, and each one must pass. The players of `QUEST_PROVE` start at 1,100 million. Never train, search or tune with them.

Caelan has two follow-ups, so he has two suites. `CaelanChecks.Suite` is the near cut and runs with the others. `CaelanChecks.Far` is the far cut and runs with his own checks. An opening may be shorter for two reasons only: the player has already taken all the life that one opening gives, or has broken a plate, which always brings him.

`QUEST_CLIMB=1000 dotnet run -c Release --project checks` compares Caelan without the turn, with his own choice, and with only near or only far cuts. `QUEST_NET` names round files of the medium dense net.
