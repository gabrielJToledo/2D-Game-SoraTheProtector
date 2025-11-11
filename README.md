# 🎮 Sora The Protector - 2D Roguelike Dungeon Crawler

A production-ready 2D roguelike dungeon game for Android and iOS, built with Unity 6 and C#. Inspired by *Vampire Survivors* with top-down pixel art style and fast-paced gameplay.

---

## 📋 Table of Contents
- [Features](#features)
- [Folder Structure](#folder-structure)
- [Getting Started](#getting-started)
- [Setup Instructions](#setup-instructions)
- [Mobile Build Instructions](#mobile-build-instructions)
- [Game Systems](#game-systems)
- [ScriptableObjects](#scriptableobjects)
- [Extending the Game](#extending-the-game)
- [Performance Optimization](#performance-optimization)

---

## ✨ Features

### Core Gameplay
- ✅ **Procedural Dungeon Generation** - Random rooms connected by corridors using Tilemap
- ✅ **Weapon System** - 4 rarity tiers (Common, Rare, Epic, Legendary) with stat bonuses
- ✅ **Player Stats** - Strength, Agility, and Magic that change based on equipped weapon
- ✅ **Mobile Controls** - Virtual joystick (movement) + attack button
- ✅ **Loot Crates** - Wooden crates containing random weapons
- ✅ **Auto-pickup System** - Automatically equips new weapons and drops old ones

### UI Systems
- ✅ **Home Screen** - Start Game, Unlocked Powers, Options
- ✅ **Stats Panel** - View current stats and equipped weapon
- ✅ **Game HUD** - Health bar, weapon display, stats button
- ✅ **Options Menu** - Audio settings, gameplay preferences
- ✅ **Unlocked Powers** - Persistent progression system

### Technical Features
- ✅ **MVC Architecture** - Clean separation of concerns
- ✅ **Singleton Managers** - GameManager, UIManager, AudioManager, SaveSystem
- ✅ **Save System** - JSON-based persistent data storage
- ✅ **Enemy Spawn Framework** - Ready for enemy implementation
- ✅ **Modular Code** - Easy to extend and maintain

---

## 📁 Folder Structure

```
Assets/
├── Audio/
│   ├── Music/           # Background music tracks
│   └── SFX/             # Sound effects
│
├── Prefabs/
│   ├── Player/          # Player prefab with controller
│   ├── UI/              # UI prefabs (HUD, menus, joystick)
│   ├── Items/           # Weapon pickups, crates
│   ├── Dungeon/         # Room tiles, doors
│   └── Enemies/         # Enemy prefabs (ready for implementation)
│
├── Scenes/
│   ├── HomeScreen.unity # Main menu scene
│   └── GameScene.unity  # Main gameplay scene
│
├── Scripts/
│   ├── Controllers/
│   │   ├── PlayerController.cs      # Player movement, combat, stats
│   │   ├── JoystickController.cs    # Virtual joystick for mobile
│   │   └── AttackButton.cs          # Attack button handler
│   │
│   ├── Managers/
│   │   ├── GameManager.cs           # Game state, scene transitions
│   │   ├── UIManager.cs             # UI panel management
│   │   └── AudioManager.cs          # Music and SFX playback
│   │
│   ├── Data/
│   │   ├── WeaponData.cs            # ScriptableObject for weapons
│   │   ├── PowerData.cs             # ScriptableObject for powers
│   │   ├── PlayerStats.cs           # Player statistics class
│   │   ├── GameSettings.cs          # Settings data structure
│   │   └── WeaponRarity.cs          # Weapon rarity enum
│   │
│   ├── Dungeon/
│   │   ├── DungeonGenerator.cs      # Procedural dungeon creation
│   │   ├── Room.cs                  # Room data structure
│   │   └── DoorController.cs        # Door interaction logic
│   │
│   ├── Items/
│   │   ├── WeaponPickup.cs          # Weapon pickup behavior
│   │   └── Crate.cs                 # Crate opening and loot
│   │
│   ├── UI/
│   │   ├── HomeScreenUI.cs          # Main menu UI
│   │   ├── GameHUD.cs               # In-game HUD
│   │   ├── StatsPanel.cs            # Stats display panel
│   │   ├── OptionsPanel.cs          # Settings menu
│   │   └── UnlockedPowersPanel.cs   # Powers list UI
│   │
│   ├── Enemies/
│   │   ├── BaseEnemy.cs             # Base enemy class
│   │   └── EnemySpawner.cs          # Enemy wave spawner
│   │
│   └── Systems/
│       └── SaveSystem.cs            # JSON save/load system
│
├── ScriptableObjects/
│   ├── Weapons/         # Weapon data assets
│   └── Powers/          # Power data assets
│
└── Sprites/
    ├── Player/          # Player sprites
    ├── Dungeon/         # Tileset for floors, walls
    ├── Items/           # Weapon and crate sprites
    ├── UI/              # UI icons and buttons
    └── Enemies/         # Enemy sprites
```

---

## 🚀 Getting Started

### Prerequisites
- **Unity 2022.3 LTS** or newer (Unity 6 recommended)
- **TextMeshPro** package (should be auto-imported)
- **2D Tilemap Editor** package
- **Mobile build support** (Android/iOS)

### Installation
1. Clone or download this project
2. Open the project in Unity
3. Wait for packages to import
4. Open `Scenes/HomeScreen.unity`
5. Press Play to test

---

## 🛠️ Setup Instructions

### Step 1: Configure Unity Project Settings

#### Player Settings
1. Go to `Edit > Project Settings > Player`
2. Set **Company Name** and **Product Name**
3. Set **Default Orientation** to `Landscape` (recommended for mobile)
4. Under **Other Settings**:
   - Set **Color Space** to `Linear` (better visuals)
   - Enable **Auto Graphics API** for both Android and iOS

#### Quality Settings
1. Go to `Edit > Project Settings > Quality`
2. For mobile optimization:
   - Disable **Shadows** (or use low quality)
   - Set **Texture Quality** to `Full Res`
   - Enable **V-Sync** for Android (disable for iOS)

#### Graphics Settings
1. Ensure **Universal Render Pipeline (URP)** is set up
2. Use the included `UniversalRenderPipelineAsset`

---

### Step 2: Create Tilemap for Dungeon

1. **Create Palette:**
   - Window > 2D > Tile Palette
   - Create new palette named "DungeonPalette"
   - Add your floor, wall, and door tiles

2. **Assign Tiles to DungeonGenerator:**
   - Select the `DungeonGenerator` GameObject in your scene
   - Drag tiles from palette to inspector fields:
     - Floor Tile
     - Wall Tile
     - Door Tile

3. **Create Tilemaps:**
   - Create GameObject > 2D Object > Tilemap > Rectangular
   - Create three tilemaps:
     - `FloorTilemap` (Sorting Layer: 0)
     - `WallTilemap` (Sorting Layer: 1)
     - `DecorationTilemap` (Sorting Layer: 2)

---

### Step 3: Create Weapon ScriptableObjects

1. **Create Weapons:**
   - Right-click in `Assets/ScriptableObjects/Weapons/`
   - Select `Create > SoraTheProtector > Weapon Data`
   - Name it (e.g., "Sword_Common")

2. **Configure Weapon Properties:**
   ```
   Weapon Name: Iron Sword
   Rarity: Common
   Base Damage: 15
   Attack Speed: 1.0
   Attack Range: 1.5
   Strength Bonus: 5
   Agility Bonus: 0
   Magic Bonus: 0
   ```

3. **Create at least 4 weapons** (one of each rarity):
   - Common: Iron Sword (STR +5)
   - Rare: Silver Blade (STR +12, AGI +3)
   - Epic: Crystal Scepter (MAG +20, STR +5)
   - Legendary: Excalibur (STR +25, AGI +10, MAG +10)

---

### Step 4: Set Up Player Prefab

1. **Create Player GameObject:**
   - Create 2D Sprite
   - Add Components:
     - `PlayerController` (script)
     - `Rigidbody2D` (set to Kinematic or Dynamic)
     - `BoxCollider2D` or `CircleCollider2D`
     - `Animator` (create basic animation controller)

2. **Configure PlayerController:**
   - Set initial stats in inspector
   - Create an attack point (empty child GameObject)
   - Assign weapon visual sprite renderer

3. **Save as Prefab** in `Assets/Prefabs/Player/`

---

### Step 5: Create UI Canvases

#### Home Screen UI
1. Create Canvas (Screen Space - Overlay)
2. Add buttons:
   - Start Game → calls `UIManager.OnStartGameButton()`
   - Unlocked Powers → calls `UIManager.ShowUnlockedPowers()`
   - Options → calls `UIManager.ShowOptions()`
3. Attach `HomeScreenUI` script

#### Game HUD
1. Create Canvas for gameplay
2. Add:
   - Health bar (Slider)
   - Weapon icon (Image)
   - Stats button → calls `UIManager.ToggleStatsPanel()`
   - Pause button
3. Attach `GameHUD` script
4. Assign references in inspector

#### Virtual Controls
1. **Create Joystick:**
   - Add Image for background (circle)
   - Add Image for handle (smaller circle)
   - Attach `JoystickController` script
   - Assign background and handle references

2. **Create Attack Button:**
   - Add Button (circular)
   - Attach `AttackButton` script
   - Position bottom-right corner

---

### Step 6: Set Up Managers

1. **Create Empty GameObject** named "GameManager"
   - Add `GameManager` script
   - Set as DontDestroyOnLoad

2. **Create Empty GameObject** named "AudioManager"
   - Add `AudioManager` script
   - Add two `AudioSource` components (music, SFX)
   - Assign audio clips

3. **Create Empty GameObject** named "SaveSystem"
   - Add `SaveSystem` script

4. **Create Empty GameObject** named "UIManager"
   - Add `UIManager` script
   - Assign all UI panel CanvasGroups

---

## 📱 Mobile Build Instructions

### Android Build

1. **Install Android Build Support:**
   - Unity Hub > Installs > Add Modules
   - Select Android Build Support + SDK & NDK

2. **Configure Build Settings:**
   - File > Build Settings
   - Switch Platform to Android
   - Set Texture Compression: ASTC
   - Set Minimum API Level: Android 7.0 (API 24)

3. **Player Settings:**
   - Set Package Name: `com.yourcompany.soratheprotector`
   - Set Version: `1.0`
   - Set Version Code: `1`
   - Disable Multi-threaded Rendering (for compatibility)
   - Set Scripting Backend: IL2CPP (better performance)
   - Set Target Architectures: ARMv7 + ARM64

4. **Build:**
   - Click `Build` or `Build and Run`
   - Choose output folder
   - Wait for build to complete

### iOS Build

1. **Install iOS Build Support:**
   - Unity Hub > Installs > Add Modules
   - Select iOS Build Support

2. **Configure Build Settings:**
   - File > Build Settings
   - Switch Platform to iOS
   - Set Target SDK: Device SDK

3. **Player Settings:**
   - Set Bundle Identifier: `com.yourcompany.soratheprotector`
   - Set Version: `1.0`
   - Set Build Number: `1`
   - Set Target Minimum iOS Version: `13.0`
   - Set Architecture: ARM64

4. **Build:**
   - Click `Build`
   - Choose output folder
   - Open generated Xcode project
   - Build and deploy from Xcode

---

## 🎯 Game Systems

### Weapon System
- **WeaponData ScriptableObjects** define weapon properties
- **Rarity affects:**
  - Stat bonuses (higher rarity = better stats)
  - Visual color (Common=Gray, Rare=Blue, Epic=Purple, Legendary=Gold)
  - Drop chance in crates
- **Auto-swap:** Picking up a weapon drops the current one

### Stats System
- **Strength:** Increases physical damage (1% per point)
- **Agility:** Increases movement speed (0.05 units per point)
- **Magic:** Affects spell damage (for future magic system)

### Dungeon Generation
- **Procedural:** Each run creates a new dungeon
- **Room-based:** 8 random rooms connected by L-shaped corridors
- **Populated with:**
  - 3 crates per room
  - 2 enemy spawn points per room
  - Doors connecting corridors to rooms

### Save System
- **Settings saved:** Audio, graphics, gameplay preferences
- **Powers saved:** Unlocked abilities persist across runs
- **Location:** `Application.persistentDataPath`
- **Format:** JSON files

---

## 🔧 ScriptableObjects

### Creating Weapons
```csharp

Weapon Name: Staff of Destruction
Rarity: Legendary
Base Damage: 40
Attack Speed: 0.8
Attack Range: 3.0
Strength Bonus: 10
Agility Bonus: 5
Magic Bonus: 30
Description: Ancient staff imbued with destructive magic.
```

### Creating Powers
```csharp

Power Name: Vitality
Power ID: power_vitality_01
Description: Increases maximum health
Health Increase: 50
Is Unlocked: false
Level: 1
```

---

## 🔨 Extending the Game

### Adding New Enemies
1. Create new class inheriting from `BaseEnemy`
2. Override `AttackTarget()` for custom behavior
3. Create prefab with sprite + animator
4. Add to `EnemySpawner` enemy prefabs array

### Adding New Weapons
1. Create `WeaponData` ScriptableObject
2. Assign sprite and configure stats
3. Add to crates' possible weapons array

### Adding Special Abilities
1. Create `PowerData` ScriptableObject
2. Add power logic in `PlayerController`
3. Powers automatically appear in Unlocked Powers menu when unlocked

### Adding New Rooms
1. Modify `DungeonGenerator` room count
2. Adjust room size ranges
3. Add room templates (future feature)

---

## ⚡ Performance Optimization

### Mobile Optimization Tips

1. **Reduce Draw Calls:**
   - Use Sprite Atlases
   - Batch similar sprites
   - Use Static Batching for non-moving objects

2. **Object Pooling:**
   - Pool weapons, enemies, particles
   - Avoid instantiate/destroy in gameplay

3. **Texture Compression:**
   - Use ASTC for Android
   - Use PVRTC for iOS
   - Reduce texture sizes (max 1024x1024)

4. **Physics Optimization:**
   - Use CircleCollider2D where possible
   - Reduce fixed timestep if needed
   - Disable collision detection for background objects

5. **Audio:**
   - Use compressed audio (Vorbis)
   - Limit simultaneous sounds
   - Use audio mixers

---

## 🎨 Art Assets (Placeholder Guide)

### Player Sprite
- Size: 32x32 or 64x64 pixels
- 4-directional or 8-directional sprites
- Animations: Idle, Walk, Attack, Hit, Death

### Weapons
- Size: 16x16 or 32x32 pixels
- Simple silhouettes
- Color-coded by rarity

### Tiles
- Floor: 16x16 pixels
- Walls: 16x16 pixels
- Doors: 16x32 pixels

### UI
- Buttons: 128x128 pixels minimum
- Joystick: 256x256 pixels
- Icons: 64x64 pixels

---

## 📝 Testing Checklist

- [ ] Player movement responds to joystick
- [ ] Attack button triggers attack animation
- [ ] Crates open and spawn weapons
- [ ] Weapons auto-equip on pickup
- [ ] Stats panel shows correct values
- [ ] Health bar updates when taking damage
- [ ] Dungeon generates without errors
- [ ] Doors open when player approaches
- [ ] Settings save and load correctly
- [ ] Audio plays for all actions
- [ ] Game builds for Android without errors
- [ ] Game builds for iOS without errors

---

## 🐛 Common Issues & Solutions

### Issue: Joystick not responding
- **Solution:** Ensure Canvas is set to "Screen Space - Overlay"
- Check that JoystickController has references assigned

### Issue: Weapons not spawning from crates
- **Solution:** Assign weapon prefab to Crate script
- Add weapon ScriptableObjects to crate's possible weapons array

### Issue: Dungeon not generating
- **Solution:** Assign all tilemap references in DungeonGenerator
- Ensure tiles are assigned in inspector

### Issue: Save system not working
- **Solution:** Check Application.persistentDataPath permissions
- Verify JSON serialization in SaveSystem

---

## 📚 Additional Resources

- [Unity 2D Documentation](https://docs.unity3d.com/Manual/2D.html)
- [Universal Render Pipeline](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest)
- [Mobile Input Documentation](https://docs.unity3d.com/Manual/MobileInput.html)
- [ScriptableObjects Guide](https://unity.com/how-to/architect-game-code-scriptable-objects)

---

## 📄 License

This project is provided as-is for educational and commercial use.

---

## 🎮 Credits

**Game:** Sora The Protector  
**Engine:** Unity 6  
**Architecture:** MVC with Singleton Managers  
**Inspired by:** Vampire Survivors

---

**Ready to build your roguelike adventure! 🚀**
