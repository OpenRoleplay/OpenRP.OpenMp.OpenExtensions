namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>Switches of an extra weather (<c>WEATHERPARAM_FLAG_*</c>).</summary>
[Flags]
public enum WeatherFlags
{
    /// <summary>No switch.</summary>
    None = 0,

    /// <summary>Heat haze.</summary>
    HeatHaze = 1,

    /// <summary>Sun glare.</summary>
    SunGlare = 2,

    /// <summary>No cloud coverage.</summary>
    NoCloudCoverage = 4,

    /// <summary>Extra sunny.</summary>
    ExtraSunniness = 8,

    /// <summary>Rainbows can appear.</summary>
    CanHaveRainbows = 16,

    /// <summary>Every switch.</summary>
    All = HeatHaze | SunGlare | NoCloudCoverage | ExtraSunniness | CanHaveRainbows,
}
