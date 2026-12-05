namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>True for one of GTA San Andreas' vehicle models or a registered custom one.</summary>
    bool IsValidVehicleModel(int modelId);

    /// <summary>The number of vehicle models in the catalogue.</summary>
    int GetVehicleModelCount();

    /// <summary>The vehicle model at an index (0 to count - 1), or <c>null</c> outside the list.</summary>
    CatalogueVehicleModel? GetVehicleModelAt(int index);

    /// <summary>Every vehicle model in the catalogue.</summary>
    IReadOnlyList<CatalogueVehicleModel> GetVehicleModels();

    /// <summary>True for one of GTA San Andreas' skins. Skins added with open.mp's AddCharModel aren't included.</summary>
    bool IsValidPedModel(int modelId);

    /// <summary>The number of skins in the catalogue.</summary>
    int GetPedModelCount();

    /// <summary>The skin at an index (0 to count - 1), or <c>null</c> outside the list.</summary>
    int? GetPedModelAt(int index);

    /// <summary>Every skin in the catalogue.</summary>
    IReadOnlyList<int> GetPedModels();

    /// <summary>True for one of GTA San Andreas' weapon models or a registered custom one.</summary>
    bool IsValidWeaponModel(int modelId);

    /// <summary>True for a weapon type 0 to 46 or a registered custom weapon type.</summary>
    bool IsValidWeaponType(int weaponType);

    /// <summary>The number of weapons in the catalogue.</summary>
    int GetWeaponCount();

    /// <summary>The weapon at an index (0 to count - 1), or <c>null</c> outside the list.</summary>
    CatalogueWeapon? GetWeaponAt(int index);

    /// <summary>Every weapon in the catalogue.</summary>
    IReadOnlyList<CatalogueWeapon> GetWeapons();

    /// <summary>
    /// The San Andreas weapon a weapon type is based on (itself for 0 to 46), or <c>null</c> for an unknown type.
    /// </summary>
    int? GetWeaponParentType(int weaponType);

    /// <summary>True for one of GTA San Andreas' or SA-MP's animations.</summary>
    bool IsValidAnimation(string library, string name);
}
