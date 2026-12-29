# RPGFramework.Battle
Battle system for the RPGFramework

The battle module is a shell for now: it loads the arena a battle names and ends with a placeholder result.

## Installation

Add these lines to the `dependencies` in your project's `Packages/manifest.json`: Battle's own line, and one for every
framework package it uses, each at its release. Unity's Package Manager fetches a git package's dependencies only from a
registry, never from their repositories, so they must be listed too. If another package's list has already added a line,
it is the same line. The Input System, Unity.Mathematics and Burst come with Unity and need no line.

Battle has no release yet, so its line follows its `main` branch, which moves only when the framework is released. To
update it, take every line again from this README on `main`.

```json
"com.rpgframework.audio": "https://github.com/KandyMan1990/RPGFramework.Audio.git#v8.2.0",
"com.rpgframework.battle": "https://github.com/KandyMan1990/RPGFramework.Battle.git",
"com.rpgframework.battle.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Battle.SharedTypes.git#v0.3.1",
"com.rpgframework.core": "https://github.com/KandyMan1990/RPGFramework.Core.git#v0.12.0",
"com.rpgframework.core.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Core.SharedTypes.git#v0.4.0",
"com.rpgframework.di": "https://github.com/KandyMan1990/RPGFramework.DI.git#v7.1.0",
"com.rpgframework.hashing": "https://github.com/KandyMan1990/RPGFramework.Hashing.git#v3.0.0",
"com.rpgframework.localisation": "https://github.com/KandyMan1990/RPGFramework.Localisation.git#v4.2.1"
```

## Setting up the battle scene

Your battle scene holds a **Battle Module** object (GameObject › RPG Framework › Battle › Battle Module), which binds the
battle itself, with the Panel Renderer its UI is drawn in. The scene's installer binds what the battles fight:

- the **Encounter Database**, as `IBattleEncounterDatabase`: each encounter a script or a field starts, by name;
- the **Enemy Group Database**, as `IBattleEnemyGroupDatabase`: the enemies each encounter fights;
- the **Enemy Database**, as `IBattleEnemyDatabase`: every enemy, and what beating it gives. All three databases are made from
  Create › RPG Framework › Battle;
- the **Battle Audio Provider**, as `IBattleAudioProvider`.

The arenas need no binding: Export, on the Game Data window's Battle Arenas tab, writes their list, `Arenas.bin`, and a bundle
for each into `StreamingAssets`, and the module reads them there.

Your global installer binds what outlives a battle, among it `IBattleSpoilsStore` to `BattleSpoilsStore`.

## What a battle gives

In the Enemy Database, or the Game Data window's Enemies tab, each enemy says what beating it gives:

- **Points**, by name. The kinds are listed above the enemies: `Experience`, which raises levels (RPGFramework.Core's README,
  *Experience and levels*), and any of your own. Every member of the party still standing gets the whole amount of each, or the
  party gets it once where the kind is **For The Party**.
- **Money**.
- **Drops**, each with a chance from 1 to 100 and what drops when it does: one of its choices, picked by their parts, so a choice
  with 3 parts beside one with 1 drops three times in four. A drop is an item, a piece of equipment or goods of your own that are
  given to the party, whether or not a shop sells it; goods bought for one member cannot be won. Each drop is rolled by itself.

A battle that is won adds up its enemies and leaves the result in `IBattleSpoilsStore`, from which your module router opens the
victory screens (RPGFramework.Menu's README, *The victory screens*); the default router does. An encounter, a script's call or the
battle mode can take away the experience (`DISABLE_EXPERIENCE`) or everything (`DISABLE_SPOILS`). A battle whose enemies give
nothing, or whose drops all missed, goes straight back.

## The bestiary

A battle records each enemy it fights in your codex (RPGFramework.Core's README, *The codex*): the entry named like the
enemy is raised to state 1, met, as the battle begins, and to 2, beaten, when it is won. Name a bestiary's entries after
your enemies, `Slime` for the enemy `Slime`, and give their paragraphs ranges of those two states. An enemy with no
entry of its name is left out.
