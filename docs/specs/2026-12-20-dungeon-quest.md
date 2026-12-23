---
status: draft
date: 2026-12-20
---

# Dungeon Quest

A medieval dungeon RPG for human players and a reinforcement learning agent.

## Story premise

An unarmored knight looking for adventure arrives in a busy town in the rain. In the tavern, a cloaked stranger promises treasure and power just outside town, then leaves. A shopkeeper offers a rusty sword and a dungeon map in exchange for stopping a mage from completing an evil spell. A series of dungeons leads to the mage’s castle, itself a dungeon. The final boss is the stranger from the tavern.

## Reading this record

The numbered decisions capture Owen’s accepted choices. Q numbers refer to the design conversation. Draft status applies to the remaining design work. The [playground spec](playground.md) and [art direction](art-direction.md) separate proposed experiments from commitments. These notes contain ending spoilers.

## Decisions

### Campaign

1. The agent’s long-term goal is to play the entire human campaign independently. Demonstrate this in a continuous playthrough from arrival in town through discovering the quest, acquiring equipment, clearing the dungeons and defeating the mage in his castle without human intervention. (Q1)

### Agent observations

2. Support two independent observation modes for the same campaign. One provides structured data about what the player can perceive, and the other provides rendered game frames. Neither mode reveals hidden information. Verify that an unseen chest behind a wall and the stranger’s unrevealed identity are absent from both observations. (Q2)

### Combat

3. Use top-down real-time combat in the exploration space, with the original NES Legend of Zelda as the reference for combat feel. (Q3)

4. The traveller can move and attack in all eight compass directions, including diagonals. (Q4)

   **Movement clarification.** The traveller always moves at a light run. A held direction starts the jog directly. Releasing it returns to the wind-blown idle facing the last direction. A quick tap still turns in place. The art preview cadence and stride are tuning examples.

### Camera

5. The camera follows the traveller smoothly through towns and wilderness. Inside dungeons, the camera stays fixed within each room and transitions when the traveller enters another room. (Q5)

### World progression

6. The overworld is interconnected. Players can discover blocked paths, acquire equipment or abilities elsewhere, and return to reach new areas. Include both doors that items open and obstacles that items let the traveller break through. (Q6)

### Campaign and training

7. Build a handcrafted campaign and a separate procedural training mode using the same game rules. Train on generated dungeons and test whether the agent can complete the full handcrafted campaign on its first encounter with it. Keep campaign content out of training. (Q7)

8. Start with challenges that isolate individual skills. Then combine those skills in procedurally generated miniature adventures that include both overworld and dungeon tasks. Keep the handcrafted campaign unseen during this curriculum. (Q8)

### Dialogue and journal

9. NPC conversations branch based on the traveller’s choices. The journal tracks quests and what the traveller has learned. It preserves clues without adding exact directions or automatically marking destinations. If the only clue is “east of town,” the journal must leave the route and entrance for the player to discover. (Q9)

### Maps

10. Collectible overworld maps provide landmarks and clues. Fog of war clears as the traveller explores, terrain is recorded automatically, and players can place their own markers. Each dungeon has its own map that the traveller must find inside that dungeon, early enough to help with exploration. (Q10)

11. In every handcrafted and generated dungeon, including the mage’s castle, the traveller must earn the map through a short encounter or puzzle and physically collect it. Place it in one of the first three rooms after the entrance, before the first major branch. No equipment obtained later in the dungeon may be required. (Q11, invariant)

    Check each layout from the entrance with only the equipment guaranteed on arrival. Count the entrance as room zero. Verify that the challenge can be completed and the map collected by room three, before any major route choice. Reject layouts where the map is awarded automatically, reachable only later, or gated by later gear.

12. The collected dungeon map shows ordinary room shapes, positions and connections, the traveller’s position, and which rooms have been explored. Show locks and obstacles only after discovery. Do not identify unseen enemies, treasure, puzzles or the boss’s location. Secret rooms and their connections stay hidden until discovered, then appear on the map. (Q12)

    Check a layout with a secret chamber beside a mapped room. Before discovery, neither observation mode should expose the chamber or its connection on the map. After discovery, both should show it.

### Secrets and optional dungeons

13. All secret areas are optional. Include entire hidden dungeons with their own bosses and unique weapons obtainable only by exploring those dungeons. The universal dungeon map rules apply inside them. (Q13)

    Verify that the traveller can complete the campaign without entering any secret area or acquiring any exclusive weapon. Check that each hidden dungeon’s exclusive weapon cannot be acquired elsewhere.

### Weapons

14. Give each weapon a distinct ability and attack pattern. Players can upgrade a favorite weapon to keep it viable through the final dungeon. (Q14)

    Check that a fully upgraded early weapon remains a practical choice against late-game enemies and the final boss.

### Character progression

15. The traveller grows through exploration and accomplishments, without XP levels or attribute points. Permanent upgrades include extra hearts that raise maximum health. Attire and weapons can benefit the wearer, and the player can choose a personal buff. Keep the number of choices small. (Q15)

    Owen chose the source of the extra hearts on 2026-12-23. Each of the seven guardians gives one Life Blessing, from three hearts to ten. Hidden dungeon bosses give none. Boss blows grow with the victories before the fight: 1, 1.5, 1.5, 2, 2, 2.5, 3 and 3.5 hearts, so three or four unblocked big blows always defeat a full traveller. Minibosses and regular enemies keep their damage. Later guardians also leave less time to dodge and to strike back.

16. Equip at most one weapon, one complete outfit and one personal buff at a time. Permanent upgrades remain active independently. Utility items are separate. A one-handed weapon leaves the other hand available for a shield. A two-handed weapon occupies both hands. Two weapons cannot be equipped together. (Q16)

    Verify that the traveller can use the starting sword alone, pair a one-handed weapon with a shield, or wield a two-handed weapon alone. Reject dual wielding and prevent shield benefits while wielding a two-handed weapon.

### Shields

17. An equipped shield passively blocks frontal attacks while the traveller is not attacking. No block input or toggle is required. Guarded projectiles deal zero damage and reflect. A guarded melee strike deals ¼ damage through the buckler and ⅛ through the oak shield. Successful blocks still knock the traveller back. (Q17)

18. A blocked projectile travels in the direction the traveller faces at impact. Verify that when a projectile is blocked while facing north, it leaves the shield heading north regardless of the incoming angle. (Q18)

19. The shield blocks melee attacks and incoming projectiles within a 90° arc centered on the traveller’s facing direction, including both 45° boundaries. Facing north, verify blocks from northwest, north and northeast, and hits from just outside either boundary, the sides and behind. A blocked shot from the northwest leaves heading north. (Q19)

### Movement and facing

20. Directional movement input controls facing in eight directions. A quick tap turns the traveller in place. Holding the direction moves them that way. Releasing it preserves the last facing direction. Verify that a stationary traveller can turn to aim a shield reflection without changing position. (Q20)

### Death and respawning

21. On death inside a dungeon, the traveller respawns at its entrance. Keep equipment, permanent upgrades, map discoveries, opened chests, unlocked doors and shortcuts, solved puzzles, and defeated bosses. Regular enemies respawn and undefeated bosses return to full health. (Q21)

    Verify by dying during a boss fight after opening a chest and unlocking a shortcut. The shortcut remains usable, the chest stays empty, the traveller retains its contents, and the boss starts the next fight at full health.

22. Entering a settlement automatically makes its inn the overworld respawn point. On death in the overworld, the traveller wakes there with all equipment, gold and progress intact. Verify that after visiting two settlements and dying closer to the first, the traveller still wakes at the second settlement’s inn. (Q22)

### Healing

23. Heart pickups from enemies and exploration immediately restore one heart. Healing potions found in chests or bought from merchants restore multiple hearts on use, with a limit on how many the traveller can carry. Resting at an inn fully restores health. Health does not regenerate passively by default. (Q23)

24. Each reusable bottle holds one potion and stays in the inventory when emptied. Increase capacity permanently by buying additional bottles at specialty shops and by completing select dungeons. (Q24)

25. Start with one bottle and cap capacity at four. One additional bottle is a one-time specialty shop purchase, one rewards clearing a main dungeon, and one rewards clearing a hidden dungeon. Verify that repeat purchases and repeat dungeon clears cannot grant duplicate bottles. (Q25)

### The mage’s plan

26. An ancient order sealed away a great power beneath the kingdom. The mage cannot break the seal himself, so he sends the traveller to defeat its dungeon guardians. Each fallen guardian weakens the seal and conditions in the kingdom worsen. Breaking the seal alone cannot complete the spell. The mage must also sacrifice a great warrior, and the journey has turned the traveller into that warrior. (Q26)

### The changing kingdom

27. Each main dungeon victory advances corruption across the kingdom, including every previously visited town. Make the decline especially apparent on returning to the starting town. Rain and thunder intensify, familiar people sound increasingly sinister, and enemies grow stronger and visibly more menacing. (Q27)

28. Corruption must never lock the player out of content, including undiscovered optional content. At each stage, revisit old regions and check that locations, NPC interactions, services, quest paths, clues, rewards, secrets and upgrades remain accessible. Test both an unfinished quest and a quest first discovered late. (Q27, invariant)

29. Adapt NPC conversations to the current stage of corruption, including when a quest starts late or spans several stages. The tone grows more sinister while the same quests, actionable clues, services and rewards remain available. Preserve earlier discoveries in the journal. (Q28)

30. Let players infer corruption from changes in the world. Show no corruption meter or explicit stage indicator. Check that neither the player interface nor the agent’s structured observations expose the internal stage. (Q28, invariant)

### The revelation

31. Build suspicion gradually through the main story. Optional exploration lets attentive players piece together the mage’s plan early, but clues must remain ambiguous even when combined. Only the final confrontation confirms the stranger’s identity, the guardians’ purpose and the traveller’s intended sacrifice. Review the full set of pre-finale clues and journal entries together for accidental confirmation. (Q29)

32. Each main dungeon guardian holds a relic that forms part of the ancient seal. All main relics are needed to enter the mage’s castle. Defeating each guardian genuinely resolves a local crisis while weakening the seal and worsening corruption across the kingdom. Verify on a return visit that the town shows both the local relief and the current stage of corruption. No optional dungeon is required for entry. (Q30)

### Guardians and townspeople

33. Centuries of maintaining the seals have drained the surrounding land and gradually corrupted the guardians. Defeating a guardian ends the local burden and briefly reveals its original form. The glimpse should leave room for interpretation until the final confrontation. (Q31)

34. The mage manipulates townspeople into encouraging the traveller to pursue the guardians and collect the relics. Their communities’ suffering is genuine. (Q31)

35. The mage exploits gaps in the kingdom’s history that have grown over generations, encouraging misleading legends and selectively suppressing what people still remember about the relics’ purpose. Townspeople can sincerely pass on distorted accounts. His magic leaves physical evidence intact, so observant players can notice discrepancies without finding definitive proof before the confrontation. (Q32)

### The traveller

36. The traveller is an ordinary outsider looking for adventure. They arrive with no memories of the kingdom’s history for the mage to suppress. As the seals weaken, the traveller hears increasingly sinister whispers and experiences disturbing dreams. These experiences suggest the mage’s influence without confirming its source before the finale. Controls, inventory, maps and recorded journal entries remain reliable. (Q33)

### Death and the ritual

37. Before the final confrontation, the mage secretly saves the traveller after each defeat because he must perform the sacrifice himself. Preserve the established respawn locations. Keep any hints ambiguous until the confrontation, and ensure the reveal makes sense even if the traveller never fell. (Q34)

38. The mage withdraws protection for the final fight. Defeat lets him complete the ritual. A retry returns to the established castle checkpoint without making the failed attempt part of the continuing story. (Q34)

### The mage’s ambition

39. The mage intends to sacrifice the traveller and absorb the primordial magic beneath the kingdom to become a god. He believes taking away humanity’s freedom to choose will end conflict and suffering. His manipulation of memories foreshadows the control he intends to impose on everyone. (Q35)

### Ending and continued play

40. After the mage falls, the guardians’ spirits emerge from the relics and help disperse the primordial magic throughout the world. The guardians are freed from their duty. The traveller returns to the starting town, where the rain finally stops. (Q36)

41. Players can continue playing after the ending and finish missed quests, explore optional dungeons and collect remaining rewards. (Q36)

42. Continue after the credits in the recovering starting town. The mage stays defeated. Towns rebuild, people regain memories, and natural weather returns. Preserve unfinished quests, exploration and rewards. Let players relive defeated bosses and major encounters, including the final battle, through memories without undoing the ending. Verify that leaving a replay returns to the recovering world with campaign progress intact. (Q37)

43. Before departing, the freed guardians leave the traveller a permanent blessing that replaces the mage’s resurrection magic. Use gentler sound and light for postgame revivals. Keep the same respawn locations and progress rules. Verify that defeats inside an optional dungeon and in the overworld return the traveller to the dungeon entrance and last settlement respectively, without restoring the mage. (Q38)

44. Build the postgame around a safer overworld and challenging optional dungeons. Settlements are safe, roads are less dangerous, and remote areas can still hold serious threats. Keep original boss memories available alongside optional awakened memories of the guardians at full strength. Each awakened guardian must use different attack patterns that call for a different player response. Health and damage increases alone do not qualify. (Q39)

### Dungeon order

45. Begin with one introductory dungeon, then open successive groups of main dungeons. Players can complete each group in any order. Use equipment and environmental obstacles to open later regions. Advance corruption by the number of main guardians defeated, regardless of order. Ensure every order within a group is possible without requiring equipment from a later dungeon or an optional area. (Q40)

46. Target seven guardians and seven relics followed by the mage’s castle, for eight main dungeons. Use groups of one, two, three and one guardians. (Q41)

### Controls and demonstrations

47. Design for an Xbox controller first, with full keyboard support including menu navigation. Controller, keyboard and RL inputs use the same logical gameplay actions. Test the first playable minigame from launch through a retry with each human input device. (Q42)

48. Support recording Owen’s playtests as demonstrations for imitation learning. Preserve the unseen campaign requirement from Q7. No demonstration from the handcrafted campaign may be used for training, including demonstrations from the first campaign slice. (Q42, Q7)

49. Automatically record Training Grounds sessions temporarily. After each session, let Owen review the replay, label it, and choose whether to save it. Support saving actual campaign gameplay as well. Keep campaign recordings separate from training demonstrations regardless of labels. Verify that the training pipeline excludes a saved campaign recording even if it is labeled as a successful demonstration. (Q43)

50. Save replay data for retained sessions and support exporting a full replay or a selected clip as MP4. Offer optional live video capture before play to preserve the original footage. Keep campaign progress independent of recordings. Verify that declining to save a recording leaves the game save intact, and that a replay recorded with live capture off can still be exported. (Q44)

### First playable and production decisions

51. Start with a medieval courtyard minigame in the Training Grounds. The traveller explores, finds a key, opens a gate and reaches a flag. Test eight-way movement, tap to face, collisions, camera following, walking animation, pickups, chests and transitions using both controller and keyboard. Owen playtests the feel. Use these mechanics in the main game. (Q45)

52. Write the shared simulation in C# so it can run without rendering. Use Godot .NET with C# for the playable game, and Python for reinforcement and imitation learning. Preserve one set of rules across human, replay and model control. The bridge is an open implementation decision. (Follow-up, language)

53. Give art development equal priority. Lead with detailed hand-pixelled 2D that feels three-dimensional from above. Use Stardew Valley as a reference for spatial depth. Refine the look with Owen before producing the roster. Cover world atmosphere, every enemy family and its corruption progression. (Follow-up, art)

54. Use the dimensional pixel art of B with the lighting and atmosphere of C. The approved [Lantern Rain reference](assets/lantern-rain.png) is camera study C, approximately 70° overhead. Prioritize quality while reusing modular sprite and animation layers. The art agent creates the animations. Owen playtests. (Q46–47)

## Milestones

- Start with playable minigames that isolate mechanics and test how they interact. Owen handles hands-on playtesting. Carry the tested mechanics into the campaign and iterate before expanding. (Q41)
- Combine them in a playable slice with the starting town, tavern, shop, one region, a full dungeon, a guardian and the first corruption transition. Establish the shared simulation and initial procedural training environments alongside it. (Q41)
- Expand toward the full campaign after the slice plays well. (Q41)

## Open questions

- Which weapons and abilities belong in the roster? Brainstorm these as the design develops.
- Which items open doors or break obstacles, and how do they work?
- Which native pixel scale preserves the approved depth and lighting in motion?
- Which enemy families, regions and guardian themes will ship? Earlier example names are provisional.
- How should we tune the tap threshold, collision footprint, stick dead zone and camera after Owen plays?
- Which runtime versions, Python bridge, replay format and save compatibility policy should we adopt?

## How we design dungeons (Owen, 2026-12-21)

Owen prefers the rebuilt Elder Sanctum and wants its way of working as the default for every dungeon.

1. Draw the dungeon on the shared whiteboard first ("Dungeon Quest dungeon maps"). Owen edits it there. Write code only for a map he has seen.
2. Do not mirror the sides. Each wing has its own rooms, doors and length.
3. Show the goal early. A great door in the middle opens after one task in each wing.
4. Give each room its own shape and one clear task.
5. Hide rooms. An easy one has a visible sign and a clue inside the dungeon. The best one holds a weapon and is a big secret: a very small sign, and a hint from a townsperson.
6. Let the player leave straight from the boss room.
7. Earn the way in. A small quest in the open world, with its own boss, gives the key to the dungeon. (Owen, 2026-12-23)
8. Give no direction signs and no hint bar. People, the journal and the place itself show the way. (Owen, 2026-12-23)
