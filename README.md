# Temple Rush

A 3D platformer game developed in Unity using C# as a university project in 2026. The game challenges players to navigate three levels, avoid obstacles, collect crystals and complete each level as quickly as possible.

## Gameplay Features

- Three levels with unlockable progression and a level selection menu
- Collectible crystals with scoring, sound effects and collection animations
- Doors unlocked by collecting crystals, and interactive levers
- Moving platforms, rotating obstacles and swinging traps
- Player death and respawn mechanics
- Level timer and a one-to-three-star rating based on completion time
- Level completion screen, restart and menu navigation

## Technologies

Unity, C#, TextMeshPro, Unity Input System, PlayerPrefs and JU TPS integration.

## Selected Scripts

| Script | Responsibility |
| --- | --- |
| `CrystalCollect.cs`, `CrystalManager.cs` | Collectibles, scoring and door unlocking |
| `LevelCompleteManager.cs` | Timer, star ratings and completion interface |
| `LevelProgress.cs`, `LevelSelect.cs` | Level progression and selection |
| `SwingingTrap.cs`, `MovingObstacle.cs` | Animated obstacles |
| `PlayerRespawn.cs`, `PlayerDeath.cs` | Player death and respawn |
| `DoorLevelComplete.cs`, `SimpleLever.cs` | Interactive objects and level transitions |

## Screenshots

| | |
| --- | --- |
| ![Game screenshot 1](Screenshots/Screenshot%201.png) | ![Game screenshot 2](Screenshots/Screenshot%202.png) |
| ![Game screenshot 3](Screenshots/Screenshot%203.png) | ![Game screenshot 4](Screenshots/Screenshot%204.png) |
| ![Game screenshot 5](Screenshots/Screenshot%205.png) | ![Game screenshot 6](Screenshots/Screenshot%206.png) |

## Repository Scope

This repository is a portfolio showcase containing selected C# gameplay scripts and screenshots. It does not include the full Unity project, scenes, packages or third-party assets. Some scripts depend on Unity packages and JU TPS components, so the repository is not a standalone playable build.

## Project Status

Completed academic project (2026).
