# RPGFramework.Battle
Battle system for the RPGFramework

The battle module is a shell for now: it loads the arena a battle names and ends with a placeholder result.

## Setting up the battle scene

Your battle scene's installer binds what the battles fight:

- the **Encounter Database**, as `IBattleEncounterDatabase`: each encounter a script or a field starts, by name;
- the **Enemy Group Database**, as `IBattleEnemyGroupDatabase`: the enemies each encounter fights, both databases made
  from Create › RPG Framework › Battle;
- the **Battle Audio Provider**, as `IBattleAudioProvider`, and the arena database the Battle Arenas export writes, as
  `IBattleArenaDatabase`.

## The bestiary

A battle records each enemy it fights in your codex (RPGFramework.Core's README, *The codex*): the entry named like the
enemy is raised to state 1, met, as the battle begins, and to 2, beaten, when it is won. Name a bestiary's entries after
your enemies, `Slime` for the enemy `Slime`, and give their paragraphs ranges of those two states. An enemy with no
entry of its name is left out.
