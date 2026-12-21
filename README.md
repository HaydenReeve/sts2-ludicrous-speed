# Ludicrous Speed

<p align="center">
  <img src="assets/readme/hero.webp" width="100%" alt="The Ironclad slashing through a plaid vortex with Whirlwind and Dazed cards beside 4x combat and 1x idle badges.">
</p>

Speed up Slay the Spire 2 combat actions and triggered effect chains when you turn on Fast Mode.

Vanilla Fast Mode skips only some animations. Triggered effects that add status cards to your deck or chain automatic plays still wait on full-length timers and tweens. Ludicrous Speed raises Godot's `Engine.TimeScale` while combat actions and non-play phases resolve, then restores `1.0` while you think, pick cards, or wait for co-op teammates.

![Frame-by-frame speed gating flow from live game state to 4x combat resolution or 1x idle play.](assets/readme/speed-gating.svg)

## Requirements

- Slay the Spire 2, installed for Windows, with mods turned on in the game
- The .NET 9 SDK or later, to build the mod

The build uses `lamali.StS2.RefLib` reference assemblies from NuGet, so you don't need the game installed.

## Build and install

To install the mod during the build, set the Slay the Spire 2 install folder. That folder contains `data_sts2_windows_x86_64`.

- Set the `STS2_GAME_DIR` environment variable to that folder.
- Copy `Directory.Build.user.props.example` to `Directory.Build.user.props`, and set `Sts2GameDir` to that folder.

Then build from the repository root.

```sh
dotnet build -c Release
```

With the game folder set, the build copies `LudicrousSpeed.dll`, `LudicrousSpeed.Core.dll`, and `LudicrousSpeed.json` into the game's `mods/LudicrousSpeed` folder. If the game folder is unset or missing, the build skips the copy.

A Release build also assembles the Steam Workshop upload in `artifacts/workshop/`. It logs a build error and stops when `assets/workshop/image.png` or any image in `assets/workshop/previews/` is 1 MB (`1,000,000` bytes) or larger. Steam rejects files of that size.

Run the unit tests with `dotnet test`.

## Configuration

On first launch, the mod writes `settings.json` in Slay the Spire 2's per-mod storage folder (`user://<platform>/<user-id>/mod_data/ludicrousspeed-25982e0e46f2a24d/data/settings.json`).

```json
{
  "enabled": true,
  "speedMultiplier": 4
}
```

| Key | Type | Default | Behaviour |
| --- | --- | --- | --- |
| `enabled` | `bool` | `true` | Enables or disables acceleration. |
| `speedMultiplier` | `number` | `4.0` | Sets the `Engine.TimeScale` multiplier while active. The mod clamps values between `1.0` and `8.0`. Setting `1.0` leaves speed and hitstop (the brief impact pause on heavy hits) unchanged. |

When `settings.json` is empty, `null`, invalid JSON, or has a non-finite `speedMultiplier`, the mod logs a warning and uses defaults in memory without overwriting the file.

## Check it works

Launch the game through Steam with mods and Fast Mode turned on, then open `%APPDATA%\SlayTheSpire2\logs\godot.log`.

When no `[LudicrousSpeed]` line appears, check that the game has mods turned on and that its `mods/LudicrousSpeed` folder contains `LudicrousSpeed.dll`, `LudicrousSpeed.Core.dll`, and `LudicrousSpeed.json`.

| Log line | Meaning |
| --- | --- |
| `[LudicrousSpeed] Wrote default settings.json (speedMultiplier=4).` | First run created default settings in mod storage. |
| `[LudicrousSpeed] Loaded settings.json (enabled=..., speedMultiplier=...).` | Settings loaded from mod storage. |
| `[LudicrousSpeed] Disabled by configuration (enabled=..., speedMultiplier=...).` | The mod skipped patching and frame polling because settings disabled acceleration. |
| `[LudicrousSpeed] Initialized Harmony patch for NHitStop.DoHitStop.` | The mod loaded and patched hitstop. |
| `[LudicrousSpeed] Attached ProcessFrame speed controller.` | The per-frame speed controller attached to Godot's scene tree. |
| `[LudicrousSpeed] Activated 4x during combat resolution.` | The controller raised `Engine.TimeScale` for the first active combat frame (at the default `4x` multiplier). |
| `[LudicrousSpeed] Skipped NHitStop.DoHitStop while accelerated.` | The mod skipped hitstop on a heavy hit while accelerated. |

## How it works

The mod declares `affects_gameplay: false`. It doesn't depend on external mods. It leaves simulation rules and network sync untouched.

1. **Snapshot live state.** Every frame on `SceneTree.ProcessFrame`, `SpeedRuntime` reads Fast Mode, combat status, the action executor, the synchronised combat phase, and UI gates (`NOverlayStack`, `NModalContainer`, `NCapstoneContainer`, `NMapScreen`, and the combat hand selection state).
2. **Apply the gating policy.** `SpeedPolicy` activates only when the mod is on, Fast Mode is on, and `speedMultiplier` is finite and above `1.0`. Combat must be active, not ending, and unpaused, with the action executor unpaused. Acceleration stops while an overlay, card-selection prompt, modal, capstone (such as deck view or settings), or map screen is open. Either the action executor runs or the combat phase matches the busy whitelist (`PreCombatSetup`, `PreEndTurnPhaseOne`, `EndTurnPhaseOne`, `EndTurnPhaseOneFlush`, `NotPlayPhase`).
3. **Manage `Engine.TimeScale`.** `TimeScaleArbiter` decides when `SpeedRuntime` writes `Engine.TimeScale`. It applies the clamped multiplier on entering acceleration or changing the target beyond a tiny tolerance. It restores `1.0` on leaving acceleration or exiting the scene tree. It skips writes when it doesn't own `Engine.TimeScale`.
4. **Skip hitstop while accelerated.** A Harmony prefix skips `NHitStop.DoHitStop` only when the live policy reports acceleration. Skipping it avoids wall-clock pauses and `Engine.TimeScale` resets during fast chains.

## Limits

- The mod applies only when you select `Fast` mode. It stays inactive in `Normal` and `Instant` modes.
- Out-of-combat transitions, events, and map travel stay at `1.0` speed.
- A heavy hit can start `NHitStop` while acceleration is off and combat can accelerate on the next frame. In that case, the hitstop finishes on its own timer before the next active transition restores the multiplier.
- Settings changes apply after you restart the game.

## Layout

- `src/LudicrousSpeed/` holds the mod's entry point, Godot runtime adapter, Harmony hitstop patch, project file, and manifest.
- `src/LudicrousSpeed.Core/` holds the pure configuration, policy, and arbiter library with no game references.
- `tests/LudicrousSpeed.Core.Tests/` holds the xUnit tests for the core library.
- `assets/readme/` holds the README art and diagrams.
- `assets/workshop/` holds the Steam Workshop metadata and preview art.
- `.config/` holds the local .NET tool manifest.
- `.githooks/` holds the leak guard's git hooks.
- `.github/workflows/` holds the test, lint, and release workflows.
- `scripts/` holds the Steam Workshop upload script.
- `artifacts/` receives build output and stays out of git.

Slay the Spire 2 loads the mod from its own `mods/` folder. The game doesn't require any file at a fixed path in this repository.

## Contributing

The repository's leak guard blocks commits and pushes that contain personal or machine-specific data. See the [hooks README](.githooks/README.md) to set it up once in each clone.

## Releasing

1. Set `version` in `src/LudicrousSpeed/LudicrousSpeed.json` to the release version in a pull request, and squash-merge it.
2. Tag that commit `vX.Y.Z`.
3. Push the tag.
4. Wait for the release workflow to finish creating the draft GitHub release.
5. Review the draft's notes.
6. Publish the release.
7. With Steam running and signed in, set `STS2_MOD_UPLOADER_DIR` to the folder that contains Mega Crit's `ModUploader.exe`, then run the upload script from PowerShell 7.

```powershell
./scripts/Publish-Workshop.ps1 -Tag vX.Y.Z
```

Use `-FirstUpload` once to create the private Workshop item and write its ID to `assets/workshop/mod_id.txt`. Commit that file before the next release.

## Licence

The mod uses the `GPL-3.0` licence. See [LICENSE](LICENSE).

Ludicrous Speed is an unofficial fan mod. Mega Crit doesn't endorse or support it. Mega Crit owns the game art in `assets/readme/hero.webp` and in the images under `assets/workshop/`. The `GPL-3.0` licence doesn't cover that art.
