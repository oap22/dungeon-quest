# Dungeon Quest

Owen owns design decisions and playtests. Read [the decision record](docs/specs/2026-12-20-dungeon-quest.md) and the relevant [build](docs/handoffs/build.md) or [art](docs/handoffs/art.md) handoff. Treat proposed examples as experiments until Owen chooses them.

## Git workflow

- Branches are allowed. Use a descriptive branch for a feature. Open a pull request when a branch is ready for Owen. Solo work may use the current checkout. For parallel work use a separate Git worktree per task, reusing an assigned one when available. Inspect `git status --short --branch`, `git worktree list` and `git log -1 --oneline` before starting.
- Start from the agreed commit containing the specs. Check `git ls-tree -r --name-only HEAD -- AGENTS.md docs` first. Uncommitted files in another checkout do not follow you. If the baseline is missing, reconcile it with Owen before relying on it.
- From the primary checkout, an example is `git worktree add -b codex/playground ../dungeon-quest-playground HEAD`. Pick a fresh path per assignment. Confirm the intended branch or detached commit. Never switch another agent’s checkout.
- Keep ownership disjoint. Preserve local edits. Report checkout path, base, changed files, checks and commit SHAs. Keep the worktree available until its work is integrated. Get Owen’s explicit yes after describing any deletion or scheduled task. Do not push or publish without authorization.
- After a permission denial stop that action and ask Owen. Run read-only checks separately from writes.
- Claude may merge a pull request without asking again when Owen approved the idea before the work was built and it passes review. Name the message or card with that approval. Any other pull request needs Owen’s yes first, and so does any change to these rules.
- An approved idea does not replace Owen’s look or playtest. Before a merge Owen must see screenshots of any artwork and play any change to fights or enemy models. A scheduled review checks open pull requests every day.

## Development

- Keep gameplay in shared C#, presentation and input in Godot .NET, and training in Python. A Training Grounds mechanic must work in campaign play without a second implementation.
- Ask Owen one consequential design question at a time with a recommendation. Resolve routine details independently. Prove the riskiest interaction early. Report automated evidence separately from hands-on testing.
- Keep campaign footage, maps, data and demonstrations outside model training, selection and tuning. Keep recordings, local saves and private data out of Git.
- Use original assets. Preserve readable silhouettes and collision cues under rain and corruption. Art and gameplay are parallel priorities.
