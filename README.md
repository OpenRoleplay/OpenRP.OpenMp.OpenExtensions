# OpenRP.OpenMp.OpenExtensions

SampSharp 1.x bindings for the **Open Extensions** open.mp component: screen effects, sky and extra weathers, HUD, water, player abilities, custom vehicles and weapons, content downloads and Discord Rich Presence. You call one service, `IOpenExtensionsService`, and handle the component's events as ordinary `[Event]` methods.

## Requirements

The library only works on a server that runs the Open Extensions component and with players who run its client plugin. Neither is publicly available.

| What | Where |
|---|---|
| `openext.dll` (Windows) or `openext.so` (Linux) | the server's `components/` folder (x64 open.mp server) |
| `openext.asi` | each player's game folder. Players without it can still play; they just don't see the extras. |
| SampSharp 1.x | `SampSharp.OpenMp.Core` and `SampSharp.OpenMp.Entities` 1.0.0-prerelease2 |

If the component isn't loaded, `IOpenExtensionsService.IsAvailable` is `false`, every service method throws `DllNotFoundException`, and the event system logs one warning instead of registering its events.

## Setup

```csharp
// ConfigureServices
services.AddOpenExtensions();
```

`AddOpenExtensions()` registers `IOpenExtensionsService` (singleton) and the system that raises the events.

## Use

```csharp
public class SpawnEffectsSystem : ISystem
{
    [Event]
    public void OnPlayerSpawn(Player player, IOpenExtensionsService openExtensions)
    {
        if (!openExtensions.HasPlayerPlugin(player))
        {
            return;
        }
        openExtensions.SetPlayerNightVision(player, true);
        openExtensions.SetPlayerWaveHeight(player, 3f);
        openExtensions.SetPlayerHudComponents(player, HudComponents.All & ~HudComponents.Money);
    }
}
```

**Return values:** a player method returns `false` for a disconnected player. The water, gameplay and visual style setters return `true` only once the player's plugin has connected. A valid value for a player still joining is kept and sent when their plugin connects, so setting things in `OnPlayerConnect` works. Out-of-range values return `false` and change nothing. An enum value that isn't defined throws `ArgumentOutOfRangeException`. Methods that look something up return `null` when there's nothing to return.

**Why `null` instead of a separate method:** "off" or "the game's own" is one value of the same setting, so `SetPlayerFloodLevel(player, null)` removes the flood and `SetPlayerWaveHeight(player, null)` gives the game's waves back.

## Events

Handlers are ordinary `[Event]` methods, named like the Pawn callbacks. They take the `Player` (and `Vehicle`) component as a parameter.

```csharp
[Event]
public bool OnLaserDotUpdate(Player player, int weaponId, Vector3 position)
{
    return player.Interior == 0; // false keeps the dot from other players, here inside interiors
}
```

| Event | Parameters |
|---|---|
| `OnPlayerOpenExtReady` | `Player player`: the plugin is ready, so `HasPlayerPlugin` is `true` and the player setters work. Comes before the download events, and again after a gamemode restart. |
| `OnAddModelCompleted` | `Player player, string modelName, int? modelId` (`null` when the client couldn't load it) |
| `OnPlayerStartedDownloading` | `Player player` (only when there are files to download) |
| `OnPlayerFinishedDownloading` | `Player player` (always, also when nothing was downloaded) |
| `OnPlayerChangeRadio` | `Player player, Vehicle vehicle, RadioStation oldStation, RadioStation newStation` |
| `OnVehicleResprayAtGarage` | `Player player, Vehicle vehicle, int colour1, int colour2, int colour3, int colour4` |
| `OnLaserDotUpdate` | `Player player, int weaponId, Vector3 position`; `weaponId` 0 means the dot went away. Return `false` to keep the dot from other players. |
| `OnPlayerPauseMenuChange` | `Player player, bool isOpen, int page` (page -1 when it closes) |
| `OnPlayerScreenResolutionChange` | `Player player, int width, int height` |
| `OnPlayerDriveByShot` | `Player player` |
| `OnPlayerStuntBonus` | `Player player, int type, int money` (`type` is always 0) |
| `OnPlayerDrinkSprunk` | `Player player` |

The last five are **client reports**: they come from the player's own computer, so a modified client can fake them. Use them for effects, not for anything that must be fair.

**Players with the plugin:** react to `OnPlayerOpenExtReady` instead of checking `HasPlayerPlugin` on a timer. Before that event is raised, the player gets an `OpenExtensionsClient` component, which goes away with the player's entity when they leave. `GetComponents<OpenExtensionsClient>()` lists every player with a working plugin.

```csharp
[Event]
public void OnPlayerOpenExtReady(Player player, IOpenExtensionsService openExtensions)
{
    openExtensions.SetPlayerHudComponents(player, HudComponents.Roleplay);
}
```

Events are raised on the main thread. An event of a player SampSharp doesn't know is dropped, and an exception in a handler is logged.

## Features

| Feature | Methods |
|---|---|
| Plugin | `IsAvailable`, `HasPlayerPlugin` |
| Screen effects | `SetPlayerScreenOverlay`, `IsPlayerScreenOverlayOn`, `SetPlayerNightVision`, `SetPlayerInfraRed`, `SetPlayerCctv`, `SetPlayerFogOverlay`, `SetPlayerVideoCameraOverlay`, `SetPlayerDarknessFilter`, `SetPlayerMotionBlur`, `SetPlayerCheckpointStyle`, `SetPlayerRaceCheckpointStyle` |
| Sky | `SetPlayerSkyFeature`, `SetSkyFeatureForAll`, `IsPlayerSkyFeatureOn` |
| Weather blends | `InterpolatePlayerWeather` (the weather changes gradually, also with the clock off); `InterpolatePlayerExtraWeather(player, id, duration)` for an extra weather |
| No-grass zones | `CreateNoGrassZone`, `DestroyNoGrassZone` (no plants in a sphere, for example under a platform of objects) |
| Extra weathers | `CreateExtraWeather`, `DestroyExtraWeather`, `SetExtraWeatherRgb`, `SetExtraWeatherRgba`, `SetExtraWeatherFloat`, `SetExtraWeatherInt`, `SetExtraWeatherFlags`, `SetExtraWeatherWindyness`; show one with `player.SetExtraWeather(id)` |
| HUD | `SetPlayerHudComponents`, `SetPlayerHudComponentsColour`, `ShowAllPlayerHudComponents` |
| Player abilities | `SetPlayerFireProof`, `SetPlayerInfiniteSprint`, `SetPlayerAircraftHeightLimit`, `SetPlayerJetpackHeightLimit`, `GetPlayerAircraftHeightLimit`, `GetPlayerJetpackHeightLimit`, `SetPlayerKnockedOffBikeState`, `SetPlayerActionAllowed`, `SetPlayerNoReload`, `SetPlayerSwitchReload`, `SetPlayerPedAnims`, `SetPlayerPauseMenuAllowed` |
| Skins | `SetPlayerSkin`, `GetPlayerSkin` (San Andreas skins and custom peds) |
| Client reports | `IsPlayerInPauseMenu`, `GetPlayerPauseMenuPage`, `GetPlayerScreenResolution` |
| Water | `SetPlayerWaterLevelOffset`, `SetWaterLevelOffsetForAll`, `SetPlayerFloodLevel`, `SetFloodLevelForAll`, `SetPlayerWaveHeight`, `SetWaveHeightForAll`, `SetPlayerDriveOnWater`, `SetPlayerInfiniteOxygen`, `SetPlayerWaterBuoyancy`, `SetPlayerUnderwaterEffect` |
| Vehicles | `CreateVehicle`, `GetVehicleModel`, `SetVehicleRgbColour`, `SetVehicleRgbColourEnabled`, `SetVehiclePearlColour`, `SetVehiclePearlRgb`, `SetVehicleLightColour`, `ResetVehicleLightColour`, `GetVehicleLightColour` (per lamp, `VehicleLight`), `AddVehicleComponent`, `RemoveVehicleComponent`, `GetVehicleComponentInSlot`, `GetVehicleComponentType` |
| Radio | `SetVehicleRadioStation`, `GetVehicleRadioStation`, `GetRadioStationName`, `SetRadioAutoTune`, `IsRadioAutoTuneOn` |
| Weapons | `GivePlayerWeapon` (also with SampSharp's `Weapon`), `ResetPlayerWeapons`, `GetPlayerWeapon`, `GetPlayerWeaponInSlot`, `GetPlayerDeathReason` |
| Custom models | `AddAtomicModel`, `AddTimeModel`, `AddAnimatedClumpModel`, `AddPedModel(CustomPedModel)`, `AddVehicleModel(CustomVehicleModel)`, `AddWeaponModel(CustomWeaponModel)`, `GetPlayerNetModelId`, `IsModelIdValidForPlayer` |
| Content and downloads | `AddCdImage`, `AddIde`, `AddIpl`, `AddDataFile`, `GetContentFileId`, `RemoveContentFile`, `SetDownloadRedirect` |
| Discord Rich Presence | `BeginDiscordPresence`, `SetDiscordPresence`, `EndDiscordPresence` |
| Catalogue | `IsValidVehicleModel`, `GetVehicleModelCount`, `GetVehicleModelAt`, `GetVehicleModels`, `IsValidPedModel`, `GetPedModelCount`, `GetPedModelAt`, `GetPedModels`, `IsValidWeaponModel`, `IsValidWeaponType`, `GetWeaponCount`, `GetWeaponAt`, `GetWeapons`, `GetWeaponParentType`, `IsValidAnimation` |

The constants of `openext.inc` are enums (`HudComponents`, `PlayerAction`, `ScreenOverlay`, `SkyFeature`, `WeatherType`, the `Weather...Parameter` enums, `WeatherFlags`, `VehicleKind`, `RadioStation`, `ModelType`, `ContentFileKind`, `DataFileType`, `ModelInfoFlags`) and `OpenExtensionsConstants`.

### Custom vehicles and weapons

```csharp
int? slot = openExtensions.AddVehicleModel(new CustomVehicleModel
{
    ModelId = 15998,
    ModelName = "oe_testcar",
    TxdName = "oe_testcar",
    Kind = VehicleKind.Automobile,
    HandlingName = "INFERNUS",
    GameName = "OETEST",
    HandlingLine = "OETESTCAR 800.0 2725.3 1.5 ...",
});

Vehicle? car = openExtensions.CreateVehicle(15998, position, angle, colour1: 1, colour2: 1);
```

- **Use the service, not SampSharp, for custom ids.** open.mp only knows San Andreas ids, so a custom vehicle runs as a stand-in: SampSharp's `Vehicle.Model` and `Player.Weapon` report the stand-in or parent weapon. `GetVehicleModel` and `GetPlayerWeapon` report the real one.
- **Custom weapon types** (100 to 127) are given with `GivePlayerWeapon(player, 105, ammo)`, because open.mp's own only takes 0 to 46.
- **Custom skins:** `AddPedModel` with a fixed id, then `SetPlayerSkin(player, id)`. open.mp runs the player as a stand-in skin (what players without the plugin see); use `GetPlayerSkin`, not SampSharp's `Player.Skin`, to read it back.
- **Death reasons:** in your `OnPlayerDeath` handler, call `GetPlayerDeathReason(player, reason)` for the real weapon. SA-MP reports a custom weapon as the weapon it's based on.

## Known limitations

- **Custom vehicles in SampSharp:** everything SampSharp knows about a custom vehicle comes from its stand-in, including its model and seats.

## Licence

This library is licensed under the [Apache License 2.0](LICENSE). The licence covers this library only; the Open Extensions component and client plugin are not part of it.
