using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public bool SetPlayerHudComponents(Player player, HudComponents visibleComponents) =>
        OpenExtInterop.OpenExt_SetHudComponents(GetPlayerId(player),
            ThrowIfUnknownFlags(visibleComponents, HudComponents.All)) != 0;

    /// <inheritdoc />
    public bool SetPlayerHudComponentsColour(Player player, HudComponents components, Color colour) =>
        OpenExtInterop.OpenExt_SetHudComponentsColour(GetPlayerId(player),
            ThrowIfUnknownFlags(components, HudComponents.All), unchecked((int)ToRgba(colour))) != 0;
}
