namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// A custom ped model (a skin) for <see cref="IOpenExtensionsService.AddPedModel"/>. The fields are those of an IDE
/// peds line. Give it to a player with <see cref="IOpenExtensionsService.SetPlayerSkin"/>.
/// </summary>
public sealed class CustomPedModel
{
    /// <summary>The model id the ped gets on every client. Required: a skin needs one id for everyone.</summary>
    public required int ModelId { get; init; }

    /// <summary>The DFF name, 1 to 23 characters.</summary>
    public required string ModelName { get; init; }

    /// <summary>The TXD name, 1 to 23 characters.</summary>
    public required string TxdName { get; init; }

    /// <summary>The ped stat, for example <c>"STAT_STREET_GUY"</c>.</summary>
    public string StatName { get; init; } = "STAT_STREET_GUY";

    /// <summary>GTA San Andreas' ped type, 0 to 31 (4 is CIVMALE, 5 CIVFEMALE, 6 COP). It also picks the stand-in
    /// skin players without the plugin see.</summary>
    public int PedType { get; init; } = 4;

    /// <summary>The animation group, for example <c>"man"</c>.</summary>
    public string AnimationGroup { get; init; } = "man";

    /// <summary>The animation block, or <c>"null"</c>.</summary>
    public string AnimationFile { get; init; } = "null";

    /// <summary>The kinds of car the ped drives, as the IDE's mask.</summary>
    public int CarsCanDrive { get; init; }

    /// <summary>The IDE's ped flags.</summary>
    public int PedFlags { get; init; }

    /// <summary>The radio stations the ped likes.</summary>
    public int Radio1 { get; init; }

    /// <inheritdoc cref="Radio1"/>
    public int Radio2 { get; init; }

    /// <summary>The speech audio type, for example <c>"PED_TYPE_GEN"</c>; empty for the game's default.</summary>
    public string AudioType { get; init; } = string.Empty;

    /// <summary>The voices, for example <c>"VOICE_GEN_RAY"</c>; empty for the game's first general voice.</summary>
    public string Voice1 { get; init; } = string.Empty;

    /// <inheritdoc cref="Voice1"/>
    public string Voice2 { get; init; } = string.Empty;
}
