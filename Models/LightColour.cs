namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>The colour a vehicle lamp shows when it's lit.</summary>
/// <param name="Red">Red, 0 to 255.</param>
/// <param name="Green">Green, 0 to 255.</param>
/// <param name="Blue">Blue, 0 to 255.</param>
public readonly record struct LightColour(byte Red, byte Green, byte Blue);
