# Evil Residents

A first-person zombie survival horror game built in **Unity 6 (`6000.3.10f1`)** with a **custom Scriptable Render Pipeline (SRP)** and custom HLSL/CG shaders. Explore a dark vintage house armed with a flashlight and pistol, fend off pursuing zombies, find the two keys, and unlock the exit door to escape.

![Unity](https://img.shields.io/badge/Unity-6000.3.10f1-000000?logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)
![Shaders](https://img.shields.io/badge/Shaders-HLSL%20%2F%20CG-5C2D91)
![License](https://img.shields.io/badge/License-MIT-blue)

---

## Features

### Custom Rendering Pipeline
Built from scratch on Unity's `RenderPipeline` API rather than relying on URP/HDRP or built-in post-processing:
- **Custom SRP (`CustomRenderPipeline`, `CustomRenderPipelineAsset`)** — Manages culling, lighting setup, shadow pass execution, opaque/unlit render passes, and fullscreen post-processing.
- **Spotlight Shadow Mapping (`ShadowMapPass`, `ShadowDepth.shader`)** — Dedicated light-space depth pass for the player's flashlight (configurable resolution up to `2048x2048` and shadow bias).
- **Custom Lit & Unlit Shaders (`CustomLit.shader`, `CustomUnlit.shader`)** — Per-pixel Blinn-Phong lighting, directional moonlight + dynamic flashlight spotlight attenuation, tangent-space normal mapping (`_BumpMap`), and shadow sampling.
- **Custom Post-Processing (`CustomPostProcessProfile`, `PostProcess.shader`)** — Contrast grading, film grain, and vignette tuned for claustrophobic horror lighting.

### Gameplay & Systems
- **First-Person Controller (`PlayerController`, `FOVController`)** — Smooth WASD movement, sprinting, mouse look, dynamic FOV control, and toggleable flashlight powered by Unity's Input System.
- **Weapon & Recoil (`GunController`, `WeaponRecoil`)** — Pistol combat with a 10-round magazine, hitscan detection, muzzle flash light/particles, procedural kickback recoil, and reload animations.
- **Player Health & Survival (`PlayerHealth`, `Damageable`)** — 5 HP health pool, post-hit invincibility frames, damage flash feedback, and kill-streak healing.
- **Zombie AI & Procedural Animation (`ZombieAI`, `ZombieProceduralAnim`)** — 3-state AI (`Idle` -> `Chase` -> `Attack`) using Unity NavMesh pathfinding and bone-driven procedural movement/attack animations.
- **Escape Puzzle (`PlayerInteraction`, `InteractableDoor`, `KeyPickup`, `PlayerInventory`, `ExitDoor`)** — Interactive doors and a two-key progression loop required to unlock the exit and win.

---

## Controls

| Input | Action |
| :--- | :--- |
| `W` `A` `S` `D` | Move |
| `Left Shift` | Sprint |
| `Mouse` | Look / Aim |
| `Left Click` | Shoot |
| `R` | Reload |
| `F` | Toggle Flashlight |
| `E` | Interact (doors, keys, exit) |

---

## Project Structure

```text
evil_residents/
├── Assets/
│   ├── Rendering/       # Custom SRP, light data, shadow pass, post-processing profile
│   ├── Shaders/         # CustomLit, CustomUnlit, ShadowDepth, PostProcess shaders
│   ├── Scripts/
│   │   ├── AI/          # Zombie state machine & procedural skeleton animation
│   │   ├── Camera/      # Dynamic FOV controller
│   │   ├── Combat/      # Damageable health component
│   │   ├── Editor/      # Scene & material setup utilities
│   │   ├── Environment/ # Doors, keys, inventory, interactables, exit logic
│   │   ├── Lighting/    # Player shadow configuration
│   │   ├── Player/      # FPS movement, shooting, recoil, health, interaction
│   │   └── UI/          # Main menu & audio setup
│   ├── Scenes/          # SampleScene & baked NavMesh
│   └── ...              # 3D models, materials, textures, audio, input actions
├── Packages/            # Unity package manifest & lockfile
└── ProjectSettings/     # Unity 6000.3.10f1 project configuration
```

---

## Getting Started

1. Install **Unity `6000.3.10f1`** via [Unity Hub](https://unity.com/download).
2. Clone this repository:
   ```bash
   git clone https://github.com/ha9ras/evil_residents.git
   ```
3. In **Unity Hub**, click **Add -> Add project from disk** and select the `evil_residents/` subfolder inside the cloned repo.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

---

## License

This project is licensed under the [MIT License](LICENSE).
