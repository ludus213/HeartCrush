# HeartCrush Project Technical Overview

This document provides a technical overview of the "HeartCrush" Unity project structure and core scripts. It is intended for developers setting up and working with the project in the Unity Editor.

## Project Structure

The project follows a clean, organized structure within the `Assets/_Project/` directory to make assets easy to find and manage.

-   **`_Project/Scripts/`**: Contains all C# scripts, organized by functionality.
    -   `Player/`: Scripts related to the player character (`PlayerController`).
    -   `Abilities/`: Scripts for player abilities (`LovePulse`, `EmpathyBeam`, `DashBreakable`).
    -   `Enemies/`: Scripts for enemy AI and state (`EmotionState`).
    -   `Gameplay/`: Scripts for interactive gameplay elements (`FragmentOfLove`).
    -   `System/`: Core system scripts (`SaveManager`, `GameData`).
-   **`_Project/Sprites/`**: A placeholder folder for all 2D sprite assets.
-   **`_Project/Audio/`**: A placeholder folder for sound effects and music.
-   **`_Project/Scenes/`**: A placeholder folder for all game scenes.

## Core Scripts and Setup Guide

### 1. Player Setup (`PlayerController.cs`)

To create the player character:
1.  Create an empty GameObject and name it "Player".
2.  Add a `Rigidbody2D` and a `CapsuleCollider2D` (or `BoxCollider2D`).
3.  Attach the `PlayerController.cs` script to the "Player" GameObject.
4.  **Crucially, set the player's Tag to "Player"**. This is required for interactions like collecting items.
5.  **Configure the script's public fields in the Inspector:**
    -   `Move Speed`, `Jump Force`, `Dash Speed`: Adjust these values to fine-tune the character's movement feel.
    -   `Ground Check`: Create an empty child GameObject, position it at the player's feet, and assign this transform to the `Ground Check` field. This is used to determine if the player is on the ground.
    -   `Ground Layer`: Create a new Physics Layer named "Ground". Assign this layer to all your level geometry (platforms, floors). In the `PlayerController` component, select this "Ground" layer for the `Ground Layer` mask.

### 2. Abilities

The player's abilities are designed to be modular components.

-   **`LovePulse.cs`**: Attach this to a child GameObject on the player. Configure the `Pulse Radius` and `Enemy Layer`. To use the ability, call the `TriggerPulse()` method from another script or an animation event.
-   **`EmpathyBeam.cs`**: Attach to a child GameObject representing the beam's origin. Call `FireBeam()` to use it.
-   **`DashBreakable.cs`**: Attach this script to any environmental object (like a cracked wall) that the player should be able to destroy by dashing. The object must have its own `Collider2D`.

### 3. Enemy Setup (`EmotionState.cs`)

To create a basic enemy:
1.  Create a GameObject for your enemy.
2.  Add a `Collider2D`.
3.  Attach the `EmotionState.cs` script.
4.  Set its `Default State` in the inspector (e.g., `Hostile`).
5.  **Place the enemy on a new Layer named "Enemy"** so that abilities like `LovePulse` can specifically target it.

### 4. Collectibles (`FragmentOfLove.cs`)

To create a "Fragment of Love" collectible:
1.  Create a GameObject for the fragment.
2.  Add a `Collider2D` and **ensure `Is Trigger` is checked**.
3.  Attach the `FragmentOfLove.cs` script.
4.  (Optional) Assign a particle effect Prefab to the `Collection Effect` field to be played on pickup.

### 5. Save System (`SaveManager.cs`)

The save system is designed to be self-managing.
1.  In your project's first scene (e.g., a main menu or splash screen), create an empty GameObject and name it "SaveManager".
2.  Attach the `SaveManager.cs` script to it.
3.  That's it. The `SaveManager` is a singleton that will persist across all scenes. It automatically loads data on startup and can be accessed from any script via `SaveManager.Instance` to save progress. For example, to add a collected fragment, another script could call:
    ```csharp
    SaveManager.Instance.AddLoveFragment(1);
    ```
