namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// A custom vehicle model for <see cref="IOpenExtensionsService.AddVehicleModel"/>: the fields of a
/// vehicles.ide line, plus optional handling lines.
/// </summary>
public sealed class CustomVehicleModel
{
    /// <summary>The model id the vehicle gets.</summary>
    public required int ModelId { get; init; }

    /// <summary>The DFF name, 1 to 23 characters.</summary>
    public required string ModelName { get; init; }

    /// <summary>The TXD name, 1 to 23 characters.</summary>
    public required string TxdName { get; init; }

    /// <summary>The kind of vehicle, which also picks its stand-in in open.mp.</summary>
    public required VehicleKind Kind { get; init; }

    /// <summary>The handling.cfg line the vehicle uses when <see cref="HandlingLine"/> is empty.</summary>
    public required string HandlingName { get; init; }

    /// <summary>The GXT name of the vehicle, at most 7 characters.</summary>
    public required string GameName { get; init; }

    /// <summary>The animation block, or <c>"null"</c>.</summary>
    public string AnimationBlock { get; init; } = "null";

    /// <summary>The vehicle class number of vehicles.ide.</summary>
    public int VehicleClass { get; init; }

    /// <summary>The vehicles.ide traffic frequency. Unused: custom vehicles never spawn in traffic.</summary>
    public int Frequency { get; init; }

    /// <summary>The vehicles.ide flags.</summary>
    public int Flags { get; init; }

    /// <summary>The component rules of vehicles.ide.</summary>
    public int ComponentRules { get; init; }

    /// <summary>The wheel model id, or -1 for the model's own.</summary>
    public int WheelModelId { get; init; } = -1;

    /// <summary>The scale of the front wheels.</summary>
    public float WheelScaleFront { get; init; } = 0.7f;

    /// <summary>The scale of the rear wheels.</summary>
    public float WheelScaleRear { get; init; } = 0.7f;

    /// <summary>The wheel upgrade class, or <see cref="OpenExtensionsConstants.NoWheelUpgradeClass"/>.</summary>
    public int WheelUpgradeClass { get; init; } = OpenExtensionsConstants.NoWheelUpgradeClass;

    /// <summary>
    /// A handling.cfg line (one line, up to 1024 characters; its first field, the name, is ignored), or empty for
    /// the line named by <see cref="HandlingName"/>.
    /// </summary>
    public string HandlingLine { get; init; } = string.Empty;

    /// <summary>The matching bike (<c>!</c>), plane (<c>$</c>) or boat (<c>%</c>) handling line, or empty.</summary>
    public string ExtraHandlingLine { get; init; } = string.Empty;
}
