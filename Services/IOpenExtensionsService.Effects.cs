using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>Switches a screen overlay on or off for the player.</summary>
    bool SetPlayerScreenOverlay(Player player, ScreenOverlay overlay, bool enabled);

    /// <summary>True when the screen overlay is on for the player.</summary>
    bool IsPlayerScreenOverlayOn(Player player, ScreenOverlay overlay);

    /// <summary>Switches the night vision overlay on or off for the player.</summary>
    bool SetPlayerNightVision(Player player, bool enabled);

    /// <summary>Switches the infrared (thermal) overlay on or off for the player.</summary>
    bool SetPlayerInfraRed(Player player, bool enabled);

    /// <summary>Switches the security camera overlay on or off for the player.</summary>
    bool SetPlayerCctv(Player player, bool enabled);

    /// <summary>Switches the fog overlay on or off for the player.</summary>
    bool SetPlayerFogOverlay(Player player, bool enabled);

    /// <summary>Switches the game's video camera frame on or off for the player.</summary>
    bool SetPlayerVideoCameraOverlay(Player player, bool enabled);

    /// <summary>Switches the darkness filter on or off for the player, with its alpha (0 to 255).</summary>
    bool SetPlayerDarknessFilter(Player player, bool enabled, byte alpha);

    /// <summary>Sets the player's motion blur, 0 to 255, or <c>null</c> for the game's own.</summary>
    bool SetPlayerMotionBlur(Player player, int? intensity);

    /// <summary>Sets the colour of the checkpoints SA-MP shows the player, or <c>null</c> for SA-MP's own.</summary>
    bool SetPlayerCheckpointStyle(Player player, Color? colour);

    /// <summary>
    /// Sets the look of the race checkpoints SA-MP shows the player: colour (<c>null</c> for SA-MP's own), size
    /// (0.1 to 100), pulse period (0 to 60 seconds), how much the size pulses (0 to 1) and rotation (-3600 to 3600).
    /// </summary>
    bool SetPlayerRaceCheckpointStyle(Player player, Color? colour, float size, TimeSpan pulsePeriod, float pulseFraction,
        int rotationRate);
}
