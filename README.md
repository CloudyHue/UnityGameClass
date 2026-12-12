# Beyond the Hour

**A 2D dungeon-crawling roguelite developed in Unity and C#**

Beyond the Hour is a challenging dungeon crawler centered around parry-based combat, character progression, and card-based upgrades. Players fight their way through enemy-filled rooms, earning experience and selecting upgrades from cards of varying rarities as they level up.

The objective is to progress through ten dungeon floors and defeat the final boss. Death resets run-specific upgrades and progress, but players gain access to permanent upgrades that persist between runs, allowing them to grow stronger with each attempt.

## Gameplay

![Beyond the Hour gameplay showing combat in a lava-filled dungeon](docs/images/gameplay.png)

## Features

- **Parry-based combat:** Timing-based defensive mechanics alongside melee attacks and dashing.
- **Card-based progression:** Earn experience and choose from upgrades of varying rarities when leveling up.
- **Permanent upgrades:** Unlock persistent improvements between runs.
- **Dungeon exploration:** A lobby, tutorial rooms, ten dungeon floors, and a final boss.
- **Enemy systems:** Multiple enemy types, navigation, behavior, and dynamic spawning.
- **Environmental hazards:** Fire and lava introduce additional challenges.
- **Save and load system:** Supports persistent progression.
- **Audio and visual feedback:** Character animations, combat feedback, sound effects, and music.

## Controls

| Input | Action |
| --- | --- |
| W | Move up |
| A | Move left |
| S | Move down |
| D | Move right |
| Left Mouse Button | Attack |
| Right Mouse Button | Parry |
| Shift | Dash |
| Escape | Pause |

<!-- If the charged attack is enabled in the final build, add: Left Mouse Button (Hold) — Charge attack. -->

## Technologies

| Technology | Purpose |
| --- | --- |
| Unity 6.3 LTS (6000.3.23f1) | Game engine |
| C# | Gameplay and system programming |
| Unity Input System | Player input |
| Cinemachine | Camera control |
| ScriptableObjects | Card data and upgrade definitions |
| Git and GitHub | Version control and collaborative development |

## Development Team

### Caleb Witthun
- Enemy navigation and behavior
- Item systems
- Environmental hazards (fire and lava)
- Save and load system
- Dynamic enemy spawning system

### Kyle Grimm
- Core player functionality
- Player special abilities
- Pause system
- Death system
- Cards and card upgrade system

### Mustafa Ali
- Player and enemy animations
- Enemy and player feedback
- Level design (lobby and all ten dungeon floors)
- Tutorial rooms
- Sound manager, sound effects, and music

## Installation and Setup

1. Install Unity Hub and Unity 6.3 LTS (6000.3.23f1). The project editor version is recorded in `ProjectSettings/ProjectVersion.txt`.
2. Clone the repository using GitHub Desktop or Git:

   ```bash
   git clone --recurse-submodules https://github.com/CloudyHue/UnityGameClass.git
   ```

   Repository access is required while the repository remains private.
3. Open Unity Hub and add the cloned project folder containing `Assets`, `Packages`, and `ProjectSettings`.
4. Open the project and allow Unity to import assets and resolve package dependencies.
5. Open the main menu scene and enter Play Mode to start the game.

## Project Documentation

- Game Design Document (GDD): Link pending.
- Technical demonstration video: Link pending.

## Third-Party Assets and Acknowledgments

The project incorporates third-party artwork, animations, music, and sound effects. Credit belongs to the respective creators.

### Artwork and Animations

| Asset | Creator and Source |
| --- | --- |
| Fire tileset | SnowHex — [Dungeon Gathering Fire Zone Expansion](https://snowhex.itch.io/dungeon-gathering-fire-zone-expansion) |
| Dungeon tileset, items, and UI | SnowHex — [Dungeon Gathering](https://snowhex.itch.io/dungeon-gathering) |
| Player character (Asha) | SnowHex — [Dungeon Gathering](https://snowhex.itch.io/dungeon-gathering) |
| Bat animation | Calciumtrice — [Animated Rat and Bat](https://opengameart.org/content/animated-rat-and-bat) |
| Fire animation | BDragon1727 — [Free Effect and Bullet 16x16](https://bdragon1727.itch.io/free-effect-and-bullet-16x16) |
| Skeleton, slime, and swarm (goblin) enemies | CookieEfedu — [Monsters: Slime, Skeleton and Goblin](https://opengameart.org/content/monsters-slime-skeleton-and-goblin), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |

### Music

| Usage | Creator and Source |
| --- | --- |
| Floors 1–4 | HydroGene — [8-bit Perilous Dungeon](https://opengameart.org/content/8-bit-perilous-dungeon) |
| Floors 5–9 | Wolfgang_ — [8-Bit Battle Loop](https://opengameart.org/content/8-bit-battle-loop) |
| Floor 10 boss | HydroGene — [Zelda Style 8-bit Boss Theme](https://opengameart.org/content/zelda-style-8-bit-boss-theme) |
| Main menu and lobby | TomMusic — Sanctuary, [Firewood Music Pack](https://tommusic.itch.io/free-fantasy-music-pack-for-rpg-adventureplatformer-firewood) |

### Sound Effects

| Asset | Creator and Source |
| --- | --- |
| General sound effects | Kenney — [RPG Audio](https://kenney.nl/assets/rpg-audio) and [Impact Sounds](https://kenney.nl/assets/impact-sounds) |
| Water sounds | Gregor Quendel — [Free Water Stream Sounds](https://gregor-quendel.itch.io/free-water-stream-sounds) |
| Sword sounds | freesound_community — Sword 01 and Sword Hit, [Pixabay](https://pixabay.com/sound-effects/) |

Third-party assets remain subject to their respective licenses. Acknowledgment does not grant permission to redistribute the original asset files.

## Project Documentation

- [Game Design Document (GDD)](docs/GameDesignDocument.pdf)