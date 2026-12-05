namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>A vehicle model from the catalogue: one of GTA San Andreas' or a registered custom one.</summary>
/// <param name="ModelId">The model id.</param>
/// <param name="Kind">The kind of vehicle.</param>
/// <param name="Subtype">The subtype number, as the component reports it.</param>
/// <param name="Name">The model's name.</param>
public sealed record CatalogueVehicleModel(int ModelId, VehicleKind Kind, int Subtype, string Name);
