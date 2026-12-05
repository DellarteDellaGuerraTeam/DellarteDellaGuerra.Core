#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Stirrups
{
    public class DadgStirrupTracker : ScriptComponentBehavior
    {
        internal static readonly List<DadgStirrupTracker> Humans = new List<DadgStirrupTracker>();
        private static int _logged;

        internal GameEntity Ent;
        internal MBAgentVisuals Visuals;   // null for portraits made of plain entities
        internal int Role;                 // 0 = unknown, 1 = horse, 2 = character
        private UIntPtr _skelPtr;
        internal sbyte FootL = -1, ToeL = -1, FootR = -1, ToeR = -1, Sit = -1;
        internal UIntPtr ScenePtr;
        private OutsideRig _rig;
        internal bool Dead;
        private bool _tickLogged;

        public override TickRequirement GetTickRequirement() { return TickRequirement.Tick; }

        /// <summary>Adds (or finds) the tracker on an entity.</summary>
        public static void Track(GameEntity e, MBAgentVisuals vis)
        {
            if (e == null || !StirrupConfig.Current.Enabled || !StirrupConfig.Current.OutsideMissions) return;
            if (Mission.Current != null) return; // in missions, StirrupsLogic takes care of it
            try
            {
                DadgStirrupTracker t = e.GetFirstScriptOfType<DadgStirrupTracker>();
                if (t == null)
                {
                    e.CreateAndAddScriptComponent(nameof(DadgStirrupTracker), true);
                    t = e.GetFirstScriptOfType<DadgStirrupTracker>();
                    if (t == null) { StirrupLog.Write("OUTSIDE: tracker not created on " + e.Name); return; }
                }
                t.Ent = e;
                if (vis != null) t.Visuals = vis;
                t.Dead = false;
                t._skelPtr = UIntPtr.Zero; // classified again on the next pass
                t.Classify();
                t.SetScriptComponentToTick(TickRequirement.Tick);
            }
            catch (Exception ex) { StirrupLog.Write("OUTSIDE: Track error " + ex.Message); }
        }

        private void Classify()
        {
            Skeleton s = Ent == null ? null : Ent.Skeleton;
            UIntPtr p = s == null ? UIntPtr.Zero : s.Pointer;
            if (p == _skelPtr && Role != 0) return;
            _skelPtr = p;
            int oldRole = Role;
            Role = 0; FootL = ToeL = FootR = ToeR = Sit = -1;
            if (s != null)
            {
                int n = s.GetBoneCount();
                bool horse = false;
                for (int b = 0; b < n; b++)
                {
                    string name = (s.GetBoneName((sbyte)b) ?? "").ToLowerInvariant();
                    if (name == "horse_head") horse = true;
                    if (name == "horsespine2") Sit = (sbyte)b;
                }
                if (horse) { Role = 1; if (Sit < 0) Sit = 2; }
                else
                {
                    if (Visuals != null)
                    {
                        try
                        {
                            FootL = Visuals.GetRealBoneIndex(HumanBone.FootL); ToeL = Visuals.GetRealBoneIndex(HumanBone.ToeL);
                            FootR = Visuals.GetRealBoneIndex(HumanBone.FootR); ToeR = Visuals.GetRealBoneIndex(HumanBone.ToeR);
                        }
                        catch { FootL = ToeL = FootR = ToeR = -1; }
                    }
                    if (FootL < 0 || ToeL < 0 || FootR < 0 || ToeR < 0) FindFeetByName(s, n);
                    if (FootL >= 0 && ToeL >= 0 && FootR >= 0 && ToeR >= 0) Role = 2;
                }
                if (_logged < 6)
                {
                    _logged++;
                    StirrupLog.Write("OUTSIDE: " + (Ent.Name ?? "?") + " skeleton=" + s.GetName() + " role=" + (Role == 1 ? "horse" : Role == 2 ? "character" : "other")
                        + (Role == 2 ? " feet=" + s.GetBoneName(FootL) + "/" + s.GetBoneName(ToeL) + "," + s.GetBoneName(FootR) + "/" + s.GetBoneName(ToeR) : "")
                        + " visuals=" + (Visuals != null));
                }
            }
            TaleWorlds.Engine.Scene sc = Ent == null ? null : Ent.Scene;
            ScenePtr = sc == null ? UIntPtr.Zero : sc.Pointer;
            if (Role == 2) { if (!Humans.Contains(this)) Humans.Add(this); }
            else Humans.Remove(this);
            if (Role != 1 && _rig != null) { _rig.Destroy(); _rig = null; }
            if (oldRole != Role) _tickLogged = false;
        }

        private void FindFeetByName(Skeleton s, int n)
        {
            for (int b = 0; b < n; b++)
            {
                string name = (s.GetBoneName((sbyte)b) ?? "").ToLowerInvariant();
                bool left = name.EndsWith(".l") || name.EndsWith("_l") || name.EndsWith("left") || name.EndsWith("l");
                bool right = name.EndsWith(".r") || name.EndsWith("_r") || name.EndsWith("right") || name.EndsWith("r");
                if (name.Contains("foot")) { if (name.EndsWith(".l") || name.EndsWith("_l") || name.EndsWith("left")) FootL = (sbyte)b; else if (name.EndsWith(".r") || name.EndsWith("_r") || name.EndsWith("right")) FootR = (sbyte)b; }
                else if (name.Contains("toe")) { if (name.EndsWith(".l") || name.EndsWith("_l") || name.EndsWith("left")) ToeL = (sbyte)b; else if (name.EndsWith(".r") || name.EndsWith("_r") || name.EndsWith("right")) ToeR = (sbyte)b; }
            }
        }

        protected override void OnTick(float dt)
        {
            if (Dead || Ent == null) return;
            try
            {
                Classify();
                if (!_tickLogged && StirrupConfig.Current.Debug)
                {
                    _tickLogged = true;
                    StirrupLog.Write("OUTSIDE: update running on " + (Ent.Name ?? "?") + " (role " + Role + ")");
                }
                if (Role != 1) return;
                if (_rig == null) _rig = new OutsideRig(Ent);
                _rig.Update(this, dt);
            }
            catch (Exception ex)
            {
                StirrupLog.Write("OUTSIDE: error " + ex.Message);
                if (_rig != null) { _rig.Destroy(); _rig = null; }
                Dead = true; // no retry on this model
            }
        }

        protected override void OnRemoved(int removeReason)
        {
            Dead = true;
            Humans.Remove(this);
            if (_rig != null) { _rig.Destroy(); _rig = null; }
            base.OnRemoved(removeReason);
        }
    }

    /// <summary>The two stirrups of a horse outside missions (same shapes and settings as in missions).</summary>
    internal sealed class OutsideRig
    {
        private readonly TaleWorlds.Engine.Scene _scene;
        private readonly GameEntity[] _stir = new GameEntity[2], _stirFar = new GameEntity[2];
        private readonly GameEntity[][] _straps = new GameEntity[2][];
        private static MatrixFrame[] _segFrames = new MatrixFrame[0];
        private readonly float[] _w = new float[2];
        private readonly Vec3[] _lastTread = new Vec3[2], _lastFwd = new Vec3[2];
        private int _near = -1;
        private bool _visible = true, _alive = true;

        public OutsideRig(GameEntity horse)
        {
            _scene = horse.Scene;
            StirrupConfig c = StirrupConfig.Current;
            Material harness = OutsideMaterials.Harness();
            for (int i = 0; i < 2; i++)
            {
                _stir[i] = Make(StirrupMeshes.GetStirrup(c, null, true));
                _stirFar[i] = Make(StirrupMeshes.GetStirrup(c, null, false));
                int n = Math.Max(1, Math.Min(48, c.StrapSegments));
                _straps[i] = new GameEntity[n];
                for (int k = 0; k < n; k++) _straps[i][k] = Make(StirrupMeshes.GetStrap(c, harness, null));
            }
        }

        private GameEntity Make(Mesh m)
        {
            GameEntity e = GameEntity.CreateEmpty(_scene, false, false, false);
            e.AddMesh(m, true);
            e.SetVisibilityExcludeParents(true);
            return e;
        }

        public void Destroy()
        {
            if (!_alive) return;
            _alive = false;
            for (int i = 0; i < 2; i++)
            {
                Kill(_stir[i]); Kill(_stirFar[i]);
                if (_straps[i] != null) foreach (GameEntity e in _straps[i]) Kill(e);
            }
        }

        private static void Kill(GameEntity e) { if (e == null) return; try { e.Remove(0); } catch { } }

        private void SetVisible(bool v, int near, int nFar)
        {
            if (v == _visible && near == _near) return;
            _visible = v; _near = near;
            for (int i = 0; i < 2; i++)
            {
                _stir[i].SetVisibilityExcludeParents(v && near == 1);
                _stirFar[i].SetVisibilityExcludeParents(v && near == 0);
                for (int q = 0; q < _straps[i].Length; q++) _straps[i][q].SetVisibilityExcludeParents(v && (near == 1 || q < nFar));
            }
        }

        public void Update(DadgStirrupTracker horse, float dt)
        {
            if (!_alive) return;
            StirrupConfig c = StirrupConfig.Current;
            GameEntity he = horse.Ent;
            Skeleton hs = he.Skeleton;
            if (hs == null) return;
            MatrixFrame horseG = he.GetGlobalFrame();
            int nFar = Math.Max(1, Math.Min(c.StrapSegmentsFar, _straps[0].Length));
            bool vis = he.IsVisibleIncludeParents();
            int near = (_scene.LastFinalRenderCameraPosition - horseG.origin).LengthSquared < c.LodDistance * c.LodDistance ? 1 : 0;
            SetVisible(vis, near, nFar);
            if (!vis) return;

            // Model scale (campaign map figures can be scaled down): sizes in metres follow it.
            float scale = horseG.rotation.s.Length;
            float k = (scale > 0.85f && scale < 1.35f) ? 1f : scale;

            Mat3 horseRot = horseG.rotation.GetUnitRotation(1f);
            MatrixFrame sitE = hs.GetBoneEntitialFrame(horse.Sit);
            Vec3 fwdFlat = horseRot.f; fwdFlat.z = 0f;
            if (fwdFlat.LengthSquared < 1e-4f) fwdFlat = new Vec3(0, 1, 0);
            fwdFlat.Normalize();
            Vec3 sideFlat = Vec3.CrossProduct(fwdFlat, new Vec3(0, 0, 1));

            // Rider: a character of the same scene whose two feet are on either side of the saddle.
            DadgStirrupTracker rider = null;
            Vec3[] feet = new Vec3[4];
            float best = float.MaxValue;
            foreach (DadgStirrupTracker h in DadgStirrupTracker.Humans)
            {
                if (h.Dead || h.Role != 2 || h.ScenePtr != horse.ScenePtr || h.Ent == null) continue;
                Skeleton rs = h.Ent.Skeleton;
                if (rs == null) continue;
                MatrixFrame rg = h.Ent.GetGlobalFrame();
                Vec3 fl = rs.GetBoneEntitialFrame(h.FootL).origin, fr = rs.GetBoneEntitialFrame(h.FootR).origin;
                Vec3 flW = rg.TransformToParent(in fl), frW = rg.TransformToParent(in fr);
                Vec3 lL = horseG.TransformToLocalNonOrthogonal(in flW), lR = horseG.TransformToLocalNonOrthogonal(in frW);
                // feet on each side of the horse, close to the saddle, a little below it
                bool ok = lL.x < -0.12f && lR.x > 0.12f && Math.Abs(lL.x) < 0.9f && Math.Abs(lR.x) < 0.9f
                    && Math.Abs(lL.y - sitE.origin.y) < 0.9f && Math.Abs(lR.y - sitE.origin.y) < 0.9f
                    && lL.z < sitE.origin.z + 0.3f && lR.z < sitE.origin.z + 0.3f && lL.z > sitE.origin.z - 1.2f && lR.z > sitE.origin.z - 1.2f;
                if (!ok) continue;
                float d = (lL.y - sitE.origin.y) * (lL.y - sitE.origin.y) + (lR.y - sitE.origin.y) * (lR.y - sitE.origin.y);
                if (d < best)
                {
                    best = d; rider = h;
                    Vec3 tl = rs.GetBoneEntitialFrame(h.ToeL).origin, tr = rs.GetBoneEntitialFrame(h.ToeR).origin;
                    feet[0] = flW; feet[1] = rg.TransformToParent(in tl); feet[2] = frW; feet[3] = rg.TransformToParent(in tr);
                }
            }

            float blendStep = c.BlendTime > 0.01f ? Math.Max(dt, 0.016f) / c.BlendTime : 1f;
            for (int i = 0; i < 2; i++)
            {
                int sign = i == 0 ? -1 : 1;
                Vec3 anchorE = sitE.origin + new Vec3(sign * c.AnchorSide, c.AnchorForward, c.AnchorUp);
                Vec3 anchorW = horseG.TransformToParent(in anchorE);
                float hang = (c.StrapLength + c.StirrupHeight) * k;
                Vec3 hangTread = anchorW + new Vec3(0, 0, -1) * hang;

                Vec3 footTread = hangTread, footFwd = fwdFlat;
                bool footOk = false;
                if (rider != null)
                {
                    Vec3 fW = feet[i * 2], tW = feet[i * 2 + 1];
                    Vec3 ball = Vec3.Lerp(fW, tW, c.FootBall);
                    Vec3 upToAnchor = anchorW - ball; upToAnchor.Normalize();
                    footTread = ball - upToAnchor * (c.Sole * k) + sideFlat * (-sign * c.FootInward * k);
                    footFwd = tW - fW;
                    if (footFwd.LengthSquared > 1e-8f) { footFwd.Normalize(); footOk = true; }
                }
                float target = footOk ? 1f : 0f;
                if (_w[i] < 0f || (_w[i] == 0f && _lastFwd[i].LengthSquared == 0f && footOk)) _w[i] = 1f; // first display: straight in place
                if (_w[i] < target) _w[i] = Math.Min(target, _w[i] + blendStep);
                else if (_w[i] > target) _w[i] = Math.Max(target, _w[i] - blendStep);
                if (_w[i] > 0f && !footOk) { footTread = _lastTread[i]; footFwd = _lastFwd[i]; }
                if (footOk) { _lastTread[i] = footTread; _lastFwd[i] = footFwd; }

                float w = _w[i]; w = w * w * (3f - 2f * w);
                Vec3 tread = Vec3.Lerp(hangTread, footTread, w);
                Vec3 fwd = Vec3.Lerp(fwdFlat, footFwd, w);
                if (c.BodyCollision && (w > 0f || !c.HangStraight)) tread = Vec3.Lerp(tread, PushOut(c, tread, ref horseG, sitE.origin, sign, (c.BodyMargin + c.EmptyMargin * (1f - w)) / Math.Max(scale, 0.01f) * k), c.HangStraight ? w : 1f);
                if (c.BodyCollision && !c.HangStraight && w < 1f) tread = Vec3.Lerp(HangOut(c, tread, ref horseG, sign, (c.BodyMargin + c.EmptyMargin + c.HangOutward) / Math.Max(scale, 0.01f) * k), tread, w);

                Vec3 toAnchor = anchorW - tread; toAnchor.Normalize();
                Vec3 upBase = (c.BodyCollision && !c.HangStraight) ? Vec3.Lerp(new Vec3(0, 0, 1), toAnchor, w) : toAnchor;
                upBase.Normalize();
                Vec3 up = Vec3.Lerp(upBase, new Vec3(0, 0, 1), w * (1f - MathF.Clamp(c.StirrupTilt, 0f, 1f)));
                up.Normalize();
                Vec3 f2 = fwd - up * Vec3.DotProduct(fwd, up);
                if (f2.LengthSquared < 1e-6f) f2 = fwdFlat - up * Vec3.DotProduct(fwdFlat, up);
                f2.Normalize();
                Vec3 sAx = Vec3.CrossProduct(f2, up); sAx.Normalize();

                MatrixFrame stirW = new MatrixFrame(new Mat3(sAx * k, f2 * k, up * k), tread);
                (_near == 1 ? _stir[i] : _stirFar[i]).SetGlobalFrame(in stirW, false);

                Vec3 eyeW = tread + up * (c.StirrupHeight * k);
                float chord = (anchorW - eyeW).Length;
                Vec3 ctrlW = eyeW + up * (chord * MathF.Clamp(c.StrapCurve, 0f, 1.5f));
                if (c.HangStraight) ctrlW = Vec3.Lerp((eyeW + anchorW) * 0.5f, ctrlW, w); // hanging: straight strap
                else if (c.BodyCollision) ctrlW = Vec3.Lerp(eyeW + up * (chord * c.HangCurve), ctrlW, w);
                int n = _near == 1 ? _straps[i].Length : nFar;
                {
                    int sg2 = sign; MatrixFrame hg2 = horseG; Vec3 sitO2 = sitE.origin; float mg2 = (c.BodyMargin * 0.5f + c.EmptyMargin * (1f - w)) / Math.Max(scale, 0.01f) * k;
                    Func<Vec3, Vec3> push2 = c.BodyCollision ? (Func<Vec3, Vec3>)(p => c.HangStraight ? Vec3.Lerp(p, PushOut(c, p, ref hg2, sitO2, sg2, mg2), w) : PushOut(c, p, ref hg2, sitO2, sg2, mg2)) : null;
                    if (_segFrames.Length < n) _segFrames = new MatrixFrame[n];
                    StirrupMeshes.StrapFrames(c, eyeW, ctrlW, anchorW, f2, fwdFlat, sign, push2, n, k, _segFrames, c.HangTrim * k * (1f - w));
                    for (int q = 0; q < n; q++) { MatrixFrame segW = _segFrames[q]; _straps[i][q].SetGlobalFrame(in segW, false); }
                }
            }
        }

        /// <summary>Same belly protection as in missions (ellipse in the horse frame).</summary>
        private static Vec3 HangOut(StirrupConfig c, Vec3 pW, ref MatrixFrame horseG, int sign, float margin)
        {
            Vec3 p = horseG.TransformToLocalNonOrthogonal(in pW);
            float want = c.BodyHalfWidth + margin;
            if (p.x * sign >= want) return pW;
            p.x = sign * want;
            return horseG.TransformToParent(in p);
        }

        private static Vec3 PushOut(StirrupConfig c, Vec3 pW, ref MatrixFrame horseG, Vec3 sitE, int sign, float margin)
        {
            Vec3 p = horseG.TransformToLocalNonOrthogonal(in pW);
            float a = c.BodyHalfWidth + margin, b = c.BodyHalfHeight + margin;
            float cz = sitE.z - c.BodyCenterDown;
            float dy = p.y - sitE.y;
            if (dy > c.BodyFront || dy < -c.BodyBack) return pW;
            float x = p.x, z = p.z - cz;
            if (x * sign < 0f) x = 0.001f * sign;
            float v = (x / a) * (x / a) + (z / b) * (z / b);
            if (v >= 1f) return pW;
            float kk = 1f / (float)Math.Sqrt(Math.Max(v, 1e-6f));
            if (Math.Abs(x) < 0.01f) { x = sign * a * (float)Math.Sqrt(Math.Max(0f, 1f - (z / b) * (z / b))); kk = 1f; }
            p.x = x * kk; p.z = cz + z * kk;
            return horseG.TransformToParent(in p);
        }
    }

    internal static class OutsideMaterials
    {
        private static Material _harness;
        private static bool _tried;
        /// <summary>Base material of the strap outside missions (copied, then given the strap leather texture).</summary>
        public static Material Harness()
        {
            if (_tried) return _harness;
            _tried = true;
            try { _harness = Material.GetFromResource(StirrupConfig.Current.OutsideBaseMaterial); } catch { _harness = null; }
            StirrupLog.Write("OUTSIDE: base material " + StirrupConfig.Current.OutsideBaseMaterial + " -> " + (_harness != null ? "ok" : "not found"));
            return _harness;
        }
    }
}
