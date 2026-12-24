# Dungeon Quest: rules for agents

Read [MISSION.md](MISSION.md) for what we are making and [VERIFY.md](VERIFY.md) for how to prove that work is good. This file says how we work. If an older spec or handoff in `docs` disagrees with this file about pushes, pull requests, merges, worktrees or training, this file wins.

Owen owns the design and does the playtests. Agents build, check, review and merge inside the rules below.

## Order of work

1. **Story.** The story comes first. Areas, bosses, enemies, weapons and items follow from it. When Owen changes the story, bring the designs that depend on it back in line before you build more on them.
2. **Design.** Design each area, boss, enemy and weapon with Owen, one at a time and in depth. Ask one important question at a time and recommend an answer. A draft stays a draft until Owen picks it. Say which parts are Owen's and which are yours.
3. **Build.** Do not change game files for a design before Owen approves it. Settle small, reversible details yourself and list them in the pull request. Test the riskiest part first.
4. **Verify.** Run the checks in [VERIFY.md](VERIFY.md) that fit the change.
5. **Pull request, review, merge.** See below.

Bug fixes, tests and docs that Owen asked for can start at step 3.

## Where work runs

- Work in the cloud when you can. Use Owen's Mac only for things that must run there, such as Owen's playtests and the Mac package.
- Run all real training on Owen's training machine. A short run to test the trainer can run anywhere.

## Branches

- One task, one branch, one owner. Start from the latest `origin/main`. Never commit to `main` directly.
- Run `git status --short --branch` and `git log -1 --oneline` before you start. For parallel work in one clone, use a Git worktree for each task.
- You may push your own work branch without asking. Do not push to a branch that belongs to another task. Do not rewrite history that others use.
- If your work needs commits from a branch that is not merged, say so in the pull request and name what else comes with it.
- Before you change a file that another open pull request also changes, agree on one version with its owner.

## Pull requests

Open a pull request into `main` when the work is finished and checked. Fight, enemy model and new art changes can wait on a pushed branch until Owen has played or seen them. In the pull request, write:

- what changed and why
- where Owen approved the idea. Name the message or card, but do not paste private links
- the checks you ran and their results, and the checks you did not run
- where Owen saw the screenshots or played the change, if the table below asks for it
- small choices you made yourself

Then hand it to the review automation. It also looks for open pull requests on a schedule. The reviewer reads the whole diff, runs the checks, and looks for bugs and private data.

## Merging

The reviewer may merge without asking Owen again when all of these are true:

- Owen approved the idea before it was built, and the work stays inside that idea.
- The review found no open problem and the checks pass.
- The row in this table is done.

| The change touches | Before the merge, Owen |
| --- | --- |
| Artwork or anything else you can see | sees screenshots from the game |
| Fights or enemy models | plays it |
| Something Owen was not asked about | says yes to it |
| These merge rules | says yes to it |
| Anything else that Owen approved as an idea | does nothing more |

Approval of an idea does not replace the screenshots or the playtest. A passing check does not either. The reviewer names Owen's approval when it merges.

## Always ask Owen first

- Deleting anything you did not make, or making a scheduled task.
- Publishing outside this repo, or adding a paid service.
- Anything you cannot undo.

If a permission is denied, stop that action and ask. Do not look for a way around it.

## This repo is public

Never commit keys, tokens, private addresses, machine names, home folder paths, private links, saves, recordings or playtest notes. Keep local files in `.local`, `runtime` and `shots`, which Git ignores. Do not write new story twists or the ending into docs before Owen says they can be public. [VERIFY.md](VERIFY.md#6-look-for-private-data) has a scan to run before each push.

## Code

- Keep game rules in shared C# under `game/core/Rules` and `game/chapters/*/Rules`. They must run without Godot. Godot handles drawing, sound and input.
- `game/core` must compile without any later chapter.
- Enemy nets run inside the C# rules, so the game and its trainer use the same fight. The learning step may run in Python on a graphics card, but every fight runs in C#. Do not make a second copy of the rules for training.
- An enemy net may train in its own fight against simulated players. Do not train on recordings or saves of Owen playing. In the game, enemies may learn from the player on that player's computer.
- The older research idea, an agent that learns to play the whole game, keeps its own rule: campaign content stays out of its training, selection and tuning.
- Every enemy choice needs a fair warning that the player can see and answer.
- When you change what goes into an enemy net or how it is scored, write it down in the pull request and tell Owen.
- Use original art. Keep shapes and attack warnings easy to read in rain and corruption.

## When you finish

Report the branch, the commit, what changed, what you checked, what you did not check, and what waits on Owen. Keep automated results apart from what a person has played.
