using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// Turns the component's events into ECS events. It registers one <c>[UnmanagedCallersOnly]</c> method per event
/// with the C API, which calls it on the main thread, and raises the event through
/// <c>IEventDispatcher.Invoke(...)</c> with the player's (and vehicle's) entity, so <c>[Event]</c> handlers can take
/// <see cref="Player"/> and <see cref="Vehicle"/> parameters. The names are those of the Pawn callbacks.
///
/// Events of a player SampSharp doesn't know (any more) are dropped.
/// </summary>
internal sealed class OpenExtensionsEventSystem : ISystem
{
    // OnLaserDotUpdate's answers to the component: show the new laser dot to other players, or keep it from them.
    private const int ShowLaserDot = 1;
    private const int HideLaserDot = 0;

    // Static because [UnmanagedCallersOnly] methods have no instance; set once, when SampSharp creates the system.
    private static IEventDispatcher? _dispatcher;
    private static IEntityManager? _entityManager;
    private static IOmpEntityProvider? _entityProvider;
    private static ILogger? _logger;
    private static bool _isRegistered;

    /// <summary>Registers the callbacks with the component, once, when it's loaded.</summary>
    public OpenExtensionsEventSystem(IEventDispatcher dispatcher, IEntityManager entityManager,
        IOmpEntityProvider entityProvider, ILogger<OpenExtensionsEventSystem> logger)
    {
        _dispatcher = dispatcher;
        _entityManager = entityManager;
        _entityProvider = entityProvider;
        _logger = logger;
        RegisterCallbacksOnce();
    }

    private static void RegisterCallbacksOnce()
    {
        if (_isRegistered)
        {
            return;
        }
        if (!OpenExtLibrary.IsLoaded)
        {
            _logger?.LogWarning("Open Extensions (openext.dll) isn't loaded, so its events won't be raised.");
            return;
        }
        RegisterCallbacks();
        _isRegistered = true;
    }

    private static unsafe void RegisterCallbacks()
    {
        OpenExtInterop.OpenExt_SetOnPlayerOpenExtReady(&OnPlayerOpenExtReady);
        OpenExtInterop.OpenExt_SetOnVehicleResprayAtGarage(&OnVehicleResprayAtGarage);
        OpenExtInterop.OpenExt_SetOnPlayerChangeRadio(&OnPlayerChangeRadio);
        OpenExtInterop.OpenExt_SetOnPlayerStartedDownloading(&OnPlayerStartedDownloading);
        OpenExtInterop.OpenExt_SetOnPlayerFinishedDownloading(&OnPlayerFinishedDownloading);
        OpenExtInterop.OpenExt_SetOnAddModelCompleted(&OnAddModelCompleted);
        OpenExtInterop.OpenExt_SetOnLaserDotUpdate(&OnLaserDotUpdate);
        OpenExtInterop.OpenExt_SetOnPlayerPauseMenuChange(&OnPlayerPauseMenuChange);
        OpenExtInterop.OpenExt_SetOnPlayerScreenResolutionChange(&OnPlayerScreenResolutionChange);
        OpenExtInterop.OpenExt_SetOnPlayerDriveByShot(&OnPlayerDriveByShot);
        OpenExtInterop.OpenExt_SetOnPlayerStuntBonus(&OnPlayerStuntBonus);
        OpenExtInterop.OpenExt_SetOnPlayerDrinkSprunk(&OnPlayerDrinkSprunk);
    }

    /// <summary>Marks the player with <see cref="OpenExtensionsClient"/> before the event, so handlers can rely on it.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerOpenExtReady(int playerId) =>
        InvokeForPlayer(playerId, "OnPlayerOpenExtReady", player =>
        {
            AddClientMarker(player);
            return [player];
        });

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnVehicleResprayAtGarage(int playerId, int vehicleId, int colour1, int colour2, int colour3,
        int colour4) =>
        InvokeForPlayer(playerId, "OnVehicleResprayAtGarage", player =>
            [player, GetVehicleEntity(vehicleId), colour1, colour2, colour3, colour4]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerChangeRadio(int playerId, int vehicleId, int oldStation, int newStation) =>
        InvokeForPlayer(playerId, "OnPlayerChangeRadio", player =>
            [player, GetVehicleEntity(vehicleId), (RadioStation)oldStation, (RadioStation)newStation]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerStartedDownloading(int playerId) =>
        InvokeForPlayer(playerId, "OnPlayerStartedDownloading", player => [player]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerFinishedDownloading(int playerId) =>
        InvokeForPlayer(playerId, "OnPlayerFinishedDownloading", player => [player]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe void OnAddModelCompleted(int playerId, byte* modelName, int modelId)
    {
        // Read inside the handler, so anything that goes wrong is logged instead of crossing into the component.
        IntPtr namePointer = (IntPtr)modelName;
        int? loadedModelId = modelId < 0 ? null : modelId; // the component sends -1 when the client couldn't load it
        InvokeForPlayer(playerId, "OnAddModelCompleted",
            player => [player, Marshal.PtrToStringUTF8(namePointer) ?? string.Empty, loadedModelId!]);
    }

    /// <summary>A handler that returns <c>false</c> keeps the new laser dot position from other players.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int OnLaserDotUpdate(int playerId, int weaponId, float x, float y, float z)
    {
        object? result = InvokeForPlayerWithResult(playerId, "OnLaserDotUpdate", player =>
            [player, weaponId, new Vector3(x, y, z)]);
        return result is false ? HideLaserDot : ShowLaserDot;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerPauseMenuChange(int playerId, int isOpen, int page) =>
        InvokeForPlayer(playerId, "OnPlayerPauseMenuChange", player => [player, isOpen != 0, page]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerScreenResolutionChange(int playerId, int width, int height) =>
        InvokeForPlayer(playerId, "OnPlayerScreenResolutionChange", player => [player, width, height]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerDriveByShot(int playerId) =>
        InvokeForPlayer(playerId, "OnPlayerDriveByShot", player => [player]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerStuntBonus(int playerId, int type, int money) =>
        InvokeForPlayer(playerId, "OnPlayerStuntBonus", player => [player, type, money]);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlayerDrinkSprunk(int playerId) =>
        InvokeForPlayer(playerId, "OnPlayerDrinkSprunk", player => [player]);

    private static void InvokeForPlayer(int playerId, string eventName, Func<EntityId, object[]> getArguments) =>
        RunSafely(eventName, () =>
        {
            EntityId player = GetPlayerEntity(playerId);
            if (_dispatcher is not null && player != default)
            {
                _dispatcher.Invoke(eventName, getArguments(player));
            }
            return null;
        });

    private static object? InvokeForPlayerWithResult(int playerId, string eventName,
        Func<EntityId, object[]> getArguments) =>
        RunSafely(eventName, () =>
        {
            EntityId player = GetPlayerEntity(playerId);
            return _dispatcher is not null && player != default
                ? _dispatcher.InvokeAs<object?>(eventName, null, getArguments(player))
                : null;
        });

    // An exception must never reach the component: it would cross the native boundary and crash the server.
    private static object? RunSafely(string eventName, Func<object?> invoke)
    {
        try
        {
            return invoke();
        }
        catch (Exception exception)
        {
            _logger?.LogError(exception, "An {EventName} handler failed.", eventName);
            return null;
        }
    }

    // The component raises the event again after a gamemode restart, so the marker may already be there.
    private static void AddClientMarker(EntityId player)
    {
        if (_entityManager is not null && _entityManager.GetComponent<OpenExtensionsClient>(player) is null)
        {
            _entityManager.AddComponent<OpenExtensionsClient>(player);
        }
    }

    private static EntityId GetPlayerEntity(int playerId) => _entityProvider?.GetPlayer(playerId)?.Entity ?? default;

    // An empty entity for a vehicle SampSharp doesn't know, so the event still reaches the handlers.
    private static EntityId GetVehicleEntity(int vehicleId) => _entityProvider?.GetVehicle(vehicleId)?.Entity ?? default;
}
