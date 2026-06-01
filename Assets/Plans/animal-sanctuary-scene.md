# Project Overview
- Game Title: Animal Sanctuary: Perspective Adoption
- High-Level Concept: An immersive 3D sanctuary where players select and "adopt" animals using perspective-shifting mechanics. Objects change their physical size based on their visual projection, inspired by Superliminal.
- Players: Single-player
- Inspiration / Reference Games: Superliminal
- Tone / Art Direction: Low-poly, whimsical, bright, and natural.
- Target Platform: PC
- Screen Orientation / Resolution: Landscape 1920x1080
- Render Pipeline: URP

# Game Mechanics
## Core Gameplay Loop
1. **Explore**: Move around a meadow to find animals.
2. **Focus**: Look at an animal to "focus" on it, making it grow slightly to stand out.
3. **Grab & Scale**: Pick up the animal. Move the camera to project it onto different surfaces, changing its actual physical scale.
4. **Adopt**: Drop the animal onto a central pedestal to finalize adoption and view its NFT metadata.

## Controls and Input Methods
- **WASD**: Movement
- **Mouse**: Look / Aim
- **Left Click / E**: Pick up / Drop animal
- **Escape**: Pause / Unlock Cursor

# UI
- **Crosshair**: Simple dot for aiming.
- **Selection Circle**: A circular reticle that appears/pulses when focusing on an animal.
- **Animal Info Card**: A panel appearing after adoption showing:
    - Species Name
    - Rarity (Common, Rare, Epic)
    - Scale Multiplier
    - "Adopt" button

# Key Asset & Context
- **Animals (ithappy)**: `Tiger_001`, `Dog_001`, `Kitty_001`, `Chicken_001`, `Deer_001`.
- **Environment (PolyRonin)**: `Pine` trees, `Rock` prefabs, `Ground` prefab.
- **Scripts**:
    - `AnimalData.cs`: Holds species, rarity, and base scale.
    - `SanctuaryInteractor.cs`: Enhanced perspective scaling with focus logic.
    - `AdoptionPedestal.cs`: Detects when an animal is placed on it.
    - `SanctuaryUI.cs`: Manages the info card and focus UI.

# Implementation Steps
1. **Scene Setup**:
    - Create a new scene `AnimalSanctuary`.
    - Place a large ground using `Ground.prefab`.
    - Surround the area with `Pine` trees and `Rocks` to form a meadow boundary.
    - Add a central "Adoption Pedestal" (Cylinder with glowing material).
2. **Animal Configuration**:
    - Spawn the 5 animals at random positions.
    - Attach `Rigidbody`, `Collider`, and `AnimalData` to each.
    - Ensure their `Animator` is set to loop "Idle" or "Walk" animations.
3. **Player & Interaction Logic**:
    - Set up the First Person Player (using existing `PlayerController` or similar).
    - Implement `SanctuaryInteractor`:
        - Raycast to find animals.
        - Handle the "Focus" state (smooth scaling while looking).
        - Implement the Superliminal scaling while grabbed (Scale = Distance / InitialDistance).
4. **Adoption System**:
    - Create `AdoptionPedestal` script.
    - Trigger an event when an `AnimalData` object is released within the pedestal's trigger zone.
5. **UI Implementation**:
    - Create a Canvas with a Crosshair, Selection Circle, and the Info Card.
    - Connect `SanctuaryUI` to the interactor and pedestal events.
6. **Polishing**:
    - Add auras/particles for rare animals.
    - Ensure animals don't clip through the ground when dropped.

# Verification & Testing
- **Test Case 1**: Grab an animal and point at a far wall. Verify it becomes huge.
- **Test Case 2**: Drop a huge tiger onto the pedestal. Verify the UI displays the correct data and scale.
- **Test Case 3**: Verify that "Focusing" (looking at) an animal causes a smooth visual feedback (circle or slight growth).
