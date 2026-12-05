namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// A custom weapon model for <see cref="IOpenExtensionsService.AddWeaponModel"/>, optionally with a custom weapon
/// type of its own.
/// </summary>
public sealed class CustomWeaponModel
{
    /// <summary>The model id the weapon gets.</summary>
    public required int ModelId { get; init; }

    /// <summary>The DFF name, 1 to 23 characters.</summary>
    public required string ModelName { get; init; }

    /// <summary>The TXD name, 1 to 23 characters.</summary>
    public required string TxdName { get; init; }

    /// <summary>The animation block, or <c>"null"</c>.</summary>
    public string AnimationBlock { get; init; } = "null";

    /// <summary>The draw distance in metres.</summary>
    public float DrawDistance { get; init; } = 100f;

    /// <summary>
    /// A custom weapon type, 100 to 127 (each used once), or <see cref="OpenExtensionsConstants.NoWeaponType"/> for
    /// a model without one. Players need fastman92's limit adjuster with the Open Extensions weapon config to use it.
    /// </summary>
    public int WeaponType { get; init; } = OpenExtensionsConstants.NoWeaponType;

    /// <summary>The stock weapon, 0 to 46, that SA-MP's sync carries for the custom type.</summary>
    public int ParentWeapon { get; init; }

    /// <summary>A weapon.dat gun line (one line, up to 1024 characters), or empty for the parent's stats.</summary>
    public string WeaponDatLine { get; init; } = string.Empty;
}
