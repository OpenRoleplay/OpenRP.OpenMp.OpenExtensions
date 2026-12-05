namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>A part of the sky or world that can be switched on or off. The numbers are part of the C API.</summary>
public enum SkyFeature
{
    /// <summary>GTA SA's sun, which SA-MP doesn't show.</summary>
    Sun = 0,

    /// <summary>GTA SA's grass, which SA-MP doesn't show.</summary>
    Grass = 1,

    /// <summary>The moon.</summary>
    Moon = 2,

    /// <summary>The stars.</summary>
    Stars = 3,

    /// <summary>The clouds on the horizon.</summary>
    LowClouds = 4,

    /// <summary>The cloud layer seen from above when flying.</summary>
    FluffyClouds = 5,

    /// <summary>The rainbow.</summary>
    Rainbow = 6,

    /// <summary>GTA SA's random rocks, bushes and trees. They are random per player and solid, so a player can get stuck on a rock nobody else sees.</summary>
    ProceduralObjects = 7,
}
