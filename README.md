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

## Assignment 3: Interaction

**Scene to open:** `Assets/Scenes/A2/A2-Environment.unity` *(no standalone `A3-Interaction.unity` exists in this repo)*  
**Setup:** Composition of scenes — opening `Assets/Scenes/A2/A2-Environment.unity` automatically loads `Assets/Scenes/A2/A2-Lighting.unity` additively on Play via `LightingSceneLoader` (and sets `A2-Lighting` as the active scene). When opening `Assets/Scenes/A4-Feedback.unity`, `EnvironmentSceneLoader` loads `A2-Environment`, which in turn loads `A2-Lighting`.  
**Project type:** Desktop

### Four decisions
- **Sensor:** Overlap (`Physics.OverlapSphereNonAlloc` in `PlayerInteractor` with a 32-collider buffer, `radius = 2` on `Player` in `A2-Environment.unity`, default `0.8f` in script, filtered by the `Interactable` layer mask — layer 3, bitmask `8` — with `QueryTriggerInteraction.Collide`). It selects the nearest `IInteractable` where `CanInteract()` is true. A proximity sphere avoids requiring pixel-exact aiming at small objects (like keys) and avoids per-frame allocations. (Separately, `GrapeTrigger` uses a trigger collider's `OnTriggerEnter` to catch thrown grape bunches.)
- **Signifier:** Outline + UI prompt. Focusing an object enables a yellow `QuickOutline` (`Outline.Mode.OutlineVisible`, width `5` on keys/doors/grapes, `10` on `palet_interior`, `20` on wooden crates) and fires `PlayerInteractor.FocusChanged` so `InteractionPromptUI` displays the target's `DisplayName` (e.g., `Press [E] to pick up`, `Press [E] to open`, `Press [E] to drop box`, `Press E`). Both clearly signal interactability in first-person exploration without a persistent center reticle.
- **Contract:** Interface `IInteractable` (`Assets/Scripts/InteractionSystem/Interfaces/IInteractable.cs`), exposing `transform`, `DisplayName`, `CanInteract()`, `Interact()`, `Interact(GameObject interactor)`, `OnFocusGained()`, and `OnFocusLost()`. The `Interactable` component implements it and delegates behavior via `UnityEvent<GameObject> onInteract`. Portable objects also share the abstract base class `CarryableItem` (`Assets/Scripts/InteractionSystem/Components/CarryableItem.cs`), extended by `KeyPickup`, `BoxPickUp`, and `GrapeBunch`.
- **Feedback:** Mixed — physical reactions (attaching carried items to `holdPoint`, smoothly swinging doors open via `Quaternion.Slerp`, placing crates on the pallet) act as visual confirmation for successful actions, while `InteractionPromptUI.ShowFeedback` adds timed on-screen cues (`2 s`) for pickups and blocked actions (e.g., `"Garage key picked up"`, `"Stomping key picked up"`, `"You need the garage key"`, `"You need Stomping area key"`, `"No Boxes to Place"`). Audio cues were added on top of these events in Assignment 4.

### Interactable objects (non-VR projects)
| Object | Class | How to trigger it | What happens |
| --- | --- | --- | --- |
| `key` (`itemId = GarageKey`) | `Interactable`, `KeyPickup` | Proximity (`radius = 2`) + `Interact` (`E` / Gamepad North) | Attaches the key to the player's `holdPoint`, disables its physics/colliders and interaction, and shows `"Garage key picked up"` (plays `key.mp3` in A4). |
| `key (1)` (`itemId = PigiaturaKey`) | `Interactable`, `KeyPickup` | Proximity (`radius = 2`) + `Interact` (`E` / Gamepad North) | Attaches the key to `holdPoint`, disables its physics/colliders and interaction, and shows `"Stomping key picked up"` (plays `key.mp3` in A4). |
| `door` (`Door.002 (1)`, `requiredId = GarageKey`) | `Interactable`, `LockedDoor` | Proximity (`radius = 2`) + `Interact` (`E` / Gamepad North) | If holding `GarageKey`, destroys the key, disables the door's `Interactable`, and swings `doorPivot` open by `90°` (plays `solo-porta-aperta.mp3` in A4); otherwise shows `"You need the garage key"`. |
| `door (1)` (`requiredId = PigiaturaKey`) | `Interactable`, `LockedDoor` | Proximity (`radius = 2`) + `Interact` (`E` / Gamepad North) | If holding `PigiaturaKey`, destroys the key, disables the door's `Interactable`, and swings `doorPivot` open by `-90°` (plays `solo-porta-aperta.mp3` in A4); otherwise shows `"You need Stomping area key"`. |
| `woodenbox` (`itemId = Box1`), `woodenbox (1)`, `woodenbox (2)` | `Interactable`, `BoxPickUp` | Proximity (`radius = 2`) + `Interact` (`E` / Gamepad North) | Attaches the crate to `holdPoint` and disables its physics/colliders and interaction (plays `grab-crate.mp3` in A4 on pickup and placement). |
| `palet_interior` | `Interactable`, `BoxDropZone` | Proximity (`radius = 2`) + `Interact` (`E` / Gamepad North) | If holding a `BoxPickUp`, snaps it to the next of 3 `placePoints`, re-enables physics, prevents re-pickup (`allowPickUpAgain = false`), and disables the drop zone once all 3 crates are placed (invoking `SetEnabled(true)` on `key (1)`); otherwise shows `"No Boxes to Place"`. |
| `GrapeInteractable` + 4 `GrapeInteractable Variant` instances (`grapes 3D (5)`) *(added in A4)* | `Interactable`, `GrapeBunch` | Proximity (`radius = 2`) + `Interact` (`E`) to pick up; `Throw` (Left Click / `Enter`) to throw | Attaches the grape bunch to `holdPoint` on pickup; releases and launches it with an impulse (`ThrowForce = 6`) on throw, re-enabling physics and interaction (plays `grab-crate.mp3` via `GrapeBunch` on pickup and throw). |
| `Cylinder` (inside `WaterBucket`) *(added in A4)* | `GrapeTrigger` | Trigger proximity (`OnTriggerEnter`) with a thrown `GrapeBunch` | Invokes `onGrapeDelivered` and consumes (destroys) the thrown grape bunch. |

### XR Interaction Toolkit interactions (VR projects only)
N/A — Desktop project (`com.unity.xr.interaction.toolkit` is not installed).

### Notes for the reviewer
- There is no standalone `Assets/Scenes/A3-Interaction.unity` scene in this repository (neither on this branch nor on `origin/assignment-3`); the Assignment 3 interaction system lives in `Assets/Scenes/A2/A2-Environment.unity`, which loads `Assets/Scenes/A2/A2-Lighting.unity` additively on Play.
- `PlayerCarry` supports holding only one `CarryableItem` at a time; trying to pick up another item while holding one logs `"Hai già qualcosa in mano!"` to the Console.
- `BoxDropZone.onBoxCompleted` calls `SetEnabled(true)` on `key (1)` (`PigiaturaKey`), though `key (1)` currently starts with `isEnabled: 1` in `A2-Environment.unity`.
- `GrapeInteractable*` and `GrapeTrigger` were added later during Assignment 4, while keys, doors, wooden crates, and the pallet drop zone come from Assignment 3.

## Assignment 4: Responsive Feedback

**Scene to open:** `Assets/Scenes/A4-Feedback.unity`  
**Built on:** A3 scene (`Assets/Scenes/A2/A2-Environment.unity` and `Assets/Scenes/A2/A2-Lighting.unity`, loaded additively on Play via `EnvironmentSceneLoader` / `LightingSceneLoader`), with added `MixerAmbientale` audio mixer, ambient soundscape and zone transition, interaction sound effects, player footsteps, throwable grape bunch physics, and a chained pulley-and-gate Timeline animation with synced 3D object audio.

### Audio on interactions
| Interaction (object) | Sound | Mixer group |
| --- | --- | --- |
| `key` (`GarageKey`) / `key (1)` (`PigiaturaKey`) – pick up (`KeyPickup.onPickedUp`) | Key pickup sound (`Assets/Audio/key.mp3`, 3D spatial) | `SFX` |
| `woodenbox` (`Box1`), `woodenbox (1)`, `woodenbox (2)` – pick up & place (`BoxPickUp.onPickedUp` / `onPlaced`) | Wooden crate grab/place sound (`Assets/Audio/grab-crate.mp3`; 3D spatial on two crates, 2D on one) | `SFX` |
| `door` (`GarageKey`) / `door (1)` (`PigiaturaKey`) – unlock & open (`LockedDoor.OnOpened`) | Door opening sound (`Assets/Audio/solo-porta-aperta.mp3`, 2D) | `SFX` |
| `GrapeInteractable` + 4 `GrapeInteractable Variant` instances – pick up & throw (`GrapeBunch.AttachTo` / `Throw`) | Crate/object grab sound (`Assets/Audio/grab-crate.mp3`, 2D) | `SFX` |

### Physics behavior
- **What it is:** Throwable grape bunches using `Rigidbody` physics (`mass: 0.5`, gravity enabled, `Continuous Speculative` collision detection, impulse throw force `ThrowForce = 6`) with a custom Physics Material (`Assets/Materials/Physics materials/Grape_Phys.physicMaterial`: dynamic/static friction `0.6`, bounciness `0.1`) and a convex `MeshCollider` on the variant prefab. Placed wooden crates (`BoxPickUp`) also re-enable `Rigidbody` physics when dropped in `BoxDropZone`.
- **Where it lives:** Five `GrapeInteractable Variant` instances in `Assets/Scenes/A2/A2-Environment.unity` (`Assets/Prefab/Pigiatura/GrapeInteractable.prefab` / `Assets/Prefab/Pigiatura/GrapeInteractable Variant.prefab`) and the `Cylinder` delivery trigger (`GrapeTrigger`, `Is Trigger = true`) inside `WaterBucket` in the Grape Crushing (*Pigiatura*) area.
- **Linked to an interaction?** Yes — linked to picking up a grape bunch (`Interact` / `E` via `GrapeBunch.PickUp`), throwing it (`Throw` action — Left Mouse Button / `Enter` via `PlayerController.OnThrow` → `GrapeBunch.Throw`), and delivering it into the `WaterBucket` trigger (`GrapeTrigger.OnTriggerEnter`, which consumes the bunch when `isThrown` is true).
- **How to see it:** In Play mode, unlock the doors using the keys to reach the Grape Crushing (*Pigiatura*) area, approach a grape bunch (`GrapeInteractable Variant`), press `E` to pick it up, then aim toward `WaterBucket` (or anywhere in the room) and press Left Click or `Enter` to throw it. If it enters the bucket trigger while thrown, it is consumed.

### Sequenced animation (at least two chained steps)
- **What it is:** A pulley mechanism (`Carrucola`) rotates first with a chain-gear sound, and once its rotation ends, the double medieval gate (`medievalDoor`) swings open (`puerta1` and `puerta2`) with a gate-opening sound.
- **Steps, in order:** 1. `Carrucola` plays the `Gira` animation clip (`0.00 s` – `3.08 s`) alongside its 3D chain sound (`0.00 s` – `3.08 s`). 2. `medievalDoor` plays `AperturaPorta` (`Assets/Prefab/A2/medieval-door/source/AperturaPorta.anim`, starting at `3.08 s` and held through `11.57 s`) alongside its 3D gate-opening sound (`3.08 s` – `11.57 s`), rotating `puerta1` (Y: `28.575°` → `94.178°`) and `puerta2` (Y: `0°` → `-116.446°`).
- **Built with:** Timeline (`Assets/Prefab/A2/medieval-door/source/MeccanismoPortone.playable`, driven by the `PlayableDirector` on `MeccanismoPortone` in `A2-Environment.unity`; an Animator Controller `Assets/Prefab/A2/carrucola/Carrucola_Controller.controller` with `Gira` → `ApriPortone` is also in the project).
- **Linked to an interaction?** No, standalone in the environment (`Play On Awake` is enabled on the `PlayableDirector`).
- **How to see it:** Press Play and move toward the medieval outer gate (`MeccanismoPortone` / `medievalDoor` with `Carrucola`). Since `Play On Awake` is active, it starts automatically on Play; you can also scrub `MeccanismoPortone.playable` in the Timeline window in Edit mode.

### Soundscape
- **Audio Mixer asset:** `Assets/Audio/Mixer/MixerAmbientale.mixer`
- **Groups:** `Master` → `SFX`, `Music` (`DopoIngresso`), `Enviroment` (`PrimaIngresso`)
- **Ambience:**
  - Exterior / before the entrance door (`AudioIniziale`, group `PrimaIngresso` under `Enviroment`): morning birds nature ambience (`Assets/Audio/empressnefertitimumbi-nature-birds-ambiance-morning-kisses-214774.mp3`, loop, 2D, volume `1.0`).
  - Interior / after crossing the entrance door (`BackgroundAudio`, group `DopoIngresso` under `Music`): whistling background track (`Assets/Audio/kaazoom-the-happy-whistler-30-sec-edit-532434.mp3`, loop, 2D, volume `0.25`).
- **Object sound effects (beyond interactions):**
  - `Player` footsteps via `PlayerFootsteps` (`Assets/Audio/step.mp3`, one-shot, 2D, volume `0.4`, walk interval `0.45 s`, run interval `0.28 s` when speed `> 8.5`, group `SFX`).
  - `Carrucola` pulley mechanism (`Assets/Audio/arunangshubanerjee-bicycle-chain-gear-shift-sound-effect-333042.mp3`, 3D spatial, triggered by Timeline Audio Track from `0.00 s` to `3.08 s`, group `SFX`).
  - `medievalDoor` main medieval gate (`Assets/Audio/solo-porta-aperta.mp3`, 3D spatial, triggered by Timeline Audio Track from `3.08 s` to `11.57 s`, group `SFX`).
- **Snapshots (optional):** `Snapshot` (default start snapshot in the mixer asset), `PrimaIngresso` (`DopoIngresso` at `-80 dB`), and `DopoIngresso` (`PrimaIngresso` at `-80 dB`, `DopoIngresso` at `0 dB`). `AudioZoneTransition` on `AudioDoorTranisition` applies `PrimaIngresso` immediately on `Start()` and crossfades over `1.0 s` to `DopoIngresso` (stopping `AudioIniziale` afterwards) when the player crosses the entrance door trigger collider.

### Notes for the reviewer
- Open `Assets/Scenes/A4-Feedback.unity` and press Play directly: `A4-Feedback.unity` (index `0`), `A2-Environment.unity` (index `1`), and `A2-Lighting.unity` (index `2`) are all enabled in `ProjectSettings/EditorBuildSettings.asset`, and `EnvironmentSceneLoader` / `LightingSceneLoader` load the environment and lighting scenes additively on Play. You can also click **Load environment scene** on `SceneLoader` in Edit mode.
- All interaction, footstep, ambient, and Timeline object `AudioSource` components are routed through `MixerAmbientale.mixer`.
- In `AperturaPorta.anim`, the keyframed rotation spans `0.00 s` – `0.167 s`, so the gate opens quickly once the pulley animation finishes at `3.08 s`.

## Documentation

The project's design document (Assignment A0) is available here:

[**A0 – Project Design Document**](https://docs.google.com/document/d/18dqgue8kTEb_YKesUOcHGtpLW7m2bPnEvSWHDcvu3lA/edit?usp=sharing)

Reference images and the environment floor plan are available in the [Docs](Docs) directory.