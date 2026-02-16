# Mundane Transit Activities

A fast-paced mobile microgame collection set in NYC's subway system. Built in Unity during CMU's National High School Game Academy (NHSGA), Summer 2025, for the Original Game Round (3 weeks). After receiving a glitched MetroCard from a broken machine, players experience the chaos of the subway through rapid-fire mini-games lasting 5-10 seconds each. Touchscreen only.

[Play the game on itch.io](https://danielc87.itch.io/mta)

## Features

- **22 Unique Microgames**: Card swiping, bug stomping, crowd dodging, guitar strumming, slot machines, rhythm battles, and more, all based on real NYC subway scenarios.
- **Multiple Input Types**: Single finger tap/drag, two-finger gestures, and motion/gyroscope controls.
- **Progressive Difficulty**: Game speed increases ~5% every 5 microgames, capping at 2.8x. Players start with 4 lives.
- **Subway Line Structure**: Each line contains 20 microgames ending with a boss encounter. Includes tutorial, story, and endless modes.
- **FMOD Audio**: Contextual sound design with dynamic music, train door effects, and per-microgame audio events.

## How It Works

1. **Start**: Player receives a glitched MetroCard and boards a subway line.
2. **Train Doors Close**: Random posters and characters display between stations.
3. **Doors Open**: A microgame loads with an input icon (one finger, two fingers, or gyro) and an action word (SWIPE, TAP, DODGE, etc.).
4. **Play**: Complete the microgame within the time limit. Fail and lose a life.
5. **Repeat**: After 20 microgames, face the line's boss. Lose all 4 lives and it's game over.

## Project Structure

```
Assets/
├── Scripts/
│   ├── GameManager.cs              # Singleton managing game flow, scoring, difficulty, and transitions
│   ├── SingleMicrogameManager.cs   # Base controller for all microgames (timer, win/loss, input type)
│   ├── CardSwipe/                  # Drag transit card through reader
│   ├── NoTouchDog/                 # Avoid petting the service animal (survival-based)
│   ├── BugStomp/                   # Tap moving insects
│   ├── CrowdDodge/                 # Navigate through commuters (physics-based drag)
│   ├── EpicSaxBattle/              # Rhythm game - tap falling notes
│   ├── StrumMicrogame/             # Two-finger guitar strum
│   ├── SlotGame/                   # Pull handle, match 3-of-a-kind
│   ├── Duel/                       # Tap targets as they appear
│   ├── ClimbSomething/             # Gyroscope/joystick platforming
│   ├── StealWallet/                # Drag wallet to goal zone
│   ├── VendingMachine/             # Swipe card + press button combo
│   ├── Captcha/                    # Select correct answer from buttons
│   ├── Boba/                       # Guide straw into bubble tea
│   ├── Draw/                       # Draw/paint on screen
│   ├── Trash/                      # Tap falling trash items
│   ├── VampireSPot/                # Identify the vampire in a crowd
│   └── ...                         # Additional microgames
├── Scenes/
│   ├── StartScene.unity            # Main menu
│   ├── TestLevelScene.unity        # Primary gameplay scene
│   └── TutorialScene.unity         # Guided tutorial
├── ScriptableObjects/
│   └── SubwayLine.cs               # Defines subway routes, microgame order, and difficulty settings
├── Prefabs/                        # Reusable game objects (each microgame is a self-contained prefab)
├── Sprites/                        # 2D artwork and UI
├── Animations/                     # Character and UI animations
├── SubwayLines/                    # ScriptableObject instances (StatenIslandLine, EndlessShuffle, etc.)
└── Plugins/FMOD/                   # Audio system
```

## Core Scripts

### GameManager.cs
Singleton orchestrating the game loop. Manages scoring, lives (4 by default), train door animations, difficulty scaling, poster/character displays between stations, and transitions between microgames. Handles tutorial mode with dialogue progression.

### SingleMicrogameManager.cs
Base controller attached to every microgame prefab. Manages the timer (default 7 seconds), tracks win/loss state, and defines the input type. Microgame scripts interact with it through two key members:
- `SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(bool didPlayerWin)` - signals game completion.
- `SingleMicrogameManager.MicrogameSingleton.isGameplayActive` - returns true when doors are open and gameplay is active.

### SubwayLine.cs (ScriptableObject)
Defines each subway route: number of microgames before the boss, difficulty ramp rate, whether order is randomized or sequential, and references to microgame prefabs.

## Adding New Microgames

1. Create a folder in `Assets/Scripts/YourMicrogameName/`.
2. Create an empty GameObject at (0,0,0) as the parent and add the `SingleMicrogameManager` component.
3. Configure settings in the inspector (timer, input type, default win state).
4. In your scripts, use `SingleMicrogameManager.MicrogameSingleton` to check `isGameplayActive` and call `triggerMicrogameEnd()`.
5. Do not include cameras or event systems in your prefab.
6. Add the prefab to a SubwayLine ScriptableObject.

## Requirements

- Unity 2022.3+
- FMOD Studio (audio)
- iOS or Android SDK for building

## Setup

1. Clone the repository.
2. Open in Unity 2022.3+.
3. Ensure the FMOD plugin is configured.
4. Open `StartScene.unity` and build for your target mobile platform.

## Credits

Made during CMU's National High School Game Academy, Summer 2025 (Original Game Round).

- **Daniel Cai** - Programmer / Producer
- **Ezra Bierman** - Programmer
- **Cooper Panaro** - Programmer
- **Keira Zhang** - Artist
- **Jay Pearse** - Artist
- **Janani Satish** - Sound Designer
