using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>Player helpers built on the service and open.mp, like the stocks of <c>openext.inc</c>.</summary>
public static class OpenExtensionsPlayerExtensions
{
    /// <summary>Shows the player an extra weather, by setting their weather to the id it's shown as.</summary>
    public static void SetExtraWeather(this Player player, int extraWeatherId)
    {
        ArgumentNullException.ThrowIfNull(player);
        player.Weather = OpenExtensionsConstants.GetExtraWeatherWeatherId(extraWeatherId);
    }

    /// <summary>Blends the player's weather into an extra weather over <paramref name="duration"/>.</summary>
    public static bool InterpolatePlayerExtraWeather(this IOpenExtensionsService openExtensions, Player player,
        int extraWeatherId, TimeSpan duration)
    {
        ArgumentNullException.ThrowIfNull(openExtensions);
        return openExtensions.InterpolatePlayerWeather(player, OpenExtensionsConstants.GetExtraWeatherWeatherId(extraWeatherId), duration);
    }

    /// <summary>Gives the player one of GTA San Andreas' weapons through the component, which tracks custom weapons.</summary>
    public static bool GivePlayerWeapon(this IOpenExtensionsService openExtensions, Player player, Weapon weapon, int ammo)
    {
        ArgumentNullException.ThrowIfNull(openExtensions);
        return openExtensions.GivePlayerWeapon(player, (int)weapon, ammo);
    }

    /// <summary>Shows the player every HUD part again.</summary>
    public static bool ShowAllPlayerHudComponents(this IOpenExtensionsService openExtensions, Player player)
    {
        ArgumentNullException.ThrowIfNull(openExtensions);
        return openExtensions.SetPlayerHudComponents(player, HudComponents.All);
    }
}
