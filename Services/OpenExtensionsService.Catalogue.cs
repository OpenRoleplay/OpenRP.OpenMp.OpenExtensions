using OpenRP.OpenMp.OpenExtensions.Interop;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public bool IsValidVehicleModel(int modelId) => OpenExtInterop.OpenExt_IsValidVehicleModel(modelId) != 0;

    /// <inheritdoc />
    public int GetVehicleModelCount() => OpenExtInterop.OpenExt_GetVehicleModelCount();

    /// <inheritdoc />
    public unsafe CatalogueVehicleModel? GetVehicleModelAt(int index)
    {
        int modelId;
        int kind;
        int subtype;
        Span<byte> name = stackalloc byte[OpenExtLibrary.TextBufferSize];
        fixed (byte* buffer = name)
        {
            if (OpenExtInterop.OpenExt_GetVehicleModelAt(index, &modelId, &kind, &subtype, buffer, name.Length) == 0)
            {
                return null;
            }
        }
        return new CatalogueVehicleModel(modelId, (VehicleKind)kind, subtype, OpenExtLibrary.GetText(name));
    }

    /// <inheritdoc />
    public IReadOnlyList<CatalogueVehicleModel> GetVehicleModels() =>
        GetAll<CatalogueVehicleModel>(GetVehicleModelCount(), index => GetVehicleModelAt(index));

    /// <inheritdoc />
    public bool IsValidPedModel(int modelId) => OpenExtInterop.OpenExt_IsValidPedModel(modelId) != 0;

    /// <inheritdoc />
    public int GetPedModelCount() => OpenExtInterop.OpenExt_GetPedModelCount();

    /// <inheritdoc />
    public int? GetPedModelAt(int index) => NullIfNegative(OpenExtInterop.OpenExt_GetPedModelAt(index));

    /// <inheritdoc />
    public IReadOnlyList<int> GetPedModels() => GetAll<int>(GetPedModelCount(), index => GetPedModelAt(index));

    /// <inheritdoc />
    public bool IsValidWeaponModel(int modelId) => OpenExtInterop.OpenExt_IsValidWeaponModel(modelId) != 0;

    /// <inheritdoc />
    public bool IsValidWeaponType(int weaponType) => OpenExtInterop.OpenExt_IsValidWeaponType(weaponType) != 0;

    /// <inheritdoc />
    public int GetWeaponCount() => OpenExtInterop.OpenExt_GetWeaponCount();

    /// <inheritdoc />
    public unsafe CatalogueWeapon? GetWeaponAt(int index)
    {
        int modelId;
        int weaponType;
        bool found = OpenExtInterop.OpenExt_GetWeaponAt(index, &modelId, &weaponType) != 0;
        return found ? new CatalogueWeapon(modelId, weaponType) : null;
    }

    /// <inheritdoc />
    public IReadOnlyList<CatalogueWeapon> GetWeapons() =>
        GetAll<CatalogueWeapon>(GetWeaponCount(), index => GetWeaponAt(index));

    /// <inheritdoc />
    public int? GetWeaponParentType(int weaponType) =>
        NullIfNegative(OpenExtInterop.OpenExt_GetWeaponParentType(weaponType));

    /// <inheritdoc />
    public bool IsValidAnimation(string library, string name)
    {
        ArgumentNullException.ThrowIfNull(library);
        ArgumentNullException.ThrowIfNull(name);
        return OpenExtInterop.OpenExt_IsValidAnimation(library, name) != 0;
    }

    // The C API lists through a Count and an At function; an index that fails to read is left out.
    private static List<T> GetAll<T>(int count, Func<int, object?> getAt) =>
        Enumerable.Range(0, count).Select(getAt).OfType<T>().ToList();
}
