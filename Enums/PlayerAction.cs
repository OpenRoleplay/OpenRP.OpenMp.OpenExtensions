namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>Something a player can be kept from doing (<c>PLAYER_ACTION_*</c>).</summary>
public enum PlayerAction
{
    /// <summary>Sprinting.</summary>
    Sprint = 0,

    /// <summary>Entering a vehicle.</summary>
    EnterVehicle = 1,

    /// <summary>Crouching.</summary>
    Crouch = 2,

    /// <summary>Firing a weapon.</summary>
    Fire = 3,

    /// <summary>Switching weapons.</summary>
    SwitchWeapon = 4,

    /// <summary>Jumping.</summary>
    Jump = 5,
}
