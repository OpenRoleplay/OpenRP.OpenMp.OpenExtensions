namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>The IDE flags of an animated object model (<c>MINFO_FLAG_*</c>).</summary>
[Flags]
public enum ModelInfoFlags
{
    /// <summary>No flag.</summary>
    None = 0,

    /// <summary>Wet roads effect.</summary>
    WetRoads = 1 << 0,

    /// <summary>Drawn last, for transparent models.</summary>
    DrawLast = (1 << 2) | (1 << 3),

    /// <summary>Additive blending.</summary>
    Additive = 1 << 3,

    /// <summary>A door.</summary>
    Door = 1 << 5,

    /// <summary>Doesn't write to the depth buffer.</summary>
    NoZWrite = 1 << 6,

    /// <summary>Casts no shadows.</summary>
    NoShadows = 1 << 7,

    /// <summary>Glass that the game breaks by code.</summary>
    CodeGlass = 1 << 9,

    /// <summary>Glass that breaks as modelled.</summary>
    ArtistGlass = 1 << 10,

    /// <summary>A garage door.</summary>
    GarageDoor = 1 << 11,

    /// <summary>Can be damaged.</summary>
    Damageable = 1 << 12,

    /// <summary>A tree.</summary>
    Tree = 1 << 13,

    /// <summary>A palm tree.</summary>
    PalmTree = 1 << 14,

    /// <summary>Flying vehicles don't collide with it.</summary>
    NoFlyerCollide = 1 << 15,

    /// <summary>A graffiti tag.</summary>
    Tag = 1 << 20,

    /// <summary>Drawn from both sides.</summary>
    NoBackfaceCulling = 1 << 21,

    /// <summary>Gives no cover.</summary>
    NoCover = 1 << 22,

    /// <summary>Only shown when wet.</summary>
    WetOnly = 1 << 23,

    /// <summary>A moving banner.</summary>
    MovingBanner = 1 << 24,

    /// <summary>The crusher's crane.</summary>
    CrusherCrane = 1 << 27,

    /// <summary>The crusher's body.</summary>
    CrusherBody = 1 << 28,

    /// <summary>The crusher's lid.</summary>
    CrusherLid = 1 << 29,
}
