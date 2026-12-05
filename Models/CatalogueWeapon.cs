namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>A weapon from the catalogue: one of GTA San Andreas' or a registered custom one.</summary>
/// <param name="ModelId">The weapon's model id.</param>
/// <param name="WeaponType">
/// The weapon type: 0 to 46, a custom weapon type 100 to 127, or <see cref="OpenExtensionsConstants.NoWeaponType"/>
/// for a model without a type of its own.
/// </param>
public readonly record struct CatalogueWeapon(int ModelId, int WeaponType);
