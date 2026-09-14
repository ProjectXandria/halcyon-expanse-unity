# Halcyon Expanse — Unity Client (C#)

Desktop/console frontend of Halcyon Expanse. Android/mobile frontend: `halcyon-expanse-godot`.

## Architecture
- `Assets/Scripts/Core/` — pure C# (no UnityEngine): `ValueNoise`, `WorldGenerator` (ports the Godot terrain math).
- `Assets/Scripts/Gameplay/` — Unity-facing: `TerrainBuilder`, `PlayerController`, `TopDownCamera`.
- `Assets/Shaders/` — `Halcyon/VertexColorTerrain` surface shader (vertex-color splat).
- `Bootstrap.cs` — builds the whole world at runtime; no .unity scenes or prefabs in the repo.

## CI
Push to `main` builds a Linux player via game-ci. Secrets: `UNITY_EMAIL`, `UNITY_PASSWORD`,
`UNITY_LICENSE` (Personal `.ulf` contents — only needed if email/password activation fails).

## Run locally
Open with Unity Hub (2022.3 LTS), press Play. Bootstrap spawns terrain, player (WASD), camera, sun, fog.

## Roadmap
1. Splat textures from shared `halcyon-expanse-assets` repo. 2. Combat + resonance abilities.
3. Enemy AI state machines. 4. Star-system warp + biome environment specs.
