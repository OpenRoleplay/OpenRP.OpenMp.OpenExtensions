using System.Numerics;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>
    /// Creates a San Andreas or custom vehicle, or returns <c>null</c>. A custom vehicle runs in open.mp as its
    /// stand-in, so SampSharp's <see cref="Vehicle.Model"/> reports the stand-in; use <see cref="GetVehicleModel"/>.
    /// <paramref name="respawnDelaySeconds"/> -1 means it never respawns; <paramref name="isStatic"/> makes it a
    /// static vehicle (AddStaticVehicleEx).
    /// </summary>
    Vehicle? CreateVehicle(int modelId, Vector3 position, float angle, int colour1, int colour2,
        int respawnDelaySeconds = -1, bool addSiren = false, bool isStatic = false);

    /// <summary>
    /// The model players with the plugin see (the custom model, not the stand-in), or <c>null</c> for a vehicle
    /// that doesn't exist.
    /// </summary>
    int? GetVehicleModel(Vehicle vehicle);

    /// <summary>Sets an RGB colour for one of the vehicle's colour slots.</summary>
    bool SetVehicleRgbColour(Vehicle vehicle, VehicleColourSlot slot, byte red, byte green, byte blue);

    /// <summary>Uses the slot's RGB colour, or the vehicle's palette colour again.</summary>
    bool SetVehicleRgbColourEnabled(Vehicle vehicle, VehicleColourSlot slot, bool enabled);

    /// <summary>Sets the vehicle's pearl colour to a palette colour.</summary>
    bool SetVehiclePearlColour(Vehicle vehicle, int paletteIndex);

    /// <summary>Sets the vehicle's pearl colour to an RGB colour.</summary>
    bool SetVehiclePearlRgb(Vehicle vehicle, byte red, byte green, byte blue);

    /// <summary>
    /// Sets the colour one of the vehicle's lamps shows when it's lit: its glare, the lamp on the body and, mixed with
    /// the other lamp of its pair, the light it casts. Whether the lamp is lit stays open.mp's (the vehicle's lights
    /// parameter and damage). <c>false</c> for a vehicle that doesn't exist.
    /// </summary>
    bool SetVehicleLightColour(Vehicle vehicle, VehicleLight light, byte red, byte green, byte blue);

    /// <summary>Gives the lamp the game's own colour back. <c>false</c> for a vehicle that doesn't exist.</summary>
    bool ResetVehicleLightColour(Vehicle vehicle, VehicleLight light);

    /// <summary>The lamp's colour, or <c>null</c> when it shows the game's own (or the vehicle doesn't exist).</summary>
    LightColour? GetVehicleLightColour(Vehicle vehicle, VehicleLight light);

    /// <summary>Adds a part to the vehicle, also to a custom vehicle.</summary>
    bool AddVehicleComponent(Vehicle vehicle, int componentId);

    /// <summary>Removes a part from the vehicle.</summary>
    bool RemoveVehicleComponent(Vehicle vehicle, int componentId);

    /// <summary>The part in a slot of the vehicle, or <c>null</c> for an empty slot.</summary>
    int? GetVehicleComponentInSlot(Vehicle vehicle, CarModType slot);

    /// <summary>The slot a part goes in, or <c>null</c> for an unknown part.</summary>
    CarModType? GetVehicleComponentType(int componentId);

    /// <summary>Sets the vehicle's radio station.</summary>
    bool SetVehicleRadioStation(Vehicle vehicle, RadioStation station);

    /// <summary>The vehicle's radio station, or <c>null</c> when no station is known yet.</summary>
    RadioStation? GetVehicleRadioStation(Vehicle vehicle);

    /// <summary>GTA San Andreas' name of a radio station, or <c>null</c> for an unknown station.</summary>
    string? GetRadioStationName(RadioStation station);

    /// <summary>Switches radio auto-tune on or off for everyone.</summary>
    void SetRadioAutoTune(bool enabled);

    /// <summary>True when radio auto-tune is on.</summary>
    bool IsRadioAutoTuneOn();
}
