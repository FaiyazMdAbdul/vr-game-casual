# VR Logistics Challenge - Scene Setup Guide

## 1. Basic Scene Setup

### XR Origin Setup
1. Create empty GameObject, name it "XR Origin"
2. Add `XROrigin` component
3. Add child GameObject "Camera Offset"
4. Under Camera Offset, add "Main Camera" with `TrackedPoseDriver` component
5. Add two child objects to XR Origin:
   - "LeftHand Controller" - Add `XRController` (Left)
   - "RightHand Controller" - Add `XRController` (Right)

### Hand Visualization & Punch Detection
1. On each controller, add child GameObject "Hand" 
2. Add a sphere collider to "Hand" (radius 0.15, SET AS TRIGGER)
3. Add `PunchDetector` script to the "Hand" object (not the controller)
4. Set `controller` reference to the parent XRController component
5. Make sure obstacles have colliders (not triggers)

## 2. Game Management Setup

### Game Manager
1. Create empty GameObject "GameManager" 
2. Add `GameManager` script
3. Configure obstacle settings:
   - Session Duration: 120 seconds
   - Obstacle Speed: 5
   - Min/Max Spawn Intervals: 0.5-2 seconds

### Score System
1. Create empty GameObject "ScoreSystem"
2. Add `ScoreSystem` script
3. Configure scoring:
   - Base Score: 10
   - Penalty: -5
   - Combo Multipliers: [1,1,2,3,4,5]

### Dodge Detection  
1. Add `DodgeDetector` script to Main Camera
2. Set Dodge Threshold: 0.3
3. Set Dodge Radius: 2.0

## 3. Obstacle Setup

### Create Obstacle Prefabs
1. Create Cube primitive
2. Scale to (0.3, 0.3, 0.3)
3. Add `Obstacle` script
4. Add `Rigidbody` (set IsKinematic = true)
5. Add `Collider` (set IsTrigger = true)
6. Set Layer to "Obstacles" (create new layer)
7. Save as Prefab in Application/Prefabs/

### Spawn Points
1. Create empty GameObjects around the player (5-8 positions)
2. Position them 8-10 units away from center
3. Name them "SpawnPoint_01", "SpawnPoint_02", etc.
4. Assign all spawn points to GameManager's spawnPoints array

## 4. UI Setup

### Canvas Setup
1. Create Canvas (World Space)
2. Set Canvas Distance: 2 units from camera
3. Scale: (0.001, 0.001, 0.001)
4. Add `UIManager` script to Canvas

### UI Elements
Create these child objects under Canvas:

**Score Display:**
- TextMeshPro object "ScoreText"
- Position: Top center
- Text: "Score: 0"

**Combo Display:**
- TextMeshPro object "ComboText" 
- Position: Center
- Initially disabled

**Timer Display:**
- TextMeshPro object "TimerText"
- Position: Top right
- Text: "02:00"

**End Screen Panel:**
- Panel object "EndScreenPanel"
- Add child TextMeshPro "FinalScoreText"
- Add child TextMeshPro "StatsText" 
- Add child Button "RestartButton"
- Initially disabled

## 5. Environment Setup (Sprint 1 - Simple)

### Background
1. Create 360° skybox material or use simple gradient
2. For quick testing, create large sphere around scene
3. Apply simple texture (cargo hold, ship deck, warehouse)

### Lighting
1. Set ambient lighting to match environment theme
2. Add main directional light
3. Consider adding particle effects for atmosphere

## 6. Layer Configuration

Create these layers:
- Default (0) - General objects
- Obstacles (8) - All obstacle objects  
- UI (9) - UI elements
- Player (10) - Player components

Set Physics collision matrix:
- Obstacles can collide with Player
- UI doesn't collide with anything

## 7. Final Configuration

### GameManager References
- Drag obstacle prefabs to obstaclePrefabs array
- Drag spawn point objects to spawnPoints array

### UIManager References  
- Assign all UI TextMeshPro components
- Assign EndScreenPanel and RestartButton

### Testing Checklist
- [ ] VR controllers track properly
- [ ] Obstacles spawn and move toward player  
- [ ] Punching destroys obstacles
- [ ] Dodging (head movement) clears obstacles
- [ ] Score updates correctly
- [ ] Combo system works
- [ ] Timer counts down
- [ ] End screen appears after 2 minutes
- [ ] Restart button works

## Quick Start Template Scene

For fastest setup, use this hierarchy:

```
Scene Root
├── XR Origin
│   ├── Camera Offset  
│   │   └── Main Camera (TrackedPoseDriver, DodgeDetector)
│   ├── LeftHand Controller (XRController, PunchDetector)
│   └── RightHand Controller (XRController, PunchDetector)  
├── GameManager (GameManager script)
├── ScoreSystem (ScoreSystem script)
├── UI Canvas (UIManager script)
│   ├── ScoreText (TextMeshPro)
│   ├── ComboText (TextMeshPro) 
│   ├── TimerText (TextMeshPro)
│   └── EndScreenPanel
├── SpawnPoints (Empty parent)
│   ├── SpawnPoint_01
│   ├── SpawnPoint_02
│   └── ... (5-8 total)
└── Environment (Simple sphere or skybox)
```