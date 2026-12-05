#nullable disable
using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Attached to a horse's visual entity. The engine calls it after the animated pose has been
    /// evaluated and before rendering, so the neck correction works with every horse animation.
    /// The bones are rotated around the horse's side axis: raised neck base, arched neck, head
    /// brought towards the vertical. Same API as NavalDLC SailVisual.
    /// Outside missions only: on a mission agent's skeleton, a script-driven post-integrate callback makes the
    /// agent impossible to hit, so battles use <see cref="HorseNeckMirror"/> instead.
    /// </summary>
    public class DadgHorseNeckScript : ScriptComponentBehavior
    {
        internal Skeleton Skel;
        internal readonly sbyte[] Bones = new sbyte[3];
        internal readonly sbyte[] Parents = new sbyte[3];
        internal readonly float[] AnglesRad = new float[3];
        internal volatile bool Active;

        // Outside missions the game recycles portrait entities: an entity that carried a horse can
        // later carry a character. When set, the skeleton is checked before each correction.
        internal bool ValidateSkeleton;

        // Distance horseneck1 -> horse_head at rest, used as a safety check (0 = disabled).
        internal float RestNeckLength;

        // Written by the mission logic (speed attenuation), read by the callback.
        internal float Factor = 1f;

        // Called by the engine, possibly outside the main thread: only read fields here.
        // Do not call Skeleton.GetBoneEntitialFrameWithIndex in this callback: it crashes the game.
        protected override bool SkeletonPostIntegrateCallback(AnimResult animResult)
        {
            if (!Active || Skel == null) return false;
            if (ValidateSkeleton)
            {
                Skeleton current = GameEntity.Skeleton;
                if (current == null || current.Pointer != Skel.Pointer) return false;
            }

            float f = Factor;
            if (f <= 0.001f) return false;

            try
            {
                // Original poses, in entity space
                var parentT = new Transformation[3];
                var boneT = new Transformation[3];
                for (int i = 0; i < 3; i++)
                {
                    parentT[i] = animResult.GetEntitialOutTransform(Parents[i], Skel);
                    boneT[i] = animResult.GetEntitialOutTransform(Bones[i], Skel);
                }

                // Safety check: if the pose does not look like a horse neck, leave it alone.
                if (RestNeckLength > 0f)
                {
                    float d = (boneT[2].Origin - boneT[0].Origin).Length;
                    if (d < RestNeckLength * 0.5f || d > RestNeckLength * 2f) return false;
                }

                bool changed = false;
                for (int i = 0; i < 3; i++)
                {
                    float a = AnglesRad[i] * f;
                    if (a == 0f) continue;
                    // Rotation around the horse's side axis, pivoting on the bone joint
                    Mat3 rx = Mat3.Identity;
                    rx.RotateAboutSide(a);
                    Transformation rotated = boneT[i];
                    rotated.Rotation = rx.TransformToParent(in boneT[i].Rotation);
                    // SetOutQuat expects a rotation local to the (original) parent:
                    // the angles add up along the neck chain.
                    Transformation local = parentT[i].TransformToLocal(rotated);
                    animResult.SetOutQuat(Bones[i], local.Rotation, Skel);
                    changed = true;
                }
                return changed;
            }
            catch
            {
                Active = false;
                return false;
            }
        }
    }
}
