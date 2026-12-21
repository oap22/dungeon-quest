# Training Grounds · Movement Playground

[Design record](2026-12-20-dungeon-quest.md) · [Build handoff](../handoffs/build.md) · [Art direction](art-direction.md)

## The first five minutes

Owen can enter a small medieval courtyard with a controller, understand where his feet will land, face a chest without stepping past it, retrieve a key, open a locked gate, cross into the flag area and retry without touching a mouse. The keyboard must support the entire loop too. A new player should be able to try the gate first and discover what it needs.

Proposed test layout, independent of campaign geography and art scale

```text
  +---------------- courtyard ----------------+  +-- goal --+
  | tree canopy       wall      key chest     |  |          |
  |    trunk          wall          .         |  |   flag   |
  |        .          wall          .         |  |     .    |
  |  start . . . . . . . . . . . locked gate ---->    .    |
  |        pond ~~~~ bridge ~~~~    .         |  |          |
  +-------------------------------------------+  +----------+
```

Use a route long enough to trigger camera following. A tall object, a narrow gap and a corner expose different movement and sorting problems. Teach the required interaction visually and through a short contextual prompt.

## Acceptance checks

| Exercise | Evidence to collect |
| --- | --- |
| Tap each direction, hold, then release | A tap changes facing without drift. Holding starts the light run promptly with no walking phase. Releasing returns to idle. Facing persists. Compare cardinal and diagonal travel over equal time. |
| Rest the stick, roll it across direction boundaries, then use the D-pad | No movement at neutral, no flickering between adjacent poses, deliberate diagonal turns work. Record what Owen feels on a real controller. |
| Walk into a wall, skim its corner, pass behind a canopy, and cross a bridge | Solid surfaces stop the feet. The canopy occludes the correct part of the body. The bridge is passable. The camera follows without shaking. |
| Try the locked gate, open the chest twice, unlock and revisit the gate | No bypass, duplicate key, repeated unlock cost or ambiguous prompt. The open gate remains traversable. |
| Cross the threshold, reach the flag, then retry | Complete once. Retry restores spawn, closed chest, empty inventory and locked gate. Repeat without a mouse on each device. |
| Run an equivalent action trace without Godot rendering | Check positions, facing, key, gate and completion against the same trace in the playable world. Record first divergence if any. |

## Engineering recommendations to validate

- Separate a quick turn from a held move without delaying the jog. Expose timing and stick thresholds for playtesting. Start with left stick or D-pad, A to interact and B to back out. Try WASD or arrows, E and Escape. Exact bindings are open.
- Let the C# simulation own collision, interactions and completion. Keep rendering, animation and physical input in Godot. Investigate fixed simulation ticks and replayable semantic actions. Test timing across frame rates before claiming determinism.
- Agree on a feet anchor, occlusion order, world scale and portrait of the test courtyard with the art agent. Keep collision independent of visual sprite bounds. Use temporary original art until the depth study is approved.
- For the first Python integration, demonstrate reset, step, termination and a successful key-to-flag trace. Keep pixels and structured observations limited to what a player can perceive. An unseen chest location, internal reward state or a target vector through a wall must not become a shortcut. Select the bridge with Owen after measuring a small prototype.
- Design for session provenance at creation. A proposed minimum record includes source mode, scenario, build, initial state or seed, timed actions and outcome. Retain enough observation data or versioned reconstruction evidence for imitation learning. Keep debug state outside model inputs. A campaign label cannot grant training eligibility. Hold validation scenarios apart from training.

## Delivery order

First make the courtyard playable. Provide exact run and test commands, versions, a short capture, known defects and an Owen playtest checklist. Add the Python smoke test and replay fidelity checks before scaling to further minigames. Track Q43–44 review, labels, live recording, MP4 export and campaign saves separately. Combat, procedural worlds, model training and campaign content are later work. No prototype result establishes campaign transfer.
