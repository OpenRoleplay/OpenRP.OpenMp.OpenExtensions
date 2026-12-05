using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    /// <inheritdoc />
    public int? GetPlayerWeapon(Player player) => NullIfNegative(OpenExtInterop.OpenExt_GetPlayerWeapon(GetPlayerId(player)));

    /// <inheritdoc />
    public int? GetPlayerWeaponInSlot(Player player, WeaponSlot slot) =>
        NullIfNegative(OpenExtInterop.OpenExt_GetPlayerWeaponInSlot(GetPlayerId(player), (int)slot));

    /// <inheritdoc />
    public bool GivePlayerWeapon(Player player, int weapon, int ammo) =>
        OpenExtInterop.OpenExt_GivePlayerWeapon(GetPlayerId(player), weapon, ammo) != 0;

    /// <inheritdoc />
    public bool ResetPlayerWeapons(Player player) => OpenExtInterop.OpenExt_ResetPlayerWeapons(GetPlayerId(player)) != 0;

    /// <inheritdoc />
    public int GetPlayerDeathReason(Player player, Weapon reason) =>
        OpenExtInterop.OpenExt_GetPlayerDeathReason(GetPlayerId(player), (int)reason);
}
