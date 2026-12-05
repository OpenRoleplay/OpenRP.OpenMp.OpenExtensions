namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>Fixed numbers of the Open Extensions component, as in <c>openext.inc</c>.</summary>
public static class OpenExtensionsConstants
{
    /// <summary>The most extra weathers that can exist at once (<c>MAX_EXTRAWEATHERS</c>).</summary>
    public const int MaxExtraWeathers = 32;

    /// <summary>
    /// The weather id players see extra weather 0 as (<c>EXTRAWEATHER_FIRST_WEATHER_ID</c>); extra weather N is
    /// this plus N.
    /// </summary>
    public const int FirstExtraWeatherId = 150;

    /// <summary>A model id that lets each client pick a free id and report it (<c>ALLOCATE_DYNAMICALLY</c>).</summary>
    public const int AllocateDynamically = -1;

    /// <summary>The first custom weapon type.</summary>
    public const int FirstCustomWeaponType = 100;

    /// <summary>The last custom weapon type.</summary>
    public const int LastCustomWeaponType = 127;

    /// <summary>The weapon type of a weapon model without a type of its own.</summary>
    public const int NoWeaponType = -1;

    /// <summary>The wheel upgrade class of a vehicle that takes no wheel upgrades.</summary>
    public const int NoWheelUpgradeClass = -1;

    /// <summary>The weather id players see an extra weather as.</summary>
    public static int GetExtraWeatherWeatherId(int extraWeatherId) => FirstExtraWeatherId + extraWeatherId;
}
