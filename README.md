# Ludicrous Speed

<p align="center">
  <img src="assets/readme/hero.webp" width="100%" alt="The Ironclad slashing through a plaid vortex with Whirlwind and Dazed cards beside badges for 1x to 4x combat and normal speed while thinking.">
</p>

Speed up Slay the Spire 2 combat actions and triggered effect chains from a Ludicrous Mode setting below Fast Mode.

Vanilla Fast Mode shortens only the waits written to respect it. Triggered effects, such as an enemy adding status cards to your deck, still wait on full-length timers. Ludicrous Speed runs those waits at Fast Mode's speed too, and it can run everything in combat at two or four times that speed. For the higher levels, the mod raises Godot's `Engine.TimeScale`, and restores `1.0` while you think, pick cards, or wait for co-op teammates.

![Frame-by-frame speed gating flow from live game state to 4x combat resolution or 1x idle play.](assets/readme/speed-gating.svg)

## See the difference

Each clip plays the same 9-energy Whirlwind on the same turn at each setting.

The elite in the first clip adds a Dazed card to your draw pile on every hit, and Fast Mode waits at full length for each one. At 1×, those waits run at Fast Mode's speed.

![Whirlwind against the elite at each setting: Fast Mode only takes 6.3 seconds, 1× takes 4.0, 2× takes 2.1, and 4× takes 1.1.](assets/readme/whirlwind-bee-elite.webp)

The enemy in the second clip adds nothing when you hit it, so 1× takes the same time as Fast Mode.

![Whirlwind against a regular enemy: Fast Mode only and 1× both take 1.7 seconds.](assets/readme/whirlwind-regular-enemy.webp)

## Requirements

You need the game to play with the mod, and the .NET SDK to build it.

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

## Settings

Open **Settings**, then **General**. The **Ludicrous Mode** and **Effect Delays** selectors appear below Fast Mode.

![The settings screen with Ludicrous Mode at 1× and Effect Delays at None below Fast Mode, and the hover tip for Effect Delays.](assets/readme/effect-delays-row.webp)

You can change them in the main menu or during a run, and a change applies at once. Their names and hover tips follow the game's language, in all 17 languages the game supports. AI wrote the translations. Corrections to the files in `src/LudicrousSpeed.Core/Localization/` are welcome.

| Level | Behaviour |
| --- | --- |
| Off | Leaves the game as it ships. |
| 1× (default) | True Fast Mode. The moments where Fast Mode still slows down now run at Fast Mode's speed. |
| 2× | Everything in combat runs at twice the speed of 1×. |
| 4× | Everything in combat runs at four times the speed of 1×. |

Ludicrous Mode also skips hitstop, the brief impact pause on heavy hits. With Fast Mode off, 1× keeps the game's normal speed, and 2× and 4× multiply it.

**Effect Delays** sets how long combat pauses for an added card, a shuffle, a buff, a debuff, or a triggered effect, such as an orb or Noxious Fumes. Attack animations keep the speed of the level.

| Option | Behaviour |
| --- | --- |
| Fast (default) | Effect pauses follow Fast Mode, including the ones that Fast Mode misses. |
| Faster | Effect pauses are half as long as with Fast. |
| None | Removes those pauses, so several effects can land at once. |

The level applies on top, so 2× runs each pause twice as fast. When Ludicrous Mode is Off, Effect Delays doesn't change anything. With Fast Mode off, Faster and None still shorten the pauses.

The mod stores the settings in `settings.json` in Slay the Spire 2's per-mod storage folder (`user://<platform>/<user-id>/mod_data/ludicrousspeed-25982e0e46f2a24d/data/settings.json`).

```json
{
  "ludicrousMode": 1,
  "effectDelays": "fast"
}
```

| Key | Type | Default | Behaviour |
| --- | --- | --- | --- |
| `ludicrousMode` | `number` | `1` | Sets the level: `0` for Off, or `1`, `2`, or `4`. The mod snaps any other number to the nearest level. |
| `effectDelays` | `string` | `"fast"` | Sets the effect pauses: `"fast"`, `"faster"`, or `"none"`. |

The mod reads the v0.1.0 keys when `ludicrousMode` is absent. `"enabled": false` or a `speedMultiplier` of `1` or less becomes Off, because v0.1.0 left the game at vanilla speed for both. A larger `speedMultiplier` snaps to the nearest level. The next change in the settings screen writes the current keys.

When `settings.json` is empty, `null`, invalid JSON, or holds a non-finite number or an unknown option, the mod logs a warning and uses defaults in memory without overwriting the file. The next change in the settings screen overwrites it.

## Check it works

Launch the game through Steam with mods turned on, then open `%APPDATA%\SlayTheSpire2\logs\godot.log`.

When no `[LudicrousSpeed]` line appears, check that the game has mods turned on and that its `mods/LudicrousSpeed` folder contains `LudicrousSpeed.dll`, `LudicrousSpeed.Core.dll`, and `LudicrousSpeed.json`.

| Log line | Meaning |
| --- | --- |
| `[LudicrousSpeed] Wrote default settings.json (SpeedConfig { LudicrousMode = X1, EffectDelays = Fast }).` | First run created default settings in mod storage. |
| `[LudicrousSpeed] Loaded settings.json (SpeedConfig { ... }).` | Settings loaded from mod storage. |
| `[LudicrousSpeed] Initialized Harmony patches for NHitStop.DoHitStop, Cmd.Wait, and Cmd.CustomScaledWait.` | The mod loaded and applied its patches. |
| `[LudicrousSpeed] The game has no ..., so those effect pauses keep their length.` | A game update renamed or removed the listed code. The mod still works, and those pauses run at the game's own length. |
| `[LudicrousSpeed] Attached ProcessFrame speed controller.` | The per-frame speed controller attached to Godot's scene tree. |
| `[LudicrousSpeed] Added the Ludicrous Mode and Effect Delays rows to the settings screen.` | The mod added both selectors to the settings screen. |
| `[LudicrousSpeed] Changed settings to SpeedConfig { ... }.` | You changed a selector in the settings screen. |
| `[LudicrousSpeed] Speed 2x in PlayPhase.` | The mod changed the speed of the game during that phase of combat. `Speed 1x` means it returned to normal speed. The game hides this line by default. To show it, add `-log Generic Debug` to the game's Steam launch options. With Ludicrous Mode at 1×, the mod never changes the speed of the game, so this line doesn't appear. |
| `[LudicrousSpeed] Skipped NHitStop.DoHitStop while accelerated.` | The mod skipped hitstop on a heavy hit. |

## How it works

The mod changes only the speed of the game. It leaves simulation rules and network sync untouched.

It declares `affects_gameplay: false`, and it doesn't depend on other mods.

1. **Snapshot live state.** `SpeedRuntime` reads the game's state every frame, on `SceneTree.ProcessFrame`. It reads combat status, the Fast Mode setting, the action executor, and the synchronised combat phase. It also reads the UI gates: `NOverlayStack`, `NModalContainer`, and the combat hand selection state.
2. **Apply the gating policy.** `SpeedPolicy` activates only when Ludicrous Mode isn't Off. Combat must be active, not ending, and unpaused. The game itself pauses a single-player fight behind the deck, settings, and map screens, and a co-op fight keeps running at the level behind them. Acceleration stops while an overlay, card-selection prompt, or modal is open. Either the action executor runs or the combat phase matches the busy whitelist (`PreCombatSetup`, `PreEndTurnPhaseOne`, `EndTurnPhaseOne`, `EndTurnPhaseOneFlush`, `NotPlayPhase`).
3. **Shorten effect pauses.** Fast Mode shortens `Cmd.CustomScaledWait`, and misses most calls to a plain `Cmd.Wait`. A Harmony prefix on `Cmd.Wait` reads the caller, and halves the pause in Fast Mode when `EffectPauses` lists that caller. The list covers added cards, shuffles, and triggered effects. The mod halves them to match the game. In v0.115.0, the game's own calls to `Cmd.CustomScaledWait` wait a median of twice as long in Normal Mode. Unlisted pauses keep the game's length, because most of them time an animation, a visual, or speech. For Faster and None, the prefix also shortens the listed `Cmd.CustomScaledWait` pauses, such as the one after a buff or a debuff.
4. **Manage `Engine.TimeScale`.** The target is the level's multiplier, and the mod never goes above it. `TimeScaleArbiter` decides when `SpeedRuntime` writes `Engine.TimeScale`. It applies the target when the target rises above `1.0` or changes beyond a tiny tolerance. It restores `1.0` on leaving acceleration or exiting the scene tree. It skips writes when it doesn't own `Engine.TimeScale`.
5. **Skip hitstop.** A Harmony prefix skips `NHitStop.DoHitStop` only while Ludicrous Mode applies. At 1× with Fast Mode off, hitstop stays. Skipping it avoids a wall-clock pause that Fast Mode misses, and an `Engine.TimeScale` reset at 2× and 4×.

## Limits

The mod speeds up combat alone, and some waits keep their own timing.

- Vanilla `Instant` mode already skips the waits that Ludicrous Mode speeds up, so Ludicrous Mode adds only its combat multiplier and its hitstop skip there.
- Out-of-combat transitions, events, and map travel stay at `1.0` speed.
- A heavy hit can start `NHitStop` while acceleration is off and combat can accelerate on the next frame. In that case, the hitstop finishes on its own timer before the next active transition restores the multiplier.
- A few enemy animations, such as Kaiser Crab's attacks, ignore Fast Mode. They keep the game's speed at 1×, and follow the level at 2× and 4×.
- Another mod's own pauses keep the length their author gave them. When another mod calls the game's listed code, the pauses inside that code shorten too.
- **Reset Gameplay** in the settings screen leaves Ludicrous Mode and Effect Delays unchanged.

## Layout

The rules that decide the speed sit apart from the code that touches the game, so tests can run without it.

- `src/LudicrousSpeed/` holds the mod's entry point, Godot runtime adapter, settings rows, Harmony patches, settings storage, project file, and manifest.
- `src/LudicrousSpeed.Core/` holds the pure configuration, policy, effect pause list, and arbiter library with no game references.
- `tests/LudicrousSpeed.Core.Tests/` holds the xUnit tests for the core library, and one that checks the mod against the first three of Mega Crit's [Workshop rules](https://megacrit.com/sts2-mod-rules/).
- `assets/readme/` holds the README art and diagrams.
- `assets/workshop/` holds the Steam Workshop metadata and preview art.
- `.config/` holds the local .NET tool manifest.
- `.githooks/` holds the leak guard's script and git hooks.
- `.github/workflows/` holds the test, code quality, prose quality, issue prose, leak guard, release, and Dependabot merge workflows.
- `.github/actions/` holds the versions of the shared checks, and `.github/dependabot.yml` keeps them current.
- `scripts/` holds the Steam Workshop upload script.
- `artifacts/` receives build output and stays out of git.

Slay the Spire 2 loads the mod from its own `mods/` folder. The game doesn't require any file at a fixed path in this repository.

## Code quality

The code quality workflow runs the shared check in [`HaydenReeve/.github`](https://github.com/HaydenReeve/.github) on every pull request that changes code, build files, or workflows.

It posts the result as a comment. It fails a pull request that introduces an error or a warning, makes a tidy file untidy, or doesn't build. A file is untidy when `jb cleanupcode` would change it. When a pull request edits the code that an older finding points at, that finding blocks too.

To run the tools locally, install the .NET 9 SDK for the build and the .NET 10 SDK for the JetBrains tools.

1. `dotnet tool restore`
2. `dotnet build --no-incremental` lists the compiler warnings.
3. `dotnet jb inspectcode LudicrousSpeed.sln --no-build --severity=WARNING --output=artifacts/inspection.sarif --disable-settings-layers="GlobalAll;GlobalPerProduct"` writes the inspection warnings to a report.
4. `dotnet jb cleanupcode LudicrousSpeed.sln --no-build --profile="Custom: Full Cleanup" --disable-settings-layers="GlobalAll;GlobalPerProduct"` cleans up the code. Commit your own changes first.

The check uses the rules in `HaydenReeve/.github`. `.editorconfig`, `LudicrousSpeed.sln.DotSettings`, and `.config/dotnet-tools.json` are copies for Rider and for these commands.

## Contributing

The repository's leak guard blocks commits and pushes that contain personal or machine-specific data.

See the [hooks README](.githooks/README.md) to set it up once in each clone. The shared checks in [`HaydenReeve/.github`](https://github.com/HaydenReeve/.github) read every pull request, and a leak, a failing unit test, or new text that breaks the prose rules blocks the merge.

## Releasing

A version tag starts the release workflow, and you upload the release to the Steam Workshop from your own PC.

1. Open a pull request that sets `version` in `src/LudicrousSpeed/LudicrousSpeed.json` to the release version. In the same pull request, write that version's Steam change note in the `changeNote` field of `assets/workshop/workshop.json`, and include `vX.Y.Z` in the note. Squash-merge the pull request.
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

The mod uses the GNU Affero General Public License, version 3 only (`AGPL-3.0-only`). See [LICENSE](LICENSE).

Ludicrous Speed is an unofficial fan mod. Mega Crit doesn't endorse or support it. Mega Crit owns the game art in the `.webp` images under `assets/readme/` and in the images under `assets/workshop/`. The `AGPL-3.0` licence doesn't cover that art.
