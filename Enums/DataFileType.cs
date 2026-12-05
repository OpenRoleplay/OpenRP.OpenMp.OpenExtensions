namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>The kind of a data file (<c>DATAFILE_*</c>). Players download them, but their game doesn't use them yet.</summary>
public enum DataFileType
{
    /// <summary>Vehicle audio settings.</summary>
    VehicleAudioSets = 0,

    /// <summary>Vehicle colour sets (carcols).</summary>
    CarColourSets = 1,

    /// <summary>Vehicle part sets (carmods).</summary>
    CarModSets = 2,
}
