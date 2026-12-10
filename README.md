# Twisted Stealth Game

**VGP236 — Programming for Game Engines | Assignment 4**  
LaSalle College Vancouver  
**Developer:** Guillermo Jiménez  
**Engine:** Unity 6.6 (6000.6.7f1)  
**Project:** `VGP236_Assignment4`  
**Main scene:** `MainLevel`

## Overview

Twisted Stealth Game is a first-person 3D stealth prototype set in an enclosed facility. The player must navigate rooms, avoid three enemies with distinct AI behaviours, use crates and walls as cover, and reach the green emergency exit without being caught.

The project focuses on AI pathfinding, behaviour changes, navigation around obstacles, player detection, and a complete gameplay loop rather than combat.

## Gameplay and controls

| Control | Action |
| --- | --- |
| W / A / S / D | Move |
| Mouse | Look around |
| Restart button | Start a new attempt after winning or losing |

- **Objective:** Reach the emergency exit.
- **Lose condition:** An enemy catches the player.
- **Win condition:** The player reaches the exit and the victory screen appears.
- **Stealth mechanic:** Use walls and crates to break the line of sight of enemies that use visual detection.

## Enemy AI

| Enemy | Behaviour |
| --- | --- |
| `Enemy_Chaser` | Initially inactive. Entering the second room activates it. It moves toward the room and pursues the player when visible; when the player is out of sight, it selects random reachable destinations. |
| `Enemy_Wanderer` | Moves between randomly selected reachable positions without intentionally pursuing the player. It remains dangerous at close range. |
| `Enemy_PatrolChase` | Patrols assigned waypoints, switches to pursuit when it detects the player, and resumes patrol after losing detection. |

Unity NavMesh agents handle movement and route planning. Visual detection uses physics raycasts to test whether solid geometry blocks the line of sight. The Chaser's visibility-based behaviour is a deliberate adaptation of the assignment's continuous-chase concept to support hiding.

## Level and presentation

The level uses enclosed rooms, connecting passages, crates for cover, coloured enemies, atmospheric lighting and a green exit marker. The interface includes victory and defeat messages (`YOU ESCAPED` and `YOU DIED`) and a restart button.

## Project structure

```text
VGP236_Assignment4/
├── Assets/
│   ├── Materials/
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Settings/
│   └── TextMesh Pro/
├── Packages/
├── ProjectSettings/
├── .gitignore
├── .gitattributes
└── README.md
```

### Main scripts

| Script | Responsibility |
| --- | --- |
| `EnemyChase.cs` | Room activation, visual detection, pursuit and wandering. |
| `EnemyWanderer.cs` | Random navigation and capture detection. |
| `EnemyPatrolChase.cs` | Waypoint patrol and pursuit state transitions. |
| `RoomTrigger.cs` | Activates the designated enemy when entering the room. |
| `ExitTrigger.cs` | Detects the player reaching the exit. |
| `GameManager.cs` | Manages win/loss state and restarting. |
| `PlayerMovement.cs` | Player movement. |
| `MouseLook.cs` | First-person camera control. |

## Running the project

1. Install Unity Hub and Unity Editor 6000.6.7f1 (or the exact version listed in `ProjectSettings/ProjectVersion.txt`).
2. Clone or extract the repository.
3. In Unity Hub, choose **Add project from disk** and select the project root containing `Assets`, `Packages`, and `ProjectSettings`.
4. Allow Unity to import assets and restore the packages specified by `Packages/manifest.json`.
5. Open `MainLevel` from the Scenes folder.
6. Press Play in the Unity Editor.

If navigation data needs to be regenerated after geometry changes, select the `Navigation` object and bake its NavMesh Surface. Check enemy references and waypoint placement before testing.

## Version control

The repository includes a Unity-specific `.gitignore` and `.gitattributes`. Keep `Assets`, `Packages`, `ProjectSettings`, and Unity `.meta` files under version control. Generated caches such as `Library`, `Temp`, and `Logs` should not be committed.

Use **Visible Meta Files** and **Force Text** asset serialization in Unity's project settings where available. Text serialization helps Git track scene and prefab changes. Git LFS is optional for large binary assets and must be configured before use.

## Validation checklist

Before submitting, verify:

- The player can move and look around.
- The Chaser activates on entering the second room.
- Walls and crates obstruct visual detection.
- The Wanderer moves randomly without chasing.
- The PatrolChase enemy transitions between patrol and pursuit.
- Enemies follow valid paths around obstacles.
- Contact with an enemy triggers defeat.
- Reaching the exit triggers victory.
- Both restart buttons work and reset the level.
- The Console has no gameplay-blocking errors.

## Assignment submission

Submit the Unity project as a ZIP through Omnivox. The assignment permits a GitHub or Google Drive link for projects over 200 MB, with the link indicated in Omnivox. Make sure the instructor has access to any private repository.

## Credits and scope

Developed as an academic prototype for VGP236. Unity and its packages are subject to their respective licenses. Any third-party art, audio or character assets added to the project should be credited here according to their licenses. This README describes the project developed during the assignment; the final repository and executable behaviour should be checked against the validation checklist above.
