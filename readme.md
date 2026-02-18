# Endless Runner (Unity)

A 3D endless runner game built in Unity where the player runs forward indefinitely while avoiding obstacles. The environment dynamically spawns road tiles and obstacles, creating an infinite gameplay experience.

## Features

- Infinite tile spawning system using a TileManager
- Procedural obstacle placement
- Collision-based Game Over system
- Game Over UI with Replay and Quit functionality
- Dynamic tile cleanup for performance optimization
- Smooth forward player movement

## Gameplay

The player automatically moves forward. The objective is to survive as long as possible while avoiding obstacles.

When the player collides with an obstacle:
- The game stops
- Game Over panel appears
- Player can Replay or Quit

## Controls

| Action | Key |
|------|-----|
| Move Left | Left Arrow |
| Move Right | Right Arrow |
| Jump | Space |
| Duck/Slide | Down Arrow |

## Project Structure

```
Assets/
├── Scripts/
│ ├── PlayerController.cs
│ ├── PlayerManager.cs
│ ├── TileManager.cs
│ └── Events.cs
├── Scenes/
│ └── Level.unity
├── Prefabs/
└── UI/
```


## How It Works

### TileManager
Spawns and deletes road tiles based on player position to create an infinite environment.

### PlayerManager
Handles game state, including triggering Game Over and managing UI.

### PlayerController
Controls player movement and detects collisions with obstacles.

### Events
Handles UI button actions such as Replay and Quit.

## Built With

- Unity (2022+ recommended)
- C#
- Unity UI System

## How to Run

1. Open the project in Unity Hub
2. Open the main scene:

```
Assets/Scenes/SampleScene.unity
```

3. Press Play

## Future Improvements

- Score system based on distance survived
- Sound effects and music
- Main menu
- Difficulty scaling
- Mobile support

## Author

Created as part of a Unity game development final project by Blanca Altamirano (*WinterBelle Studios*).
