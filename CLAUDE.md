# CLAUDE.md

Guidance for AI assistants working in the **Space and Time** repository. Read
this before making changes; it captures the structure, conventions, and the
known sharp edges of this codebase.

---

## 1. Project at a glance

- **Genre / pitch:** 2D top-down puzzle-action game. The player explores a
  rearrangeable grid of "tiles" (rooms), shoots projectiles, picks up keys,
  fights enemies, charges portals, and reaches an exit door — all on a
  countdown timer that doubles as the player's health.
- **Origin:** Built during a game jam over ~1 day (the bulk of commits are
  dated **2025-06-08**). It is now being refactored into a codebase that
  can sustain long-term development — see `REFACTORING_PLAN.md`. Phases
  0–7 are done; expect some jam-era code to remain in places the plan
  hasn't reached yet.
- **Engine:** **Unity 6 (`6000.3.6f1`)** with the **Universal Render Pipeline
  (URP)** and the **2D Feature** package.
- **Primary build target:** **WebGL.** Build output is not committed (see
  §8).

---

## 1a. Design philosophy — read this before adding anything new

**The game is being actively developed and its content will keep growing.**
New tile types, new enemy archetypes, new projectiles, new interactables,
new mechanics, new levels, and new visual styles are all expected.

Treat every system as if it will gain a sibling within a month:

- **Modular.** A system does one thing. Movement, attacking, pausing, time
  tracking, tile placement — each lives in one file with one
  responsibility. New behaviour goes in a new file, not bolted onto an
  existing one.
- **Independent.** No system reaches into another system's internals.
  Communication goes through interfaces, ScriptableObject data, or events.
  Avoid `FindFirstObjectByType` when a service exists for the thing you
  need (`GameSystems.State`, `GameSystems.Time`, `GameInput`).
- **Replaceable.** Any concrete implementation should be swappable for
  another behind the same interface. This is why we have `IGameTime` /
  `IGameState`, `EnemyDefinition`, `TileDefinition`. A new behaviour =
  a new `ScriptableObject` (data) and/or a new component (logic), not an
  edit to a god class.
- **Expandable.** Adding a new tile colour, a new enemy archetype, or a
  new projectile must require only:
  1. one new ScriptableObject asset (data), and
  2. optionally one new MonoBehaviour component (behaviour).
  No edits to `DragDropSystem`, `Enemy.cs`, etc. If you find yourself
  about to add a switch/case or an enum branch in a long-lived system,
  stop and ask whether the new variant should live in its own component
  or definition instead.

**Tile types known to be in scope:**

- *Basic / movable* — yellow tiles, the puzzle's main mover. Wired via
  `YellowTileDefinition` (or per-instance variants going forward).
- *Immovable* — red tiles, locked in place. Wired via
  `RedTileDefinition`.
- *Time-reversible* — a planned movable variant; details to be designed.
  When added, it will get its own `TileDefinition` and (likely) its own
  behaviour component.
- *Special / interactive* — the current green / portal tiles, which
  carry their own behaviour script (`Green.cs`, `Portal.cs`). New
  variants should follow the same pattern: a `TileDefinition` plus an
  optional behaviour component, never an edit to `DragDropSystem`.

Expect more types beyond these. If you write code that hardcodes the
current set, you are creating tomorrow's bug.

---

## 2. Repository layout

```
SpaceAndTime/
├── Assets/
│   ├── Animations/               # Animator controllers + .anim clips (flat)
│   ├── Data/                     # Per-type definitions: enemy, tile, projectile, item assets
│   ├── Images/MainMenu/          # Main-menu raster art
│   ├── Material/                 # Physics materials
│   ├── Prefabs/                  # Gameplay prefabs (flat folder)
│   ├── Resources/Data/           # GameSettings.asset, LevelSequence.asset (loaded via .Current)
│   ├── Scenes/                   # See §3
│   ├── Scripts/<Module>/         # Gameplay code, one folder + asmdef per module (see §4)
│   ├── Settings/                 # URP renderer + scene template
│   ├── Sounds/                   # .wav music + sfx (large, uncompressed)
│   ├── Sprites/                  # Mixed-language subfolders (see §6)
│   ├── Tests/EditMode/           # EditMode tests + their asmdef
│   ├── Texture/                  # (empty / placeholder)
│   ├── TextMesh Pro/             # Stock TMP install
│   ├── InputSystem_Actions.inputactions   # Project-wide input actions (see §5)
│   ├── DefaultVolumeProfile.asset
│   └── UniversalRenderPipelineGlobalSettings.asset
├── Packages/                     # manifest.json + packages-lock.json
├── ProjectSettings/              # Unity project settings (commit these!)
├── .github/PULL_REQUEST_TEMPLATE.md
├── .editorconfig                 # 4-space indent, Allman braces, LF
├── README.md, LICENSE, ARCHITECTURE.md
├── REFACTORING_PLAN.md           # Phased refactor plan + progress checkboxes
├── .vsconfig, .idea/             # IDE settings (committed)
└── .gitignore                    # Unity gitignore + /Web/, /WebBuild/ and *.zip
```

There is **no CI config** yet (planned in Phase 9).

---

## 3. Scenes

`ProjectSettings/EditorBuildSettings.asset` lists three scenes in the build:

| Index | Scene             | Role                                  |
|------:|-------------------|---------------------------------------|
| 0     | `mainMenu.unity`  | Title screen, "Play" / "Quit"         |
| 1     | `Level1.unity`    | First playable level                  |
| 2     | `Level2.unity`    | Second playable level (currently last)|

**Play order comes from `Assets/Resources/Data/LevelSequence.asset`,
not from Build Settings.** It lists the main menu, the levels in order
(each with a display name), and an optional end scene shown after the
last level (empty = back to the main menu).

- All scene loading goes through the static `LevelFlow` (`Levels/`):
  `StartGame`, `LoadLevel(index)`, `LoadNextLevel`, `RestartLevel`,
  `LoadMainMenu`. **Never call `SceneManager.LoadScene` elsewhere**, and
  never use build indices.
- After `LevelCleared`, `LevelFlowRunner` (created automatically at
  startup, kept across scenes) waits for `GameInput.ContinuePressed` and
  calls `LevelFlow.LoadNextLevel()`.
- **To add a level:** create the scene, then add it to
  `LevelSequence.asset`. Editing the asset appends missing scenes to
  Build Settings; the build check does it again before each build.
- Build Settings index `0` is still the scene a player build starts in,
  so keep `mainMenu.unity` first there.

These scenes exist in `Assets/Scenes/` but are **not** in the build —
treat them as scratch/dev scenes and do not delete without asking:
`AAAAAAAA.unity`, `Bandrejnane.unity`, `Dusan.unity`, `SampleScene.unity`,
`SampleSceneAgain.unity`.

---

## 4. Script inventory (`Assets/Scripts/`)

Scripts are grouped into module folders, each with its own assembly
definition (`SpaceAndTime.<Module>.asmdef`). There are **no namespaces**
yet — every type is in the global namespace (namespaces are a deferred
Phase 4 item).

Assembly references (no cycles allowed):

| Assembly | References |
|---|---|
| `SpaceAndTime.Input` | `Unity.InputSystem` (leaf) |
| `SpaceAndTime.Core` | — (leaf) |
| `SpaceAndTime.Levels` | Core, Input |
| `SpaceAndTime.Levels.Editor` | Levels (Editor only) |
| `SpaceAndTime.Camera` | Input |
| `SpaceAndTime.Audio` | Core |
| `SpaceAndTime.Enemies` | Core |
| `SpaceAndTime.Tiles` | Core, Input |
| `SpaceAndTime.Projectiles` | Core |
| `SpaceAndTime.Player` | Core, Projectiles, Input |
| `SpaceAndTime.UI` | Core, `UnityEngine.UI`, Input, Levels |
| `SpaceAndTime.Interactables` | Core, Player |
| `SpaceAndTime.Tests.EditMode` | Core + test framework (Editor only) |

If a new script needs a type from another module, add that module to its
asmdef's `references` — and check that this doesn't create a cycle.

**Input/** — `GameInput.cs`: static facade over the project-wide input
actions. The only code that touches the Input System package.

**Core/**
- `IGameState.cs` / `GameManager.cs` — paused / game-over / level-cleared
  state and their events.
- `IGameTime.cs` / `GameTimeManager.cs` — the countdown (also the
  player's HP) and `TimeChanged`.
- `GameSystems.cs` — per-scene service locator for the two services above.
- `GameSettings.cs` — global tunables ScriptableObject.
- `IProjectileTarget.cs` — implemented by anything a projectile can hit.
- `ComponentPool.cs` — fixed pool over a holder's pre-placed children.

**Levels/**
- `LevelSequence.cs` — the play-order asset; `LevelEntry.cs` (scene +
  display name); `SceneRef.cs` (scene asset in the editor, stored path in
  builds).
- `LevelFlow.cs` — static, stateless scene loading (see §3).
- `LevelFlowRunner.cs` — auto-created; loads the next level on Continue.
- `Editor/SceneRefDrawer.cs` (scene-only inspector field),
  `Editor/LevelSequenceBuildCheck.cs` (pre-build validation).

**Player/**
- `PlayerController.cs` — movement, sprite waddle, death (subscribes to
  `PlayerDied`).
- `PlayerAttack.cs` — aims at the pointer and fires from a
  `ComponentPool<Projectile>` over `fireballHolder`'s children.
- `PlayerInventory.cs` — item counts per `ItemDefinition`; collects any
  `IPickup` it touches. `ItemDefinition.cs`, `IPickup.cs`.
- `HandController.cs` — custom cursor (idle/pinch hand sprites).

**Enemies/**
- `Enemy.cs` — generic driver: definition, sight of the player, pause,
  death (an `IProjectileTarget`). Runs the `IEnemyBehaviour` components
  on the same GameObject, highest `Priority` first; the first whose
  `Tick` returns true acts that step, otherwise the enemy stands still.
- Behaviours: `MeleeAttack.cs` (priority 10; drains time in range, raises
  `AttackStarted` / `AttackStopped`), `ChasePlayer.cs` (priority 0;
  chases, then searches the last-seen spot). Both sit on
  `EnemyCandle.prefab`, so every enemy variant inherits them.
- `EnemyDefinition.cs` — per-archetype stats. `DiodeParticleSystem.cs` —
  FX on `MeleeAttack`'s events.

**Tiles/**
- `DragDropSystem.cs` — owns the `Dictionary<Vector2Int, GameObject>` of
  placed tiles; mouse-driven move + rotate; neighbour wall updates.
- `Draggable.cs` — per-tile component, reads its `TileDefinition`.
- `TileDefinition.cs` — per-tile-type data.

**Interactables/**
- `Door.cs` — consumes its `requiredItem` from the player's inventory
  and calls `IGameState.TriggerLevelCleared()`.
- `ItemPickup.cs` — an `IPickup` that adds an `ItemDefinition` (e.g.
  `KeyItem`) to the inventory. Was `Key.cs`; same script GUID.
- `Portal.cs` + `PortalCollider.cs` — multi-stage portal that "charges" when
  hit by projectiles, then teleports the player.
- `Green.cs` + `GreenCollider.cs` — multi-stage destructible (vine/road).
  `PortalCollider` and `GreenCollider` are `IProjectileTarget`s.

**Projectiles/** — `Projectile.cs` (generic; `Launch(position, direction)`,
notifies `IProjectileTarget`s it hits) and `ProjectileDefinition.cs`.

**Camera/** — `CameraController.cs` (smooth follow, optional bounds),
`CameraZoom.cs` (scroll zoom).

**Audio/** — `SongSpeedUp.cs`: swaps music tracks by remaining time.

**UI/** — `UIManager.cs` (pause/resume animations, restart, quit, main
menu), `MainMenu.cs`, `PauseMenuButton.cs`, `WatchManager.cs` (clock fill),
`Dies.cs` / `Wins.cs` (show panels on `PlayerDied` / `LevelCleared`).

---

## 5. Conventions & invariants

### Coding style
- **C# version:** Unity 6 default (C# 9). No `nullable` enabled.
- **Formatting:** `.editorconfig` — 4-space indent, Allman braces, LF.
- **Naming:** PascalCase for types and public methods, camelCase for
  locals and fields; `_camelCase` is used for newer private fields. Phase 1
  standardised most of the jam-era names; match the surrounding file when
  it is consistent.
- **Comments:** English. The Serbian inline comments were translated in
  Phase 1; Serbian remains in asset and folder names (see §6).

### Architecture invariants
- **Tunable values live in ScriptableObjects.**
  - `GameSettings` (singleton, loaded from
    `Assets/Resources/Data/GameSettings.asset` via `GameSettings.Current`)
    holds the global numbers: `startingTime`, `maxTime`,
    `enemyAttackTimeDrain`, `musicMediumThreshold`, `musicFastThreshold`.
    **Do not** reintroduce hardcoded 75/2/50/25 values — read them from
    `GameSettings.Current`.
  - Per-type definitions live under `Assets/Data/`, and every prefab of
    that type must have one assigned (missing ones log an error):
    - `EnemyDefinition` — enemy stats. **A new enemy** = a prefab
      (usually a variant of `EnemyCandle`) + a new `EnemyDefinition` +
      optionally a new `IEnemyBehaviour` component. No `Enemy.cs` edit.
    - `TileDefinition` — tile data; `Draggable.IsMovable` reads
      `isMovable`. **A new tile type** = a new `TileDefinition` (and a
      behaviour component if it has unique logic). Immovable tiles are
      Prefab Variants (`*Imovable.prefab`) overriding the sprite and the
      definition.
    - `ProjectileDefinition` — speed, lifetime, time cost per shot,
      hit mask, optional hit effect. **A new projectile** = a new
      definition on a projectile prefab.
    - `ItemDefinition` — a carryable item (`KeyItem`). **A new item** =
      a new definition on an `ItemPickup`; doors and other consumers
      take the item they need as a field.
- **Talking to things you hit or touch goes through interfaces**, never
  concrete types: projectiles call `IProjectileTarget.OnProjectileHit()`
  on what they hit (Core); `PlayerInventory` calls `IPickup.PickUp()` on
  pickups it touches (Player). A new hittable thing or pickup implements
  the interface; don't add a type check to `Projectile` or the inventory.
- **Pools:** reuse `ComponentPool<T>` (Core) instead of hand-rolling a
  pool.
- **Session state lives behind services, not statics.**
  - `IGameState` (implemented by `GameManager`) owns `IsPaused`,
    `IsGameOver`, `IsLevelCleared` plus the events `Paused`, `Resumed`,
    `PlayerDied`, `LevelCleared`. Reach it via `GameSystems.State`.
  - `IGameTime` (implemented by `GameTimeManager`) owns the countdown
    plus the `TimeChanged` event. Reach it via `GameSystems.Time`.
  - **Do not reintroduce static mutable game state.** When a system
    reacts to a transition (player died, level cleared, paused/resumed),
    subscribe to the matching event instead of polling a flag every frame.
- **Core never references a gameplay module.** Gameplay modules
  reference Core, so the reverse would be a cycle. When Core needs a
  gameplay module to react, raise an event on `IGameState` / `IGameTime`
  and let the module subscribe (e.g. `PlayerController` listens for
  `PlayerDied` to play its death).
- **Pause is a "current-state" check, not a polled change.** Per-frame
  `Update` guards that skip work when paused are written
  `if (GameSystems.State?.IsPaused ?? false) return;`. Use events when
  you care about the transition; use the property when you care about
  the value right now.
- **Health and the timer share one value.** `IGameTime.ReduceTime`
  returns `false` and triggers `PlayerDied` (via `IGameState.TriggerGameOver`)
  when the time would go non-positive.
- `IGameState.TriggerLevelCleared()` sets `IsLevelCleared = true` and
  pauses the game; `Continue` (Space) afterwards loads the next level
  via `LevelFlowRunner` → `LevelFlow.LoadNextLevel()`.
- The drag/drop tile registry (`DragDropSystem.draggableObjects`) is
  keyed by `Vector2Int` cell coordinates on `DragDropSystem.grid`. Tiles
  register themselves in `Draggable.Start()`.
- **Layers used (see `ProjectSettings/TagManager.asset`):**
  `3 Player`, `6 Enemy`, `7 Wall`, `8 Dragged`, `9 Item`, `10 Projectile`.
  Some code still hard-codes these layer numbers
  (`DragDropSystem.SetLayerRecursively` toggles between `7` and `8`;
  `ProjectileDefinition.hitMask` defaults to "everything but layer 3").
  Projectiles otherwise use their definition's `hitMask`. If you need to introduce a new layer,
  prefer `LayerMask.NameToLayer` — but expect existing code to keep using
  the literals.
- **Tags relied on:** `"Player"` (used by several `FindGameObjectWithTag`
  callers). Don't rename it.

### Input
- All gameplay input goes through the **Input System package** via the
  project-wide actions asset `Assets/InputSystem_Actions.inputactions`
  (assigned under Project Settings → Input System Package).
- Gameplay code reads input only through the static facade
  `GameInput` (`Assets/Scripts/Input/`, assembly `SpaceAndTime.Input`):
  `GameInput.Move`, `AttackPressed`, `PointerPosition`, `GrabPressed`,
  `GrabReleased`, `RotatePressed`, `Zoom`, `PausePressed`,
  `ContinuePressed`. **Do not use `UnityEngine.Input` or name keys in
  gameplay code**, and don't reference `Unity.InputSystem` from other
  assemblies.
- To add a control: add the action to the asset (in the right map:
  `Player`, `Pointer`, `Tiles`, `Camera`, `Game`), add one property to
  `GameInput`, and add `SpaceAndTime.Input` to the consuming module's
  asmdef if it isn't there yet. Leave the `UI` map alone: the scenes'
  `InputSystemUIInputModule` uses it.
- Active Input Handling is still "Both" in Player Settings.

### Prefabs / scenes
- Prefabs live flat in `Assets/Prefabs/`. Variant prefabs were renamed to
  drop Unity's auto-generated space (`EnemyCandleSecondVariant.prefab`,
  `EnemyDiodaVariant.prefab`, `EnemyHourglassVariant.prefab`).
- Several `*Imovable.prefab` variants exist (immovable versions of tiles).
  `Imovable` is a typo of "Immovable"; leave it alone unless doing a
  coordinated rename through the Unity editor.

---

## 6. Languages in the codebase

This is a multilingual codebase. You will encounter:

- **Serbian** identifiers and folder names — primarily for art assets.
  Examples: `CrveniTajlovi/` ("red tiles"), `PokretniTajlovi(Zuti)/`
  ("movable tiles (yellow)"), `Ruka/` ("hand"), `VrataKljuc/`
  ("door key"). Scene name `Bandrejnane`.
- **English** code identifiers and comments.
- **Occasional swearing/banter** in old commit messages. Treat these as
  informal — do not echo them in commits or PRs you author.

When adding new content, **prefer English** for new identifiers, file
names, and comments. Do not mass-rename existing Serbian assets without
explicit user direction — asset GUIDs follow the `.meta` files, not the
filenames, so renames are safe in theory, but the scenes/prefabs reference
sprites by serialized GUID and will silently miss any renames that aren't
done through the Unity editor.

---

## 7. Known sharp edges (read before editing)

Resolved by the refactor so far: the duplicate pause system, the
file/class-name mismatch, static game state, leftover debug logs, empty
Unity messages, untranslated comments, the committed WebGL build,
scene loading by build index (now `LevelFlow` + `LevelSequence`), the
`TileType` enum, and the orphan `wasdMovement` field.

Still open:

1. **`FindFirstObjectByType` / `FindGameObjectWithTag` in `Start`.** Many
   scripts grab references this way (`Draggable`, `Portal`, `Enemy`'s
   player lookup, `CameraController`, `GameSystems`' fallback). If the script's `Start`
   runs before the target exists, it silently fails. New code should
   prefer `[SerializeField]` references or the services in §5.
2. **`WatchManager`'s clock fill** is `.75f - remaining / 100f`: it
   assumes a 75-second maximum instead of reading `IGameTime.MaxTime`.
   Changing `maxTime` in `GameSettings` will misdraw the clock.
3. **Build folders.** `/Web/`, `/WebBuild/` and `*.zip` are git-ignored;
   a build written anywhere else will show up as untracked. Don't commit
   build output.
4. **Some prefabs and scenes were wired by hand-edited YAML** in Phase 7
   (enemy behaviours, player inventory, key/door items). If one looks
   odd in the inspector, re-save it from the editor rather than editing
   the YAML further.

---

## 8. Build, run, and test workflow

There is no CI, no Makefile, no `package.json`-style scripts. Everything
goes through Unity.

### Opening the project
1. Install Unity Hub.
2. Install **Unity `6000.3.6f1`** (the version recorded in
   `ProjectSettings/ProjectVersion.txt`). Newer 6.x patch releases will
   prompt an upgrade — let it happen only if the user approves, then
   commit the updated `ProjectVersion.txt`.
3. Open the folder `SpaceAndTime/` in Unity Hub.

### Running in the editor
- Open `Assets/Scenes/mainMenu.unity` and press **Play**.
- Or open `Assets/Scenes/Level1.unity` directly to skip the menu.

### Building (WebGL)
- **File → Build Settings → Web**, then **Build**, into `Web/` at the
  repo root (git-ignored). Build output is never committed.

### Tests
- EditMode tests live in `Assets/Tests/EditMode/`
  (`SpaceAndTime.Tests.EditMode.asmdef`). Today there is one smoke test.
- Run them with **Window → General → Test Runner → EditMode → Run All**.
  A test that calls `Assert.Pass` shows its message with a stack trace in
  the details pane; that is still a pass.
- No PlayMode tests yet (Phase 9).

### Linting / formatting
- `.editorconfig` only. No Roslyn analyzers configured.

---

## 9. Working in this repo as an assistant

### General rules
- **Be conservative.** This codebase relies on implicit conventions
  (layer numbers, tag strings, prefab names). Changing any of those
  without a full sweep will silently break a scene.
- **Editor-only changes need verification.** Most non-trivial edits in
  Unity affect `.unity` and `.prefab` YAML files — you cannot fully
  validate those from the command line. You also cannot compile: Unity
  does that. State plainly when a change needs the Unity editor open to
  verify, and ask the user to confirm before committing.
- **Don't claim "ran tests", "compiles", or "verified in browser" unless
  it was actually done.** There is no headless harness in this repo.

### Editing scripts
- One script per file, class name matching file name, in the module
  folder it belongs to.
- Default to **not adding `Update`** to a new MonoBehaviour unless you
  need per-frame work. Prefer events, coroutines, or `FixedUpdate` for
  physics.
- New MonoBehaviours that need references should expose them as
  `[SerializeField] private` fields, not look them up with
  `FindFirstObjectByType`.
- Gate per-frame gameplay code on pause with
  `if (GameSystems.State?.IsPaused ?? false) return;`.
- New files need `.meta` files. Let Unity generate them, then commit them
  alongside the file.

### Editing scenes / prefabs
- Prefer to make changes through the Unity editor where possible. If you
  must hand-edit YAML, only do so for clearly mechanical changes (e.g.
  bulk-renaming a serialized field) and always show a diff to the user
  first.
- Be alert: **GUIDs in `.meta` files matter**. Never delete `.meta`
  files for assets that are referenced; this will detach every reference
  in every scene/prefab.

### Git workflow
- Refactor work happens on **`refactoring-the-codebase`**; push there,
  not `main`. Phases 0–1 are merged into `main`; later phases are not yet.
- Write conventional, imperative commit subjects (e.g. `refactor: phase 5
  migrate gameplay input to the Input System`). Don't match the old
  low-effort jam-era messages.
- **Never** `git push --force` to `main`. Never amend or rewrite history
  on a shared branch.
- Don't commit build output or other large binaries unless asked.

### When asked to add a feature
1. Find the closest existing analogue (e.g. "another tile type" → look
   at the green tile pair `Green.cs` + `GreenCollider.cs` and the portal
   pair `Portal.cs` + `PortalCollider.cs`).
2. Mirror that file/prefab pair rather than inventing a new architecture.
3. If the closest analogue is one of the refactor targets in
   `REFACTORING_PLAN.md`, ask whether the user wants the new feature in
   the **old style** (consistent, ships fast) or the **new style**
   (lifts a slice of the refactor with it).

### When asked to refactor
- Refer to `REFACTORING_PLAN.md`. Each phase there is scoped to be
  shippable on its own. Do not attempt the whole refactor in one PR.
  Tick its checkboxes (and note any deviation) as items land.
- After any structural refactor, re-open every scene in the editor and
  press Play — broken `[SerializeField]` references show up there, not
  in the compiler.

---

## 10. Quick reference: where is X?

| I want to…                                | Look at…                                  |
|-------------------------------------------|-------------------------------------------|
| Change starting time / max HP             | `Assets/Resources/Data/GameSettings.asset`|
| Change shot cost / speed / lifetime       | `Assets/Data/PlayerProjectileDefinition.asset` |
| Change shot cooldown                      | `PlayerAttack` component on `Player.prefab`|
| Tweak an enemy's stats                    | Its `EnemyDefinition` in `Assets/Data/`   |
| Add a new enemy                           | Variant of `EnemyCandle.prefab` + new `EnemyDefinition` (+ `IEnemyBehaviour` component if new behaviour) |
| Change chase / melee behaviour            | `Scripts/Enemies/ChasePlayer.cs`, `MeleeAttack.cs` |
| Add a tile type                           | New `TileDefinition` in `Assets/Data/`    |
| Add a collectable item                    | New `ItemDefinition` + an `ItemPickup` using it |
| Make something react to being shot        | Implement `IProjectileTarget` on its collider's GameObject |
| Change or add a control / key binding     | `InputSystem_Actions.inputactions` + `Scripts/Input/GameInput.cs` |
| Add a new level / change level order      | `Assets/Resources/Data/LevelSequence.asset` |
| Change how scenes load                    | `Scripts/Levels/LevelFlow.cs`             |
| Change pause behaviour                    | `Scripts/UI/UIManager.cs` (Pause/Resume)  |
| Change camera follow / bounds             | `Scripts/Camera/CameraController.cs`      |
| Music speed-up thresholds                 | `GameSettings.asset` (`musicMediumThreshold`, `musicFastThreshold`) |
| Tile drag/drop / rotate / placement       | `Scripts/Tiles/DragDropSystem.cs` + `Draggable.cs` |
| Win / lose UI                             | `Wins.cs` / `Dies.cs` + the panels they toggle on the Canvas prefab |
| Layer numbers / tags                      | `ProjectSettings/TagManager.asset`        |

---

## 11. Companion documents

- **`REFACTORING_PLAN.md`** — phased plan for evolving this game-jam
  codebase into something that can sustain a multi-year project, with
  per-item progress. Read it before making structural changes.
- **`ARCHITECTURE.md`** — short pointer into this file and the plan.
- **`README.md`** — human-facing overview and setup.
