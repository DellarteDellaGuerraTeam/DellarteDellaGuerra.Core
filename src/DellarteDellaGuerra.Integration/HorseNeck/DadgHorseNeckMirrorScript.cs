#nullable disable
using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Visual double of a horse in battle. The horse's own skeleton is left untouched: it is the one the engine
    /// uses for hits, and driving it from a script makes the horse impossible to hit. The horse's meshes are moved
    /// to this second skeleton, which copies the pose of the real one every frame and arches the neck.
    /// </summary>
    public class DadgHorseNeckMirrorScript : ScriptComponentBehavior
    {
        internal Skeleton Skel;
        internal sbyte[] Parents;
        // Bone frames of the real skeleton, in entity space, written on the main thread (double buffer).
        internal MatrixFrame[][] Frames;
        internal volatile int Ready = -1;

        // Neck correction, as in DadgHorseNeckScript.
        internal readonly sbyte[] NeckBones = { -1, -1, -1 };
        internal readonly float[] AnglesRad = new float[3];
        internal float Factor = 1f;
        internal volatile bool Active;

        // Called by the engine, possibly outside the main thread: only read fields here.
        protected override bool SkeletonPostIntegrateCallback(AnimResult animResult)
        {
            int r = Ready;
            if (!Active || Skel == null || r < 0) return false;
            try
            {
                MatrixFrame[] frames = Frames[r];
                float f = Factor;
                for (int b = 0; b < frames.Length; b++)
                {
                    Transformation wanted = Transformation.CreateFromMatrixFrame(frames[b]);
                    int k = Array.IndexOf(NeckBones, (sbyte)b);
                    if (k >= 0 && f > 0.001f && AnglesRad[k] != 0f)
                    {
                        Mat3 rx = Mat3.Identity;
                        rx.RotateAboutSide(AnglesRad[k] * f);
                        wanted.Rotation = rx.TransformToParent(in wanted.Rotation);
                    }
                    sbyte p = Parents[b];
                    // Relative to the parent's original pose: the neck angles add up along the chain.
                    Transformation local = p < 0
                        ? wanted
                        : Transformation.CreateFromMatrixFrame(frames[p]).TransformToLocal(wanted);
                    animResult.SetOutQuat((sbyte)b, local.Rotation, Skel);
                    animResult.SetOutBoneDisplacement((sbyte)b, local.Origin, Skel);
                }
                return true;
            }
            catch
            {
                Active = false;
                return false;
            }
        }
    }
}
