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
| [tools/test_train_hero.py](../../tools/test_train_hero.py) | Checks of its arithmetic, against numbers worked out by hand |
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

## Results

Eight fights for each boss, blank nets, sword:

- The script beats all 28 with the agent's buttons. It reads exact warnings, so use it as a teacher and not as a fair rival.
- Random presses beat no guardian, except Aldren now and then. They beat some champions nearly every time: Stonebound, Winter Knight, Sentinel and Twins. A win there says little.
- A small throwaway PPO on one boss learned Aldren in 80 seconds on a small cloud machine: from 6.5% to 99% of 200 new fights. In the same time it learned Rosethorn from 0% to 55.5%. That tests the environment. It is not a trained model.
- The trainer, 516,096 decisions on all bosses, fights of at most 100 seconds, 16 fights for each boss: 60.7% wins with the script as a teacher and 46.0% without. That is one seed each, so take it as a hint. Without a graphics card it makes about 3,000 decisions a second on 2 cores. Nerath, Azhar, Ylvara, Caelan, Auren and the thing below were still at 0. The taught net also won nothing against Astraea and Castellan, where it ran out of time, and the other one won some of those.
- About 46,000 decisions a second on 4 cores with all bosses. The two maps take most of that time.

## Not done

- a long training run
- a reaction delay
- fights against trained boss nets. No standard nets are in the repo, so the bosses use blank ones
- the agent inside the Godot game
