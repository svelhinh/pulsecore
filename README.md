# Pulsecore

A small 3D top-down arena shooter prototype built with **Unity 6 (6000.6.5f1)**.

Pulsecore is a gameplay-programming portfolio piece. It is a **finished
prototype, not an ongoing game**: the goal is to show clean, event-driven
gameplay code (player control, combat, enemy AI, wave flow, UI and feedback),
not content or visual polish.

> **Status:** playable prototype (one arena, three waves, win/lose/restart).
> Development is paused. Visuals use primitive shapes and simple materials.

![Pulsecore gameplay](docs/media/gameplay.gif)

**[Download the Windows prototype](https://github.com/svelhinh/pulsecore/releases/tag/v0.1.0-prototype)**

**[Watch the gameplay video](https://github.com/svelhinh/pulsecore/releases/download/v0.1.0-prototype/pulsecore-gameplay.mp4)**

## Screenshots

| Arena | Combat | Wave 3 |
|---|---|---|
| ![Arena](docs/media/arena.webp) | ![Combat](docs/media/combat.webp) | ![Wave 3](docs/media/wave-3.webp) |

## Implemented features

All items below are present in the code and scene data of this repository.

- **Player**
  - Rigidbody-based movement.
  - Aiming toward the mouse cursor (ray against a ground plane) or the gamepad right stick (with dead zone).
  - Dash with duration and cooldown, in the current movement direction.
  - Hold-to-fire with a fire-rate limit; bullets are Rigidbody projectiles.
- **Combat**
  - Reusable `Health` component (damage, death, events).
  - Bullets deal damage on trigger contact; player bullets ignore the player.
- **Enemies**
  - *Melee*: chases the player via NavMesh and attacks at close range with a cooldown.
  - *Ranged*: keeps a preferred distance, shoots, and retreats when the player gets too close.
- **Waves**: 3 waves; each wave spawns `2 + n` melee and `1 + n` ranged enemies (n = wave index from 0) on a list of spawn points, with a delay between waves.
- **Game flow**: `Playing`, `Victory` and `GameOver` states, end screens with a restart button (scene reload).
- **HUD**: health bar and label, current wave out of total, remaining enemies.
- **Feedback**: damage flash (material swap), screen damage vignette, camera shake on player damage (Cinemachine Impulse), impact and death VFX prefabs, sound effects for shooting, hits, deaths and player damage.
- **Debug mode** (editor and development builds only): `F8` toggles player invulnerability and one-hit enemy kills.

## Controls

| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| Move | `W` `A` `S` `D` | Left stick |
| Aim | Mouse position | Right stick |
| Fire (hold) | Left mouse button | Right trigger |
| Dash | `Space` | South button (A / Cross) |
| Debug mode (dev only) | `F8` | n/a |

Bindings come from `Assets/Pulsecore/Input/PlayerInputActions.inputactions`.

## Code organization

```
Assets/Pulsecore/
  Scripts/
    Player/     PlayerMovement, PlayerAim, PlayerFire
    Combat/     Health, Bullet
    Enemies/    Enemy (abstract), EnemyMelee, EnemyRanged
    Managers/   GameManager, WaveManager
    Feedback/   DamageFlash, PlayerDamageShake, PlayerDamageAudio
    UI/         GameplayHUD, GameFlowUI, PlayerDamageVignette
    Debug/      DevMode
  Input/        Input actions asset
  Prefabs/      Bullets, Enemies, VFX
  Scenes/       Arena.unity (the only scene)
  UI/           UXML / USS for the HUD and end screens
  Audio/SFX/    Sound effects (see CREDITS.md)
```

The project uses the default (global) C# assembly; there are no assembly definitions.

### Event-driven design around `Health`

`Health` owns the hit points and exposes three C# events:
`OnDamaged`, `OnHealthChanged` and `OnDied`. It knows nothing about who listens.
Other components subscribe in `OnEnable` and unsubscribe in `OnDisable`:

- `DamageFlash` and `PlayerDamageShake` react to `OnDamaged`.
- `PlayerDamageVignette` reacts to `OnDamaged`.
- `GameplayHUD` reacts to `OnHealthChanged`.
- `GameManager` reacts to the player's `OnDied` (game over).
- `Enemy` reads `IsDead` and raises its own `OnDieEvent`, which `WaveManager` uses to track remaining enemies.

`WaveManager` raises `OnWaveChanged`, `OnEnemiesCountChanged` and
`OnAllWavesCompleted`; `GameManager` turns the last one into a `Victory` state
and raises `OnGameEnded` for the UI.

### Enemies and NavMesh

`Enemy` is an abstract base class requiring a `NavMeshAgent` and a `Health`
component. It handles the shared target, attack cooldown, death effect and
death sound, and delegates per-frame behavior to `UpdateBehaviour()`.

- `EnemyMelee`: sets the agent destination to the player until within attack range, then stops and damages the player on a cooldown.
- `EnemyRanged`: rotates toward the player (limited rotation speed) and uses the distance to the player to choose between approaching, standing and firing, or retreating. The retreat point is validated with `NavMesh.SamplePosition`.

The arena NavMesh is baked with a NavMesh Surface (AI Navigation package).

### Input System, Cinemachine, UI Toolkit

- **Input System**: a `PlayerInput` component sends messages (`OnMove`, `OnAimMouse`, `OnAimStick`, `OnFire`, `OnDash`) to the player scripts. Input is deactivated when the game ends.
- **Cinemachine 3**: camera follow, plus an impulse source triggered when the player is damaged. The impulse manager is cleared on restart.
- **UI Toolkit**: HUD, damage vignette and end screens are UXML/USS documents rendered through `PanelRenderer`, bound from code.

## Getting started

Requirements: **Unity 6000.6.5f1** (see `ProjectSettings/ProjectVersion.txt`).

1. Clone the repository.
2. Open the folder with Unity Hub using the editor version above. Packages are resolved from `Packages/manifest.json` and `packages-lock.json` (an internet connection is needed on first open).
3. Open `Assets/Pulsecore/Scenes/Arena.unity` and press Play.

### Building (Windows)

`File > Build Profiles` (or Build Settings), select **Windows**, and build.
`Arena.unity` is the only scene in the build list. Do not output the build
inside the project folder.

Command line alternative:

```
Unity.exe -batchmode -nographics -quit -projectPath <project> ^
  -buildWindows64Player <output>\Pulsecore.exe -logFile <log>
```

WebGL has not been configured or tested.

## Current limitations

- One scene, one arena, three fixed waves with hard-coded spawn counts.
- Placeholder visuals (primitive shapes and basic materials).
- No pause menu, main menu, score, pickups, upgrades or settings.
- Projectiles, VFX and sounds are instantiated and destroyed at runtime (no object pooling).
- `GameManager` is a simple singleton accessed directly by `PlayerFire`.
- No automated tests are included.
- Balancing values are set in the scene and prefabs and have not been tuned.
- No performance measurements have been made.
- Only keyboard/mouse and gamepad bindings are defined; touch and other devices are not supported.

## Credits

See [CREDITS.md](CREDITS.md) for third-party assets and their licenses.
