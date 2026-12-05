using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public bool SetPlayerFireProof(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetFireProof(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerInfiniteSprint(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetInfiniteSprint(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerAircraftHeightLimit(Player player, float heightLimit) =>
        OpenExtInterop.OpenExt_SetAircraftHeightLimit(GetPlayerId(player), heightLimit) != 0;

    /// <inheritdoc />
    public bool SetPlayerJetpackHeightLimit(Player player, float heightLimit) =>
        OpenExtInterop.OpenExt_SetJetpackHeightLimit(GetPlayerId(player), heightLimit) != 0;

    /// <inheritdoc />
    public unsafe float? GetPlayerAircraftHeightLimit(Player player)
    {
        float heightLimit;
        bool found = OpenExtInterop.OpenExt_GetAircraftHeightLimit(GetPlayerId(player), &heightLimit) != 0;
        return found ? heightLimit : null;
    }

    /// <inheritdoc />
    public unsafe float? GetPlayerJetpackHeightLimit(Player player)
    {
        float heightLimit;
        bool found = OpenExtInterop.OpenExt_GetJetpackHeightLimit(GetPlayerId(player), &heightLimit) != 0;
        return found ? heightLimit : null;
    }

    /// <inheritdoc />
    public bool SetPlayerKnockedOffBikeState(Player player, BikeKnockOffState state) =>
        OpenExtInterop.OpenExt_SetKnockedOffBikeState(GetPlayerId(player), ThrowIfUndefined(state)) != 0;

    /// <inheritdoc />
    public bool SetPlayerActionAllowed(Player player, PlayerAction action, bool allowed) =>
        OpenExtInterop.OpenExt_SetPlayerAction(GetPlayerId(player), ThrowIfUndefined(action), ToInt(allowed)) != 0;

    /// <inheritdoc />
    public bool SetPlayerNoReload(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetNoReload(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerSwitchReload(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetSwitchReload(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerPedAnims(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetPedAnims(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerPauseMenuAllowed(Player player, bool allowed) =>
        OpenExtInterop.OpenExt_SetPauseMenuAllowed(GetPlayerId(player), ToInt(allowed)) != 0;

    /// <inheritdoc />
    public bool IsPlayerInPauseMenu(Player player) => OpenExtInterop.OpenExt_IsInPauseMenu(GetPlayerId(player)) != 0;

    /// <inheritdoc />
    public int? GetPlayerPauseMenuPage(Player player) =>
        NullIfNegative(OpenExtInterop.OpenExt_GetPauseMenuPage(GetPlayerId(player)));

    /// <inheritdoc />
    public unsafe ScreenResolution? GetPlayerScreenResolution(Player player)
    {
        int width;
        int height;
        bool reported = OpenExtInterop.OpenExt_GetScreenResolution(GetPlayerId(player), &width, &height) != 0;
        return reported ? new ScreenResolution(width, height) : null;
    }

    /// <inheritdoc />
    public bool SetPlayerSkin(Player player, int skinId) =>
        OpenExtInterop.OpenExt_SetPlayerSkin(GetPlayerId(player), skinId) != 0;

    /// <inheritdoc />
    public int GetPlayerSkin(Player player) => OpenExtInterop.OpenExt_GetPlayerSkin(GetPlayerId(player));
}
