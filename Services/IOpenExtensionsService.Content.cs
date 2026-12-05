using System.Numerics;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public partial interface IOpenExtensionsService
{
    /// <summary>
    /// Registers an animated object model. Returns its slot, or <c>null</c> (the component logs why). Pass
    /// <see cref="OpenExtensionsConstants.AllocateDynamically"/> as <paramref name="modelId"/> to let each client pick
    /// an id; the client reports it through OnAddModelCompleted.
    /// </summary>
    int? AddAnimatedClumpModel(int modelId, string modelName, string txdName, string animationBlock, float drawDistance,
        ModelInfoFlags flags = ModelInfoFlags.None);

    /// <summary>
    /// Registers a plain object model, which can come from a CD image and be encrypted (unlike open.mp's
    /// AddSimpleModel). Returns its slot, or <c>null</c>. A name with a vehicle part prefix ("exh_", "spl_", "wheel_"
    /// and so on) and a fixed id makes it a custom vehicle part.
    /// </summary>
    int? AddAtomicModel(int modelId, string modelName, string txdName, float drawDistance, ModelInfoFlags flags = ModelInfoFlags.None);

    /// <summary>Registers an object shown only from <paramref name="hourOn"/> to <paramref name="hourOff"/> (0 to 24).
    /// Returns its slot, or <c>null</c>.</summary>
    int? AddTimeModel(int modelId, string modelName, string txdName, float drawDistance, int hourOn, int hourOff,
        ModelInfoFlags flags = ModelInfoFlags.None);

    /// <summary>Registers a skin. Returns its slot, or <c>null</c> (the component logs why).</summary>
    int? AddPedModel(CustomPedModel model);

    /// <summary>Registers a custom vehicle model. Returns its slot, or <c>null</c> (the component logs why).</summary>
    int? AddVehicleModel(CustomVehicleModel model);

    /// <summary>
    /// Registers a custom weapon model, optionally with a custom weapon type. Returns its slot, or <c>null</c>.
    /// </summary>
    int? AddWeaponModel(CustomWeaponModel model);

    /// <summary>Adds a CD image (IMG archive) players download. Returns its file id, or <c>null</c>.</summary>
    int? AddCdImage(string path);

    /// <summary>Adds an IDE file players download and load. Returns its file id, or <c>null</c>.</summary>
    int? AddIde(string path);

    /// <summary>Adds a text IPL file, moved by <paramref name="offset"/>. Returns its file id, or <c>null</c>.</summary>
    int? AddIpl(string path, Vector3 offset = default);

    /// <summary>Adds a data file players download. Returns its file id, or <c>null</c>.</summary>
    int? AddDataFile(string path, DataFileType type);

    /// <summary>The file id of a content file that was added, or <c>null</c>.</summary>
    int? GetContentFileId(ContentFileKind kind, string path);

    /// <summary>Removes a content file that was added.</summary>
    bool RemoveContentFile(ContentFileKind kind, int fileId);

    /// <summary>
    /// The model id the player's client gave a custom model, or <c>null</c> until it reported it, and when it
    /// couldn't load the model. Clients may give the same model different ids.
    /// </summary>
    int? GetPlayerNetModelId(Player player, string modelName);

    /// <summary>
    /// True when the model id is valid for the player's client. With <paramref name="player"/> <c>null</c>, only
    /// fixed ids are checked.
    /// </summary>
    bool IsModelIdValidForPlayer(ModelType modelType, Player? player, int modelId);

    /// <summary>
    /// Sends players who join from now on to a web server or CDN for their downloads, or back to the built-in file
    /// server with <c>null</c>. The address starts with http:// or https://, and is at most 127 characters.
    /// </summary>
    bool SetDownloadRedirect(string? baseUrl);
}
