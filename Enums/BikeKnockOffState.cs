namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>Whether bikes knock a player off (<c>BIKE_KNOCK_OFF_*</c>).</summary>
public enum BikeKnockOffState
{
    /// <summary>The game decides, as usual.</summary>
    Default = 0,

    /// <summary>The player never falls off.</summary>
    Never = 1,

    /// <summary>The player always falls off.</summary>
    Always = 2,
}
