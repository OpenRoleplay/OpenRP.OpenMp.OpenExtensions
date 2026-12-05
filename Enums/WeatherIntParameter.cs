namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>A whole number of an extra weather (<c>WEATHERPARAM_INT_*</c>).</summary>
public enum WeatherIntParameter
{
    /// <summary>[Shdw] the darkness of ped and vehicle shadows.</summary>
    ShadowStrength = 0,

    /// <summary>[LightShd] light shadows (street lamps).</summary>
    LightShadowStrength = 1,

    /// <summary>[PoleShd] the shadows of poles.</summary>
    PoleShadowStrength = 2,

    /// <summary>[WaterFogAlpha] the strength of the fog over water.</summary>
    WaterFogAlpha = 3,

    /// <summary>[IntensityLimit] the radiosity limit (the glow from bright areas).</summary>
    RadiosityIntensityLimit = 4,
}
