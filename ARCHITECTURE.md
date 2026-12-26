# Architecture

> **Status: living document.** The codebase is mid-refactor; what is
> *implemented* today is described in §3, what is *target* is in §4, and
> [`REFACTORING_PLAN.md`](REFACTORING_PLAN.md) lists how we get from one
> to the other.

## 1. Where to start

- [`CLAUDE.md`](CLAUDE.md) — the codebase as it stands today: structure,
  conventions, design philosophy, and known sharp edges. **Read this
  first.**
- [`REFACTORING_PLAN.md`](REFACTORING_PLAN.md) — the phased plan for
  evolving the game-jam codebase into a maintainable project.

## 2. Design principles (apply to everything)

The product is a moving target. New tile types (basic, immovable,
time-reversible — and more to come), new enemy archetypes, new
projectiles, new mechanics, new visual styles are all expected.

Every system is therefore built to be:

- **Modular** — one responsibility per file.
- **Independent** — communicates through interfaces, events, or
  ScriptableObject data; never reaches into another system's internals.
- **Replaceable** — concrete behaviour swaps behind the same interface.
- **Expandable** — adding a new variant means adding one asset (and
  optionally one component), not editing an existing system.

If you find yourself about to add a `switch`/`case` or a new enum branch
inside a long-lived system, stop and add a new ScriptableObject or
component instead.

## 3. Current state (post Phase 7)

- **Modules with real boundaries.** `Assets/Scripts/` is split into
  module folders, each its own assembly (`SpaceAndTime.<Module>`). Core
  references no gameplay module; the full reference graph is in
  `CLAUDE.md` §4. Namespaces are not added yet.
- **Services and events, not statics.** `IGameState` and `IGameTime`
  (reached via `GameSystems`) own session state and raise `Paused`,
  `Resumed`, `PlayerDied`, `LevelCleared` and `TimeChanged`.
- **Data over code.** `GameSettings` (global numbers) plus one
  definition asset per content type under `Assets/Data/`:
  `EnemyDefinition`, `TileDefinition`, `ProjectileDefinition`,
  `ItemDefinition`.
- **Pluggable content through interfaces.**
  - Enemies: `Enemy` is a generic driver running `IEnemyBehaviour`
    components (`ChasePlayer`, `MeleeAttack`) by priority.
  - Projectiles: one generic `Projectile`; whatever it hits is told via
    `IProjectileTarget`.
  - Pickups: `PlayerInventory` collects any `IPickup`; `ItemPickup`
    adds an `ItemDefinition`, and `Door` consumes one.
- **Input through one facade.** `GameInput` over the project-wide Input
  System actions.
- **Level flow from data.** `LevelSequence` sets the play order;
  `LevelFlow` does all scene loading.

## 4. Module layout

| Module          | Responsibility                                              |
|-----------------|-------------------------------------------------------------|
| `Core`          | Game services (time, state), settings, service locator, `ComponentPool`, `IProjectileTarget` |
| `Input`         | `GameInput` facade over the Input System                    |
| `Levels`        | `LevelSequence` data and `LevelFlow` scene loading          |
| `Player`        | Movement, attack, cursor, inventory and pickups             |
| `Enemies`       | Enemy driver, behaviours and definitions                    |
| `Tiles`         | Drag-drop puzzle grid and tile definitions                  |
| `Interactables` | Doors, item pickups, portals, destructibles                 |
| `Projectiles`   | Generic projectile and its definition                       |
| `Audio`         | Music and sound effects                                     |
| `Camera`        | Camera follow and zoom                                      |
| `UI`            | Menus, HUD, win/lose screens                                |
| `Dev`           | Debug-only tooling that must not ship (empty)               |

## 5. Runtime model (target, mostly in place)

- **Services over statics.** `IGameTime` and `IGameState` replace the
  static `GameManager`/`GameTimeManager` fields, owned by a single
  `GameSystems` root per scene.
- **Events over polling.** Systems subscribe to service events
  (`LevelCleared`, `PlayerDied`, `Paused`) instead of checking flags in
  `Update`. Per-frame display-style polling (`WatchManager` reading the
  clock) is fine; per-frame change-detection polling (`Dies.cs` checking
  whether the player just died) is not.
- **Data over code.** Tunable values live in ScriptableObjects
  (`GameSettings`, `EnemyDefinition`, `TileDefinition`,
  `ProjectileDefinition`), so designers iterate without recompiling.
- **Scene flow via data.** A `LevelSequence` ScriptableObject defines
  level order, replacing hardcoded build-index arithmetic.
- **Pluggable content.** Each tile / enemy / projectile / pickup family
  is built so a new variant slots in via a new SO (data) plus an
  optional component (behaviour), with zero edits to existing system
  files.

## 6. Tile types — current and planned

| Type            | Movable | Behaviour script | Status          |
|-----------------|:-------:|------------------|-----------------|
| Basic / yellow  | yes     | (drag/drop only) | shipped         |
| Immovable / red | no      | (drag/drop only) | shipped         |
| Special / green | no      | `Green.cs`       | shipped         |
| Portal          | no      | `Portal.cs`      | shipped         |
| Time-reversible | yes     | TBD              | planned         |
| (future)        | ?       | ?                | open            |

Every type gets its own `TileDefinition` SO. Any new behaviour goes in
its own component on the prefab — not as a branch inside `DragDropSystem`
or `Draggable`.
