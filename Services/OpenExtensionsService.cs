using System.Runtime.CompilerServices;
using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// <see cref="IOpenExtensionsService"/> over the C API of <c>openext.dll</c> (see <see cref="OpenExtInterop"/>).
/// One partial file per feature area.
/// </summary>
public sealed partial class OpenExtensionsService : IOpenExtensionsService
{
    // open.mp's INVALID_PLAYER_ID and INVALID_VEHICLE_ID: the component finds no player or vehicle for them, so a
    // destroyed component gives the C API's "missing" answer instead of an exception. Not -1, because
    // IsModelIdValidForPlayer reads -1 as "fixed ids only".
    private const int InvalidId = 0xFFFF;

    private readonly IOmpEntityProvider _entityProvider;

    /// <summary>Creates the service; <paramref name="entityProvider"/> turns created vehicle ids into components.</summary>
    public OpenExtensionsService(IOmpEntityProvider entityProvider)
    {
        _entityProvider = entityProvider;
    }

    /// <inheritdoc />
    public bool IsAvailable => OpenExtLibrary.IsLoaded;

    /// <inheritdoc />
    public bool HasPlayerPlugin(Player player) => OpenExtInterop.OpenExt_HasPlugin(GetPlayerId(player)) != 0;

    private static int GetPlayerId(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        return player.IsComponentAlive ? player.Id : InvalidId;
    }

    private static int GetVehicleId(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        return vehicle.IsComponentAlive ? vehicle.Id : InvalidId;
    }

    private static int ToInt(bool value) => OpenExtLibrary.ToInt(value);

    private static uint ToRgba(Color colour) =>
        ((uint)colour.R << 24) | ((uint)colour.G << 16) | ((uint)colour.B << 8) | colour.A;

    // The C API answers "nothing" with -1 where it returns a number.
    private static int? NullIfNegative(int value) => value < 0 ? null : value;

    private static int ThrowIfUndefined<TEnum>(TEnum value, [CallerArgumentExpression(nameof(value))] string? name = null)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ArgumentOutOfRangeException(name, value, $"Not a defined {typeof(TEnum).Name}.");
        }
        return Convert.ToInt32(value);
    }

    private static int ThrowIfUnknownFlags<TEnum>(TEnum value, TEnum all,
        [CallerArgumentExpression(nameof(value))] string? name = null)
        where TEnum : struct, Enum
    {
        int bits = Convert.ToInt32(value);
        if ((bits & ~Convert.ToInt32(all)) != 0)
        {
            throw new ArgumentOutOfRangeException(name, value, $"Contains bits that aren't {typeof(TEnum).Name} flags.");
        }
        return bits;
    }
}
