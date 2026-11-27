# Turn It Off

A Valheim mod that turns the game's weather particles (snow, rain, fog, mist, dust, ash and more) on or off one by one. Built on [BepInEx](https://github.com/BepInEx/BepInEx) and [Jötunn](https://github.com/Valheim-Modding/Jotunn).

The player-facing description, settings list and install steps are in [`TurnItOff/Package/README.md`](TurnItOff/Package/README.md), which is the README packaged for Thunderstore.

## Project layout

| Path | What it is |
|---|---|
| `TurnItOff/TurnItOffPlugin.cs` | Plugin entry point: binds the config, sets up Harmony patches and reapplies settings when they change |
| `TurnItOff/MainConfig.cs` | The config sections and particle settings, and the game particle system names each setting controls |
| `TurnItOff/Particles.cs` | Turns particle systems off or on to match their settings |
| `TurnItOff/Patches/` | Harmony patches on the game's weather (`EnvMan`) and particle code |
| `TurnItOff/Package/` | Thunderstore package files: README, CHANGELOG, manifest.json, icon.png |
| `Shared/ModSettings/` | Shared code for the in-game mod settings panel and config rounding |

## Building

1. Set your Valheim install folder in `Environment.props` (`VALHEIM_INSTALL`). The built DLL is copied to `BepInEx\plugins\TurnItOff` there.
2. Set `ExecutePrebuild` in `DoPrebuild.props` to `true` if you need Jötunn to generate publicized game assemblies (after a game update, for example).
3. Build `TurnItOff.sln` in Visual Studio, or with MSBuild: `MSBuild TurnItOff.sln -restore -p:Configuration=Release`.

A **Release** build also sets the version in `Package\manifest.json` from the assembly version, and zips the package into `TurnItOff\ThunderStore\`.
