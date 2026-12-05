using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>
    /// Shows the HUD parts in <paramref name="visibleComponents"/> to the player and hides the rest. Everything is
    /// shown until this is called.
    /// </summary>
    bool SetPlayerHudComponents(Player player, HudComponents visibleComponents);

    /// <summary>Colours the HUD parts in <paramref name="components"/> for the player.</summary>
    bool SetPlayerHudComponentsColour(Player player, HudComponents components, Color colour);
}
