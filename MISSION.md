# Mission

Make a dark action RPG in which the enemies learn how you play, so no two players get the same game.

Dungeon Quest is a solo, top-down game made with Godot and C#. You arrive in Willowbrook in the rain. Something is wrong with the village, and nobody can say what it is. This page has no spoilers beyond the start of the game. Some older files in `docs` do.

## What the game must do

**Enemies learn from you.** All enemies learn, and bosses learn the most. They use small neural nets. A net starts with training against simulated players. Then it adapts to habits such as which way you dodge, how far away you stand and when you heal. What one enemy learns about you can help the next one. When an enemy loses, the ones after it get smarter.

**The learning is fair.** There is a cap on how much enemies can learn in each section. Every attack has a warning you can see and answer. Enemies get smarter, not cheaper. More health and more damage do not count as learning.

**The story comes first.** Places, bosses, enemies, weapons and items all come from the story. If a fight is fun but does not belong in the story, change the fight.

**The mood is cosmic horror.** The game is mysterious and creepy, and it tells you little. Fear comes from what you do not know. Hint at things and let the player work them out.

**Everything has a reason to exist.** Owen wants a deep relationship with every enemy, boss, weapon and area. Design each one by hand and with care. Every location gives the player a blessing.

**People stay written.** Townspeople have written dialogue, not a language model. Quest facts stay fixed.

## How we know it works

- Two players with different habits meet enemies that act differently, and each player can feel it.
- A player who changes habits sees the enemies change too.
- After a loss, the player can say which warning they missed.
- The village and its people stay in the player's mind after the game is off.
- Owen plays it and wants to play again.

The first three can be measured in part with simulated players. Only a person can judge the rest. [VERIFY.md](VERIFY.md) says how we check each kind of work.

## Where we are

- The whole campaign can be played from the title to the credits: five chapters, seven guardians and a castle.
- The first boss with a neural net is built on a branch and waits for Owen's playtest. The enemies on `main` do not learn yet.
- The main story is settled. The opening, bosses, enemies, weapons and areas are being redesigned to match it, one at a time.

Update this section when one of these lines stops being true.

## Not the goal right now

- More content for its own sake. One boss that learns well is worth more than five that do not.
- Characters that chat freely.
- An agent that learns to play the whole campaign. That was the first research idea, and its rules are still in the [decision record](docs/specs/2026-12-20-dungeon-quest.md). The work now is on enemies that learn from people.

## Who decides

Owen decides the story, the design and what feels right. Agents suggest, build and check. [AGENTS.md](AGENTS.md) has the working rules.
