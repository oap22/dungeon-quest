# The player agent: its training ground

An agent can learn to play the traveller against the bosses. This page says what the agent sees, presses and is paid for, and how to train it.

This agent fights all 28 bosses of the practice room, guardians and champions, campaign bosses included, because Owen asked for all the bosses. So it is a different agent from the older research idea in [AGENTS.md](../../AGENTS.md#code), which must not train on campaign content. No boss here can serve as an unseen test for this agent. New arena bosses could.

## Run it

```bash
dotnet build checks -c Release
pip install numpy pythonnet
python tools/hero_env.py
```

The last line prints how often the script and random presses beat each boss, and how many decisions a second this computer makes. `DOTNET_ROOT` must point to the .NET SDK, as `env.sh` does.

| File | What it holds |
| --- | --- |
| [checks/HeroEnv.cs](../../checks/HeroEnv.cs) | The buttons, the view, one fight, and many fights at once |
| [tools/hero_env.py](../../tools/hero_env.py) | The same for Python, with NumPy arrays that share the memory of the game |
| [tools/train_hero.py](../../tools/train_hero.py) | The trainer |
| [tools/test_train_hero.py](../../tools/test_train_hero.py) | Checks of its arithmetic, against numbers worked out by hand and against the plain way to play a stretch |
| [checks/HeroChecks.cs](../../checks/HeroChecks.cs) | The checks. `QUEST_ONLY=hero dotnet run -c Release --project checks` |

Every fight runs in the C# rules, through `PracticeRoom.Start`. There is no second copy of a rule. The nets of the bosses run as in the game.

## What it presses

One decision holds for 4 frames, so there are 15 a second. It has two parts:

- a move: stand, or one of eight directions
- a deed: none, attack, guard, special, heal, use

A press counts on the first frame. Guard and special stay down for all four. `allowed` marks the presses that do something now. Lock-on is on, as in the game. Words in a fight go on by themselves.

## What it sees

702 numbers, all relative to the feet. `env.names` names each one. There are facts about the traveller, the boss bar, the target, a shot, the eight nearest visible foes, and two maps of 17 by 17 cells: how soon a blow lands on each cell, and where nobody can walk.

It never sees the nets, their guesses, the habit profile, the lessons, the dice or the number of deaths. A check changes the habits, the lessons and the deaths and asks for the same view.

Two things are easier for it than for a person. It has no reaction time, and it reads marked ground without a mistake. The time to a blow comes in eight steps, as a shape that fills. Add a delay before you call it a fair match for a person.

## What it is paid

- a win is 1, a fall is -1
- on the way, half of the change in (its share of hearts - the boss's share of life)

The second part comes to nothing over a whole fight, so it changes how fast the agent learns and not what the best play is. That holds only if `discount` is the same as the learner's. When the time runs out, `late` is set. That fight is not over: the learner must add its own estimate of `env.last`.

## Train it

Real training runs on Owen's training machine. It needs PyTorch, NumPy, pythonnet and the .NET 8 SDK. [tools/train_queue.py](../../tools/train_queue.py) can hold the run.

```bash
dotnet build checks -c Release
python tools/train_hero.py train first
python tools/train_hero.py train first --resume
python tools/train_hero.py measure first
```

The first command trains one net on all bosses. The second goes on after a stop. The third plays the best net in 200 new fights against each boss. Everything goes to `.local/hero/first`, which Git ignores. `python tools/train_hero.py --help` lists the settings.

- The method is PPO. One net plays all bosses, and it is not told which boss it fights. A second net, the judge, only helps in training and does know.
- Each boss gets the same number of decisions, however long its fights are.
- At first the net also copies the script (`--teach`). That fades to nothing over the first 10 million decisions, so the net can become better than the script. `--teach 0` learns alone.
- Three groups of fights never mix: those to learn from, those that pick `best.pt`, and those of `measure`.
- `log.csv` counts every fight that ended in training, so short fights count more often there. Trust `bosses.csv` and `measure`.
- Watch `judge_knows`: it should climb towards 1. `spread` should fall slowly. If it drops to nearly 0 early, raise `--spread`.
- Train at least three seeds before you call one setting better than another.

## Speed

These always count, and change no number that is learned:

- `hero_env.py` lets .NET compile busy code a second time, with what it saw at the first try (`DOTNET_TieredCompilation=1`). This gives nearly all of the gain in a stretch. Set the variable to 0 to turn it off.
- `hero_env.py` also lets it do so at once (`DOTNET_TC_CallCountingDelayMs=0`). Without it the first 130,000 decisions or so run in slow code.
- `HeroEnv(..., once=True)` lets a fight that ended rest. Every measurement uses it.
- The judge looks at a whole stretch at once, and rewards travel to the card in one piece. Only the view and the presses travel at each decision.
- Without a card, the trainer keeps its memory from one batch to the next (`keep_memory`, only on Linux). With the usual batch of 8,192, learning on two threads went from about 357 to 298 us of CPU time for each decision. With batches of 2,048 the gain was 4 to 12% in three pairs of runs. It takes up to 110 MB more memory.
- The thread sleeps while it waits for the card, and so do the helpers of PyTorch. The script thinks while the card answers.

CPU time on a busy cloud machine with 4 x64 cores, old and new in turn, all bosses but Mudbell:

| | Before | Now |
| --- | --- | --- |
| A stretch without the net, for each decision | 62 to 68 us | 42 to 48 us |
| The same with the script | 61 to 73 us | 38 to 44 us |
| A measurement without the net, 8 fights for each boss | 9.7 to 10.5 s | 4.1 to 4.6 s |

These are off, because the same seed then learns another net. None has been measured on a graphics card, and nobody has compared how well they learn:

| Option | What it does |
| --- | --- |
| `--ahead` | Fights the next stretch while the net learns. The net that fights is one round older, and the chances of its presses are kept, as PPO needs. It holds two stretches on the card. |
| `--halves` | One half of the fights goes on while the card answers the other. |
| `--fused` | The fused form of Adam |
| `--short-floats` | Learns with 16-bit numbers where PyTorch thinks it safe |
| `--compile` | Lets PyTorch compile the net for learning. The first rounds are slow. |
| `--pin` | The card reads the memory of the game itself. It changes no number. It says so if the machine cannot do it. |

With a pretended card that takes 15 ms for an answer to 512 fights and 40 ms for a batch, one decision took 178 to 229 us on the clock, 149 with `--halves`, 98 to 102 with `--ahead` and 91 to 97 with both. Real times depend on the card. Try `--ahead` first.

Learning itself can not become much faster on the processor with the same sums. Measured on one x64 core with batches of 2,048:

| Learning, CPU time for each decision | |
| --- | --- |
| All of it | about 270 us |
| Only its matrix products and filters, in PyTorch's own form | about 175 us |
| The same with the slowest filter step written as matrix products | about 125 us |
| Its 5.25 million multiply-adds at the best speed of this core | about 75 us |

So the same net for the same seed can be learned 2 times faster at most, and 3.5 times is the end for 32-bit numbers on this processor. A version by hand of the two filters gave the same bits and took 14% less time. It is not in the trainer: it needs 45 lines, and real training runs on the card. The order of the sums also depends on the number of threads, so another `--cores` learns another net on the processor.

On the card, compare the time of a round of learning with and without `--fused`, `--short-floats` and `--compile`, each alone, and look at how busy the card is.

The maps stay 32-bit numbers. Copying a view costs far less than its fight, and packing it into bytes would cost the cores more than it saves.

## Results

Eight fights for each boss, blank nets, sword:

- The script beats all 28 with the agent's buttons. It reads exact warnings, so use it as a teacher and not as a fair rival.
- Random presses beat no guardian, except Aldren now and then. They beat some champions nearly every time: Stonebound, Winter Knight, Sentinel and Twins. A win there says little.
- A small throwaway PPO on one boss learned Aldren in 80 seconds on a small cloud machine: from 6.5% to 99% of 200 new fights. In the same time it learned Rosethorn from 0% to 55.5%. That tests the environment. It is not a trained model.
- The trainer, 516,096 decisions on all bosses, fights of at most 100 seconds, 16 fights for each boss: 60.7% wins with the script as a teacher and 46.0% without. That is one seed each, so take it as a hint. Without a graphics card it makes about 3,000 decisions a second on 2 cores. Nerath, Azhar, Ylvara, Caelan, Auren and the thing below were still at 0. The taught net also won nothing against Astraea and Castellan, where it ran out of time, and the other one won some of those.
- About 46,000 decisions a second on 4 cores with all bosses. The two maps take most of that time.

## Not done

- a long training run
- any measurement of the trainer on a graphics card
- a reaction delay
- fights against trained boss nets. No standard nets are in the repo, so the bosses use blank ones
- the agent inside the Godot game
