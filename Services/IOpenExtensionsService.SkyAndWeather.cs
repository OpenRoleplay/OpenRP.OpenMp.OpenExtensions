using System.Numerics;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>Switches a sky feature on or off for the player.</summary>
    bool SetPlayerSkyFeature(Player player, SkyFeature feature, bool enabled);

    /// <summary>
    /// Switches a sky feature on or off for everyone, also for players who join later. A value set for one player
    /// before their plugin connected wins.
    /// </summary>
    bool SetSkyFeatureForAll(SkyFeature feature, bool enabled);

    /// <summary>True when the sky feature is on for the player.</summary>
    bool IsPlayerSkyFeatureOn(Player player, SkyFeature feature);

    /// <summary>
    /// Creates a no-grass zone: a sphere where players' games grow no plants, for example under a platform built
    /// from objects. With <paramref name="procObjects"/> GTA's random rocks and bushes go too. For everyone, also
    /// players who join later. Returns the zone id (0 to 1023), or <c>null</c> when all are in use or the radius
    /// isn't 0.1 to 1000 metres. Plants grow per ground triangle, so a big triangle that only partly reaches into
    /// the zone loses all of its plants.
    /// </summary>
    int? CreateNoGrassZone(Vector3 position, float radius, bool procObjects = true);

    /// <summary>Removes a no-grass zone; the grass grows back.</summary>
    bool DestroyNoGrassZone(int zoneId);

    /// <summary>
    /// Sets the player's weather like <c>player.Weather</c>, but it changes gradually over
    /// <paramref name="duration"/> (up to an hour; zero changes it at once), also while their clock is off, where
    /// setting the weather changes it at once. Works with extra weathers too. <c>player.Weather</c> gives the new
    /// weather right away. Returns true when the player's plugin blends it; false when the change is instant (no
    /// plugin, or a zero duration) or a value is out of range (weather 0 to 255).
    /// </summary>
    bool InterpolatePlayerWeather(Player player, int weather, TimeSpan duration);

    /// <summary>
    /// Creates an extra weather, a copy of weather 0 until values are set. Returns its id (0 to 31), or <c>null</c>
    /// when all are in use. Players see it as weather <see cref="OpenExtensionsConstants.GetExtraWeatherWeatherId"/>.
    /// <paramref name="weatherType"/> gives it rain, fog, clouds or a sandstorm (<see cref="WeatherType"/>).
    /// <paramref name="windyness"/> is the wind for the whole day: 0 calm, 1 as in rain, 1.5 as in a sandstorm.
    /// </summary>
    int? CreateExtraWeather(WeatherType weatherType, float windyness);

    /// <summary>Destroys an extra weather.</summary>
    bool DestroyExtraWeather(int extraWeatherId);

    /// <summary>Sets an RGB colour of an extra weather for one hour (0 to 23); values blend by the minute.</summary>
    bool SetExtraWeatherRgb(int extraWeatherId, int hour, WeatherRgbParameter parameter, byte red, byte green, byte blue);

    /// <summary>Sets an RGBA colour of an extra weather for one hour (0 to 23).</summary>
    bool SetExtraWeatherRgba(int extraWeatherId, int hour, WeatherRgbaParameter parameter, float red, float green,
        float blue, float alpha);

    /// <summary>Sets a number of an extra weather for one hour (0 to 23).</summary>
    bool SetExtraWeatherFloat(int extraWeatherId, int hour, WeatherFloatParameter parameter, float value);

    /// <summary>Sets a whole number of an extra weather for one hour (0 to 23).</summary>
    bool SetExtraWeatherInt(int extraWeatherId, int hour, WeatherIntParameter parameter, int value);

    /// <summary>
    /// Sets an extra weather's heat haze, sun glare, cloud cover, extra sunnyness and whether rainbows can appear,
    /// instead of what its weather type gives it.
    /// </summary>
    bool SetExtraWeatherFlags(int extraWeatherId, WeatherFlags flags);

    /// <summary>Sets the wind of an extra weather for the whole day.</summary>
    bool SetExtraWeatherWindyness(int extraWeatherId, float windyness);
}
