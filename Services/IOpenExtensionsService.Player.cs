using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>Makes the player fire proof or not.</summary>
    bool SetPlayerFireProof(Player player, bool enabled);

    /// <summary>Gives the player infinite sprint or takes it away.</summary>
    bool SetPlayerInfiniteSprint(Player player, bool enabled);

    /// <summary>Sets the height aircraft can fly to for the player.</summary>
    bool SetPlayerAircraftHeightLimit(Player player, float heightLimit);

    /// <summary>Sets the height a jetpack can fly to for the player.</summary>
    bool SetPlayerJetpackHeightLimit(Player player, float heightLimit);

    /// <summary>The player's aircraft height limit (0 when none was set), or <c>null</c> for a disconnected player.</summary>
    float? GetPlayerAircraftHeightLimit(Player player);

    /// <summary>The player's jetpack height limit (0 when none was set), or <c>null</c> for a disconnected player.</summary>
    float? GetPlayerJetpackHeightLimit(Player player);

    /// <summary>Sets whether bikes knock the player off.</summary>
    bool SetPlayerKnockedOffBikeState(Player player, BikeKnockOffState state);

    /// <summary>Allows or blocks an action (sprint, entering vehicles, crouch, fire, switching weapons, jump).</summary>
    bool SetPlayerActionAllowed(Player player, PlayerAction action, bool allowed);

    /// <summary>Makes the player's weapons never need a reload, or need one again.</summary>
    bool SetPlayerNoReload(Player player, bool enabled);

    /// <summary>Lets the player switch weapons without the switch reloading them, or not.</summary>
    bool SetPlayerSwitchReload(Player player, bool enabled);

    /// <summary>Uses the on-foot animation set for this player only (open.mp's own switch is global).</summary>
    bool SetPlayerPedAnims(Player player, bool enabled);

    /// <summary>Allows the pause menu to open for the player, or keeps it from opening.</summary>
    bool SetPlayerPauseMenuAllowed(Player player, bool allowed);

    /// <summary>True when the player's client reports the pause menu is open (a modified client can fake it).</summary>
    bool IsPlayerInPauseMenu(Player player);

    /// <summary>The pause menu page the player's client reports, or <c>null</c> when it's closed or unknown.</summary>
    int? GetPlayerPauseMenuPage(Player player);

    /// <summary>The screen resolution the player's client reported, or <c>null</c> until it did.</summary>
    ScreenResolution? GetPlayerScreenResolution(Player player);

    /// <summary>
    /// Gives the player a San Andreas skin or a ped from <see cref="AddPedModel"/>. For a custom ped, open.mp runs the
    /// player as a stand-in skin of the same kind (what players without the plugin see); players with the plugin see
    /// the real model. Use this instead of SampSharp's skin setter for custom peds.
    /// </summary>
    bool SetPlayerSkin(Player player, int skinId);

    /// <summary>The player's custom ped model, else their skin.</summary>
    int GetPlayerSkin(Player player);
}
