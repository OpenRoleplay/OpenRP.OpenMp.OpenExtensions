namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>An RGBA colour of an extra weather (<c>WEATHERPARAM_RGBA_*</c>), each part a float.</summary>
public enum WeatherRgbaParameter
{
    /// <summary>[WaterRGBA] the water's colour and alpha, 0 to 255.</summary>
    Water = 0,

    /// <summary>[RGB1, Alpha1] the colour filter's first colour: RGB 0 to 255, alpha 0 to 128 (PS2 scale; GTA SA doubles it).</summary>
    PostEffect1 = 1,

    /// <summary>[RGB2, Alpha2] the colour filter's second colour, in the same units.</summary>
    PostEffect2 = 2,
}
