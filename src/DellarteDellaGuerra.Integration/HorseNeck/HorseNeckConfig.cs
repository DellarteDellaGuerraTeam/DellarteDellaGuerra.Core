#nullable disable
using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using DellarteDellaGuerra.Infrastructure.Utils;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Settings of the rounded horse neck feature, read from ModuleData/CustomXml/horse_neck.xml
    /// (found among DADG's modules, see <see cref="ResourceLocator.GetHorseNeckXmlFilePath"/>).
    /// The file is re-read when it changes, so angles can be tuned without restarting the game.
    /// </summary>
    public sealed class HorseNeckConfig
    {
        public bool Enabled = true;
        public bool Debug = false;

        // Angles in degrees around the horse's side axis. Positive raises, negative lowers.
        public float NeckBase = 10f;   // horseneck1: raises the base of the neck
        public float NeckUpper = -8f;  // horseneck2: arches the upper neck
        public float Head = -20f;      // horse_head: brings the face towards the vertical

        // Weakened with speed: a galloping horse stretches its neck.
        public float SpeedStart = 5f;  // m/s: full effect below
        public float SpeedFull = 11f;  // m/s: effect = GallopFactor above
        public float GallopFactor = 0.45f;
        public float Smoothing = 4f;   // transition speed (per second)

        // Campaign map, menus and portraits (Harmony patches registered in DadgServiceContainer.RegisterPatches,
        // read once when the patches are applied).
        public bool OutsideMissions = true;
        public bool PatchAgentVisualsCreate = true; // campaign map, inventory, party, clan
        public bool PatchBasicTableau = true;       // save menu, encyclopedia
        public bool PatchCharCreation = true;       // character creation

        public static volatile HorseNeckConfig Current = new HorseNeckConfig();

        private static DateTime _lastWrite;

        internal static string ModuleDirectory()
        {
            // The DLL lives in Modules/DellarteDellaGuerra.Core/bin/<platform>/
            string dll = Assembly.GetExecutingAssembly().Location;
            return System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(dll), "..", ".."));
        }

        private static string ConfigPath()
        {
            return ResourceLocator.GetHorseNeckXmlFilePath();
        }

        /// <summary>Re-reads the settings file if it was modified since the last read.</summary>
        public static HorseNeckConfig ReloadIfChanged()
        {
            try
            {
                string path = ConfigPath();
                if (path == null) return Current;
                DateTime w = File.GetLastWriteTimeUtc(path);
                if (w != _lastWrite)
                {
                    _lastWrite = w;
                    Load();
                }
            }
            catch
            {
                // keep the current settings
            }
            return Current;
        }

        public static HorseNeckConfig Load()
        {
            var cfg = new HorseNeckConfig();
            try
            {
                string path = ConfigPath();
                if (path != null && File.Exists(path))
                {
                    var doc = new XmlDocument();
                    doc.Load(path);
                    XmlElement e = doc.DocumentElement;
                    cfg.Enabled = B(e, "enabled", cfg.Enabled);
                    cfg.Debug = B(e, "debug", cfg.Debug);
                    cfg.NeckBase = F(e, "neck_base", cfg.NeckBase);
                    cfg.NeckUpper = F(e, "neck_upper", cfg.NeckUpper);
                    cfg.Head = F(e, "head", cfg.Head);
                    cfg.SpeedStart = F(e, "speed_start", cfg.SpeedStart);
                    cfg.SpeedFull = F(e, "speed_full", cfg.SpeedFull);
                    cfg.GallopFactor = F(e, "gallop_factor", cfg.GallopFactor);
                    cfg.Smoothing = F(e, "smoothing", cfg.Smoothing);
                    cfg.OutsideMissions = B(e, "outside_missions", cfg.OutsideMissions);
                    cfg.PatchAgentVisualsCreate = B(e, "patch_agent_visuals_create", cfg.PatchAgentVisualsCreate);
                    cfg.PatchBasicTableau = B(e, "patch_basic_tableau", cfg.PatchBasicTableau);
                    cfg.PatchCharCreation = B(e, "patch_char_creation", cfg.PatchCharCreation);
                }
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(new InformationMessage("[DADG horse neck] Settings error: " + ex.Message));
            }
            Current = cfg;
            return cfg;
        }

        private static float F(XmlElement e, string name, float def)
        {
            return float.TryParse(e.GetAttribute(name), NumberStyles.Float, CultureInfo.InvariantCulture, out float r) ? r : def;
        }

        private static bool B(XmlElement e, string name, bool def)
        {
            return bool.TryParse(e.GetAttribute(name), out bool r) ? r : def;
        }
    }

    /// <summary>Diagnostic log (Modules/DellarteDellaGuerra.Core/horse_neck_debug.txt), written only when debug="true".</summary>
    internal static class HorseNeckLog
    {
        private static readonly object Lock = new object();
        private static string _path;
        private static int _lines;

        public static void Write(string msg)
        {
            if (!HorseNeckConfig.Current.Debug || _lines > 3000) return;
            try
            {
                lock (Lock)
                {
                    if (_path == null)
                    {
                        _path = System.IO.Path.Combine(HorseNeckConfig.ModuleDirectory(), "horse_neck_debug.txt");
                        File.WriteAllText(_path, "DADG horse neck - debug log " + DateTime.Now + Environment.NewLine);
                    }
                    _lines++;
                    File.AppendAllText(_path, DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + Environment.NewLine);
                }
            }
            catch
            {
                // logging must never break the game
            }
        }
    }
}
