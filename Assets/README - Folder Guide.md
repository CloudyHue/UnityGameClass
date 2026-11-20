# Assets Folder Guide - Beyond The Hour

Where things go. Please keep the top of Assets/ free of loose files.

| Folder | What goes in it |
|---|---|
| Animations/ | .anim clips + Animator controllers. Player/, Environment/ (doors), Enemy Goblin/Skeleton/Slime/ |
| Audio/ | Sound effects and music |
| Cards/ | Card ScriptableObjects (Common / Rare / Permanent) |
| Prefabs/ | Reusable objects: Cards, Effects, Enemies, Environment, Hitboxes, Parry, Player Abilities, UI |
| Scenes/Game/ | Real game scenes that are in the build: Main Menu, MapTesting, Floor 1-3 |
| Scenes/Testing/ | Player Testing Main 1/2/3, MapLobby - test scenes, not in the build |
| Scenes/Old Scenes/ | Old scenes kept for reference |
| Scripts/ | Card, Enemy, Environment, Items, Manager, Player, Scene, Tutorial |
| Sprites/ | Art images. Third-party packs stay in their own folders (Dungeon Gathering, DG Fire Zone Free) |
| Tiles/ | Tile assets for Tilemaps. Dungeon Tiles/, Floors/ (props + floor tiles), Pack Tiles/ (tile assets made from the art packs, one folder per sheet: DG 1.4, Set 1.0, Set 4.x, Rule Tiles, Misc) |
| Palettes/ | Tile palettes for the Tile Palette window |
| Materials/, Settings/, Input System/, Navigation/, TextMesh Pro/ | Engine setup - don't move |

## Rules
1. Move or rename files inside Unity's Project window, never in Finder/Explorer, so links don't break.
2. New scenes for testing go in Scenes/Testing. Only Scenes/Game is in the build.
3. When you paint tiles from a palette, Unity saves the tile asset where you choose - pick a folder under Tiles/.
4. Commit and push before pulling a teammate's big folder move.
