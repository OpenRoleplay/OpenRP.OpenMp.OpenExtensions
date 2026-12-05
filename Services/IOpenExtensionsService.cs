using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// Calls the Open Extensions component (<c>components/openext.dll</c> or <c>components/openext.so</c>). Only players who run the client plugin
/// (<c>openext.asi</c>) see the effects; for other players the calls change nothing they can see.
///
/// <para>
/// <b>Return values:</b> a player method returns <c>false</c> for a disconnected player. The water, gameplay and
/// visual style setters return <c>true</c> only for valid values on a player whose plugin has connected; a valid
/// value for a player still joining is kept and sent when their plugin connects. Values that are out of range return <c>false</c> and
/// change nothing; an enum value that isn't defined throws <see cref="ArgumentOutOfRangeException"/>.
/// </para>
/// <para>
/// Call it on the main thread only, like every open.mp API. If the component isn't loaded, every method throws
/// <see cref="DllNotFoundException"/>; check <see cref="IsAvailable"/>.
/// </para>
/// </summary>
public partial interface IOpenExtensionsService
{
    /// <summary>True when the server loaded the Open Extensions component.</summary>
    bool IsAvailable { get; }

    /// <summary>True when the player runs the client plugin and it has connected. Only they get the extras.</summary>
    bool HasPlayerPlugin(Player player);
}
