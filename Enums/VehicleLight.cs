namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>One of a vehicle's four lamps (<c>VEHICLE_LIGHT_*</c>). A rear lamp is both the tail light and the brake light.</summary>
public enum VehicleLight
{
    /// <summary>The left headlight.</summary>
    FrontLeft = 0,

    /// <summary>The right headlight.</summary>
    FrontRight = 1,

    /// <summary>The left tail and brake light.</summary>
    RearLeft = 2,

    /// <summary>The right tail and brake light.</summary>
    RearRight = 3,
}
