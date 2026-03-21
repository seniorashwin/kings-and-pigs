# 2D Platformer Prototype (Unity 6)

## Project Overview

This is a micro 2D platformer prototype built in Unity 6 to demonstrate core gameplay systems, enemy AI behavior, and animation-driven logic.

The project focuses on building clean, modular systems rather than full game polish. It serves as a technical showcase of player mechanics, enemy interactions, and scene transitions.

---

## Implemented Systems

### Player System

* Horizontal movement using `Rigidbody2D.linearVelocity`
* Jump with grounded detection
* Attack system with animation-timed hitbox
* Damage system with:

  * Invulnerability frames
  * Knockback response
* Animator-driven states:

  * Idle
  * Run
  * Jump / Fall / Land
  * Attack
  * Hit

---

### Enemy AI (Pig)

* Patrol behavior with timed direction switching
* Idle pause at patrol endpoints
* Player detection using trigger collider
* Repeated attack system with cooldown
* Animation-driven attack execution
* Proper sprite and collider flipping:

  * Detection collider
  * Attack hitbox

---

### Combat System

* Event-based hit detection (animation events)
* No continuous polling in Update
* Clean separation between:

  * Hit detection
  * Damage processing
  * Animation control

---

### Door & Scene Transition System

* Door-based level transitions
* Opening and closing animations
* Scene loading triggered via animation events
* Player control disabled during transition

---

## Technical Details

* Engine: Unity 6
* Input: New Input System
* Physics: Rigidbody2D (`linearVelocity`)
* Architecture:

  * Animator-driven state control
  * Event-based interactions
  * Minimal Update-based logic
* Focus on deterministic behavior (no unstable state loops)

---

## Known Issues

### 1. Player Death System (Incomplete)

* Death animation triggers but is not fully stable
* Animation may freeze on the first frame
* Death state is not yet a true terminal state
* Input and animator control are not fully isolated during death

**Status:** Identified, requires refactor

---

### 2. Player Hit Reaction (Needs Polish)

* Hit animation works correctly
* Invulnerability is functional
* Transition back to locomotion needs refinement
* Knockback tuning not finalized

---

### 3. Scene Transition Polish (Partial)

* Door system works and loads scenes
* Player positioning and transition flow need improvement
* Entry/exit consistency not finalized

---

## Scope & Limitations

This project is intentionally scoped as a **micro prototype**.

Not included:

* UI (health bars, menus)
* Audio system
* Save/load or checkpoint system
* Advanced level design
* Camera effects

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
* Debugging and handling of state conflicts
* Clean system structuring for small-scale games

---

## Status

Work in progress. Core gameplay loop is functional, with remaining focus on:

* Finalizing player death system
* Polishing transitions
* Refining hit reactions

```
```
