namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>A number of an extra weather (<c>WEATHERPARAM_FLOAT_*</c>). Sizes and brightnesses are GTA San Andreas' timecyc.dat values.</summary>
public enum WeatherFloatParameter
{
    /// <summary>[SunSz] the sun's size.</summary>
    SunSize = 0,

    /// <summary>[SprSz] the size of light coronas (lamps, headlights).</summary>
    SpriteSize = 1,

    /// <summary>[SprBght] the brightness of light coronas.</summary>
    SpriteBrightness = 2,

    /// <summary>[FarClp] the draw distance in metres (whole numbers).</summary>
    FarClip = 3,

    /// <summary>[FogSt] where the fog starts, in metres (whole numbers).</summary>
    FogStart = 4,

    /// <summary>[LightOnGround] the brightness of light pools on the ground.</summary>
    LightOnGroundBrightness = 5,

    /// <summary>[CloudAlpha] 0 to 255, rounded.</summary>
    CloudAlpha = 6,
}
