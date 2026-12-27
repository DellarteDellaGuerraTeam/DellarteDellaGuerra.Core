using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.Naval;

/// <summary>Per-party path searches and shore clamps since the last hourly navmesh scan.</summary>
internal static class NavmeshCounters
{
    internal sealed class Counts
    {
        public int Paths, Failures, Clamps;
    }

    // Party movement runs partly on worker threads.
    private static ConcurrentDictionary<MobileParty, Counts> _current = new();

    internal static void Path(MobileParty party, bool found)
    {
        var counts = _current.GetOrAdd(party, _ => new Counts());
        Interlocked.Increment(ref counts.Paths);
        if (!found) Interlocked.Increment(ref counts.Failures);
    }

    internal static void Clamp(MobileParty party) =>
        Interlocked.Increment(ref _current.GetOrAdd(party, _ => new Counts()).Clamps);

    internal static ConcurrentDictionary<MobileParty, Counts> Take() =>
        Interlocked.Exchange(ref _current, new ConcurrentDictionary<MobileParty, Counts>());
}

/// <summary>
/// Logs navmesh trouble to the mod log so an unattended campaign can be diagnosed afterwards: the loaded map,
/// parties standing still away from their move target, parties failing most path searches, and parties on
/// terrain their navigation type cannot use. Every line starts with "navmesh" and is key=value.
/// Parties that stay stuck or on such terrain are nudged back onto usable navmesh.
/// </summary>
internal sealed class NavmeshDiagnosticsCampaignBehavior : CampaignBehaviorBase
{
    private const int StuckHours = 3;
    private const float StillDistance = 0.05f;
    private const float TargetDistance = 0.5f;
    private const int MinFailures = 20;
    private const float MaxPathNudge = 3f;

    private static readonly AccessTools.FieldRef<MobileParty, bool> PathMode =
        AccessTools.FieldRefAccess<MobileParty, bool>("_pathMode");
    private static readonly AccessTools.FieldRef<MobileParty, bool> PathNotFound =
        AccessTools.FieldRefAccess<MobileParty, bool>("_aiPathNotFound");

    private sealed class Watch
    {
        public CampaignVec2 Position, LastValid;
        public bool HasLastValid;
        public int StillHours, InvalidHours, FailingHours;
    }

    private readonly ILogger _logger;
    private readonly Dictionary<MobileParty, Watch> _watches = new();
    private int _paths, _failures, _clamps;

    public NavmeshDiagnosticsCampaignBehavior(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<NavmeshDiagnosticsCampaignBehavior>();
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, _ => LogMap());
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, Scan);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, Summarize);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void LogMap()
    {
        var scene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
        var invalid = Campaign.Current.Models.PartyNavigationModel
            .GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType.Default);
        _logger.Info($"navmesh map scene={scene.GetName()} navalDlc={!CampaignNavigationSelector.IsActive} " +
                     $"navmeshCrc={scene.GetNavigationMeshCRC()} sceneXmlCrc={scene.GetSceneXMLCRC()} " +
                     $"invalidLandTerrain=[{string.Join(",", invalid)}]");
    }

    private void Scan()
    {
        var counts = NavmeshCounters.Take();
        foreach (var c in counts.Values)
        {
            _paths += c.Paths;
            _failures += c.Failures;
            _clamps += c.Clamps;
        }

        foreach (var party in MobileParty.All)
        {
            if (!party.IsActive || party.IsMainParty || party.IsTransitionInProgress) continue;
            counts.TryGetValue(party, out var c);
            if (!_watches.TryGetValue(party, out var watch))
                _watches[party] = watch = new Watch { Position = party.Position };
            CheckTerrain(party, watch, c);
            CheckStill(party, watch, c);
            CheckPaths(party, watch, c);
        }
    }

    // Fast forward can step a party across a bad face for an hour; only a party that stays is reported.
    private void CheckTerrain(MobileParty party, Watch watch, NavmeshCounters.Counts? c)
    {
        var face = party.CurrentNavigationFace;
        bool valid = party.CurrentSettlement != null;
        if (!valid && face.IsValid())
        {
            var terrain = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(face);
            // A party on a bridge deck resolves to the under-bridge face beneath it, as in vanilla.
            valid = terrain == TerrainType.UnderBridge || terrain != 0 && Campaign.Current.Models.PartyNavigationModel
                .IsTerrainTypeValidForNavigationType(terrain, party.NavigationCapability);
        }
        if (valid && face.IsValid() && party.CurrentSettlement == null)
        {
            watch.LastValid = party.Position;
            watch.HasLastValid = true;
        }
        if (!Persists(!valid, ref watch.InvalidHours)) return;
        _logger.Warn($"navmesh invalid-terrain hours={watch.InvalidHours} {Describe(party, c)}");
        // Searches from these faces (mountains, rivers) fail, so the party never walks off them. The native
        // nearest-face search faults when its start face is of an excluded terrain type, so go back instead.
        if (!watch.HasLastValid || party.CurrentSettlement != null || party.MapEvent != null ||
            party.BesiegedSettlement != null || party.AttachedTo != null) return;
        Nudge(party, watch.LastValid, "invalid-terrain");
    }

    private void CheckStill(MobileParty party, Watch watch, NavmeshCounters.Counts? c)
    {
        bool moving = party.PartyMoveMode != MoveModeType.Hold && party.MapEvent == null &&
                      party.CurrentSettlement == null && party.AttachedTo == null &&
                      party.BesiegedSettlement == null && party.MoveTargetPoint.IsValid() &&
                      party.Position.Distance(party.MoveTargetPoint) > TargetDistance;
        bool still = moving && party.Position.Distance(watch.Position) < StillDistance;
        watch.Position = party.Position;
        if (!still)
        {
            if (watch.StillHours >= StuckHours)
                _logger.Info($"navmesh unstuck party={party.StringId} afterHours={watch.StillHours} pos={Format(party.Position)}");
            watch.StillHours = 0;
            return;
        }
        watch.StillHours++;
        if (watch.StillHours == StuckHours || watch.StillHours % 24 == 0)
            _logger.Warn($"navmesh stuck hours={watch.StillHours} {Describe(party, c)}");
        // A path step that clips a navmesh hole lands on no face, so vanilla refuses the move every tick
        // and, with an unchanged target, never searches again. The face centre is clear of the hole edge.
        var face = party.CurrentNavigationFace;
        if (watch.StillHours < StuckHours || !face.IsValid()) return;
        // Around a sharp hole corner the found path itself cuts the hole, and from the face centre the party
        // walks straight back into it. Its next path point lies past the corner.
        if (PathMode(party) && party.PathBegin < party.Path.Size)
        {
            var next = new CampaignVec2(party.Path[party.PathBegin], !party.IsCurrentlyAtSea);
            if (next.Face.IsValid() && party.Position.Distance(next) < MaxPathNudge)
            {
                Nudge(party, next, "stuck-path");
                return;
            }
        }
        Nudge(party, new CampaignVec2(Campaign.Current.MapSceneWrapper.GetNavigationMeshCenterPosition(face),
            !party.IsCurrentlyAtSea), "stuck");
    }

    // Moves the party and makes its next AI move search a fresh path from there.
    private void Nudge(MobileParty party, CampaignVec2 to, string reason)
    {
        if (!to.IsValid() || !to.Face.IsValid()) return;
        _logger.Warn($"navmesh nudge reason={reason} party={party.StringId} from={Format(party.Position)} to={Format(to)} face={Face(to)}");
        party.Position = to;
        party.PathLastFace = PathFaceRecord.NullFaceRecord;
        if (_watches.TryGetValue(party, out var watch)) watch.Position = to;
    }

    private void CheckPaths(MobileParty party, Watch watch, NavmeshCounters.Counts? c)
    {
        bool failing = c != null && c.Failures >= MinFailures && c.Failures * 10 >= c.Paths * 9;
        if (Persists(failing, ref watch.FailingHours))
            _logger.Warn($"navmesh path-failures hours={watch.FailingHours} {Describe(party, c)}");
    }

    // True on the hour a condition reaches StuckHours, then once a day while it lasts.
    private static bool Persists(bool condition, ref int hours)
    {
        hours = condition ? hours + 1 : 0;
        return hours == StuckHours || hours > 0 && hours % 24 == 0;
    }

    private void Summarize()
    {
        int stuck = _watches.Count(w => w.Value.StillHours >= StuckHours);
        _logger.Info($"navmesh daily date=\"{TaleWorlds.CampaignSystem.CampaignTime.Now}\" parties={MobileParty.All.Count} stuck={stuck} " +
                     $"pathSearches={_paths} pathFailures={_failures} shoreClamps={_clamps}");
        _paths = _failures = _clamps = 0;
        foreach (var party in _watches.Keys.Where(p => !p.IsActive).ToList()) _watches.Remove(party);
    }

    private static string Describe(MobileParty party, NavmeshCounters.Counts? c)
    {
        var target = party.MoveTargetPoint;
        return $"party={party.StringId} name=\"{party.Name}\" pos={Format(party.Position)} face={Face(party.Position)} " +
               $"atSea={party.IsCurrentlyAtSea} nav={party.NavigationCapability} desired={party.DesiredAiNavigationType} " +
               $"move={party.PartyMoveMode} default={party.DefaultBehavior} short={party.ShortTermBehavior} " +
               $"target={Format(target)} targetFace={Face(target)} targetSettlement={party.TargetSettlement?.StringId} " +
               $"targetParty={party.TargetParty?.StringId} dist={party.Position.Distance(target).ToString("F2", CultureInfo.InvariantCulture)} " +
               $"pathMode={PathMode(party)} pathNotFound={PathNotFound(party)} " +
               $"hourPaths={c?.Paths ?? 0} hourFailures={c?.Failures ?? 0} hourClamps={c?.Clamps ?? 0}";
    }

    private static string Format(CampaignVec2 position) =>
        position.X.ToString("F2", CultureInfo.InvariantCulture) + "," + position.Y.ToString("F2", CultureInfo.InvariantCulture);

    private static string Face(CampaignVec2 position)
    {
        var face = position.Face;
        if (!face.IsValid()) return "none";
        var terrain = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(face);
        return $"{face.FaceIndex}:{terrain}({(int)terrain})";
    }
}

/// <summary>Counts each party's path searches and failures for <see cref="NavmeshDiagnosticsCampaignBehavior"/>.</summary>
public class CountPathSearchesPatch : IPatch
{
    public MethodInfo? TargetMethod => AccessTools.Method(typeof(MobileParty), "ComputePath",
        new[] { typeof(CampaignVec2), typeof(MobileParty.NavigationType), typeof(bool) });

    public MethodInfo? PatchMethod => AccessTools.Method(typeof(CountPathSearchesPatch), nameof(Postfix));

    public PatchType PatchType => PatchType.Postfix;

    // A search that SkipKnownDeadEndsPatch answered without searching is not counted.
    private static void Postfix(MobileParty __instance, bool __result, bool __runOriginal)
    {
        if (__runOriginal)
        {
            NavmeshCounters.Path(__instance, __result);
        }
    }
}
