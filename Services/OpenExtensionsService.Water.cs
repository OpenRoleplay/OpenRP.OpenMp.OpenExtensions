using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public bool SetPlayerWaterLevelOffset(Player player, float offset) =>
        OpenExtInterop.OpenExt_SetWaterLevelOffset(GetPlayerId(player), offset) != 0;

    /// <inheritdoc />
    public bool SetWaterLevelOffsetForAll(float offset) => OpenExtInterop.OpenExt_SetWaterLevelOffsetForAll(offset) != 0;

    /// <inheritdoc />
    public bool SetPlayerFloodLevel(Player player, float? height)
    {
        int playerId = GetPlayerId(player);
        int result = height is { } floodHeight
            ? OpenExtInterop.OpenExt_SetFloodLevel(playerId, floodHeight)
            : OpenExtInterop.OpenExt_DisableFlood(playerId);
        return result != 0;
    }

    /// <inheritdoc />
    public bool SetFloodLevelForAll(float? height)
    {
        int result = height is { } floodHeight
            ? OpenExtInterop.OpenExt_SetFloodLevelForAll(floodHeight)
            : OpenExtInterop.OpenExt_DisableFloodForAll();
        return result != 0;
    }

    /// <inheritdoc />
    public bool SetPlayerWaveHeight(Player player, float? height)
    {
        int playerId = GetPlayerId(player);
        int result = height is { } waveHeight
            ? OpenExtInterop.OpenExt_SetWaveHeight(playerId, waveHeight)
            : OpenExtInterop.OpenExt_ResetWaveHeight(playerId);
        return result != 0;
    }

    /// <inheritdoc />
    public bool SetWaveHeightForAll(float? height)
    {
        int result = height is { } waveHeight
            ? OpenExtInterop.OpenExt_SetWaveHeightForAll(waveHeight)
            : OpenExtInterop.OpenExt_ResetWaveHeightForAll();
        return result != 0;
    }

    /// <inheritdoc />
    public bool SetPlayerDriveOnWater(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetDriveOnWater(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerInfiniteOxygen(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetInfiniteOxygen(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerWaterBuoyancy(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetWaterBuoyancy(GetPlayerId(player), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetPlayerUnderwaterEffect(Player player, bool enabled) =>
        OpenExtInterop.OpenExt_SetUnderwaterEffect(GetPlayerId(player), ToInt(enabled)) != 0;
}
