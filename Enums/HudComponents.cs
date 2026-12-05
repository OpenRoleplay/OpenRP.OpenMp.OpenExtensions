namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>Parts of the HUD, as bits (<c>HUD_COMPONENT_*</c>).</summary>
[Flags]
public enum HudComponents
{
    /// <summary>No part.</summary>
    None = 0,

    /// <summary>The ammo counter.</summary>
    Ammo = 1,

    /// <summary>The weapon icon.</summary>
    WeaponIcon = 2,

    /// <summary>The health bar.</summary>
    Health = 4,

    /// <summary>The oxygen bar.</summary>
    Oxygen = 8,

    /// <summary>The armour bar.</summary>
    Armour = 16,

    /// <summary>The radar.</summary>
    Radar = 32,

    /// <summary>The crosshair.</summary>
    Crosshair = 64,

    /// <summary>The money counter.</summary>
    Money = 128,

    /// <summary>The laser dot of an aimed weapon.</summary>
    LaserDot = 256,

    /// <summary>Every part.</summary>
    All = Ammo | WeaponIcon | Health | Oxygen | Armour | Radar | Crosshair | Money | LaserDot,

    /// <summary>Every part except the radar, for roleplay.</summary>
    Roleplay = All & ~Radar,
}
