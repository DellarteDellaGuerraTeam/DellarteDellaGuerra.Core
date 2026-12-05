#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using DellarteDellaGuerra.Infrastructure.Utils;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Stirrups
{
    public sealed class StirrupConfig
    {
        public bool Enabled = true;
        public bool Debug = false;
        public bool RequireHarness = true;
        public float AnchorSide = 0.18f, AnchorForward = 0.37f, AnchorUp = 0.26f;
        public float StrapLength = 0.62f, StrapWidth = 0.035f;
        public float StirrupHeight = 0.145f, StirrupWidth = 0.14f;
        public float StrapCurve = 0.02f;
        public float StrapOverlap = 0.002f, EmptyMargin = 0.04f, HangOutward = 0f, HangCurve = 0.6f, HangTrim = 0.16f; public bool HangStraight = false;
        public float StrapTwist = 90f, StrapTwistStart = 0.25f, StrapTwistEnd = 0.9f;
        public int StrapSegments = 40, StrapSegmentsFar = 4;
        public float LodDistance = 15f, StrapTexPerSegment = 0.11f;
        public string StrapTexture = "stirrup_girth_flat4";
        public bool StrapFlatNormal = true, StrapSpecular = true;
        public string StrapBaseMaterial = "auto";
        public bool OutsideMissions = true;
        public string OutsideBaseMaterial = "horse_harness_imperial_a";
        public float[] ReinsUv = { 0f, 0f, 1f, 1f };
        public bool SteelTexture = true, SteelSpecular = true, StrapLeatherAuto = true, KeepRiderLength = true, DumpHarnessTextures = false;
        public Dictionary<string, float[]> LeatherZones = new Dictionary<string, float[]>();
        public bool BodyCollision = true;
        public float BodyHalfWidth = 0.27f, BodyHalfHeight = 0.32f, BodyCenterDown = 0.10f, BodyFront = 0.55f, BodyBack = 0.60f, BodyMargin = 0.015f;
        public float SteelTiling = 8f, StirrupThickness = 0.012f, TreadDepth = 0.045f, ArmDepth = 0.014f, FootInward = 0.012f;
        public int StirrupSmooth = 3;
        public float StirrupStraight = 0.5f, StirrupTilt = 0.15f;
        public Vec2 StirrupUv = new Vec2(0.5f, 0.5f), StrapUv = new Vec2(0.5f, 0.5f);
        public float FootBall = 0.8f, Sole = 0.033f;
        public float BlendTime = 0.35f;
        public float Swing = 1.0f, SwingDamping = 2.5f;
        public uint StirrupColor = 0xFFFFFFFF, StrapColor = 0xFF4A2E1A;
        public string StirrupMaterial = "empire_plate_armor", StrapMaterial = "leather";
        public string StirrupMesh = "", StrapMesh = "";
        public string AttachMode = "world"; // world | child | agent
        public float DebugScale = 1f;

        public static volatile StirrupConfig Current = new StirrupConfig();
        private static DateTime _lastWrite;

        /// <summary>stirrups.xml in ModuleData/CustomXml of the DADG modules (null if missing: built-in defaults).</summary>
        private static string ConfigPath() { return ResourceLocator.GetStirrupsXmlFilePath(); }

        /// <summary>Folder of the stirrup and strap textures (Textures/Stirrups in the DADG modules).</summary>
        public static string TexturesDir() { return ResourceLocator.GetStirrupsTexturesFolderPath(); }

        /// <summary>Re-reads the file if it changed. Returns true when new settings were loaded.</summary>
        public static bool ReloadIfChanged()
        {
            try
            {
                DateTime w = File.GetLastWriteTimeUtc(ConfigPath());
                if (w != _lastWrite) { _lastWrite = w; Load(); return true; }
            }
            catch { }
            return false;
        }

        public static StirrupConfig Load()
        {
            var c = new StirrupConfig();
            try
            {
                string path = ConfigPath();
                if (File.Exists(path))
                {
                    _lastWrite = File.GetLastWriteTimeUtc(path);
                    var doc = new XmlDocument();
                    doc.Load(path);
                    XmlElement e = doc.DocumentElement;
                    c.Enabled = B(e, "enabled", c.Enabled);
                    c.Debug = B(e, "debug", c.Debug);
                    c.RequireHarness = B(e, "require_harness", c.RequireHarness);
                    c.AnchorSide = F(e, "anchor_side", c.AnchorSide);
                    c.AnchorForward = F(e, "anchor_forward", c.AnchorForward);
                    c.AnchorUp = F(e, "anchor_up", c.AnchorUp);
                    c.StrapLength = F(e, "strap_length", c.StrapLength);
                    c.StrapWidth = F(e, "strap_width", c.StrapWidth);
                    c.StrapCurve = F(e, "strap_curve", c.StrapCurve);
                    c.StrapTwist = F(e, "strap_twist", c.StrapTwist);
                    c.StrapOverlap = F(e, "strap_overlap", c.StrapOverlap);
                    c.EmptyMargin = F(e, "empty_margin", c.EmptyMargin);
                    c.HangStraight = B(e, "hang_straight", c.HangStraight);
                    c.HangOutward = F(e, "hang_outward", c.HangOutward);
                    c.HangCurve = F(e, "hang_curve", c.HangCurve);
                    c.HangTrim = F(e, "hang_trim", c.HangTrim);
                    c.StrapTwistStart = F(e, "strap_twist_start", c.StrapTwistStart);
                    c.StrapTwistEnd = F(e, "strap_twist_end", c.StrapTwistEnd);
                    c.StrapSegments = (int)F(e, "strap_segments", c.StrapSegments);
                    c.StrapSegmentsFar = (int)F(e, "strap_segments_far", c.StrapSegmentsFar);
                    c.LodDistance = F(e, "lod_distance", c.LodDistance);
                    c.StrapTexPerSegment = F(e, "strap_tex_per_segment", c.StrapTexPerSegment);
                    c.StrapTexture = S(e, "strap_texture", c.StrapTexture);
                    c.StrapFlatNormal = B(e, "strap_flat_normal", c.StrapFlatNormal);
                    c.StrapSpecular = B(e, "strap_specular", c.StrapSpecular);
                    c.StrapBaseMaterial = S(e, "strap_base_material", c.StrapBaseMaterial);
                    c.OutsideMissions = B(e, "outside_missions", c.OutsideMissions);
                    c.OutsideBaseMaterial = S(e, "outside_base_material", c.OutsideBaseMaterial);
                    {
                        string[] rp = e.GetAttribute("reins_uv").Split(',');
                        float r0, r1, r2, r3;
                        if (rp.Length == 4 && float.TryParse(rp[0], NumberStyles.Float, CultureInfo.InvariantCulture, out r0) && float.TryParse(rp[1], NumberStyles.Float, CultureInfo.InvariantCulture, out r1)
                            && float.TryParse(rp[2], NumberStyles.Float, CultureInfo.InvariantCulture, out r2) && float.TryParse(rp[3], NumberStyles.Float, CultureInfo.InvariantCulture, out r3))
                            c.ReinsUv = new[] { r0, r1, r2, r3 };
                    }
                    c.SteelTexture = B(e, "steel_texture", c.SteelTexture);
                    c.StrapLeatherAuto = B(e, "strap_leather_auto", c.StrapLeatherAuto);
                    c.KeepRiderLength = B(e, "keep_rider_length", c.KeepRiderLength);
                    c.BodyCollision = B(e, "body_collision", c.BodyCollision);
                    c.BodyHalfWidth = F(e, "body_half_width", c.BodyHalfWidth);
                    c.BodyHalfHeight = F(e, "body_half_height", c.BodyHalfHeight);
                    c.BodyCenterDown = F(e, "body_center_down", c.BodyCenterDown);
                    c.BodyFront = F(e, "body_front", c.BodyFront);
                    c.BodyBack = F(e, "body_back", c.BodyBack);
                    c.BodyMargin = F(e, "body_margin", c.BodyMargin);
                    c.DumpHarnessTextures = B(e, "dump_harness_textures", c.DumpHarnessTextures);
                    foreach (XmlNode node in e.ChildNodes)
                    {
                        var le = node as XmlElement;
                        if (le == null || le.Name != "Leather") continue;
                        string[] p = le.GetAttribute("uv").Split(',');
                        float a, b2, c2, d;
                        if (p.Length == 4 && float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out a) && float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out b2)
                            && float.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out c2) && float.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                            c.LeatherZones[le.GetAttribute("material")] = new[] { a, b2, c2, d };
                    }
                    c.SteelSpecular = B(e, "steel_specular", c.SteelSpecular);
                    c.SteelTiling = F(e, "steel_tiling", c.SteelTiling);
                    c.StirrupThickness = F(e, "stirrup_thickness", c.StirrupThickness);
                    c.TreadDepth = F(e, "tread_depth", c.TreadDepth);
                    c.ArmDepth = F(e, "arm_depth", c.ArmDepth);
                    c.StirrupSmooth = (int)F(e, "stirrup_smooth", c.StirrupSmooth);
                    c.FootInward = F(e, "foot_inward", c.FootInward);
                    c.StirrupHeight = F(e, "stirrup_height", c.StirrupHeight);
                    c.StirrupWidth = F(e, "stirrup_width", c.StirrupWidth);
                    c.StirrupStraight = F(e, "stirrup_straight", c.StirrupStraight);
                    c.StirrupTilt = F(e, "stirrup_tilt", c.StirrupTilt);
                    c.FootBall = F(e, "foot_ball", c.FootBall);
                    c.Sole = F(e, "sole", c.Sole);
                    c.BlendTime = F(e, "blend_time", c.BlendTime);
                    c.Swing = F(e, "swing", c.Swing);
                    c.SwingDamping = F(e, "swing_damping", c.SwingDamping);
                    c.StirrupColor = H(e, "stirrup_color", c.StirrupColor);
                    c.StrapColor = H(e, "strap_color", c.StrapColor);
                    c.StirrupMaterial = S(e, "stirrup_material", c.StirrupMaterial);
                    c.StrapMaterial = S(e, "strap_material", c.StrapMaterial);
                    c.StirrupMesh = S(e, "stirrup_mesh", c.StirrupMesh);
                    c.StrapMesh = S(e, "strap_mesh", c.StrapMesh);
                    c.AttachMode = S(e, "attach_mode", c.AttachMode).ToLowerInvariant();
                    c.DebugScale = F(e, "debug_scale", c.DebugScale);
                    c.StirrupUv = UV(e, "stirrup_uv", c.StirrupUv);
                    c.StrapUv = UV(e, "strap_uv", c.StrapUv);
                }
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(new InformationMessage("[Stirrups] Settings error: " + ex.Message));
            }
            Current = c;
            return c;
        }

        private static float F(XmlElement e, string n, float d) { float r; return float.TryParse(e.GetAttribute(n), NumberStyles.Float, CultureInfo.InvariantCulture, out r) ? r : d; }
        private static Vec2 UV(XmlElement e, string n, Vec2 d)
        {
            string[] p = e.GetAttribute(n).Split(',');
            float a, b;
            if (p.Length == 2 && float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out a) && float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out b)) return new Vec2(a, b);
            return d;
        }
        private static bool B(XmlElement e, string n, bool d) { bool r; return bool.TryParse(e.GetAttribute(n), out r) ? r : d; }
        private static string S(XmlElement e, string n, string d) { return e.HasAttribute(n) ? e.GetAttribute(n).Trim() : d; }
        private static uint H(XmlElement e, string n, uint d) { uint r; return uint.TryParse(e.GetAttribute(n), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r) ? r : d; }
    }

    public static class StirrupLog
    {
        private static readonly object Lock = new object();
        private static string _path;
        private static int _lines;
        public static void Write(string msg)
        {
            if (!StirrupConfig.Current.Debug || _lines > 3000) return;
            try
            {
                lock (Lock)
                {
                    if (_path == null)
                    {
                        string dir = ResourceLocator.GetLogFolderPath();
                        if (dir == null) return;
                        _path = System.IO.Path.Combine(dir, "stirrups_debug_log.txt");
                        File.WriteAllText(_path, "Stirrups - debug log " + DateTime.Now + Environment.NewLine);
                    }
                    _lines++;
                    File.AppendAllText(_path, DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + Environment.NewLine);
                }
            }
            catch { }
        }
        public static string V(Vec3 v) { return v.x.ToString("0.00", CultureInfo.InvariantCulture) + "," + v.y.ToString("0.00", CultureInfo.InvariantCulture) + "," + v.z.ToString("0.00", CultureInfo.InvariantCulture); }
    }

    /// <summary>Builds the stirrup and strap meshes.</summary>
    public static class StirrupMeshes
    {
        private static Vec2 _uv = new Vec2(0.5f, 0.5f);
        // Stirrup frame: origin at the centre of the tread, u up (towards the strap),
        // f = foot direction (the foot goes through the stirrup from back to front), s = side.
        private static Mesh _stirrupHigh, _stirrupLow;
        private static Material _stirrupCacheMat;

        /// <summary>The stirrup mesh is built once (detailed and simple versions), then copied.</summary>
        public static Mesh GetStirrup(StirrupConfig c, Material auto, bool high)
        {
            if (_stirrupHigh == null || _stirrupCacheMat != auto)
            {
                _stirrupHigh = CreateStirrup(c, auto, true);
                _stirrupLow = CreateStirrup(c, auto, false);
                _stirrupCacheMat = auto;
                StirrupLog.Write("STIRRUP mesh: " + _stirrupHigh.GetFaceCount() + " triangles near, " + _stirrupLow.GetFaceCount() + " far");
            }
            return (high ? _stirrupHigh : _stirrupLow).CreateCopy();
        }

        public static Mesh CreateStirrup(StirrupConfig c, Material auto, bool high)
        {
            Material mat = GetMaterial(c.StirrupMaterial, auto);
            if (c.SteelTexture) mat = SteelMaterial(mat) ?? mat;
            Mesh m = Mesh.CreateMeshWithMaterial(mat);
            _uv = c.StirrupUv;
            UIntPtr h = m.LockEditDataWrite();
            float w = c.StirrupWidth * 0.5f, H = c.StirrupHeight, eye = 0.022f;
            uint col = c.SteelTexture ? 0xFFFFFFFF : c.StirrupColor;

            // 1) Stirrup outline, as a closed loop, in the (s, u) plane:
            //    tread -> right arm (Bezier) -> flat top -> left arm -> back to the tread.
            float ctrl = MathF.Clamp(c.StirrupStraight, 0f, 1f) * H;
            var path = new List<Vec3>();
            int seg = high ? 16 : 4;
            float edge = 0.015f; // extra points near the corners, for tight roundings
            path.Add(new Vec3(-w + edge, 0, 0)); path.Add(new Vec3(w - edge, 0, 0));
            for (int k = 0; k <= seg; k++) { float u = (float)k / seg, iu = 1f - u; path.Add(new Vec3(w, 0, 0) * (iu * iu) + new Vec3(w, 0, ctrl) * (2f * iu * u) + new Vec3(eye, 0, H) * (u * u)); }
            if (eye > edge * 0.6f) { path.Add(new Vec3(eye * 0.4f, 0, H)); path.Add(new Vec3(-eye * 0.4f, 0, H)); }
            for (int k = 0; k <= seg; k++) { float u = (float)k / seg, iu = 1f - u; path.Add(new Vec3(-eye, 0, H) * (iu * iu) + new Vec3(-w, 0, ctrl) * (2f * iu * u) + new Vec3(-w, 0, 0) * (u * u)); }
            // 2) Corner smoothing (Chaikin) on the closed loop
            for (int it = 0; it < (high ? Math.Max(0, c.StirrupSmooth) : 1); it++)
            {
                var np = new List<Vec3>(path.Count * 2);
                for (int k = 0; k < path.Count; k++)
                {
                    Vec3 a = path[k], b = path[(k + 1) % path.Count];
                    if ((b - a).LengthSquared < 1e-10f) continue;
                    np.Add(a * 0.75f + b * 0.25f); np.Add(a * 0.25f + b * 0.75f);
                }
                path = np;
            }
            // 3) Oval section swept along the outline: thin in the plane, wider (foot direction) at the tread.
            int ring = high ? 14 : 5, n = path.Count;
            float th = c.StirrupThickness * 0.5f;
            var idx = new int[n + 1, ring + 1];
            float dist = 0f;
            Vec3 F = new Vec3(0, 1, 0);
            for (int kk = 0; kk <= n; kk++)
            {
                int k = kk % n; // the last ring repeats the first one, with the texture coordinate going on (no seam)
                Vec3 P = path[k];
                Vec3 T = path[(k + 1) % n] - path[(k + n - 1) % n]; T.Normalize();
                Vec3 N = Vec3.CrossProduct(T, F); N.Normalize(); // perpendicular in the stirrup plane
                if (kk > 0) dist += (path[k] - path[kk - 1]).Length;
                float tz = MathF.Clamp(P.z / 0.03f, 0f, 1f); tz = tz * tz * (3f - 2f * tz);
                float d = c.TreadDepth * 0.5f + (c.ArmDepth * 0.5f - c.TreadDepth * 0.5f) * tz;
                float tIn = th * (1f - 0.35f * (1f - tz)); // slightly flatter tread
                for (int r = 0; r <= ring; r++)
                {
                    double a = 2 * Math.PI * r / ring;
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                    Vec3 pos = P + N * (ca * tIn) + F * (sa * d);
                    Vec3 nor = N * (ca / tIn) + F * (sa / d); nor.Normalize();
                    Vec2 uv = new Vec2(dist * c.SteelTiling, (float)r / ring);
                    idx[kk, r] = m.AddFaceCorner(pos, nor, uv, col, h);
                }
            }
            for (int k = 0; k < n; k++)
            {
                int k2 = k + 1;
                for (int r = 0; r < ring; r++)
                {
                    int r2 = r + 1;
                    m.AddFace(idx[k, r], idx[k2, r], idx[k2, r2], h);
                    m.AddFace(idx[k, r], idx[k2, r2], idx[k, r2], h);
                }
            }
            m.ComputeTangents();
            m.RecomputeBoundingBox();
            m.UnlockEditDataWrite(h);
            m.CullingMode = MBMeshCullingMode.None;
            m.Color = col;
            return m;
        }

        // ---------- steel texture (files of the Textures/Stirrups folder) ----------
        private static Material _steel;
        private static bool _steelTried;

        private static Texture LoadTex(string file)
        {
            string folder = StirrupConfig.TexturesDir();
            if (folder == null) { StirrupLog.Write("TEXTURE folder not found: " + file); return null; }
            string full = System.IO.Path.Combine(folder, file);
            if (!File.Exists(full)) { StirrupLog.Write("TEXTURE missing: " + full); return null; }
            Texture t = null;
            try { t = Texture.LoadTextureFromPath(file, folder + System.IO.Path.DirectorySeparatorChar); } catch (Exception ex) { StirrupLog.Write("TEXTURE LoadTextureFromPath error " + ex.Message); }
            if (t == null)
                try { t = Texture.CreateFromMemory(File.ReadAllBytes(full)); } catch (Exception ex) { StirrupLog.Write("TEXTURE CreateFromMemory error " + ex.Message); }
            StirrupLog.Write("TEXTURE " + file + " -> " + (t == null ? "failed" : (t.Width + "x" + t.Height)));
            return t;
        }

        private static Material SteelMaterial(Material baseMat)
        {
            if (_steelTried) return _steel;
            _steelTried = true;
            try
            {
                Texture d = LoadTex("stirrup_steel_d.png");
                if (d == null) return null;
                Material m = baseMat.CreateCopy();
                m.SetTexture(Material.MBTextureType.DiffuseMap, d);
                Texture n = LoadTex("stirrup_steel_n.png");
                if (n != null) m.SetTexture(Material.MBTextureType.BumpMap, n);
                if (StirrupConfig.Current.SteelSpecular)
                {
                    Texture s = LoadTex("stirrup_steel_s.png");
                    if (s != null) m.SetTexture(Material.MBTextureType.SpecularMap, s);
                }
                _steel = m;
                StirrupLog.Write("STEEL material created from " + baseMat.Name);
            }
            catch (Exception ex) { StirrupLog.Write("STEEL error " + ex.Message); }
            return _steel;
        }

        private static Material _leatherMat;
        private static bool _leatherTried;

        /// <summary>Copy of the saddle material with the strap leather texture (Textures/Stirrups/&lt;strap_texture&gt;_*.png).</summary>
        private static Material LeatherMaterial(Material baseMat)
        {
            if (_leatherTried) return _leatherMat;
            _leatherTried = true;
            try
            {
                string pre = string.IsNullOrEmpty(StirrupConfig.Current.StrapTexture) ? "stirrup_leather" : StirrupConfig.Current.StrapTexture;
                Texture d = LoadTex(pre + "_d.png");
                if (d == null) return null;
                Material m = baseMat.CreateCopy();
                m.SetTexture(Material.MBTextureType.DiffuseMap, d);
                StirrupConfig cc = StirrupConfig.Current;
                if (cc.StrapFlatNormal)
                {
                    Texture n = LoadTex("stirrup_flat_n.png"); // flat normal map (valid with XY in RG or in AG)
                    if (n != null) m.SetTexture(Material.MBTextureType.BumpMap, n);
                }
                if (cc.StrapSpecular)
                {
                    Texture sp = LoadTex(pre + "_s.png");
                    if (sp != null) m.SetTexture(Material.MBTextureType.SpecularMap, sp);
                }
                _leatherMat = m;
                StirrupLog.Write("LEATHER material created from " + baseMat.Name + " with " + pre);
            }
            catch (Exception ex) { StirrupLog.Write("LEATHER error " + ex.Message); }
            return _leatherMat;
        }

        /// <summary>Call when the settings change, to try loading again.</summary>
        public static void ResetSteel() { _steel = null; _steelTried = false; _leatherMat = null; _leatherTried = false; _stirrupHigh = null; _stirrupLow = null; ResetStraps(); }
        // Unit strap piece: from u = 0 to u = 1, scaled to length by its frame.
        // ---------- strap: saddle leather ----------
        private struct UvRect { public float U0, V0, U1, V1; public bool Ok; public string Info; }
        private static readonly Dictionary<string, UvRect> _leather = new Dictionary<string, UvRect>();
        private static readonly Dictionary<string, Mesh> _strapCache = new Dictionary<string, Mesh>();
        private static readonly Dictionary<string, StrapUv> _strapUv = new Dictionary<string, StrapUv>();
        /// <summary>Texture area and colour of the last strap requested.</summary>
        public struct StrapUv { public float U0, U1, V0, V1; public uint Col; }
        public static StrapUv LastStrapUv;

        public static Mesh GetStrap(StirrupConfig c, Material harnessMat, Material reinsMat)
        {
            bool leather = string.Equals(c.StrapMaterial, "leather", StringComparison.OrdinalIgnoreCase);
            bool reins = string.Equals(c.StrapMaterial, "reins", StringComparison.OrdinalIgnoreCase) && reinsMat != null;
            Material mat = reins ? reinsMat : GetMaterial(leather ? "auto" : c.StrapMaterial, harnessMat);
            if (leather && !string.IsNullOrEmpty(c.StrapBaseMaterial) && !string.Equals(c.StrapBaseMaterial, "auto", StringComparison.OrdinalIgnoreCase))
            {
                Material bm = null;
                try { bm = Material.GetFromResource(c.StrapBaseMaterial); } catch { }
                if (bm != null) mat = bm; else StirrupLog.Write("MATERIAL not found: " + c.StrapBaseMaterial);
            }
            if (leather && mat != null) { Material lm = LeatherMaterial(mat); if (lm != null) mat = lm; else leather = false; }
            string key = (leather ? "leather" : (reins ? "reins:" : "") + (mat == null ? "-" : (mat.Name ?? "-")));
            Mesh cached;
            if (!_strapCache.TryGetValue(key, out cached))
            {
                UvRect r = new UvRect { Ok = false };
                float[] z;
                if (leather)
                    r = new UvRect { Ok = true, U0 = 0f, V0 = 0f, U1 = 1f, V1 = 1f, Info = "strap leather texture" };
                else if (reins)
                    r = new UvRect { Ok = true, U0 = c.ReinsUv[0], V0 = c.ReinsUv[1], U1 = c.ReinsUv[2], V1 = c.ReinsUv[3], Info = "reins texture" };
                else if (c.StrapLeatherAuto && mat != null && c.LeatherZones.TryGetValue(mat.Name ?? "-", out z))
                    r = new UvRect { Ok = true, U0 = z[0], V0 = z[1], U1 = z[2], V1 = z[3], Info = "area set in the XML" };
                StirrupLog.Write("STRAP " + key + ": " + (r.Ok ? r.Info : "plain colour"));
                cached = BuildStrap(c, mat, r);
                _strapCache[key] = cached;
                _strapUv[key] = new StrapUv
                {
                    Col = r.Ok ? 0xFFFFFFFF : c.StrapColor,
                    U0 = r.Ok ? r.U0 : c.StrapUv.x, U1 = r.Ok ? r.U1 : c.StrapUv.x,
                    V0 = r.Ok ? r.V0 : c.StrapUv.y, V1 = r.Ok ? r.V0 + (r.V1 - r.V0) * c.StrapTexPerSegment : c.StrapUv.y
                };
            }
            StrapUv su;
            if (_strapUv.TryGetValue(key, out su)) LastStrapUv = su;
            return cached.CreateCopy();
        }

        /// <summary>
        /// Twist of the strap around its axis: at the bottom (near the stirrup) the flat face looks forward,
        /// at the top it is turned by strap_twist degrees (90 = flat face lying along the horse).
        /// t = position along the strap (0 = stirrup, 1 = saddle). The twist happens between twist_start and twist_end.
        /// </summary>
        public static void Twist(StirrupConfig c, float t, float sign, Vec3 sd, ref Vec3 sf, ref Vec3 ss)
        {
            if (Math.Abs(c.StrapTwist) < 0.01f) return;
            float a0 = c.StrapTwistStart, a1 = Math.Max(c.StrapTwistEnd, a0 + 0.001f);
            float x = MathF.Clamp((t - a0) / (a1 - a0), 0f, 1f);
            x = x * x * (3f - 2f * x); // smooth start and end
            if (x <= 0f) return;
            float ang = c.StrapTwist * x * (float)(Math.PI / 180.0) * (sign < 0 ? -1f : 1f);
            float co = (float)Math.Cos(ang), si = (float)Math.Sin(ang);
            Vec3 nf = sf * co + ss * si;
            nf.Normalize();
            Vec3 ns = Vec3.CrossProduct(nf, sd); ns.Normalize();
            sf = nf; ss = ns;
        }

        private static Vec3[] _rp = new Vec3[0], _rf = new Vec3[0], _rs = new Vec3[0];
        private static float[] _rl = new float[0];

        /// <summary>
        /// Frames of the n strap pieces along the curve (Bezier eye -> control -> anchor).
        /// Each joint has its own frame (smoothed tangent, flat face towards fwd, twist),
        /// and each piece takes the average of the frames at its two ends: from one piece to the next
        /// the orientation changes in small steps, which softens the joints.
        /// </summary>
        public static void StrapFrames(StirrupConfig c, Vec3 eye, Vec3 ctrl, Vec3 anchor, Vec3 fwd, Vec3 fwdFallback, int sign,
            Func<Vec3, Vec3> push, int n, float k, MatrixFrame[] outFrames, float trimTop = 0f)
        {
            int count = n + 1;
            if (_rp.Length < count) { _rp = new Vec3[count]; _rf = new Vec3[count]; _rs = new Vec3[count]; _rl = new float[count]; }
            float tEnd = 1f;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < count; i++)
                {
                    float t = (float)i / n * tEnd, it = 1f - t;
                    Vec3 p = eye * (it * it) + ctrl * (2f * it * t) + anchor * (t * t);
                    if (push != null && i > 0 && (i < n || tEnd < 1f)) p = push(p);
                    _rp[i] = p;
                }
                _rl[0] = 0f;
                for (int i = 1; i < count; i++) _rl[i] = _rl[i - 1] + (_rp[i] - _rp[i - 1]).Length;
                // trimTop: the strap stops a little before the anchor (its top does not stick out of the saddle)
                if (pass == 0 && trimTop > 0.0005f && _rl[n] > 0.01f) tEnd = MathF.Clamp(1f - trimTop / _rl[n], 0.5f, 1f);
                else break;
            }
            float total = Math.Max(_rl[n], 0.001f);
            for (int i = 0; i < count; i++)
            {
                Vec3 sd = _rp[Math.Min(i + 1, n)] - _rp[Math.Max(i - 1, 0)];
                if (sd.Normalize() < 1e-6f) sd = new Vec3(0, 0, 1);
                Vec3 sf = fwd - sd * Vec3.DotProduct(fwd, sd);
                if (sf.LengthSquared < 1e-6f) sf = fwdFallback - sd * Vec3.DotProduct(fwdFallback, sd);
                sf.Normalize();
                Vec3 ss = Vec3.CrossProduct(sf, sd); ss.Normalize();
                Twist(c, _rl[i] / total, sign, sd, ref sf, ref ss);
                _rf[i] = sf; _rs[i] = ss;
            }
            float overlap = c.StrapOverlap * k;
            for (int q = 0; q < n; q++)
            {
                Vec3 sd = _rp[q + 1] - _rp[q];
                float segLen = Math.Max(0.0005f, sd.Normalize());
                Vec3 sf = _rf[q] + _rf[q + 1];
                sf = sf - sd * Vec3.DotProduct(sf, sd);
                if (sf.LengthSquared < 1e-6f) sf = _rf[q];
                sf.Normalize();
                Vec3 ss = Vec3.CrossProduct(sf, sd); ss.Normalize();
                float len = segLen + (q + 1 < n ? overlap : 0f);
                // the piece starts a little before its point (half of the overlap on each side)
                Vec3 start = _rp[q] - (q > 0 ? sd * (overlap * 0.5f) : Vec3.Zero);
                if (q > 0) len += overlap * 0.5f;
                outFrames[q] = new MatrixFrame(new Mat3(ss * k, sf * k, sd * len), start);
            }
        }

        private static Mesh BuildStrap(StirrupConfig c, Material mat, UvRect r)
        {
            Mesh m = Mesh.CreateMeshWithMaterial(mat ?? Material.GetDefaultMaterial());
            UIntPtr h = m.LockEditDataWrite();
            uint col = r.Ok ? 0xFFFFFFFF : c.StrapColor;
            float hw = c.StrapWidth * 0.5f, ht = 0.0035f;
            float u0 = r.Ok ? r.U0 : c.StrapUv.x, u1 = r.Ok ? r.U1 : c.StrapUv.x;
            float v0 = r.Ok ? r.V0 : c.StrapUv.y, v1 = r.Ok ? r.V0 + (r.V1 - r.V0) * c.StrapTexPerSegment : c.StrapUv.y;
            // Section: two flat faces (front, back) with even lighting + two rounded edges.
            Vec3 Z = new Vec3(0, 0, 1);
            float hr = ht;                    // radius of the rounded edges = half thickness
            float xf = hw - hr;               // width of the flat part
            for (int side = -1; side <= 1; side += 2)
            {
                Vec3 n = new Vec3(0, side, 0);
                Vec3 p0 = new Vec3(-xf, side * ht, 0), p1 = new Vec3(xf, side * ht, 0);
                float ua = u0 + (u1 - u0) * (0.5f - 0.5f * xf / hw), ub = u0 + (u1 - u0) * (0.5f + 0.5f * xf / hw);
                // vertex order depends on the side, so that each face looks outwards
                if (side < 0) Face(m, h, p0, p1, p1 + Z, p0 + Z, n, new Vec2(ua, v0), new Vec2(ub, v0), new Vec2(ub, v1), new Vec2(ua, v1), col);
                else Face(m, h, p1, p0, p0 + Z, p1 + Z, n, new Vec2(ub, v0), new Vec2(ua, v0), new Vec2(ua, v1), new Vec2(ub, v1), col);
            }
            const int arc = 6;
            for (int edgeSide = -1; edgeSide <= 1; edgeSide += 2)
            {
                var ids = new int[2, arc + 1];
                float ue = edgeSide < 0 ? u0 : u1;
                for (int end = 0; end < 2; end++)
                    for (int k = 0; k <= arc; k++)
                    {
                        double ang = -Math.PI / 2 + Math.PI * k / arc; // from the back face to the front face
                        float cx = (float)Math.Cos(ang), cy = (float)Math.Sin(ang);
                        Vec3 nor = new Vec3(edgeSide * cx, cy, 0);
                        Vec3 pos = new Vec3(edgeSide * (xf + hr * cx), ht * cy, end);
                        ids[end, k] = m.AddFaceCorner(pos, nor, new Vec2(ue, end == 0 ? v0 : v1), col, h);
                    }
                for (int k = 0; k < arc; k++)
                {
                    // the right edge mirrors the left one: the order is reversed so that it still looks outwards
                    if (edgeSide < 0) { m.AddFace(ids[0, k], ids[1, k], ids[1, k + 1], h); m.AddFace(ids[0, k], ids[1, k + 1], ids[0, k + 1], h); }
                    else { m.AddFace(ids[0, k], ids[1, k + 1], ids[1, k], h); m.AddFace(ids[0, k], ids[0, k + 1], ids[1, k + 1], h); }
                }
            }
            m.ComputeTangents();
            m.RecomputeBoundingBox();
            m.UnlockEditDataWrite(h);
            m.CullingMode = MBMeshCullingMode.None;
            m.Color = col;
            return m;
        }

        private static void Face(Mesh m, UIntPtr h, Vec3 a, Vec3 b, Vec3 c, Vec3 d, Vec3 n, Vec2 ua, Vec2 ub, Vec2 uc, Vec2 ud, uint col)
        {
            int ia = m.AddFaceCorner(a, n, ua, col, h), ib = m.AddFaceCorner(b, n, ub, col, h), ic = m.AddFaceCorner(c, n, uc, col, h), id = m.AddFaceCorner(d, n, ud, col, h);
            m.AddFace(ia, ib, ic, h);
            m.AddFace(ia, ic, id, h);
        }

        /// <summary>
        /// Reads the saddle colour texture and looks for a leather area (even brown).
        /// Supported formats: 8 bits per channel (RGBA or BGRA), DXT1 (BC1), DXT5 (BC3).
        /// </summary>
        private static UvRect FindLeather(Material mat)
        {
            string name = mat.Name ?? "?";
            UvRect res;
            if (_leather.TryGetValue(name, out res)) return res;
            res = new UvRect { Ok = false, Info = "?" };
            try
            {
                Texture t = mat.GetTexture(Material.MBTextureType.DiffuseMap);
                if (t == null) { res.Info = "no texture"; }
                else
                {
                    int w = t.Width, hgt = t.Height;
                    if (w <= 0 || hgt <= 0 || (long)w * hgt > 2048L * 2048L) res.Info = "size " + w + "x" + hgt;
                    else
                    {
                        byte[] buf = new byte[w * hgt * 8]; // margin: the engine may also return the mipmaps
                        for (int i = 0; i < buf.Length; i++) buf[i] = 0xCD;
                        t.GetPixelData(buf);
                        int last = buf.Length - 1;
                        while (last >= 0 && buf[last] == 0xCD) last--;
                        double bpp = (last + 1) / (double)(w * hgt);
                        float[] rgb = null; string fmt;
                        if (bpp > 3.5 && bpp < 6.5) { fmt = "RGBA8"; rgb = DecodeRgba(buf, w, hgt); }
                        else if (bpp > 0.9 && bpp < 1.45) { fmt = "BC3"; rgb = DecodeBc(buf, w, hgt, 16, 8); }
                        else if (bpp > 0.45 && bpp < 0.72) { fmt = "BC1"; rgb = DecodeBc(buf, w, hgt, 8, 0); }
                        else fmt = "unknown (" + bpp.ToString("0.00", CultureInfo.InvariantCulture) + " byte/pixel)";
                        res.Info = name + " " + w + "x" + hgt + " " + fmt;
                        if (rgb != null) res = PickLeather(rgb, w, hgt, res.Info);
                    }
                }
            }
            catch (Exception ex) { res.Info = "error " + ex.Message; }
            StirrupLog.Write("LEATHER " + name + ": " + (res.Ok ? "area found " : "failed ") + res.Info);
            _leather[name] = res;
            return res;
        }

        private static float[] DecodeRgba(byte[] b, int w, int h)
        {
            // Channel order: the one giving the most brown pixels (a saddle is mostly brown).
            float[] rgb = new float[w * h * 3];
            int brownRgb = 0, brownBgr = 0;
            for (int i = 0; i < w * h; i += 7)
            {
                if (IsBrown(b[i * 4] / 255f, b[i * 4 + 1] / 255f, b[i * 4 + 2] / 255f)) brownRgb++;
                if (IsBrown(b[i * 4 + 2] / 255f, b[i * 4 + 1] / 255f, b[i * 4] / 255f)) brownBgr++;
            }
            bool bgr = brownBgr > brownRgb;
            for (int i = 0; i < w * h; i++)
            {
                rgb[i * 3] = b[i * 4 + (bgr ? 2 : 0)] / 255f;
                rgb[i * 3 + 1] = b[i * 4 + 1] / 255f;
                rgb[i * 3 + 2] = b[i * 4 + (bgr ? 0 : 2)] / 255f;
            }
            return rgb;
        }

        // DXT decoding: blockBytes = 8 (BC1) or 16 (BC3); colorOffset = position of the colour block in the block.
        private static float[] DecodeBc(byte[] b, int w, int h, int blockBytes, int colorOffset)
        {
            float[] rgb = new float[w * h * 3];
            int bw = (w + 3) / 4, bh = (h + 3) / 4;
            var pal = new float[4, 3];
            for (int by = 0; by < bh; by++)
                for (int bx = 0; bx < bw; bx++)
                {
                    int o = (by * bw + bx) * blockBytes + colorOffset;
                    if (o + 8 > b.Length) return rgb;
                    int c0 = b[o] | (b[o + 1] << 8), c1 = b[o + 2] | (b[o + 3] << 8);
                    Rgb565(c0, pal, 0); Rgb565(c1, pal, 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (c0 > c1 || blockBytes == 16) { pal[2, k] = (2 * pal[0, k] + pal[1, k]) / 3f; pal[3, k] = (pal[0, k] + 2 * pal[1, k]) / 3f; }
                        else { pal[2, k] = (pal[0, k] + pal[1, k]) / 2f; pal[3, k] = 0f; }
                    }
                    uint bits = (uint)(b[o + 4] | (b[o + 5] << 8) | (b[o + 6] << 16) | (b[o + 7] << 24));
                    for (int py = 0; py < 4; py++)
                        for (int px = 0; px < 4; px++)
                        {
                            int x = bx * 4 + px, y = by * 4 + py;
                            if (x >= w || y >= h) continue;
                            int sel = (int)((bits >> (2 * (py * 4 + px))) & 3);
                            int i = (y * w + x) * 3;
                            rgb[i] = pal[sel, 0]; rgb[i + 1] = pal[sel, 1]; rgb[i + 2] = pal[sel, 2];
                        }
                }
            return rgb;
        }

        private static void Rgb565(int c, float[,] pal, int i)
        {
            pal[i, 0] = ((c >> 11) & 31) / 31f; pal[i, 1] = ((c >> 5) & 63) / 63f; pal[i, 2] = (c & 31) / 31f;
        }

        private static bool IsBrown(float r, float g, float b)
        {
            float mx = Math.Max(r, Math.Max(g, b)), mn = Math.Min(r, Math.Min(g, b));
            if (mx < 0.08f || mx > 0.75f) return false;
            float s = (mx - mn) / mx;
            if (s < 0.2f || s > 0.85f) return false;
            if (mx != r) return false;              // red dominant
            float hue = 60f * ((g - b) / (mx - mn + 1e-6f)); // hue between red (0 deg) and yellow (60 deg)
            return hue >= 8f && hue <= 45f;
        }

        private static UvRect PickLeather(float[] rgb, int w, int h, string info)
        {
            // Grid of cells; the most "leather" cell is kept (almost all brown, little contrast).
            int cells = 16, cw = w / cells, ch = h / cells;
            float best = -1f; int bxBest = -1, byBest = -1; float br = 0, bg = 0, bb = 0;
            for (int cy = 0; cy < cells; cy++)
                for (int cx = 0; cx < cells; cx++)
                {
                    int n = 0, brown = 0; float sr = 0, sg = 0, sb = 0, sl = 0, sl2 = 0;
                    for (int y = cy * ch; y < (cy + 1) * ch; y += 2)
                        for (int x = cx * cw; x < (cx + 1) * cw; x += 2)
                        {
                            int i = (y * w + x) * 3;
                            float r = rgb[i], g = rgb[i + 1], b = rgb[i + 2];
                            n++; if (IsBrown(r, g, b)) brown++;
                            sr += r; sg += g; sb += b;
                            float l = (r + g + b) / 3f; sl += l; sl2 += l * l;
                        }
                    if (n == 0) continue;
                    float frac = brown / (float)n;
                    float mean = sl / n, var = Math.Max(0f, sl2 / n - mean * mean);
                    float score = frac - 4f * (float)Math.Sqrt(var);
                    if (frac > 0.85f && score > best) { best = score; bxBest = cx; byBest = cy; br = sr / n; bg = sg / n; bb = sb / n; }
                }
            var r2 = new UvRect { Ok = false, Info = info };
            if (bxBest < 0) { r2.Info += ": no leather area"; return r2; }
            float m = 0.1f / cells;
            r2.U0 = (float)bxBest / cells + m; r2.U1 = (float)(bxBest + 1) / cells - m;
            r2.V0 = (float)byBest / cells + m; r2.V1 = (float)(byBest + 1) / cells - m;
            r2.Ok = true;
            r2.Info += " cell " + bxBest + "," + byBest + " average colour " + (int)(br * 255) + "," + (int)(bg * 255) + "," + (int)(bb * 255);
            return r2;
        }

        public static void ResetStraps() { _strapCache.Clear(); _strapUv.Clear(); }

        private static Material GetMaterial(string name, Material auto)
        {
            Material mat = null;
            if (name != null && name.StartsWith("auto", StringComparison.OrdinalIgnoreCase)) mat = auto;
            else if (!string.IsNullOrEmpty(name) && !string.Equals(name, "default", StringComparison.OrdinalIgnoreCase))
            {
                try { mat = Material.GetFromResource(name); } catch { mat = null; }
                if (mat == null) StirrupLog.Write("MATERIAL not found: " + name);
            }
            return mat ?? Material.GetDefaultMaterial();
        }

        private static void Finish(Mesh m, UIntPtr h, uint col)
        {
            m.ComputeNormals();
            m.ComputeTangents();
            m.RecomputeBoundingBox();
            m.UnlockEditDataWrite(h);
            m.CullingMode = MBMeshCullingMode.None;
            m.Color = col;
        }

        /// <summary>Box from a to b. ha and hb: perpendicular half thicknesses; if hb is zero it is computed automatically.</summary>
        private static void Box(Mesh m, UIntPtr h, Vec3 a, Vec3 b, Vec3 ha, Vec3 hb, uint col)
        {
            Vec3 dir = b - a;
            if (hb.LengthSquared < 1e-8f)
            {
                Vec3 n = Vec3.CrossProduct(dir, ha);
                n.Normalize();
                hb = n * ha.Length;
            }
            Vec3[] p = new Vec3[8];
            int k = 0;
            for (int end = 0; end < 2; end++)
                for (int i = -1; i <= 1; i += 2)
                    for (int j = -1; j <= 1; j += 2)
                        p[k++] = (end == 0 ? a : b) + ha * i + hb * j;
            // indices : end*4 + (i==1?2:0) + (j==1?1:0)
            Quad(m, h, p[0], p[1], p[3], p[2], col); // end a
            Quad(m, h, p[4], p[6], p[7], p[5], col); // end b
            Quad(m, h, p[0], p[4], p[5], p[1], col); // side -ha
            Quad(m, h, p[2], p[3], p[7], p[6], col); // side +ha
            Quad(m, h, p[0], p[2], p[6], p[4], col); // side -hb
            Quad(m, h, p[1], p[5], p[7], p[3], col); // side +hb
        }

        private static void Quad(Mesh m, UIntPtr h, Vec3 a, Vec3 b, Vec3 c, Vec3 d, uint col)
        {
            Vec2 uv = _uv;
            m.AddTriangle(a, b, c, uv, uv, uv, col, h);
            m.AddTriangle(a, c, d, uv, uv, uv, col, h);
        }
    }

    /// <summary>A stirrup (left or right) and its strap.</summary>
    internal sealed class StirrupSide
    {
        public int Sign;               // -1 = left, +1 = right (horse s axis)
        public GameEntity Stirrup, StirrupFar;
        public GameEntity[] Straps;
        public float Weight;           // 0 = hanging from the saddle, 1 = under the foot
        public float SwingF, SwingS, VelF, VelS; // swing (radians) when hanging
        public Vec3 LastFootTread, LastFootFwd = new Vec3(0, 1, 0);
        public float RiderLen = -1f;   // strap length set by the last rider (eye -> anchor)
    }

    internal sealed class HorseStirrups
    {
        public Agent Horse;
        public GameEntity Entity;
        public MBAgentVisuals Visuals;
        public Skeleton Skel;
        public sbyte SitBone;
        public StirrupSide[] Sides = new StirrupSide[2];
        public bool? HasSaddle;
        public bool Built;
        public string Mode;            // attach mode used at creation
        public Material AutoMaterial, MetalMaterial, ReinsMaterial;
        public int Near = -1;          // 1 = near the camera (detailed), 0 = far
        public string AutoMaterialName = "-", MetalMaterialName = "-";
        public Vec3 PrevVelocity;
        public bool Frozen;
        public int Diag;               // number of diagnostic lines already written
        public float DiagTimer;
    }

    public class StirrupsLogic : MissionLogic
    {
        private StirrupConfig _cfg;
        private readonly Dictionary<Agent, HorseStirrups> _horses = new Dictionary<Agent, HorseStirrups>();
        private int _failures, _built, _diagHorses;
        private string _lastError;
        private bool _reported;
        private float _reloadTimer;

        public StirrupsLogic(StirrupConfig cfg) { _cfg = cfg; }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (!_cfg.Enabled || agent == null || !agent.IsMount) return;
            try { Register(agent); }
            catch (Exception ex) { _failures++; _lastError = ex.Message; StirrupLog.Write("BUILD error " + ex); }
        }

        private void Register(Agent horse)
        {
            MBAgentVisuals vis = horse.AgentVisuals;
            if (vis == null) return;
            GameEntity ent = vis.GetEntity();
            Skeleton skel = vis.GetSkeleton();
            if (ent == null || skel == null || horse.Monster == null) return;
            sbyte sit = horse.Monster.RiderSitBoneIndex;
            if (sit < 0 || sit >= skel.GetBoneCount()) return;
            bool isHorse = false;
            int n = skel.GetBoneCount();
            for (int b = 0; b < n; b++)
                if (string.Equals(skel.GetBoneName((sbyte)b), "horse_head", StringComparison.OrdinalIgnoreCase)) { isHorse = true; break; }
            if (!isHorse) return;
            _horses[horse] = new HorseStirrups { Horse = horse, Entity = ent, Visuals = vis, Skel = skel, SitBone = sit };
        }

        // ---------- stirrup creation (once the saddle is known) ----------

        private static ItemObject Harness(Agent a)
        {
            try
            {
                if (a == null || a.SpawnEquipment == null) return null;
                EquipmentElement el = a.SpawnEquipment[EquipmentIndex.HorseHarness];
                return el.IsEmpty ? null : el.Item;
            }
            catch { return null; }
        }

        private void FindAutoMaterial(HorseStirrups hs, ItemObject harness)
        {
            if (harness == null) return;
            try
            {
                string rn = harness.ArmorComponent != null ? harness.ArmorComponent.ReinsMesh : null;
                MetaMesh rm = string.IsNullOrEmpty(rn) ? null : MetaMesh.GetCopy(rn, false, true);
                for (int j = 0; rm != null && j < rm.MeshCount && hs.ReinsMaterial == null; j++)
                {
                    Mesh me = rm.GetMeshAtIndex(j);
                    if (me != null && me.GetMaterial() != null) hs.ReinsMaterial = me.GetMaterial();
                }
                if (_diagHorses < 3)
                {
                    Texture t = hs.ReinsMaterial == null ? null : hs.ReinsMaterial.GetTexture(Material.MBTextureType.DiffuseMap);
                    StirrupLog.Write("REINS " + harness.StringId + " mesh=" + rn + " material=" + (hs.ReinsMaterial == null ? "none" : hs.ReinsMaterial.Name)
                        + (t == null ? "" : " texture=" + t.Name + " " + t.Width + "x" + t.Height));
                }
            }
            catch (Exception ex) { StirrupLog.Write("REINS error " + ex.Message); }
            try
            {
                string name = harness.MultiMeshName;
                MetaMesh mm = string.IsNullOrEmpty(name) ? null : MetaMesh.GetCopy(name, false, true);
                var sb = new StringBuilder("HARNESS " + harness.StringId + " mesh=" + name + " :");
                if (mm != null)
                    for (int j = 0; j < mm.MeshCount; j++)
                    {
                        Mesh me = mm.GetMeshAtIndex(j);
                        Material mat = me == null ? null : me.GetMaterial();
                        sb.Append(" [" + (me == null ? "?" : me.Name) + " -> " + (mat == null ? "?" : mat.Name) + "]");
                        if (hs.AutoMaterial == null && mat != null) { hs.AutoMaterial = mat; hs.AutoMaterialName = mat.Name; DumpTexture(mat); }
                    }
                if (_diagHorses < 3) StirrupLog.Write(sb.ToString());
            }
            catch (Exception ex) { StirrupLog.Write("HARNESS error " + ex.Message); }
        }

        private static readonly HashSet<string> _dumped = new HashSet<string>();

        /// <summary>Saves the colour texture of a saddle in Textures/Stirrups/harnesses (to locate the girth).</summary>
        private void DumpTexture(Material mat)
        {
            if (!_cfg.DumpHarnessTextures || mat == null || mat.Name == null || _dumped.Contains(mat.Name)) return;
            _dumped.Add(mat.Name);
            try
            {
                Texture t = mat.GetTexture(Material.MBTextureType.DiffuseMap);
                if (t == null) { StirrupLog.Write("EXPORT " + mat.Name + ": no texture"); return; }
                string texDir = StirrupConfig.TexturesDir();
                if (texDir == null) return;
                string dir = System.IO.Path.Combine(texDir, "harnesses");
                Directory.CreateDirectory(dir);
                string path = System.IO.Path.Combine(dir, mat.Name + ".png");
                if (File.Exists(path)) return;
                t.SaveToFile(path, false);
                StirrupLog.Write("EXPORT " + mat.Name + " (" + t.Name + ", " + t.Width + "x" + t.Height + ") -> " + (File.Exists(path) ? path : "failed"));
            }
            catch (Exception ex) { StirrupLog.Write("EXPORT " + mat.Name + " error " + ex.Message); }
        }

        private static readonly string[] MetalWords = { "metal", "iron", "steel", "chain", "mail", "plate", "blade", "sword", "helmet" };

        /// <summary>Looks for a metal material in the rider's and horse's equipment.</summary>
        private void FindMetalMaterial(HorseStirrups hs, Agent rider, Agent horse)
        {
            var seen = new List<string>();
            foreach (Agent a in new[] { rider, horse })
            {
                if (a == null || a.SpawnEquipment == null) continue;
                for (int i = 0; i < (int)EquipmentIndex.NumEquipmentSetSlots; i++)
                {
                    try
                    {
                        EquipmentElement el = a.SpawnEquipment[i];
                        if (el.IsEmpty || el.Item == null || string.IsNullOrEmpty(el.Item.MultiMeshName)) continue;
                        MetaMesh mm = MetaMesh.GetCopy(el.Item.MultiMeshName, false, true);
                        if (mm == null) continue;
                        for (int j = 0; j < mm.MeshCount; j++)
                        {
                            Mesh me = mm.GetMeshAtIndex(j);
                            Material mat = me == null ? null : me.GetMaterial();
                            if (mat == null) continue;
                            string n = mat.Name ?? "";
                            if (!seen.Contains(n)) seen.Add(n);
                            if (hs.MetalMaterial != null) continue;
                            string low = n.ToLowerInvariant();
                            foreach (string w in MetalWords)
                                if (low.Contains(w)) { hs.MetalMaterial = mat; hs.MetalMaterialName = n; break; }
                        }
                    }
                    catch { }
                }
            }
            if (_diagHorses < 3) StirrupLog.Write("MATERIALS equipment: " + string.Join(", ", seen) + " => metal used: " + hs.MetalMaterialName);
        }

        private MatrixFrame[] _segFrames = new MatrixFrame[0];

        private void BuildParts(HorseStirrups hs)
        {
            hs.Mode = _cfg.AttachMode;
            for (int i = 0; i < 2; i++)
            {
                var side = new StirrupSide { Sign = i == 0 ? -1 : 1 };
                side.Stirrup = CreatePart(hs, 0);
                side.StirrupFar = CreatePart(hs, 1);
                int nSeg = Math.Max(1, Math.Min(48, _cfg.StrapSegments));
                side.Straps = new GameEntity[nSeg];
                for (int k = 0; k < nSeg; k++) side.Straps[k] = CreatePart(hs, 2);
                hs.Sides[i] = side;
            }
            hs.Built = true;
            _built++;
        }

        // kind: 0 = detailed stirrup, 1 = simple stirrup (far), 2 = strap piece
        private GameEntity CreatePart(HorseStirrups hs, int kind)
        {
            bool stirrup = kind < 2;
            GameEntity e = GameEntity.CreateEmpty(Mission.Scene, false, false, false);
            string meshName = stirrup ? _cfg.StirrupMesh : _cfg.StrapMesh;
            MetaMesh mm = null;
            if (!string.IsNullOrEmpty(meshName))
            {
                mm = MetaMesh.GetCopy(meshName, false, true);
                if (mm == null) StirrupLog.Write("MESH not found: " + meshName);
            }
            if (mm != null) e.AddMultiMesh(mm, true);
            else
            {
                Material metal = string.Equals(_cfg.StirrupMaterial, "auto_metal", StringComparison.OrdinalIgnoreCase) ? (hs.MetalMaterial ?? hs.AutoMaterial) : hs.AutoMaterial;
                e.AddMesh(stirrup ? StirrupMeshes.GetStirrup(_cfg, metal, kind == 0) : StirrupMeshes.GetStrap(_cfg, hs.AutoMaterial, hs.ReinsMaterial), true);
            }
            if (hs.Mode == "child") hs.Entity.AddChild(e, false);
            else if (hs.Mode == "agent") hs.Visuals.AddChildEntity(e);
            // "world": independent entity in the scene, placed in world coordinates
            e.SetVisibilityExcludeParents(true);
            return e;
        }

        private void RemoveParts(HorseStirrups hs)
        {
            if (!hs.Built) return;
            foreach (StirrupSide s in hs.Sides)
            {
                RemovePart(hs, s.Stirrup);
                RemovePart(hs, s.StirrupFar);
                if (s.Straps != null) foreach (GameEntity st in s.Straps) RemovePart(hs, st);
            }
            hs.Built = false;
        }

        private static void RemovePart(HorseStirrups hs, GameEntity e)
        {
            if (e == null) return;
            try
            {
                if (hs.Mode == "child") hs.Entity.RemoveChild(e, false, false, false, 0);
                else if (hs.Mode == "agent") hs.Visuals.RemoveChildEntity(e, 0);
            }
            catch { }
            try { e.Remove(0); } catch { }
        }

        // ---------- loop ----------

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            HorseStirrups hs;
            if (affectedAgent != null && _horses.TryGetValue(affectedAgent, out hs))
            {
                hs.Frozen = true;
                // In "world" mode the stirrups no longer follow the horse: they are removed.
                if (hs.Mode == "world") { try { RemoveParts(hs); } catch { } }
                _horses.Remove(affectedAgent);
            }
        }

        public override void OnMissionTick(float dt)
        {
            _reloadTimer += dt;
            if (_reloadTimer > 1f)
            {
                _reloadTimer = 0f;
                if (StirrupConfig.ReloadIfChanged())
                {
                    _cfg = StirrupConfig.Current;
                    StirrupMeshes.ResetSteel();
                    foreach (HorseStirrups hs in _horses.Values) { if (!hs.Frozen) { try { RemoveParts(hs); } catch { } hs.Diag = 0; hs.Near = -1; } }
                    _diagHorses = 0;
                    if (_cfg.Debug) InformationManager.DisplayMessage(new InformationMessage("[Stirrups] Settings reloaded (mode " + _cfg.AttachMode + ")"));
                }
            }
            if (_cfg.Debug && !_reported && Mission != null && Mission.CurrentTime > 4f)
            {
                _reported = true;
                string msg = "[Stirrups] " + _horses.Count + " horse(s), stirrups on " + _built + ", mode " + _cfg.AttachMode;
                if (_failures > 0) msg += ", " + _failures + " failure(s): " + _lastError;
                InformationManager.DisplayMessage(new InformationMessage(msg));
                StirrupLog.Write(msg);
            }
            if (!_cfg.Enabled || dt <= 0f) return;
            foreach (HorseStirrups hs in _horses.Values)
            {
                if (hs.Frozen) continue;
                try { Update(hs, dt); }
                catch (Exception ex)
                {
                    hs.Frozen = true;
                    _failures++; _lastError = ex.Message;
                    StirrupLog.Write("UPDATE error " + ex);
                }
            }
        }

        private void Update(HorseStirrups hs, float dt)
        {
            Agent horse = hs.Horse;
            if (!horse.IsActive()) return;
            Agent rider = horse.RiderAgent;

            if (hs.HasSaddle == null)
            {
                ItemObject h = Harness(horse) ?? Harness(rider);
                if (h != null || !_cfg.RequireHarness) { hs.HasSaddle = true; FindAutoMaterial(hs, h); FindMetalMaterial(hs, rider, horse); }
                else if (rider != null || Mission.CurrentTime > 2f) hs.HasSaddle = false;
            }
            if (hs.HasSaddle != true) return;
            if (!hs.Built) BuildParts(hs);

            MatrixFrame horseG = hs.Entity.GetGlobalFrame();
            // Level of detail from the camera distance
            int near = (Mission.Scene.LastFinalRenderCameraPosition - horseG.origin).LengthSquared < _cfg.LodDistance * _cfg.LodDistance ? 1 : 0;
            int nFar = Math.Max(1, Math.Min(_cfg.StrapSegmentsFar, hs.Sides[0].Straps.Length));
            if (near != hs.Near)
            {
                hs.Near = near;
                foreach (StirrupSide sd0 in hs.Sides)
                {
                    sd0.Stirrup.SetVisibilityExcludeParents(near == 1);
                    sd0.StirrupFar.SetVisibilityExcludeParents(near == 0);
                    for (int q = 0; q < sd0.Straps.Length; q++) sd0.Straps[q].SetVisibilityExcludeParents(near == 1 || q < nFar);
                }
            }
            Mat3 horseRot = horseG.rotation.GetUnitRotation(1f);
            MatrixFrame sitE = hs.Skel.GetBoneEntitialFrame(hs.SitBone);

            bool riding = false;
            MBAgentVisuals rv = null;
            if (rider != null && rider.IsActive() && rider.MountAgent == horse)
            {
                Agent.ActionCodeType act = rider.GetCurrentActionType(0);
                riding = act != Agent.ActionCodeType.Mount && act != Agent.ActionCodeType.Dismount
                    && !(act >= Agent.ActionCodeType.FallAllBegin && act <= Agent.ActionCodeType.FallAllEnd)
                    && act != Agent.ActionCodeType.Fall;
                rv = rider.AgentVisuals;
                if (rv == null) riding = false;
            }

            Vec3 vel = horse.Velocity;
            Vec3 acc = (vel - hs.PrevVelocity) * (1f / dt);
            hs.PrevVelocity = vel;
            Vec3 fwdFlat = horseRot.f; fwdFlat.z = 0f;
            if (fwdFlat.LengthSquared < 1e-4f) fwdFlat = new Vec3(0, 1, 0);
            fwdFlat.Normalize();
            Vec3 sideFlat = Vec3.CrossProduct(fwdFlat, new Vec3(0, 0, 1));
            float accF = MathF.Clamp(Vec3.DotProduct(acc, fwdFlat), -30f, 30f), accS = MathF.Clamp(Vec3.DotProduct(acc, sideFlat), -30f, 30f);

            float blendStep = _cfg.BlendTime > 0.01f ? dt / _cfg.BlendTime : 1f;
            bool diag = _cfg.Debug && hs.Diag < 4 && (hs.Diag > 0 || _diagHorses < 3);
            if (diag) { hs.DiagTimer -= dt; if (hs.DiagTimer > 0f) diag = false; else hs.DiagTimer = 2f; }
            var dsb = diag ? new StringBuilder() : null;

            for (int i = 0; i < 2; i++)
            {
                StirrupSide s = hs.Sides[i];
                Vec3 anchorE = sitE.origin + new Vec3(s.Sign * _cfg.AnchorSide, _cfg.AnchorForward, _cfg.AnchorUp);
                Vec3 anchorW = horseG.TransformToParent(in anchorE);

                // Hanging stirrup: it keeps the length set by the last rider (otherwise strap_length).
                float hang = (_cfg.KeepRiderLength && s.RiderLen > 0f ? s.RiderLen : _cfg.StrapLength) + _cfg.StirrupHeight;
                float g = 9.81f, L = Math.Max(0.1f, hang), k = _cfg.Swing;
                s.VelF += (-(g / L) * (float)Math.Sin(s.SwingF) - _cfg.SwingDamping * s.VelF - k * accF / L) * dt;
                s.VelS += (-(g / L) * (float)Math.Sin(s.SwingS) - _cfg.SwingDamping * s.VelS - k * accS / L) * dt;
                s.SwingF = MathF.Clamp(s.SwingF + s.VelF * dt, -1.2f, 1.2f);
                s.SwingS = MathF.Clamp(s.SwingS + s.VelS * dt, -1.2f, 1.2f);
                Vec3 down = new Vec3(0, 0, -1) + fwdFlat * (float)Math.Tan(s.SwingF) + sideFlat * (float)Math.Tan(s.SwingS);
                down.Normalize();
                Vec3 hangTread = anchorW + down * hang;
                Vec3 hangFwd = fwdFlat;

                Vec3 footTread = hangTread, footFwd = hangFwd, footW = Vec3.Zero;
                bool footOk = false;
                if (riding)
                {
                    HumanBone fb = s.Sign < 0 ? HumanBone.FootL : HumanBone.FootR;
                    HumanBone tb = s.Sign < 0 ? HumanBone.ToeL : HumanBone.ToeR;
                    sbyte foot = rv.GetRealBoneIndex(fb), toe = rv.GetRealBoneIndex(tb);
                    Skeleton rs = rv.GetSkeleton();
                    if (foot >= 0 && toe >= 0 && rs != null)
                    {
                        MatrixFrame riderG = rv.GetEntity().GetGlobalFrame();
                        Vec3 footE = rs.GetBoneEntitialFrame(foot).origin, toeE = rs.GetBoneEntitialFrame(toe).origin;
                        footW = riderG.TransformToParent(in footE);
                        Vec3 toeW = riderG.TransformToParent(in toeE);
                        Vec3 ball = Vec3.Lerp(footW, toeW, _cfg.FootBall);
                        Vec3 upToAnchor = anchorW - ball; upToAnchor.Normalize();
                        footTread = ball - upToAnchor * _cfg.Sole + sideFlat * (-s.Sign * _cfg.FootInward); // a little towards the horse
                        footFwd = toeW - footW;
                        if (footFwd.LengthSquared > 1e-6f) { footFwd.Normalize(); footOk = true; }
                    }
                }

                float target = footOk ? 1f : 0f;
                if (s.Weight < target) s.Weight = Math.Min(target, s.Weight + blendStep);
                else if (s.Weight > target) s.Weight = Math.Max(target, s.Weight - blendStep);
                if (s.Weight > 0f && !footOk) { footTread = s.LastFootTread; footFwd = s.LastFootFwd; } // foot out: progressive return
                if (footOk) { s.LastFootTread = footTread; s.LastFootFwd = footFwd; }
                if (s.Weight > 0f) { s.SwingF = 0f; s.SwingS = 0f; s.VelF = 0f; s.VelS = 0f; }

                float w = Smooth(s.Weight);
                Vec3 tread = Vec3.Lerp(hangTread, footTread, w);
                // Under the foot: the stirrup stays out of the belly.
                // Hanging (no rider): the stirrup is kept off the belly by the same margin as the strap (empty_margin),
                // without its width, so that it hangs in line with the strap instead of moving away from it.
                if (_cfg.BodyCollision && (w > 0f || !_cfg.HangStraight)) tread = Vec3.Lerp(tread, PushOut(tread, ref horseG, sitE.origin, s.Sign, _cfg.BodyMargin + _cfg.EmptyMargin * (1f - w)), _cfg.HangStraight ? w : 1f);
                // Hanging: the stirrup goes down straight below the flank (widest part of the belly), not below the anchor,
                // so that the strap lying on the belly goes on straight down.
                if (_cfg.BodyCollision && !_cfg.HangStraight && w < 1f) tread = Vec3.Lerp(HangOut(tread, ref horseG, s.Sign, _cfg.BodyMargin + _cfg.EmptyMargin + _cfg.HangOutward), tread, w);
                Vec3 fwd = Vec3.Lerp(hangFwd, footFwd, w);

                // Stirrup: hanging, it lines up with the strap; under the foot it straightens up towards the vertical
                // (stirrup_tilt = share of tilt towards the strap that it keeps).
                Vec3 toAnchor = anchorW - tread; toAnchor.Normalize();
                // hanging beside the belly: the stirrup hangs along gravity (swing included)
                Vec3 upBase = (_cfg.BodyCollision && !_cfg.HangStraight) ? Vec3.Lerp(-down, toAnchor, w) : toAnchor;
                upBase.Normalize();
                Vec3 up = Vec3.Lerp(upBase, new Vec3(0, 0, 1), w * (1f - MathF.Clamp(_cfg.StirrupTilt, 0f, 1f)));
                up.Normalize();
                Vec3 f2 = fwd - up * Vec3.DotProduct(fwd, up);
                if (f2.LengthSquared < 1e-6f) f2 = fwdFlat - up * Vec3.DotProduct(fwdFlat, up);
                f2.Normalize();
                Vec3 sAx = Vec3.CrossProduct(f2, up);
                sAx.Normalize();

                float sc = _cfg.DebugScale > 0.01f ? _cfg.DebugScale : 1f;
                Mat3 stirRot = new Mat3(sAx * sc, f2 * sc, up * sc);
                MatrixFrame stirW = new MatrixFrame(stirRot, tread);

                GameEntity stirE = hs.Near == 1 ? s.Stirrup : s.StirrupFar;
                if (hs.Mode == "world") stirE.SetGlobalFrame(in stirW, false);
                else { MatrixFrame stirL = horseG.TransformToLocalNonOrthogonal(in stirW); stirE.SetFrame(ref stirL, false); }

                // Strap: Bezier curve from the stirrup eye to the anchor. It leaves along the stirrup axis
                // (control point above the eye), then bends towards the saddle. strap_curve = strength of the bend.
                Vec3 eyeW = tread + up * (_cfg.StirrupHeight * sc);
                float chord = (anchorW - eyeW).Length;
                if (footOk && s.Weight >= 0.999f) s.RiderLen = chord; // remembers the rider's setting
                Vec3 ctrlW = eyeW + up * (chord * MathF.Clamp(_cfg.StrapCurve, 0f, 1.5f));
                if (_cfg.HangStraight) ctrlW = Vec3.Lerp((eyeW + anchorW) * 0.5f, ctrlW, w); // hanging: straight strap
                else if (_cfg.BodyCollision) ctrlW = Vec3.Lerp(eyeW + up * (chord * _cfg.HangCurve), ctrlW, w); // hanging: the strap goes up straight along the flank, then curves towards the saddle
                int n = hs.Near == 1 ? s.Straps.Length : nFar;
                {
                    StirrupSide sRef2 = s; MatrixFrame hg2 = horseG; Vec3 sitO2 = sitE.origin;
                    Func<Vec3, Vec3> push2 = _cfg.BodyCollision ? (Func<Vec3, Vec3>)(p => (_cfg.HangStraight ? Vec3.Lerp(p, PushOut(p, ref hg2, sitO2, sRef2.Sign, _cfg.BodyMargin * 0.5f), w) : PushOut(p, ref hg2, sitO2, sRef2.Sign, _cfg.BodyMargin * 0.5f + _cfg.EmptyMargin * (1f - w)))) : null;
                    if (_segFrames.Length < n) _segFrames = new MatrixFrame[n];
                    StirrupMeshes.StrapFrames(_cfg, eyeW, ctrlW, anchorW, f2, fwdFlat, s.Sign, push2, n, sc, _segFrames, _cfg.HangTrim * sc * (1f - w));
                    for (int q = 0; q < n; q++)
                    {
                        MatrixFrame segW = _segFrames[q];
                        if (hs.Mode == "world") s.Straps[q].SetGlobalFrame(in segW, false);
                        else { MatrixFrame segL = horseG.TransformToLocalNonOrthogonal(in segW); s.Straps[q].SetFrame(ref segL, false); }
                    }
                }

                if (dsb != null)
                {
                    Vec3 got = s.Stirrup.GetGlobalFrame().origin;
                    dsb.Append(" | " + (s.Sign < 0 ? "G" : "D") + " w=" + s.Weight.ToString("0.0", CultureInfo.InvariantCulture)
                        + " anchor=" + StirrupLog.V(anchorW) + " wanted=" + StirrupLog.V(tread) + " actual=" + StirrupLog.V(got)
                        + (footOk ? " foot=" + StirrupLog.V(footW) : "")
                        + " vis=" + s.Stirrup.IsVisibleIncludeParents()
                        + " meshes=" + s.Stirrup.MultiMeshComponentCount);
                }
            }

            if (dsb != null)
            {
                if (hs.Diag == 0) _diagHorses++;
                hs.Diag++;
                StirrupLog.Write("DIAG horse " + horse.Index + " mode=" + hs.Mode + " mat=" + hs.AutoMaterialName + "/" + hs.MetalMaterialName + " ridden=" + riding
                    + " chevalPos=" + StirrupLog.V(horseG.origin) + " chevalEchelle=" + StirrupLog.V(horseG.rotation.GetScaleVector())
                    + " saddle(entity)=" + StirrupLog.V(sitE.origin) + dsb);
            }
        }

        /// <summary>Approximate side of the stirrup (perpendicular to the foot direction, horizontal).</summary>
        private static Vec3 sAxisGuess(Vec3 fwd)
        {
            Vec3 a = Vec3.CrossProduct(fwd, new Vec3(0, 0, 1));
            if (a.LengthSquared < 1e-6f) return new Vec3(1, 0, 0);
            a.Normalize();
            return a;
        }

        /// <summary>
        /// The horse belly is approximated by an ellipse (front view) that follows the horse, centred below the saddle bone.
        /// A point inside it is pushed outwards, on the side of its stirrup.
        /// Sizes are in the horse frame, so they follow its size.
        /// </summary>
        /// <summary>Moves a point sideways out to the widest part of the belly (+ margin), in the horse frame.</summary>
        private Vec3 HangOut(Vec3 pW, ref MatrixFrame horseG, int sign, float margin)
        {
            Vec3 p = horseG.TransformToLocalNonOrthogonal(in pW);
            float want = _cfg.BodyHalfWidth + margin;
            if (p.x * sign >= want) return pW;
            p.x = sign * want;
            return horseG.TransformToParent(in p);
        }

        private Vec3 PushOut(Vec3 pW, ref MatrixFrame horseG, Vec3 sitE, int sign, float margin)
        {
            Vec3 p = horseG.TransformToLocalNonOrthogonal(in pW);
            float a = _cfg.BodyHalfWidth + margin, b = _cfg.BodyHalfHeight + margin;
            float cz = sitE.z - _cfg.BodyCenterDown;
            float dy = p.y - sitE.y;
            if (dy > _cfg.BodyFront || dy < -_cfg.BodyBack) return pW; // outside the trunk (in front of the chest, behind the croup)
            float x = p.x, z = p.z - cz;
            if (x * sign < 0f) x = 0.001f * sign;    // always on the right side
            float v = (x / a) * (x / a) + (z / b) * (z / b);
            if (v >= 1f) return pW;
            float k = 1f / (float)Math.Sqrt(Math.Max(v, 1e-6f));
            if (Math.Abs(x) < 0.01f) { x = sign * a * (float)Math.Sqrt(Math.Max(0f, 1f - (z / b) * (z / b))); k = 1f; } // point in the middle: pushed sideways
            p.x = x * k; p.z = cz + z * k;
            return horseG.TransformToParent(in p);
        }

        private static float Smooth(float x) { x = MathF.Clamp(x, 0f, 1f); return x * x * (3f - 2f * x); }

        protected override void OnEndMission()
        {
            foreach (HorseStirrups hs in _horses.Values) hs.Frozen = true;
            _horses.Clear();
        }
    }
}
