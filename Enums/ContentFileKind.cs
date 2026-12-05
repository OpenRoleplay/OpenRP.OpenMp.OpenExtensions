namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>The kind of a content file. The numbers are part of the C API.</summary>
public enum ContentFileKind
{
    /// <summary>A CD image (IMG archive), added with <see cref="IOpenExtensionsService.AddCdImage"/>.</summary>
    CdImage = 0,

    /// <summary>An IDE file, added with <see cref="IOpenExtensionsService.AddIde"/>.</summary>
    Ide = 1,

    /// <summary>A text IPL file, added with <see cref="IOpenExtensionsService.AddIpl"/>.</summary>
    Ipl = 2,

    /// <summary>A data file, added with <see cref="IOpenExtensionsService.AddDataFile"/>.</summary>
    DataFile = 3,
}
