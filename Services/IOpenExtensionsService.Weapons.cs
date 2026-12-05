using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>
    /// The weapon the player holds, custom weapon types included (SampSharp's own only knows 0 to 46), or <c>null</c>
    /// for a disconnected player.
    /// </summary>
    int? GetPlayerWeapon(Player player);

    /// <summary>The weapon in one of the player's slots, custom weapon types included, or <c>null</c>.</summary>
    int? GetPlayerWeaponInSlot(Player player, WeaponSlot slot);

    /// <summary>
    /// Gives the player a weapon: 0 to 46, or a custom weapon type (100 to 127). For a custom type the player gets
    /// its parent weapon in open.mp, and their plugin is told the real type.
    /// </summary>
    bool GivePlayerWeapon(Player player, int weapon, int ammo);

    /// <summary>Takes all weapons from the player, custom ones included.</summary>
    bool ResetPlayerWeapons(Player player);

    /// <summary>
    /// The real weapon of a death. Call it in your OnPlayerDeath handler with its reason: SA-MP reports a custom
    /// weapon as the San Andreas weapon it's based on.
    /// </summary>
    int GetPlayerDeathReason(Player player, Weapon reason);
}
