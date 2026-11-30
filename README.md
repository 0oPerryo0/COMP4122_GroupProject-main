# EVOTURE — COMP4122 Group Project

Survivor-like action roguelite for PC (Unity 2022.3.62f3c1, Windows, keyboard + mouse).

## Open the project

1. Unity Hub → **Add project from disk** → this folder.
2. Use editor **2022.3.62f3c1**.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

Controls: **WASD** to move. Weapons fire automatically at the nearest enemy.

## What is playable now (combat vertical slice)

- 3 waves × 60 s per level, enemies spawn from the screen edges.
- Player: 100 HP, 0.5 s invulnerability after a hit, clamped to a 19.2 × 10.8 playfield.
- Three enemy types: **Grunt** (red, tanky), **Runner** (orange, fast and fragile),
  **Brute** (purple, slow and heavy, from wave 2).
- Automatic wand: fires a pooled projectile every 0.3 s at the nearest enemy in range;
  damage, knockback and hit flash.
- Enemies have soft volume: they push each other and the player apart without any
  Rigidbody2D / Collider2D. Walking into a pack slows the player but never traps them.
- Killing enemies drops coins; coins are magnetised and collected on contact.
- HUD (C's `HudPresenter`) is driven by the real run state through
  `IRunHudEventSource`; the preview harness is disabled in the scene.
- Death freezes the run (`Time.timeScale = 0`).

## Folder ownership (do not cross-edit)

| Owner | Files |
|---|---|
| A (combat / integration) | `Assets/Scripts/Combat/`, `Assets/Sprites/Combat/`, `Assets/Prefabs/Combat/`, `Assets/Scenes/SampleScene.unity` |
| B (flow / data) | run state machine, node map, shop economy, evolution data, save |
| C (presentation / UI) | `Assets/Scripts/UI/`, `Assets/Art/`, `Assets/Audio/`, `Assets/Prefabs/UI/` |

`Assets/Scripts/Combat/Editor/CombatSceneSetup.cs` is an editor-only tool that
recreates the placeholder sprites, the four prefabs and the main scene.
Menu: **Tools > Combat > Build Prototype Scene**. It never ships in a build.

## Key scripts

- `PlayerController` — WASD movement, playfield clamp, crowd push.
- `PlayerHealth` — health, damage, invulnerability, death event.
- `Enemy` / `EnemyStats` — pooled chase AI, contact damage, knockback, hit flash.
- `EnemySeparation` — allocation-free soft collision (enemy-enemy and enemy-player).
- `AutoWeapon` / `Projectile` — nearest-target auto attack with a fixed-size projectile pool.
- `WaveDirector` — 3 × 60 s waves, weighted enemy table, coin drops, pools.
- `Coin` / `CoinWallet` — pooled drops, magnet pickup, run currency.
- `RunHudSource` / `HudBinder` — aggregate game state into `HudSnapshot` and bind C's HUD.
- `RunDeathHandler` — freezes the run on death.
- `ComponentPool<T>` — prewarmed component pool; no runtime Instantiate/Destroy.

## Build

`File > Build Settings` already contains `SampleScene`.
Target **Windows x64**, output to `Builds/Windows/COMP4122.exe`.
The current build is in `Builds/Windows/` (not committed; share it separately).

## Notes

- Art and audio are CC0 Kenney packs (`Assets/Art`, `Assets/Audio`).
- Gameplay numbers live in plain C# classes and serialized fields — no ScriptableObjects,
  so three people can merge without asset conflicts.
- `Library/`, `Builds/`, `Logs/`, `Screenshots/` are git-ignored.
