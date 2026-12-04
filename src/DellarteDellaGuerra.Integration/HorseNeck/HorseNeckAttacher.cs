#nullable disable
using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>Adds (or refreshes) the neck script on an entity that carries a horse skeleton.</summary>
    internal static class HorseNeckAttacher
    {
        private static readonly string[] BoneNames = { "horseneck1", "horseneck2", "horse_head" };

        public static DadgHorseNeckScript TryAttach(GameEntity entity, Skeleton skel, HorseNeckConfig cfg, out string error)
        {
            error = null;
            if (entity == null || skel == null || cfg == null || !cfg.Enabled) return null;

            // Find the bones by name: mounts without them (camels...) are ignored.
            var idx = new sbyte[] { -1, -1, -1 };
            int count = skel.GetBoneCount();
            for (int b = 0; b < count; b++)
            {
                string n = skel.GetBoneName((sbyte)b);
                for (int k = 0; k < 3; k++)
                    if (string.Equals(n, BoneNames[k], StringComparison.OrdinalIgnoreCase)) idx[k] = (sbyte)b;
            }
            if (idx[0] < 0 || idx[1] < 0 || idx[2] < 0) return null;

            // Reuse the script if the entity is refreshed several times
            DadgHorseNeckScript script = entity.GetFirstScriptOfType<DadgHorseNeckScript>();
            if (script == null)
            {
                entity.CreateAndAddScriptComponent(nameof(DadgHorseNeckScript), true);
                script = entity.GetFirstScriptOfType<DadgHorseNeckScript>();
            }
            if (script == null)
            {
                error = "script not created";
                return null;
            }

            const float d2r = (float)(Math.PI / 180.0);
            script.Active = false;
            script.Skel = skel;
            for (int k = 0; k < 3; k++)
            {
                script.Bones[k] = idx[k];
                script.Parents[k] = skel.GetParentBoneIndex(idx[k]);
            }
            script.AnglesRad[0] = cfg.NeckBase * d2r;
            script.AnglesRad[1] = cfg.NeckUpper * d2r;
            script.AnglesRad[2] = cfg.Head * d2r;
            script.Factor = 1f;
            script.ValidateSkeleton = false;
            try
            {
                // Note: returns zeros for the horse skeleton in v1.5.x, the check is then disabled.
                Vec3 a = skel.GetBoneEntitialRestFrame(idx[0]).origin;
                Vec3 b = skel.GetBoneEntitialRestFrame(idx[2]).origin;
                float len = (b - a).Length;
                script.RestNeckLength = (len > 0.2f && len < 5f) ? len : 0f;
            }
            catch
            {
                script.RestNeckLength = 0f;
            }
            script.Active = true;
            skel.EnableScriptDrivenPostIntegrateCallback();
            return script;
        }

        /// <summary>Outside missions (campaign map, menus, portraits).</summary>
        public static void TryAttach(GameEntity entity)
        {
            HorseNeckConfig cfg = HorseNeckConfig.ReloadIfChanged();
            if (entity == null || !cfg.OutsideMissions) return;
            DadgHorseNeckScript existing = entity.GetFirstScriptOfType<DadgHorseNeckScript>();
            DadgHorseNeckScript s = TryAttach(entity, entity.Skeleton, cfg, out string err);
            if (s != null) s.ValidateSkeleton = true;
            else if (existing != null) existing.Active = false; // the entity no longer carries a horse
            if (err != null) HorseNeckLog.Write("ATTACH " + entity.Name + " error=" + err);
        }
    }
}
