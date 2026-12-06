using System;
using System.Reflection;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace DellarteDellaGuerra.Integration.Heraldry;

/// <summary>
/// Vanilla MissionScreen and AgentVisuals request a banner texture for each banner_replacement_mesh, then release
/// their reference to the mesh straight away. When the banner is not cached yet, the texture arrives frames later
/// and ApplyBannerTextureToMesh can run on a freed mesh (NullReferenceException on GetMaterial()). Vanilla has no
/// tableau armour so it never hits this; DADG's livery jacks and tabards do.
/// This holds an extra reference to the mesh until the banner callback has run, and logs late or skipped banners.
///
/// EXPERIMENTAL: this rests on an unproven assumption, that vanilla's early ManualInvalidate is what leaves the mesh
/// without a material by the time the banner is ready. If the assumption holds, this fixes the root cause rather
/// than patching over the symptom: a plain null-material guard on ApplyBannerTextureToMesh would only hide the crash.
/// If it does not hold, the "Suppressed banner crash" warnings will keep appearing, and the cause lies elsewhere.
/// It relies on two compiler and engine internals that a game update may change: the lambda closure's
/// `currentMesh` field, and Mesh's internal pointer constructor.
/// </summary>
public class KeepBannerMeshAliveUntilTextureReadyPatch : IPatch
{
    private static readonly ConstructorInfo MeshWrapperConstructor =
        AccessTools.Constructor(typeof(Mesh), new[] { typeof(UIntPtr) });

    private static ILogger? _logger;

    public KeepBannerMeshAliveUntilTextureReadyPatch(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<KeepBannerMeshAliveUntilTextureReadyPatch>();
    }

    public MethodInfo? TargetMethod => AccessTools.DeclaredMethod(typeof(BannerVisual),
        nameof(BannerVisual.GetTableauTextureLarge),
        new[] { typeof(BannerDebugInfo).MakeByRefType(), typeof(Action<Texture>), typeof(bool) });

    public MethodInfo? PatchMethod =>
        AccessTools.Method(typeof(KeepBannerMeshAliveUntilTextureReadyPatch), nameof(Prefix));

    public PatchType PatchType => PatchType.Prefix;

    private static void Prefix(ref Action<Texture> setAction)
    {
        if (!TryGetArmourMesh(setAction, out Mesh mesh, out string source)) return;

        // Every managed wrapper owns one native reference, so this second wrapper keeps the mesh alive
        // after vanilla releases the first one.
        var extraReference = (Mesh)MeshWrapperConstructor.Invoke(new object[] { mesh.Pointer });
        string materialAtRequest = mesh.GetMaterial()?.Name ?? "<none>";
        int requestFrame = Utilities.EngineFrameNo;
        Action<Texture> applyTexture = setAction;

        setAction = texture =>
        {
            try
            {
                int framesWaited = Utilities.EngineFrameNo - requestFrame;
                string details = $"source {source}, mesh '{mesh.Name}', material when requested '{materialAtRequest}', " +
                                 $"waited {framesWaited} frames";
                if (mesh.GetMaterial() == null)
                {
                    _logger?.Warn($"Suppressed banner crash: the banner mesh has no material when its banner is ready. {details}");
                    return;
                }

                applyTexture(texture);
                if (framesWaited > 0)
                    _logger?.Info($"Kept banner mesh alive until its banner rendered (vanilla had released it). {details}");
            }
            finally
            {
                extraReference.ManualInvalidate();
            }
        };
    }

    // The callbacks of interest are the vanilla armour closures, which capture the mesh as `currentMesh`.
    private static bool TryGetArmourMesh(Action<Texture> setAction, out Mesh mesh, out string source)
    {
        object? closure = setAction?.Target;
        Type? owner = closure?.GetType().DeclaringType;
        mesh = null!;
        source = owner?.Name ?? "";
        if (owner != typeof(MissionScreen) && owner != typeof(AgentVisuals)) return false;

        mesh = (AccessTools.Field(closure!.GetType(), "currentMesh")?.GetValue(closure) as Mesh)!;
        return mesh != null;
    }
}
