namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// An extra weather's rain, fog, clouds or sandstorm (<c>WEATHERTYPE_*</c>), as the stock weather named here has
/// them; its colours stay its own. Rain and fog can't be combined.
/// </summary>
public enum WeatherType
{
    /// <summary>Clear and sunny (as EXTRASUNNY_LA).</summary>
    Default = 0,

    /// <summary>Rain, wet roads and lightning (as RAINY_SF).</summary>
    Rainy = 1,

    /// <summary>Overcast (as CLOUDY_LA).</summary>
    Cloudy = 2,

    /// <summary>Fog (as FOGGY_SF).</summary>
    Foggy = 3,

    /// <summary>Rain (as RAINY_COUNTRYSIDE); give it a high windyness for the storm.</summary>
    Hurricane = 4,

    /// <summary>A sandstorm (as SANDSTORM_DESERT).</summary>
    Sandstorm = 5,
}
