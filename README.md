# 2D Platformer Prototype (Unity 6)

## Project Overview

This is a micro 2D platformer prototype built in Unity 6 to demonstrate core gameplay systems, enemy AI behavior, and animation-driven logic.

The project focuses on building clean, modular systems rather than full game polish. It serves as a technical showcase of player mechanics, enemy interactions, health, and door-based scene transitions.

---

## Controls

| Action | Keyboard / Mouse | Gamepad |
| --- | --- | --- |
| Move | `A` / `D` or Left / Right arrows | Left stick, D-pad |
| Jump | `Space` | South button |
| Attack | `Enter` or Left mouse button | West button |

The Input System asset also defines `Look`, `Interact`, `Crouch`, `Previous`, `Next`, `Sprint` and a `UI` action map, which are not wired to gameplay yet.

---

## Implemented Systems

### Player System

* Horizontal movement using `Rigidbody2D.linearVelocity`
* Input handled through the New Input System via the generated `PlayerInputActions` wrapper
  * `Move` polled as a value action
  * `Jump` and `Attack` handled through action callbacks
* Ground detection using collision contacts against the `Ground` layer (with contact-normal checks)
* Jump, fall and land flow with landing handled by animation events
* Attack system with animation-timed hitbox; movement is locked while attacking
* Health and damage system (`PlayerHealth`):
  * 3 max health
  * Invulnerability window after taking damage
  * Knockback response and hurt state
  * `Heal`, `ResetHealth`, and `OnHealthChanged` / `OnDamaged` / `OnDied` events
  * Dead state blocks movement, jumping, attacking and further damage
* Top-left health bar (`PlayerHealthBar`) built at runtime with the `Live Bar` backing sprite and heart icons, driven by `PlayerHealth` events
* Animator-driven states:
  * Idle
  * Run
  * Jump / Fall / Land
  * Attack
  * Hit
  * Dead
  * DoorIn / DoorOut
* One-shot clips (`Attack`, `Hit`, `Dead`, `DoorIn`, `DoorOut`) do not loop; death and hit hold their final frame

### Enemy AI (Pig)

* Patrol behavior with timed direction switching and idle pauses at patrol endpoints
* Ledge and wall raycasts turn the enemy around at platform edges or walls
* Player detection using a trigger collider
* Repeated attack system with cooldown
* Animation-driven attack execution
* Hit stun that interrupts attacks
* Death handling:
  * Stops patrol and physics
  * Disables colliders
  * Plays `pig_Dead` and destroys the object after a short delay
* Proper sprite and collider flipping:
  * Sprite renderer
  * Detection collider
  * Attack hitbox

### Combat System

* Animation-event hitbox activation (`EnableHitbox` / `DisableHitbox`)
* Hit triggers (not per-frame damage polling)
* Clean separation between:
  * Hit detection
  * Damage processing
  * Animation control
* Enemy attack passes knockback direction to `PlayerHealth.TakeDamage`

### Door & Scene Transition System

* Entry (spawn) doors open automatically and play the player `DoorOut` animation
* Exit doors trigger on player overlap, play the player `DoorIn` animation, and load `targetScene`
* Scene loading is triggered from the door opening animation event (`OnDoorOpened`)
* Player control is locked during the transition and restored from the door animation event (`OnDoorClosed`)
* The Level 1 exit door is configured to load `Level2`

### Camera

* `CameraFollow` smoothly follows the player in X and Y using `Vector2.SmoothDamp` in `LateUpdate`
* Snaps to the target on level start, supports an offset and configurable smooth time (`0` for instant follow)

---

## Project Structure

```
Assets/
  Prefabs/
    Player/        Player prefab, animator controller, player animation clips
    PigEnemy/      Pig enemy prefab, animator controller, pig animation clips
    Props/Door/    Door prefab, animator controller, door animation clips
  Scenes/
    Level1.unity   Playable level with Player, enemies and doors
    Level2.unity   Destination scene for the exit door (incomplete setup)
  Scripts/
    CameraFollow.cs
    Player/        PlayerController, PlayerHealth, PlayerHealthBar,
                   PlayerAttackHitbox, PlayerAnim
    Enemy/         EnemyPatrol, EnemyHealth, EnemyAttackHitbox, PlayerDetector
    DoorTransition/DoorTransition.cs
    Input/         PlayerInputActions.inputactions and generated wrapper
  Sprites/         Kings and Pigs sprites (including health bar / heart UI)
```

---

## Technical Details

* Engine: Unity 6 (`6000.3.4f1`)
* Render pipeline: Universal Render Pipeline (2D), with `PixelPerfectCamera` at 16 PPU and 320x180 reference resolution
* Input: New Input System (`com.unity.inputsystem`)
* UI: `com.unity.ugui` runtime overlay canvas for the health bar
* Physics: `Rigidbody2D` with `linearVelocity`
* Architecture:
  * Animator-driven state control
  * Animation-event interactions
  * Event-based health updates
  * Polling only for movement input and animation parameters
* Focus on deterministic behavior (no unstable state loops)

---

## Known Issues / Remaining Work

### 1. Scene Transition Setup Gaps

* Only `Level1` is listed in Build Settings; `Level2` must be added before `SceneManager.LoadScene("Level2")` works in builds
* `Level2` has no Player instance, so no player exists after transitioning
* `Level2`'s Main Camera does not have `CameraFollow` attached
* Player spawn positioning on scene arrival is not implemented

### 2. Death / Respawn Flow (Incomplete)

* Player death state and animation now work, and input/movement/combat are locked while dead
* There is no game-over screen, respawn, or checkpoint flow yet
* `PlayerHealth.ResetHealth()` / `PlayerController.ResetState()` exist but are not called by any scene flow

### 3. Health Bar Limitation

* The health bar layout is built for 3 hearts (matching the `Live Bar` sprite's three slots); increasing `maxHealth` beyond 3 requires updating the bar graphics/layout

### 4. Input Map Cleanup

* Unused actions (`Look`, `Interact`, `Crouch`, `Previous`, `Next`, `Sprint`) and the `UI` map are still present in the Input Actions asset
* Vertical movement input is read but player movement is horizontal only

### 5. Camera

* Follow camera has no bounds clamping, so it can show past the tilemap edges
* No camera shake or room-based framing yet

### 6. Polish

* Enemy and combat timing/tuning are still prototype values
* Door transition polish (entry/exit timing, arrival placement) needs more work

---

## Scope & Limitations

This project is intentionally scoped as a **micro prototype**.

Not included:

* Menus, game-over/respawn UI, pause system
* Audio system
* Save/load or checkpoint system
* Advanced level design
* Camera effects (shake, zoom, room bounds)

The focus is strictly on gameplay systems and interaction logic.

---

## Assets

* Asset Pack: *Kings and Pigs* by Pixel Frog

---

## Purpose

This project demonstrates:

* Core gameplay programming in Unity
* Animator and code integration
* Enemy AI behavior design
* Health, combat and UI feedback systems
* Debugging and handling of state conflicts
* Clean system structuring for small-scale games

---

## Status

Work in progress. Core gameplay loop is functional (movement, combat, enemy AI, health UI, doors, camera follow), with remaining focus on:

* Completing Level 2 scene setup and transition arrival
* Adding death/respawn flow
* Adding camera bounds and transition polish
