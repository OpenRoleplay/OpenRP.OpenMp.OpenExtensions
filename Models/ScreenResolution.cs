namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>A player's screen resolution, as their client plugin reported it (a modified client can fake it).</summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
public readonly record struct ScreenResolution(int Width, int Height);
