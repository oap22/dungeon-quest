# The player agent: its training ground

An agent can learn to play the traveller against the bosses. This page describes the environment: what the agent sees, presses and is paid for. There is no trainer in the repo yet.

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

## Results

Eight fights for each boss, blank nets, sword:

- The script beats all 28 with the agent's buttons. It reads exact warnings, so use it as a teacher and not as a fair rival.
- Random presses beat no guardian, except Aldren now and then. They beat some champions nearly every time: Stonebound, Winter Knight, Sentinel and Twins. A win there says little.
- A small throwaway PPO on one boss learned Aldren in 80 seconds on a small cloud machine: from 6.5% to 99% of 200 new fights. In the same time it learned Rosethorn from 0% to 55.5%. That tests the environment. It is not a trained model.
- About 46,000 decisions a second on 4 cores with all bosses. The two maps take most of that time.

## Not done

- a trainer
- a reaction delay
- fights against trained boss nets. No standard nets are in the repo, so the bosses use blank ones
- the agent inside the Godot game
