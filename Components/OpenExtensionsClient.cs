using SampSharp.Entities;

namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>
/// Marks a player whose Open Extensions plugin is ready (the event <c>OnPlayerOpenExtReady</c>). It is added before
/// that event is raised and goes away with the player's entity when the player leaves, so
/// <c>GetComponents&lt;OpenExtensionsClient&gt;()</c> lists every player with a working plugin.
/// </summary>
public sealed class OpenExtensionsClient : Component;
