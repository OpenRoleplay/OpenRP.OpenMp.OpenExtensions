namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>
    /// Starts Discord Rich Presence with the Discord application id, for every player with the plugin (they need
    /// Discord running). Players who join later get it too.
    /// </summary>
    void BeginDiscordPresence(string applicationId);

    /// <summary>Sets what Discord Rich Presence shows for every player with the plugin.</summary>
    void SetDiscordPresence(string details, string largeImageKey = "", string largeImageText = "",
        string smallImageKey = "", string smallImageText = "");

    /// <summary>Stops Discord Rich Presence for every player.</summary>
    void EndDiscordPresence();
}
