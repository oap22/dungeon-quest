# How to verify work

A change is verified when the right checks ran on the final commit and you wrote down the results. Automated checks prove that the rules work. They do not prove that a fight is fair, that art looks right or that the game is fun. Only a person can say that.

## Which checks to run

| The change touches | Run |
| --- | --- |
| Docs only | Check each link, path and command you wrote, then 6 |
| Rules (`Rules` folders, `checks`) | 1, 2, 3, 6 |
| Drawing, sound or menus | 1, 2, 3, 4, 6. Owen sees screenshots |
| Fights | 1, 2, 3, 4, 6. Owen plays it |
| Enemy models | 1, 2, 3, 5, 6. Owen plays it |
| Chapters, shared code in `game/core`, or `tools/package.py` | Also the package checks in 2 |

If a check fails, fix the cause. Never remove a check, loosen a limit or skip a test to make it pass. If a limit is wrong, say why in the pull request.

## Set up

The checks need Godot 4.5.1 with .NET, the .NET 8 SDK, zsh and Python 3. Git ignores the `runtime` folder that holds the first two.

**Mac:** put the Godot .NET app at `runtime/Godot_mono.app` and the .NET SDK at `runtime/sdk`.

**Linux or cloud:** the scripts look for the Mac paths, so point those paths at the Linux tools. Install zsh with `apt-get update && apt-get install -y zsh`. Then run this from the repo root:

```sh
T="$HOME/quest-tools"; mkdir -p "$T/sdk"
curl -sSfL -o "$T/godot.zip" https://github.com/godotengine/godot/releases/download/4.5.1-stable/Godot_v4.5.1-stable_mono_linux_x86_64.zip
unzip -q "$T/godot.zip" -d "$T"
curl -sSfL https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.419/dotnet-sdk-8.0.419-linux-x64.tar.gz | tar xz -C "$T/sdk"
G="$T/Godot_v4.5.1-stable_mono_linux_x86_64"; A=runtime/Godot_mono.app/Contents
mkdir -p "$A/MacOS" "$A/Resources"
ln -sfn "$T/sdk" runtime/sdk
ln -sfn "$G/GodotSharp" "$A/Resources/GodotSharp"
printf '#!/bin/sh\nexec "%s" "$@"\n' "$G/Godot_v4.5.1-stable_mono_linux.x86_64" > "$A/MacOS/Godot"
chmod +x "$A/MacOS/Godot"
```

Run every command below from the repo root, after `source env.sh`. The times are from a cloud machine.

## 1. Build

```sh
dotnet build game
```

Pass: `Build succeeded` with 0 errors. Explain any new warning. About 10 seconds.

## 2. Rule checks

```sh
dotnet run --project checks
```

Pass: `PASS` lines, no exception and exit code 0. About 40 seconds, or 25 with `-c Release`. Add a check for each new rule, and one that would have caught each bug you fix.

To see how often each foe gets stuck behind something solid, run `QUEST_PATHS=1 dotnet run -c Release --project checks`. Add `QUEST_ONLY=grove/4` to see where. New movement code asks `Visit.Chase`, `Visit.RoadSteer` or `Bout.Route` for the way, and `Visit.Room` for the free ground in one direction.

Package checks:

```sh
python3 tools/package.py --check
python3 -m unittest discover tools
```

Pass: each chapter cutoff from 1 to the last says `PASS`, and the unit test says `OK`. About 25 seconds.

## 3. The whole story

```sh
tools/prove.sh shots/proof
QUEST_TITLE_TEST=yes ./Play.command --headless --quit-after 3
QUEST_TRIAL_TEST="winter starfall" ./Play.command --headless --quit-after 3
```

The first command plays the story from the arrival to the end, in all six orders of Chapter III. Pass: `36 checks passed` and no `BUILD FAILED` or `STORY FAILED`. If you add or remove a story check, say the new number in the pull request and change it here. Allow a minute. The second checks the title and the save slots, and prints one `PASS` line. The third checks the fights of `TryWeapon.command`, and prints one `PASS` line for each weapon.

Both use temporary saves. Never test on Owen's saves.

## Speed

When a change is only for speed, or when drawing could get slower, time every place before and after it, with the same save. Use your own test save, not one of Owen's:

```sh
tools/bench.sh SAVE.json 60
```

Each line has the times of one place and a fingerprint of all its frames. Pass: a speed change gives the same fingerprints as before. Run it twice, because other programs on the computer change the times.

## 4. Look at it

Check 3 writes saves that you can use to draw any place in the game:

```sh
tools/look.sh shots/proof/chapter-two.json shots/look crossroads
```

The place names are at the top of [Looks.cs](game/core/Looks.cs). Use `arms` as the place to draw every weapon.

- Open the pictures and look at them. A file that exists is not a check.
- Show Owen the game at its real size, with before and after for a change to something old. Show motion as a short film or a row of frames.
- Check that attack warnings and the player stay easy to see.
- Give Owen the pictures in the project, not in the repo. `shots` stays out of Git.

## 5. Enemy models

- The rule checks pass with the trained weights and with the same limits as before.
- Compare the new net with the old one, and learning on with learning off, against the same new simulated players. Use players that were not in training.
- Give the size of the gain and its error. If the gain is smaller than the gap between two runs with different seeds, call it no gain.
- Check that each attack still has its full warning and that the cap for each section holds.
- Write down the commit, the seed and the settings, so that someone can repeat the run.
- Tell Owen in plain words what the net sees and what it is rewarded for, if either one changed.

## 6. Look for private data

The repo is public. Commit your work, then run this before each push:

```sh
git fetch origin main
git diff origin/main...HEAD | command grep -nEi '^\+.*(/Users/[a-z]|/home/[a-z]|BEGIN [A-Z ]*PRIVATE KEY|gh[pousr]_[a-z0-9]{20}|github_pat_|sk-[a-z0-9-]{20}|AKIA[0-9A-Z]{16}|(password|secret|token|api_?key) *[=:]|[a-z0-9._-]+@[a-z0-9-]+\.[a-z]|192\.168\.|\b10\.[0-9]+\.[0-9]+\.[0-9]+)'
git diff --stat origin/main...HEAD
```

Pass: the scan prints nothing, or you read each line it prints and it is harmless. An error is not a pass. `command grep` skips shell functions that replace `grep` in some cloud sessions. This scan's own line will match when this file changes. Read the file list too. No saves, recordings, logs or stray pictures should be in it.

The scan can miss things. Read your own diff for machine names, private links and story twists.

## 7. Playtest

Owen does this one. Make it easy:

- Give one command that starts at the part to test, with its own saves.
- For a foe or a net, that command is `./Practice.command`. Say what to pick in its menu.
- Say what changed and ask one to three things to watch for, such as "could you see the slam coming?"
- Write "not played by a person" in the pull request until Owen has played it. Scripted key presses are not a playtest.
- If the fight, the net or its numbers change after the playtest, ask Owen to play it again.

## Report the result

Write this in the pull request:

```text
Commit checked:
Ran: each command and its result
Not run: each check that fits the change but did not run, and why
Seen by Owen: screenshots, or not needed
Played by Owen: yes, not yet, or not needed
```

If a check failed, say so and show the output. Results from an older commit do not count after the code changes.

## For the reviewer

1. Read the whole diff and compare it with what Owen approved.
2. Run the checks again yourself on the head commit. Do not rely on the author's results.
3. Look for bugs that the checks cannot see, such as a warning that never draws.
4. Run the private data scan.
5. Use the merge table in [AGENTS.md](AGENTS.md#merging). If anything is missing, say what it is and do not merge.
