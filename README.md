# 3D Roll-A-Ball Game (Unity Engine)

## About The Project
A 3D physics-based arcade game developed in **Unity** using **C#**. The project implements core game development paradigms, including 3D rigid-body kinematics, vector math for AI pathfinding, trigger event handling, and a dynamic third-person camera tracking system.

## Core Gameplay Mechanics
1. **Physics-Based Movement:** The player controls a 3D sphere using `Rigidbody.AddForce()`, responding to real-time keyboard inputs (`W, A, S, D`) mapped through Unity's input manager.
2. **Dynamic 3D Camera-Man:** A custom `CameraFollow` script tracks the player's transform coordinates in `LateUpdate()`, maintaining a locked positional offset to smoothly follow the ball without rotating wildly.
3. **Trigger Event Collection:** Collectible cubes feature adjusted box colliders set to `Is Trigger`, allowing the player to absorb/disable them upon collision.
4. **AI Chasing Mechanics:** The enemy ball utilizes vector normalization (`Vector3.normalized`) to compute a constant directional force vector pointing from the enemy's position directly to the player's live transform, creating an active tracking threat.
5. **Game Over Condition:** Hard collision tracking (`OnCollisionEnter`) detects contact between the enemy and the player, instantly executing `Destroy(gameObject)` to terminate the session.

## Gameplay Demonstration (Screen Recording)


https://github.com/user-attachments/assets/9b52edfc-660d-4041-882f-d8d12bce0f83



## App Walkthrough & Screenshots

### 1. 3D Arena Setup

<img width="1917" height="1078" alt="Screenshot 2026-12-21 035248" src="https://github.com/user-attachments/assets/1cf9af95-d25d-4304-a10f-d79ccbd041d9" />


### 2. Active Gameplay & Chasing AI

<img width="1916" height="1078" alt="Screenshot 2026-12-21 035657" src="https://github.com/user-attachments/assets/e85b446f-9fb2-432e-a3e6-394364781736" />


### 3. Game Over State

<img width="1917" height="1028" alt="Screenshot 2026-12-21 122855" src="https://github.com/user-attachments/assets/13fbb047-9dd4-43bf-80d8-11d5b3f0c219" />


## Built With
* C#
* Unity Engine (Universal 3D Pipeline)
* Visual Studio

## Technical Highlights
* **RigidBody Force Application:** Utilizes continuous force application (`FixedUpdate`) rather than raw teleportation for realistic ball momentum.
* **Null Reference Safety:** Implements strict `if (player != null)` conditional checks across update loops to prevent engine exceptions upon object destruction.
* **Modular Script Architecture:** Separates responsibilities cleanly into independent components (`PlayerController`, `EnemyMove`, and `CameraFollow`).
