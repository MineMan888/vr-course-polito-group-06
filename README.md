# From Grapes to Wine – A Journey into Traditional Winemaking

## Project Overview

**Course:** Virtual Reality – Politecnico di Torino (2026/2027)  
**Group:** 06  
**Project:** From Grapes to Wine

### Synopsis

*From Grapes to Wine* is an educational Virtual Reality experience designed to immerse users in the traditional winemaking process.

The application allows users to explore a rural environment and discover how wine was produced before the introduction of modern industrial machinery.

Through a first-person perspective, users will experience the different stages of traditional winemaking, including crushing, devatting, storage and tasting.

The project focuses on cultural heritage, historical education, and learning through direct interaction with the environment and traditional equipment.

## Assignment 1 – Environment Blockout

The first assignment focuses on creating a blockout of a typical Piedmont’s farmstead.

The environment includes five main functional areas:

* **Unloading Area:** a garage where grapes are taken.
* **Grape Crushing Area:** a dedicated space for manually crushing harvested grapes.
* **Devatting Area:** an area where fermented wine is separated from grape pomace (skins, seeds, and other solid residues).
* **Storage Area:** a space for storing wine in traditional containers.
* **Tasting Area:** in the end, an area where users can drink and learn about flavours of wine.

The environment is initially represented using simple geometric shapes to establish its scale, layout, and spatial organisation.

Users can explore the environment through a first-person controller implemented with Unity's new Input System.

The scene is located at `Assets/Scenes/Blockout.unity`.

## Development

* **Engine:** Unity 6.3 or newer
* **Render Pipeline:** Universal Render Pipeline (URP)
* **Input:** Unity Input System
* **Assignment branch:** `assignment-1`

## Assignment 2 - Texture and Lighting

Links to external assets:
* **Wooden Cart:** https://skfb.ly/ooQTR
* **Outside Door:** https://skfb.ly/6RNr9
* **Wooden Box:** https://skfb.ly/JsXC
* **Rock Pavement:** https://polyhaven.com/a/stone_tiles_02
* **Brick Wall:** https://polyhaven.com/a/medieval_red_brick
* **Torch:** https://skfb.ly/6SZXN

## Assignment 4: Responsive Feedback

**Scene to open:** `Assets/Scenes/A4-Feedback.unity`  
**Built on:** A3 scene (`Assets/Scenes/A2/A2-Environment.unity` and `Assets/Scenes/A2/A2-Lighting.unity`, loaded additively on Play via `EnvironmentSceneLoader` / `LightingSceneLoader`), with added `MixerAmbientale` audio mixer, ambient soundscape and zone transition, interaction sound effects, player footsteps, throwable grape bunch physics, and a chained pulley-and-gate Timeline animation.

### Audio on interactions
| Interaction (object) | Sound | Mixer group |
| --- | --- | --- |
| `key` (`GarageKey`) / `key (1)` (`PigiaturaKey`) – pick up (`KeyPickup.onPickedUp`) | Key pickup sound (`Assets/Audio/key.mp3`, 3D spatial) | Unassigned (default output) |
| `woodenbox` (`Box1`), `woodenbox (1)`, `woodenbox (2)` – pick up & place (`BoxPickUp.onPickedUp` / `onPlaced`) | Wooden crate grab/place sound (`Assets/Audio/grab-crate.mp3`; 3D spatial on `woodenbox` & `woodenbox (2)`, 2D on `woodenbox (1)`) | Unassigned (default output) |
| `door` (`GarageKey`) / `door (1)` (`PigiaturaKey`) – unlock & open (`LockedDoor.OnOpened`) | Door opening sound (`Assets/Audio/solo-porta-aperta.mp3`, 2D) | Unassigned (default output) |

### Physics behavior
- **What it is:** Throwable grape bunches using `Rigidbody` physics (`mass: 0.5`, gravity enabled, `Continuous Speculative` collision detection, impulse throw force `ThrowForce = 6`) with a custom Physics Material (`Assets/Materials/Physics materials/Grape_Phys.physicMaterial`: dynamic/static friction `0.6`, bounciness `0.1`) and a convex `MeshCollider` on the variant prefab. Placed wooden crates (`BoxPickUp`) also re-enable `Rigidbody` physics when dropped in `BoxDropZone`.
- **Where it lives:** Five `GrapeInteractable Variant` instances in `Assets/Scenes/A2/A2-Environment.unity` (`Assets/Prefab/Pigiatura/GrapeInteractable.prefab` / `Assets/Prefab/Pigiatura/GrapeInteractable Variant.prefab`) and the `Cylinder` delivery trigger (`GrapeTrigger`, `Is Trigger = true`) inside `WaterBucket` in the Grape Crushing (*Pigiatura*) area.
- **Linked to an interaction?** Yes — linked to picking up a grape bunch (`Interact` / `E` via `GrapeBunch.PickUp`), throwing it (`Throw` action — Left Mouse Button / `Enter` via `PlayerController.OnThrow` → `GrapeBunch.Throw`), and delivering it into the `WaterBucket` trigger (`GrapeTrigger.OnTriggerEnter`, which consumes the bunch when `isThrown` is true).
- **How to see it:** In Play mode, unlock the doors using the keys to reach the Grape Crushing (*Pigiatura*) area, approach a grape bunch (`GrapeInteractable Variant`), press `E` to pick it up, then aim toward `WaterBucket` (or anywhere in the room) and press Left Click or `Enter` to throw it. If it enters the bucket trigger while thrown, it is consumed.

### Sequenced animation (at least two chained steps)
- **What it is:** A pulley mechanism (`Carrucola`) rotates first, and once its rotation ends, the double medieval gate (`medievalDoor`) swings open (`puerta1` and `puerta2`).
- **Steps, in order:** 1. `Carrucola` plays the `Gira` animation clip (`0.00 s` – `3.08 s`). 2. `medievalDoor` plays `AperturaPorta` (`Assets/Prefab/A2/medieval-door/source/AperturaPorta.anim`, starting at `3.08 s` and held through `11.57 s`), rotating `puerta1` (Y: `28.575°` → `94.178°`) and `puerta2` (Y: `0°` → `-116.446°`).
- **Built with:** Timeline (`Assets/Prefab/A2/medieval-door/source/MeccanismoPortone.playable`, driven by the `PlayableDirector` on `MeccanismoPortone` in `A2-Environment.unity`; an Animator Controller `Assets/Prefab/A2/carrucola/Carrucola_Controller.controller` with `Gira` → `ApriPortone` is also in the project).
- **Linked to an interaction?** No, standalone in the environment (`Play On Awake` is enabled on the `PlayableDirector`).
- **How to see it:** Press Play and move toward the medieval outer gate (`MeccanismoPortone` / `medievalDoor` with `Carrucola`). Since `Play On Awake` is active, it starts automatically on Play; you can also scrub `MeccanismoPortone.playable` in the Timeline window in Edit mode.

### Soundscape
- **Audio Mixer asset:** `Assets/Audio/Mixer/MixerAmbientale.mixer`
- **Groups:** `Master` → `PrimaIngresso`, `DopoIngresso`
- **Ambience:**
  - Exterior / before the entrance door (`AudioIniziale`, group `PrimaIngresso`): morning birds nature ambience (`Assets/Audio/empressnefertitimumbi-nature-birds-ambiance-morning-kisses-214774.mp3`, loop, 2D, volume `1.0`).
  - Interior / after crossing the entrance door (`BackgroundAudio`, group `DopoIngresso`): whistling background track (`Assets/Audio/kaazoom-the-happy-whistler-30-sec-edit-532434.mp3`, loop, 2D, volume `0.25`).
- **Object sound effects (beyond interactions):** `Player` footsteps via `PlayerFootsteps` (`Assets/Audio/step.mp3`, one-shot, 2D, volume `0.4`, walk interval `0.45 s`, run interval `0.28 s` when speed `> 8.5`; mixer group currently unassigned).
- **Snapshots (optional):** `Snapshot` (default start snapshot in the mixer asset), `PrimaIngresso` (`DopoIngresso` at `-80 dB`), and `DopoIngresso` (`PrimaIngresso` at `-80 dB`, `DopoIngresso` at `0 dB`). `AudioZoneTransition` on `AudioDoorTranisition` applies `PrimaIngresso` immediately on `Start()` and crossfades over `1.0 s` to `DopoIngresso` (stopping `AudioIniziale` afterwards) when the player crosses the entrance door trigger collider.

### Notes for the reviewer
- Open `Assets/Scenes/A4-Feedback.unity` and press Play directly: `EnvironmentSceneLoader` loads `A2-Environment` additively in the Editor (and `LightingSceneLoader` loads `A2-Lighting`), even though `A4-Feedback.unity` is not yet added to `ProjectSettings/EditorBuildSettings.asset`. You can also click **Load environment scene** on `SceneLoader` in Edit mode.
- The interaction and footstep `AudioSource` components inside `A2-Environment.unity` (`key`, `key (1)`, `woodenbox*`, `door`, `door (1)`, `Player`) currently have no `OutputAudioMixerGroup` assigned, so they bypass `MixerAmbientale.mixer`.
- In `AperturaPorta.anim`, the keyframed rotation spans `0.00 s` – `0.167 s`, so the gate opens quickly once the pulley animation finishes at `3.08 s`.

## Documentation

The project's design document (Assignment A0) is available here:

[**A0 – Project Design Document**](https://docs.google.com/document/d/18dqgue8kTEb_YKesUOcHGtpLW7m2bPnEvSWHDcvu3lA/edit?usp=sharing)

Reference images and the environment floor plan are available in the [Docs](Docs) directory.