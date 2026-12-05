using System.Numerics;
using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public Vehicle? CreateVehicle(int modelId, Vector3 position, float angle, int colour1, int colour2,
        int respawnDelaySeconds = -1, bool addSiren = false, bool isStatic = false)
    {
        int vehicleId = OpenExtInterop.OpenExt_CreateVehicle(modelId, position.X, position.Y, position.Z, angle, colour1,
            colour2, respawnDelaySeconds, ToInt(addSiren), ToInt(isStatic));
        return vehicleId < 0 ? null : _entityProvider.GetVehicle(vehicleId);
    }

    /// <inheritdoc />
    public int? GetVehicleModel(Vehicle vehicle) =>
        NullIfNegative(OpenExtInterop.OpenExt_GetVehicleModel(GetVehicleId(vehicle)));

    /// <inheritdoc />
    public bool SetVehicleRgbColour(Vehicle vehicle, VehicleColourSlot slot, byte red, byte green, byte blue) =>
        OpenExtInterop.OpenExt_SetVehicleRgbColour(GetVehicleId(vehicle), ThrowIfUndefined(slot), red, green, blue) != 0;

    /// <inheritdoc />
    public bool SetVehicleRgbColourEnabled(Vehicle vehicle, VehicleColourSlot slot, bool enabled) =>
        OpenExtInterop.OpenExt_SetVehicleRgbColourEnabled(GetVehicleId(vehicle), ThrowIfUndefined(slot),
            ToInt(enabled)) != 0;

    /// <inheritdoc />
    public bool SetVehiclePearlColour(Vehicle vehicle, int paletteIndex) =>
        OpenExtInterop.OpenExt_SetVehiclePearlColour(GetVehicleId(vehicle), paletteIndex) != 0;

    /// <inheritdoc />
    public bool SetVehiclePearlRgb(Vehicle vehicle, byte red, byte green, byte blue) =>
        OpenExtInterop.OpenExt_SetVehiclePearlRgb(GetVehicleId(vehicle), red, green, blue) != 0;

    /// <inheritdoc />
    public bool SetVehicleLightColour(Vehicle vehicle, VehicleLight light, byte red, byte green, byte blue) =>
        OpenExtInterop.OpenExt_SetVehicleLightColour(GetVehicleId(vehicle), ThrowIfUndefined(light), red, green, blue) != 0;

    /// <inheritdoc />
    public bool ResetVehicleLightColour(Vehicle vehicle, VehicleLight light) =>
        OpenExtInterop.OpenExt_ResetVehicleLightColour(GetVehicleId(vehicle), ThrowIfUndefined(light)) != 0;

    /// <inheritdoc />
    public unsafe LightColour? GetVehicleLightColour(Vehicle vehicle, VehicleLight light)
    {
        int red;
        int green;
        int blue;
        bool hasColour = OpenExtInterop.OpenExt_GetVehicleLightColour(GetVehicleId(vehicle), ThrowIfUndefined(light),
            &red, &green, &blue) != 0;
        return hasColour ? new LightColour((byte)red, (byte)green, (byte)blue) : null;
    }

    /// <inheritdoc />
    public bool AddVehicleComponent(Vehicle vehicle, int componentId) =>
        OpenExtInterop.OpenExt_AddVehicleComponent(GetVehicleId(vehicle), componentId) != 0;

    /// <inheritdoc />
    public bool RemoveVehicleComponent(Vehicle vehicle, int componentId) =>
        OpenExtInterop.OpenExt_RemoveVehicleComponent(GetVehicleId(vehicle), componentId) != 0;

    /// <inheritdoc />
    public int? GetVehicleComponentInSlot(Vehicle vehicle, CarModType slot) =>
        NullIfNegative(OpenExtInterop.OpenExt_GetVehicleComponentInSlot(GetVehicleId(vehicle), (int)slot));

    /// <inheritdoc />
    public CarModType? GetVehicleComponentType(int componentId)
    {
        int slot = OpenExtInterop.OpenExt_GetComponentType(componentId);
        return slot < 0 ? null : (CarModType)slot;
    }

    /// <inheritdoc />
    public bool SetVehicleRadioStation(Vehicle vehicle, RadioStation station) =>
        OpenExtInterop.OpenExt_SetVehicleRadioStation(GetVehicleId(vehicle), ThrowIfUndefined(station)) != 0;

    /// <inheritdoc />
    public RadioStation? GetVehicleRadioStation(Vehicle vehicle)
    {
        int station = OpenExtInterop.OpenExt_GetVehicleRadioStation(GetVehicleId(vehicle));
        return station < 0 ? null : (RadioStation)station;
    }

    /// <inheritdoc />
    public unsafe string? GetRadioStationName(RadioStation station)
    {
        Span<byte> name = stackalloc byte[OpenExtLibrary.TextBufferSize];
        fixed (byte* buffer = name)
        {
            bool known = OpenExtInterop.OpenExt_GetRadioStationName((int)station, buffer, name.Length) != 0;
            return known ? OpenExtLibrary.GetText(name) : null;
        }
    }

    /// <inheritdoc />
    public void SetRadioAutoTune(bool enabled) => OpenExtInterop.OpenExt_SetRadioAutoTune(ToInt(enabled));

    /// <inheritdoc />
    public bool IsRadioAutoTuneOn() => OpenExtInterop.OpenExt_IsRadioAutoTuneOn() != 0;
}
