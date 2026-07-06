# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Drill Hose Flame** is a Unity 6 (6000.5.0f1) 2D dungeon RPG with grid-based overworld movement and a turn-based roulette combat system. It uses URP 2D for rendering and the new Unity Input System.

## Running the Project

Open the project in **Unity Hub** with Unity 6000.5.0f1. There is no CLI build command — everything is done through the Unity Editor. Scripts are edited in VS Code (`.vscode/` config is present).

- Overworld scene: `Assets/Scenes/Level1.unity`
- Combat scene: `Assets/Scenes/CombatScene.unity`

## Architecture

### Input Layer (`Assets/Scripts/Input/`)

`InputManager_SO` is a **ScriptableObject** (asset at `Assets/Scripts/Input/InputManager_SO.asset`) that acts as the project-wide input event bus. It wraps the generated `InputSystem_Actions` class and exposes three C# events:
- `OnMove(Vector2)` — directional input
- `OnJump` — interact / spin wheel (Space / gamepad A)
- `OnSpin` — also wired to Jump button (for the roulette)

Any MonoBehaviour that needs input holds a serialized reference to this SO and subscribes/unsubscribes in `OnEnable`/`OnDisable`. This avoids singletons and survives scene loads.

### Overworld (`Level1` scene)

`Player.cs` implements tile-by-tile grid movement via a coroutine (`Move()`). Each input moves the player exactly one unit. Before moving, `checkFront()` does a `Physics2D.OverlapCircle` on the `detectionLayer` to block collisions. A second overlap check on `interactablesLayer` drives item interaction (currently stubbed). The `Animator` is driven by `Walking` (bool), `InputH` (float), and `InputV` (float) parameters.

`CameraFollow.cs` smoothly lerps the camera position to follow the player's transform in `LateUpdate`.

### Combat (`CombatScene`)

Turn flow is managed entirely by `CombatManager.cs` as a state machine using the `CombatTurn` enum (`PlayerSpin → PlayerAction → EnemyTurn → Victory/Defeat`).

**Roulette wheel** (`RouletteController.cs`):
- Spins a `RectTransform` (UI element) at configurable speed with acceleration/deceleration coroutines
- On stop, reads `localEulerAngles.z`, normalizes to 0–360°, and maps the pointer angle to a `RouletteSegment`
- Fires `OnSegmentSelected(AttackType)` consumed by `CombatManager`
- Segments are 90° quadrants: Water(0–90°), Fire(90–180°), Drill(180–270°), Random(270–360°)
- `AttackType.Random` re-rolls to Water/Fire/Drill randomly

**Attack resolution** in `CombatManager.ResolvePlayerAttack()`: each `AttackType` (Water/Fire/Drill) maps to a `QTEType` (`QuickTimeEvent.cs`) — Water is `TimedPress` (stop a sweeping cursor in a target window), Fire/Drill are `Mash` (hammer the button to fill a gauge). The QTE yields a `QTEResult` with a `QTERating` (Miss/Good/Great/Perfect) and a damage `multiplier`; final damage is `baseDamage * multiplier` where base damage is fixed per type (Water=15, Fire=20, Drill=25). Both QTE modes reuse `InputManager_SO.OnJump` for presses.

**Scene transition bridge**: `CombatPlayerBridge.cs` sits on the same GameObject as `Player`. It disables the `Player` component on `Awake` to freeze overworld movement while in combat, and re-enables it on `OnDestroy`. The `TODO` in `CombatManager.EndCombat()` marks where `SceneManager.LoadScene("OverworldScene")` should go.

### Asset Organization

```
Assets/
  Scripts/
    Input/     — InputManager_SO (ScriptableObject + generated InputSystem_Actions)
    Player/    — Player.cs (overworld movement)
    Camera/    — CameraFollow.cs
    Combat/    — CombatManager.cs, CombatPlayerBridge.cs, QuickTimeEvent.cs
    Roulette/  — RouletteController.cs, RouletteSegment.cs (data class + AttackType enum)
  Animations/
    Player/    — directional walk/idle animations + Animator Controller
    Enemies/    — enemy idle animations + Animator Controllers
  Sprites/
    CombatScene/ — background scenery variants (Blue/Orange/Purple)
    Dungeon/     — tilemap sprites
    Enemies/     — enemy sprites
    Roulette/    — wheel UI sprites
  Prefabs/
    Player.prefab
    Roulette.prefab
  Fonts/         — SPINNER_ TTF + TMP SDF asset
```
