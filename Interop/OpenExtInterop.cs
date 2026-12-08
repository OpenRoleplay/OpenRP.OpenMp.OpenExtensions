using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenRP.OpenMp.OpenExtensions.Interop;

/// <summary>
/// The C API of the Open Extensions component (<c>include/openext_capi.h</c>), exported by
/// <c>components/openext.dll</c> (Windows) or <c>components/openext.so</c> (Linux). The method names are the C names, so they can be checked against the header.
///
/// The conventions of the header: yes/no values are <c>int</c> (0 or 1), strings in are zero-terminated
/// UTF-8, strings out go into a buffer with its size in bytes, out parameters are pointers, Cdecl.
/// </summary>
internal static unsafe partial class OpenExtInterop
{
    // The server loads the component from components/; OpenExtLibrary.ResolveComponent finds that copy.
    internal const string Library = "openext";

    // Before the first call into the component, so every call is resolved the same way.
    static OpenExtInterop()
    {
        NativeLibrary.SetDllImportResolver(typeof(OpenExtInterop).Assembly, OpenExtLibrary.ResolveComponent);
    }

    // ---- Clients ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_HasPlugin(int playerId);

    // ---- Player effects ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetScreenOverlay(int playerId, int overlay, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsScreenOverlayOn(int playerId, int overlay);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetPlayerSkin(int playerId, int skinId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPlayerSkin(int playerId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetDarknessFilter(int playerId, int on, int intensity);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetFireProof(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetInfiniteSprint(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetAircraftHeightLimit(int playerId, float limit);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetJetpackHeightLimit(int playerId, float limit);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetAircraftHeightLimit(int playerId, float* limit);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetJetpackHeightLimit(int playerId, float* limit);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetKnockedOffBikeState(int playerId, int state);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetHudComponents(int playerId, int components);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetHudComponentsColour(int playerId, int components, int colour);

    // ---- Water ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetWaterLevelOffset(int playerId, float offset);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetWaterLevelOffsetForAll(float offset);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetFloodLevel(int playerId, float height);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetFloodLevelForAll(float height);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_DisableFlood(int playerId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_DisableFloodForAll();

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetWaveHeight(int playerId, float height);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetWaveHeightForAll(float height);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_ResetWaveHeight(int playerId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_ResetWaveHeightForAll();

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetDriveOnWater(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetInfiniteOxygen(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetWaterBuoyancy(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetUnderwaterEffect(int playerId, int on);

    // ---- Gameplay switches, client reports and visual styles ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetPlayerAction(int playerId, int action, int allowed);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetNoReload(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetSwitchReload(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetPedAnims(int playerId, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetPauseMenuAllowed(int playerId, int allowed);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsInPauseMenu(int playerId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPauseMenuPage(int playerId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetScreenResolution(int playerId, int* width, int* height);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetMotionBlur(int playerId, int intensity);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetCheckpointStyle(int playerId, uint rgba);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetRaceCheckpointStyle(int playerId, uint rgba, float size, int pulsePeriodMs,
        float pulseFraction, int rotationRate);

    // ---- Sky and weather ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetSkyFeature(int playerId, int feature, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetSkyFeatureForEveryone(int feature, int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsSkyFeatureOn(int playerId, int feature);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_CreateNoGrassZone(float x, float y, float z, float radius, int procObjects);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_DestroyNoGrassZone(int zoneId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_InterpolatePlayerWeather(int playerId, int weather, int durationMs);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_CreateExtraWeather(int weatherType, float windyness);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_DestroyExtraWeather(int weatherId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetExtraWeatherRgb(int weatherId, int hour, int param, int red, int green, int blue);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetExtraWeatherRgba(int weatherId, int hour, int param, float red, float green,
        float blue, float alpha);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetExtraWeatherFloat(int weatherId, int hour, int param, float value);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetExtraWeatherInt(int weatherId, int hour, int param, int value);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetExtraWeatherFlags(int weatherId, int flags);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetExtraWeatherWindyness(int weatherId, float windyness);

    // ---- Discord Rich Presence ----

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_InitialiseDiscordPresence(string applicationId);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_UpdateDiscordPresence(string smallImageKey, string smallImageText,
        string largeImageKey, string largeImageText, string details);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_ShutdownDiscordPresence();

    // ---- Vehicles ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_CreateVehicle(int modelId, float x, float y, float z, float angle, int colour1,
        int colour2, int respawnDelaySeconds, int siren, int isStatic);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetVehicleModel(int vehicleId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetVehicleRgbColour(int vehicleId, int colourSlot, int red, int green, int blue);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetVehicleRgbColourEnabled(int vehicleId, int colourSlot, int enabled);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetVehiclePearlColour(int vehicleId, int paletteIndex);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetVehiclePearlRgb(int vehicleId, int red, int green, int blue);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetVehicleLightColour(int vehicleId, int light, int red, int green, int blue);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_ResetVehicleLightColour(int vehicleId, int light);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetVehicleLightColour(int vehicleId, int light, int* red, int* green, int* blue);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddVehicleComponent(int vehicleId, int componentId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_RemoveVehicleComponent(int vehicleId, int componentId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetVehicleComponentInSlot(int vehicleId, int slot);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetComponentType(int componentId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetVehicleRadioStation(int vehicleId, int station);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetVehicleRadioStation(int vehicleId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetRadioStationName(int station, byte* name, int size);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_SetRadioAutoTune(int on);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsRadioAutoTuneOn();

    // ---- Weapons ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPlayerWeapon(int playerId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPlayerWeaponInSlot(int playerId, int slot);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GivePlayerWeapon(int playerId, int weapon, int ammo);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_ResetPlayerWeapons(int playerId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPlayerDeathReason(int playerId, int reason);

    // ---- Custom models and content files ----

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddAnimatedClumpModel(int modelId, string modelName, string txdName,
        string animBlock, float drawDistance, int flags);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddAtomicModel(int modelId, string modelName, string txdName, float drawDistance, int flags);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddTimeModel(int modelId, string modelName, string txdName, float drawDistance, int flags,
        int timeOn, int timeOff);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddPedModel(int modelId, string modelName, string txdName, string statName, int pedType,
        string animGroup, string animFile, int carsCanDrive, int pedFlags, int radio1, int radio2, string audioType,
        string voice1, string voice2);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddVehicleModel(int modelId, string modelName, string txdName, int vehicleType,
        string handling, string gameName, string animBlock, int vehicleClass, int frequency, int flags,
        int compRules, int wheelModel, float wheelScaleFront, float wheelScaleRear, int wheelUpgradeClass,
        string handlingLine, string extraHandlingLine);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddWeaponModel(int modelId, string modelName, string txdName, string animBlock,
        float drawDistance, int weaponType, int parentWeapon, string datLine);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddCdImage(string path);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddIde(string path);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddIpl(string path, float offsetX, float offsetY, float offsetZ);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_AddDataFile(string path, int type);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetContentFileId(int kind, string path);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_RemoveContentFile(int kind, int fileId);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPlayerNetModelId(int playerId, string modelName);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsModelIdValidForPlayer(int modelType, int playerId, int modelId);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_RedirectDownloadsTo(string baseUrl);

    // ---- Models GTA San Andreas knows, plus the registered ones ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsValidVehicleModel(int modelId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetVehicleModelCount();

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetVehicleModelAt(int index, int* modelId, int* type, int* subtype, byte* name,
        int nameSize);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsValidPedModel(int modelId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPedModelCount();

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetPedModelAt(int index);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsValidWeaponModel(int modelId);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsValidWeaponType(int weaponType);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetWeaponCount();

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetWeaponAt(int index, int* modelId, int* weaponType);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_GetWeaponParentType(int weaponType);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial int OpenExt_IsValidAnimation(string library, string name);

    // ---- Events: one function pointer per event, null to stop ----

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnVehicleResprayAtGarage(
        delegate* unmanaged[Cdecl]<int, int, int, int, int, int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerChangeRadio(delegate* unmanaged[Cdecl]<int, int, int, int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerStartedDownloading(delegate* unmanaged[Cdecl]<int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerFinishedDownloading(delegate* unmanaged[Cdecl]<int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnAddModelCompleted(delegate* unmanaged[Cdecl]<int, byte*, int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnLaserDotUpdate(
        delegate* unmanaged[Cdecl]<int, int, float, float, float, int> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerPauseMenuChange(delegate* unmanaged[Cdecl]<int, int, int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerScreenResolutionChange(
        delegate* unmanaged[Cdecl]<int, int, int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerDriveByShot(delegate* unmanaged[Cdecl]<int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerStuntBonus(delegate* unmanaged[Cdecl]<int, int, int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerDrinkSprunk(delegate* unmanaged[Cdecl]<int, void> handler);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void OpenExt_SetOnPlayerOpenExtReady(delegate* unmanaged[Cdecl]<int, void> handler);
}
