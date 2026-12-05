namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>An RGB colour of an extra weather (<c>WEATHERPARAM_RGB_*</c>), each part 0 to 255.</summary>
public enum WeatherRgbParameter
{
    /// <summary>[Amb] ambient light on the world.</summary>
    Ambient = 0,

    /// <summary>[Amb_Obj] ambient light on peds, vehicles and objects.</summary>
    AmbientObjects = 1,

    /// <summary>[Sky top] the sky colour overhead.</summary>
    SkyTop = 2,

    /// <summary>[Sky bot] the sky colour at the horizon, and the fog's colour.</summary>
    SkyBottom = 3,

    /// <summary>[SunCore] the sun's centre.</summary>
    SunCore = 4,

    /// <summary>[SunCorona] the glow around the sun.</summary>
    SunCorona = 5,

    /// <summary>[LowCloudsRGB] the clouds on the horizon.</summary>
    LowClouds = 6,

    /// <summary>[BottomCloudRGB] the cloud layer seen from above when flying.</summary>
    FluffyCloudsBottom = 7,
}
