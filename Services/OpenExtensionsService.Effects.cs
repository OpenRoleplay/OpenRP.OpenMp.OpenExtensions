using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    // SetMotionBlur's "the game's own" and SetCheckpointStyle's "SA-MP's own colour".
    private const int GameMotionBlur = -1;
    private const uint SampCheckpointColour = 0;

    /// <inheritdoc />
    public bool SetPlayerScreenOverlay(Player player, ScreenOverlay overlay, bool enabled) =>
        OpenExtInterop.OpenExt_SetScreenOverlay(GetPlayerId(player), ThrowIfUndefined(overlay), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool IsPlayerScreenOverlayOn(Player player, ScreenOverlay overlay) =>
        OpenExtInterop.OpenExt_IsScreenOverlayOn(GetPlayerId(player), ThrowIfUndefined(overlay)) != 0;

    /// <inheritdoc />
    public bool SetPlayerNightVision(Player player, bool enabled) =>
        SetPlayerScreenOverlay(player, ScreenOverlay.NightVision, enabled);

    /// <inheritdoc />
    public bool SetPlayerInfraRed(Player player, bool enabled) =>
        SetPlayerScreenOverlay(player, ScreenOverlay.InfraRed, enabled);

    /// <inheritdoc />
    public bool SetPlayerCctv(Player player, bool enabled) => SetPlayerScreenOverlay(player, ScreenOverlay.Cctv, enabled);

    /// <inheritdoc />
    public bool SetPlayerFogOverlay(Player player, bool enabled) =>
        SetPlayerScreenOverlay(player, ScreenOverlay.Fog, enabled);

    /// <inheritdoc />
    public bool SetPlayerVideoCameraOverlay(Player player, bool enabled) =>
        SetPlayerScreenOverlay(player, ScreenOverlay.VideoCamera, enabled);

    /// <inheritdoc />
    public bool SetPlayerDarknessFilter(Player player, bool enabled, byte alpha) =>
        OpenExtInterop.OpenExt_SetDarknessFilter(GetPlayerId(player), ToInt(enabled), alpha) != 0;

    /// <inheritdoc />
    public bool SetPlayerMotionBlur(Player player, int? intensity) =>
        OpenExtInterop.OpenExt_SetMotionBlur(GetPlayerId(player), intensity ?? GameMotionBlur) != 0;

    /// <inheritdoc />
    public bool SetPlayerCheckpointStyle(Player player, Color? colour) =>
        OpenExtInterop.OpenExt_SetCheckpointStyle(GetPlayerId(player), GetCheckpointColour(colour)) != 0;

    /// <inheritdoc />
    public bool SetPlayerRaceCheckpointStyle(Player player, Color? colour, float size, TimeSpan pulsePeriod,
        float pulseFraction, int rotationRate)
    {
        int pulsePeriodMilliseconds = (int)Math.Clamp(pulsePeriod.TotalMilliseconds, int.MinValue, int.MaxValue);
        return OpenExtInterop.OpenExt_SetRaceCheckpointStyle(GetPlayerId(player), GetCheckpointColour(colour), size,
            pulsePeriodMilliseconds, pulseFraction, rotationRate) != 0;
    }

    private static uint GetCheckpointColour(Color? colour) => colour is { } value ? ToRgba(value) : SampCheckpointColour;
}
