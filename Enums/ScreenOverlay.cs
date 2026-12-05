namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>A full-screen overlay on a player's game. The numbers are part of the C API.</summary>
public enum ScreenOverlay
{
    /// <summary>The green night vision goggles view.</summary>
    NightVision = 0,

    /// <summary>The thermal goggles view.</summary>
    InfraRed = 1,

    /// <summary>A security camera look.</summary>
    Cctv = 2,

    /// <summary>A dark filter; <see cref="IOpenExtensionsService.SetPlayerDarknessFilter"/> also sets its strength.</summary>
    DarknessFilter = 3,

    /// <summary>A fog overlay.</summary>
    Fog = 4,

    /// <summary>The game's video camera frame and grain.</summary>
    VideoCamera = 5,
}
