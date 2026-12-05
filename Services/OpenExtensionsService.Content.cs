using System.Numerics;
using OpenRP.OpenMp.OpenExtensions.Interop;
using SampSharp.Entities.SAMP;

namespace OpenRP.OpenMp.OpenExtensions;

public sealed partial class OpenExtensionsService
{
    // IsModelIdValidForPlayer's "no player: check fixed ids only".
    private const int NoPlayerId = -1;

    /// <inheritdoc />
    public int? AddAnimatedClumpModel(int modelId, string modelName, string txdName, string animationBlock,
        float drawDistance, ModelInfoFlags flags = ModelInfoFlags.None)
    {
        ArgumentNullException.ThrowIfNull(modelName);
        ArgumentNullException.ThrowIfNull(txdName);
        ArgumentNullException.ThrowIfNull(animationBlock);
        return NullIfNegative(OpenExtInterop.OpenExt_AddAnimatedClumpModel(modelId, modelName, txdName, animationBlock,
            drawDistance, (int)flags));
    }

    /// <inheritdoc />
    public int? AddAtomicModel(int modelId, string modelName, string txdName, float drawDistance,
        ModelInfoFlags flags = ModelInfoFlags.None)
    {
        ArgumentNullException.ThrowIfNull(modelName);
        ArgumentNullException.ThrowIfNull(txdName);
        return NullIfNegative(OpenExtInterop.OpenExt_AddAtomicModel(modelId, modelName, txdName, drawDistance, (int)flags));
    }

    /// <inheritdoc />
    public int? AddTimeModel(int modelId, string modelName, string txdName, float drawDistance, int hourOn, int hourOff,
        ModelInfoFlags flags = ModelInfoFlags.None)
    {
        ArgumentNullException.ThrowIfNull(modelName);
        ArgumentNullException.ThrowIfNull(txdName);
        return NullIfNegative(OpenExtInterop.OpenExt_AddTimeModel(modelId, modelName, txdName, drawDistance, (int)flags,
            hourOn, hourOff));
    }

    /// <inheritdoc />
    public int? AddPedModel(CustomPedModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        return NullIfNegative(OpenExtInterop.OpenExt_AddPedModel(model.ModelId, model.ModelName, model.TxdName, model.StatName,
            model.PedType, model.AnimationGroup, model.AnimationFile, model.CarsCanDrive, model.PedFlags, model.Radio1,
            model.Radio2, model.AudioType, model.Voice1, model.Voice2));
    }

    /// <inheritdoc />
    public int? AddVehicleModel(CustomVehicleModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        return NullIfNegative(OpenExtInterop.OpenExt_AddVehicleModel(model.ModelId, model.ModelName, model.TxdName,
            ThrowIfUndefined(model.Kind), model.HandlingName, model.GameName, model.AnimationBlock, model.VehicleClass,
            model.Frequency, model.Flags, model.ComponentRules, model.WheelModelId, model.WheelScaleFront,
            model.WheelScaleRear, model.WheelUpgradeClass, model.HandlingLine, model.ExtraHandlingLine));
    }

    /// <inheritdoc />
    public int? AddWeaponModel(CustomWeaponModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        return NullIfNegative(OpenExtInterop.OpenExt_AddWeaponModel(model.ModelId, model.ModelName, model.TxdName,
            model.AnimationBlock, model.DrawDistance, model.WeaponType, model.ParentWeapon, model.WeaponDatLine));
    }

    /// <inheritdoc />
    public int? AddCdImage(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return NullIfNegative(OpenExtInterop.OpenExt_AddCdImage(path));
    }

    /// <inheritdoc />
    public int? AddIde(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return NullIfNegative(OpenExtInterop.OpenExt_AddIde(path));
    }

    /// <inheritdoc />
    public int? AddIpl(string path, Vector3 offset = default)
    {
        ArgumentNullException.ThrowIfNull(path);
        return NullIfNegative(OpenExtInterop.OpenExt_AddIpl(path, offset.X, offset.Y, offset.Z));
    }

    /// <inheritdoc />
    public int? AddDataFile(string path, DataFileType type)
    {
        ArgumentNullException.ThrowIfNull(path);
        return NullIfNegative(OpenExtInterop.OpenExt_AddDataFile(path, ThrowIfUndefined(type)));
    }

    /// <inheritdoc />
    public int? GetContentFileId(ContentFileKind kind, string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return NullIfNegative(OpenExtInterop.OpenExt_GetContentFileId(ThrowIfUndefined(kind), path));
    }

    /// <inheritdoc />
    public bool RemoveContentFile(ContentFileKind kind, int fileId) =>
        OpenExtInterop.OpenExt_RemoveContentFile(ThrowIfUndefined(kind), fileId) != 0;

    /// <inheritdoc />
    public int? GetPlayerNetModelId(Player player, string modelName)
    {
        ArgumentNullException.ThrowIfNull(modelName);
        return NullIfNegative(OpenExtInterop.OpenExt_GetPlayerNetModelId(GetPlayerId(player), modelName));
    }

    /// <inheritdoc />
    public bool IsModelIdValidForPlayer(ModelType modelType, Player? player, int modelId)
    {
        int playerId = player is null ? NoPlayerId : GetPlayerId(player);
        return OpenExtInterop.OpenExt_IsModelIdValidForPlayer(ThrowIfUndefined(modelType), playerId, modelId) != 0;
    }

    /// <inheritdoc />
    public bool SetDownloadRedirect(string? baseUrl) =>
        OpenExtInterop.OpenExt_RedirectDownloadsTo(baseUrl ?? string.Empty) != 0;
}
