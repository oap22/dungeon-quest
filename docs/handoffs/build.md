# Dungeon Quest · Build handoff

For the traveller, see the [world framing and scale notes](../specs/art-direction.md#world-framing-and-motion-review) and the [Godot motion study](../art/traveller/jog/README.md). Use the same world scale across rooms. Keep facing, stride phase and the foot pivot continuous during movement changes. Feed the presentation with actual simulation travel and stop at collisions. The camera test script has no gameplay authority.

## Handoff 2026-12-20 19:14 CST

Requested outcome:

Deliver the first playable Training Grounds courtyard on Mac. Owen wants to test the interactions himself. Use the campaign mechanics here so the prototype survives into production.

Workspace, branch, commit, and owned files:

Dungeon Quest, initial base `3d6c75d` on main. The docs were prepared in the existing design checkout and delivered as local files. Verify the current checkout contains the specs before opening a detached worktree. Follow [AGENTS.md](../../AGENTS.md). Own the game, simulation, tests, training adapter and launch documentation. Agree with the art agent on scale, feet pivot, eight-direction pose names and occlusion. Keep engine import and scene wiring on the engineering side. Use original placeholders to avoid waiting on the style review.

Completed acceptance criteria and evidence paths:

[Decisions Q1–45 and follow-ups](../specs/2026-12-20-dungeon-quest.md) capture the product decisions. [Playground and acceptance tests](../specs/playground.md) define the first playable loop. In the design record start with Q2, Q4–8, Q20, Q41–45 and decisions 52–53. Read Q9–40 before expanding scope. This is a design handoff. Implementation acceptance is outstanding.

Decisions and reasons:

C# owns the rules, Godot .NET handles input and presentation, Python drives learning. One logical action stream serves Owen, replay and agent. A campaign playtest must never enter training. Defer broad frameworks until a walk to the chest, gate and flag exposes real needs.

Checks run, exact results, and checks not run:

At planning start, `git log -1 --oneline` showed `3d6c75d Initial commit` and `git ls-files` listed only README.md. No build, hardware, art or training checks ran. Recheck HEAD, status and worktree ownership on pickup.

Remaining blockers and unresolved claims:

Runtime versions, Python transport and replay persistence are open. Physical Xbox input, target performance, rendering, Python parity and recording remain unverified. There is no executable or test command at the baseline.

Next concrete action:

Prove the smallest end-to-end movement loop. Check local .NET and Godot .NET compatibility, then show a tap turning and a hold walking through the same C# rules under keyboard, controller and scripted input. Extend that trace to the full courtyard. Return exact run commands, tested versions, a capture, automated evidence and a short controller checklist for Owen.

Use engineering-principles and implement. Keep technical choices proportional to this milestone.

Authorization boundaries still in effect:

Owen requested “all of those handoffs and specs should be created in the repo” and chose “Use detached worktrees by default, with no new branches”. This handoff records design intent. Begin production when assigned. No permission to publish, merge, delete or schedule is implied.

Retrospective path and issue URL:

None, no design failure. The existing planning checkout remained on its original branch after Git denied detachment.

The next agent should verify the live artifact and current ownership before continuing.
