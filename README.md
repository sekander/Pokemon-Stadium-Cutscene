# Pokémon Championship Cinematic Director

A Unity-based multi-camera broadcast system for creating professional sports-style cinematic sequences, featuring timeline-driven animations, particle effects, and synchronized dialogue.

## 🎥 Project Overview

This system simulates a professional sports broadcast for Pokémon championship introductions, coordinating multiple cameras, dialogue sequences, and visual effects to create polished cinematic presentations.

## ✨ Features

### 🎬 Timeline Animation System
- JSON-driven dialogue sequences with triggerable events
- Typewriter text effects with adjustable speed and skip functionality
- Auto-advance system with configurable delays
- Event-driven callbacks for animation synchronization

### 📹 Multi-Camera Management
- Three-camera setup: main stadium view + two picture-in-picture (PIP) angles
- Smooth transitions between 12+ preset camera positions
- Real-time camera switching with hotkey controls
- Orbital camera movement with mouse/keyboard input

### 🎆 Visual Effects
- Physics-based confetti particle system with gravity, rotation, and velocity
- Adjustable particle parameters (strength, angle spread, rotation speed)
- Automatic memory management and cleanup
- Timeline-triggered particle explosions at narrative climaxes

### 🎮 Director Controls
- Hotkey-based real-time control during playback
- Pause, resume, restart, and speed adjustment
- Camera freeze for perfect framing
- Manual camera override options

## 🛠 Technical Implementation

### Core Systems

1. **VNController (Visual Novel Controller)**
   - Dialogue tree management with JSON serialization
   - Typewriter text animation coroutines
   - Input handling (space to continue, R to restart, C to clear)
   - Auto-advance with configurable timing

2. **CameraOrbitAroundPoint**
   - Professional orbital camera with preset management
   - Smooth transitions between camera positions
   - Mouse/keyboard controls for manual operation
   - Real-time target following for dynamic framing

3. **ConfettiLauncher**
   - Sprite-based particle system with physics simulation
   - Configurable launch parameters
   - Automatic cleanup and memory management

4. **GameManager**
   - Scene choreography and timing coordination
   - Multi-dialogue stream synchronization
   - Event sequencing for cinematic presentation

### 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── VNController.cs          # Main dialogue system controller
│   ├── CameraOrbitAroundPoint.cs # Cinematic camera system
│   ├── ConfettiLauncher.cs      # Particle effects system
│   ├── GameManager.cs           # Scene choreography
│   ├── SceneChange.cs           # Scene management
│   └── FollowCamera.cs          # UI billboarding
├── Prefabs/                     # Reusable components
├── JSON/                        # Dialogue data files
└── Sprites/                     # Confetti and UI assets
```

## 🚀 Setup Instructions

1. **Clone the repository**
   ```bash
   git clone [repository-url]
   ```

2. **Open in Unity**
   - Requires Unity 2021.3 or later
   - TextMeshPro package installed

3. **Configure your scene**
   - Add VNController to your dialogue canvas
   - Set up CameraOrbitAroundPoint for cinematic shots
   - Configure ConfettiLauncher with your sprite assets
   - Create JSON dialogue files following the DialogueData format

4. **Run the scene**
   - Press Space to advance dialogue
   - Use R to restart the sequence
   - Press 1, 2, 3 for camera presets
   - Use O to toggle orbit, L to lock position

## 🎮 Controls

| Key | Function |
|-----|----------|
| Space | Advance dialogue / Skip typing |
| R | Restart dialogue sequence |
| C | Clear text display |
| 1, 2, 3 | Switch to camera presets |
| O | Toggle orbital camera movement |
| L | Lock/unlock orbit position |
| F | Freeze/unfreeze camera |
| WASD/QE | Move orbit center |
| Right Click + Drag | Manual camera orbit |

## 🔧 Customization

### Adding Camera Presets
Edit the `presets` array in `CameraOrbitAroundPoint.cs`:
```csharp
public CameraPreset[] presets = new CameraPreset[]
{
    new CameraPreset()
    {
        presetName = "PlayerView",
        hotkey = KeyCode.Alpha1,
        targetTransform = null, // Assign your transform here
        distance = 10f,
        horizontalAngle = 0f,
        verticalAngle = 30f
    }
    // Add more presets as needed
};
```

### Custom Particle Effects
Configure `ConfettiLauncher.cs`:
- Add your sprites to `yourConfettiImages`
- Adjust `shootDirection`, `strength`, and `angleSpread`
- Modify `gravity` and `rotationSpeed` for different physics

### Dialogue Sequences
Create JSON files with your narrative structure and load them at runtime:
```csharp
vnController.LoadJsonFromString(jsonString);
vnController.StartDialogue("start_node_id");
```

## 📈 Performance Notes

- Particle system includes automatic cleanup for large confetti bursts
- Dialogue system uses coroutines for non-blocking text animation
- Camera transitions use lerp smoothing for fluid movement
- JSON parsing optimized for runtime dialogue changes

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

## 📄 License

This project is available for personal and educational use. See LICENSE file for details.

## 👤 Author

Nahid Sekander  
sekander@protonmail.com  
GitHub: [sekander](https://github.com/sekander)

---
