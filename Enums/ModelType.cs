namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>The kind of a custom model. The numbers are part of the C API.</summary>
public enum ModelType
{
    /// <summary>An animated object (<see cref="IOpenExtensionsService.AddAnimatedClumpModel"/>).</summary>
    AnimatedObject = 0,

    /// <summary>A vehicle (<see cref="IOpenExtensionsService.AddVehicleModel"/>).</summary>
    Vehicle = 1,

    /// <summary>A weapon (<see cref="IOpenExtensionsService.AddWeaponModel"/>).</summary>
    Weapon = 2,

    /// <summary>A plain object (<see cref="IOpenExtensionsService.AddAtomicModel"/>).</summary>
    Object = 3,

    /// <summary>An object shown only between two hours (<see cref="IOpenExtensionsService.AddTimeModel"/>).</summary>
    TimedObject = 4,

    /// <summary>A skin (<see cref="IOpenExtensionsService.AddPedModel"/>).</summary>
    Ped = 5,
}
