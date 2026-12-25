# Dungeon Quest

A traveller walks into town in the rain. A stranger in the tavern promises treasure. A shopkeeper offers a rusty sword, a map, and a request to stop a mage. The traveller will see this town again, and each time something will have changed.

Dungeon Quest is a solo, top-down action RPG with a handcrafted campaign and a cosmic horror mood. The goal is enemies that learn how you play, so no two players get the same game. The first boss that learns is still on a branch. Read the [mission](MISSION.md) for the whole idea.

**Chapter One** starts at the Willowbrook title screen. [Play the chapter](docs/guide.md) through the tavern, village green and old mill to the sealed gate in Gloam Gallery. You can walk back to town. The separate combat practice scene remains available for development.

## Start here

| Goal | Read |
| --- | --- |
| Know what we are making and why | [Mission](MISSION.md) |
| Implement the story and optional adventures (spoilers) | [Campaign spec](docs/specs/2026-12-21-campaign-loop.md) · [Implementation handoff](docs/handoffs/campaign.md) |
| Build the first minigame | [Engineering handoff](docs/handoffs/build.md) · [Playground spec](docs/specs/playground.md) |
| Review the traveller | [Traveller animations and Godot instructions](docs/art/traveller/README.md) |
| Train an agent that plays the traveller | [Player agent](docs/handoffs/hero-agent.md) |
| Develop the look of the game | [Art handoff](docs/handoffs/art.md) · [Art direction and enemy coverage](docs/specs/art-direction.md) |
| Understand the full campaign, systems and research rules | [Design decisions, including spoilers](docs/specs/2026-12-20-dungeon-quest.md) |
| Work in the repo | [Rules for agents](AGENTS.md) |
| Check work before a merge | [How to verify work](VERIFY.md) |

## Folders

| Folder | What it holds |
| --- | --- |
| [game/core](game/core) | Code that every chapter uses: menus, saves, map, dialogue, dungeon halls |
| [game/core/Rules](game/core/Rules) | The same for rules: movement, combat, items, story state. Runs without Godot |
| [game/chapters](game/chapters) | Chapters 01 to 05, each with its own places, creatures, rules and art |
| [game/playground](game/playground) | The early test town, vault and gallery |
| [checks](checks) | Rule tests |
| [tools](tools) | Story proof, picture tool, packaging and one-time art scripts |
| [docs](docs) | [Guide](docs/guide.md), specs, handoffs and art sources |

Start the game with `Play.command`. Fight any foe on its own with `Practice.command` ([how it works](docs/practice-room.md)). `runtime`, `shots` and `.local` stay out of git.

## First playable

Explore a medieval courtyard with an Xbox controller or keyboard. Find a key, open a gate and reach the flag. Owen will test movement and interactions while the art track develops a detailed pixel-art world with convincing depth.

The Training Grounds grow one mechanic at a time. The first campaign slice brings them together in a town, one surrounding region and one dungeon. The full target is seven guardians and a castle, plus optional dungeons.

## Technology and training

C# owns the game rules. Godot .NET presents them to the player. Enemies use small neural nets that run inside the same C# rules. Their C# trainer plays the enemy's own fight against simulated players. Recordings and saves of real play stay out of training.

The project began with a research idea: an agent that learns in generated adventures and then finishes the campaign unseen. That is not the goal right now. Its rules are in the [decision record](docs/specs/2026-12-20-dungeon-quest.md). A playtest, an automated test and a held-out evaluation answer different questions.
