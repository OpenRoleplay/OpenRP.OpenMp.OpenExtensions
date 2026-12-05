using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>Raises or lowers every water height for the player, -200 to 200; swimming and boats follow it.</summary>
    bool SetPlayerWaterLevelOffset(Player player, float offset);

    /// <summary>Raises or lowers every water height for everyone, also for players who join later.</summary>
    bool SetWaterLevelOffsetForAll(float offset);

    /// <summary>
    /// Floods the whole map for the player at a height from -100 to 500, or removes the flood with <c>null</c>.
    /// The flood isn't drawn inside interiors.
    /// </summary>
    bool SetPlayerFloodLevel(Player player, float? height);

    /// <summary>Floods the whole map for everyone, or removes the flood with <c>null</c>.</summary>
    bool SetFloodLevelForAll(float? height);

    /// <summary>Sets the height of the open sea's waves for the player, 0 to 5, or <c>null</c> for the game's own.</summary>
    bool SetPlayerWaveHeight(Player player, float? height);

    /// <summary>Sets the height of the open sea's waves for everyone, or <c>null</c> for the game's own.</summary>
    bool SetWaveHeightForAll(float? height);

    /// <summary>Lets the player's vehicles drive on the water surface, or not.</summary>
    bool SetPlayerDriveOnWater(Player player, bool enabled);

    /// <summary>Gives the player infinite oxygen under water, or takes it away.</summary>
    bool SetPlayerInfiniteOxygen(Player player, bool enabled);

    /// <summary>
    /// Makes vehicles float or not. Switched off, it affects every ped on the player's game, not only the player.
    /// </summary>
    bool SetPlayerWaterBuoyancy(Player player, bool enabled);

    /// <summary>Shows or hides the blue screen tint under water for the player.</summary>
    bool SetPlayerUnderwaterEffect(Player player, bool enabled);
}
