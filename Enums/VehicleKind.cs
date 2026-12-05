namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>The kind of a vehicle model (<c>VEHICLE_TYPE_*</c>). A custom vehicle runs in open.mp as a San Andreas vehicle of the same kind, its stand-in.</summary>
public enum VehicleKind
{
    /// <summary>A car; stand-in Sentinel (405).</summary>
    Automobile = 0,

    /// <summary>A monster truck; stand-in Monster (444).</summary>
    MonsterTruck = 1,

    /// <summary>A heavy industrial vehicle; stand-in Sentinel (405).</summary>
    HeavyIndustrial = 2,

    /// <summary>A helicopter; stand-in Maverick (487).</summary>
    Helicopter = 3,

    /// <summary>A plane; stand-in Dodo (593).</summary>
    Plane = 4,

    /// <summary>A boat; stand-in Speeder (452).</summary>
    Boat = 5,

    /// <summary>A hovercraft; stand-in Vortex (539).</summary>
    Hovercraft = 6,

    /// <summary>An ATV; stand-in Quad (471).</summary>
    AllTerrainVehicle = 7,

    /// <summary>A train. Custom trains can't be spawned: open.mp only runs GTA SA's own trains.</summary>
    Train = 8,

    /// <summary>A motorbike; stand-in PCJ-600 (461).</summary>
    Bike = 9,

    /// <summary>A trike; stand-in PCJ-600 (461).</summary>
    Trike = 10,

    /// <summary>A quad; stand-in Quad (471).</summary>
    Quad = 11,

    /// <summary>A bicycle; stand-in BMX (481).</summary>
    Bmx = 12,

    /// <summary>A trailer; stand-in Article Trailer (435).</summary>
    Trailer = 13,
}
