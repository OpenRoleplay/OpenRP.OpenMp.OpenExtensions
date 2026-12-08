using System.Numerics;
using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public bool SetPlayerSkyFeature(Player player, SkyFeature feature, bool enabled) =>
        OpenExtInterop.OpenExt_SetSkyFeature(GetPlayerId(player), ThrowIfUndefined(feature), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetSkyFeatureForAll(SkyFeature feature, bool enabled) =>
        OpenExtInterop.OpenExt_SetSkyFeatureForEveryone(ThrowIfUndefined(feature), ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool IsPlayerSkyFeatureOn(Player player, SkyFeature feature) =>
        OpenExtInterop.OpenExt_IsSkyFeatureOn(GetPlayerId(player), ThrowIfUndefined(feature)) != 0;

    /// <inheritdoc />
    public int? CreateNoGrassZone(Vector3 position, float radius, bool procObjects = true) =>
        NullIfNegative(OpenExtInterop.OpenExt_CreateNoGrassZone(position.X, position.Y, position.Z, radius, ToInt(procObjects)));

    /// <inheritdoc />
    public bool DestroyNoGrassZone(int zoneId) => OpenExtInterop.OpenExt_DestroyNoGrassZone(zoneId) != 0;

    /// <inheritdoc />
    public bool InterpolatePlayerWeather(Player player, int weather, TimeSpan duration)
    {
        int durationMilliseconds = (int)Math.Clamp(duration.TotalMilliseconds, int.MinValue, int.MaxValue);
        return OpenExtInterop.OpenExt_InterpolatePlayerWeather(GetPlayerId(player), weather, durationMilliseconds) != 0;
    }

    /// <inheritdoc />
    public int? CreateExtraWeather(WeatherType weatherType, float windyness)
    {
        int extraWeatherId = OpenExtInterop.OpenExt_CreateExtraWeather(ThrowIfUndefined(weatherType), windyness);
        return NullIfNegative(extraWeatherId);
    }

    /// <inheritdoc />
    public bool DestroyExtraWeather(int extraWeatherId) => OpenExtInterop.OpenExt_DestroyExtraWeather(extraWeatherId) != 0;

    /// <inheritdoc />
    public bool SetExtraWeatherRgb(int extraWeatherId, int hour, WeatherRgbParameter parameter, byte red, byte green,
        byte blue) =>
        OpenExtInterop.OpenExt_SetExtraWeatherRgb(extraWeatherId, hour, ThrowIfUndefined(parameter), red, green, blue) != 0;

    /// <inheritdoc />
    public bool SetExtraWeatherRgba(int extraWeatherId, int hour, WeatherRgbaParameter parameter, float red, float green,
        float blue, float alpha) =>
        OpenExtInterop.OpenExt_SetExtraWeatherRgba(extraWeatherId, hour, ThrowIfUndefined(parameter), red, green, blue,
            alpha) != 0;

    /// <inheritdoc />
    public bool SetExtraWeatherFloat(int extraWeatherId, int hour, WeatherFloatParameter parameter, float value) =>
        OpenExtInterop.OpenExt_SetExtraWeatherFloat(extraWeatherId, hour, ThrowIfUndefined(parameter), value) != 0;

    /// <inheritdoc />
    public bool SetExtraWeatherInt(int extraWeatherId, int hour, WeatherIntParameter parameter, int value) =>
        OpenExtInterop.OpenExt_SetExtraWeatherInt(extraWeatherId, hour, ThrowIfUndefined(parameter), value) != 0;

    /// <inheritdoc />
    public bool SetExtraWeatherFlags(int extraWeatherId, WeatherFlags flags) =>
        OpenExtInterop.OpenExt_SetExtraWeatherFlags(extraWeatherId, ThrowIfUnknownFlags(flags, WeatherFlags.All)) != 0;

    /// <inheritdoc />
    public bool SetExtraWeatherWindyness(int extraWeatherId, float windyness) =>
        OpenExtInterop.OpenExt_SetExtraWeatherWindyness(extraWeatherId, windyness) != 0;
}
