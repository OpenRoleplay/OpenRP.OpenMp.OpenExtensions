using OpenRP.OpenMp.OpenExtensions.Interop;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public void BeginDiscordPresence(string applicationId)
    {
        ArgumentNullException.ThrowIfNull(applicationId);
        OpenExtInterop.OpenExt_InitialiseDiscordPresence(applicationId);
    }

    /// <inheritdoc />
    public void SetDiscordPresence(string details, string largeImageKey = "", string largeImageText = "",
        string smallImageKey = "", string smallImageText = "")
    {
        ArgumentNullException.ThrowIfNull(details);
        OpenExtInterop.OpenExt_UpdateDiscordPresence(smallImageKey ?? string.Empty, smallImageText ?? string.Empty,
            largeImageKey ?? string.Empty, largeImageText ?? string.Empty, details);
    }

    /// <inheritdoc />
    public void EndDiscordPresence() => OpenExtInterop.OpenExt_ShutdownDiscordPresence();
}
