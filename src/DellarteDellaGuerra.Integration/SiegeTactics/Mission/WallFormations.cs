using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// One defender formation per ladder lane holding its wall walk: the lane's infantry on the wall,
/// never more than the cap (WallCapMissionLogic fills it). The game's AI does not control it, so the
/// siege AI neither merges it, splits it nor gives it orders; its places, a line along the walk facing
/// out, all lie on the walk. Coventry's two wall formations kept their men and stood on the walk from
/// deployment to the gates falling (run 17), where the lane formation's own places, set by the AI, lay
/// in the court below (run 7).
///
/// The defenders hold all eight regular formations in a big siege, so a wall formation takes the
/// smallest one and moves its few men into the biggest formation of their side (Coventry: 3 to 7 men).
/// </summary>
public class WallFormations
{
    private const float LineWidthMetres = 26f;
    // Left short of the walk's ends, so that the end men's places stay on it.
    private const float WalkEndMetres = 1f;
    // The front rank stands this far in from the walk's outer edge, the parapet.
    private const float ParapetMetres = 0.6f;
    private const float WalkDepthReach = 6f;
    // A line spans a short break in the walk: two ranks hold more places than the cap's men, so the
    // few places over a tower door cost none of them a place. Held to the unbroken stretch, Coventry's
    // left line stood 18.5 m long, 40 men packed 19-24 within 4 m of one (run 37).
    private const float BridgedGapMetres = 2.5f;
    // One man a metre of the line, one rank: Coventry's stone walk is about 2.5 m wide, and two ranks of
    // 40 on it stood as one dense mass from above (run 39 screenshots).
    private const float MetresPerMan = 1f;

    private readonly WallSpace _wallSpace = new();
    // Each wall formation's width: its walk's unbroken stretch, at most LineWidthMetres.
    private readonly Dictionary<Formation, float> _widthOf = new();

    private readonly Dictionary<FormationAI.BehaviorSide, Formation> _formationOfLane = new();
    // Shoulder to shoulder: at Line's own spacing (2) a man takes about 1.3 m of the line, so 40 men
    // stood in 4 ranks 5.4 m deep on Coventry's 4 m walk; the rear ranks' places fell to the street
    // below, those men walked down, and the rest bunched by the ladder tops, 18-32 men within 4 m of
    // one (runs 29-30). At 0 a man takes about 0.6 m and all 40 stand in one rank along the walk.
    private const int WallSpacing = 0;
    private const int SpareMen = 8;

    /// <summary>
    /// How many men the lane's wall line holds, one rank along its walk; the lane's other men wait
    /// behind the barricades. Without a wall formation, the cap.
    /// </summary>
    public int PlacesOf(FormationAI.BehaviorSide side, int cap)
    {
        return Of(side) is { } formation && _widthOf.TryGetValue(formation, out var width)
            ? Math.Min(cap, (int)(width / MetresPerMan))
            : cap;
    }

    /// <summary>
    /// How many men the lane's wall formation holds: its places and a few spares in a short rank
    /// behind them, who step into a gap at once. Filled to its places alone, Coventry's left line held
    /// 11-13 of its 23 under the attackers' arrows before a ladder was up, each fallen man's
    /// replacement 25 s on his way from the barricades, and the first climbers took the walk (run 57).
    /// </summary>
    public int MenOf(FormationAI.BehaviorSide side, int cap)
    {
        return Math.Min(cap, PlacesOf(side, cap) + SpareMen);
    }

    public bool IsWallFormation(Formation? formation)
    {
        return formation != null && _formationOfLane.ContainsValue(formation);
    }

    public Formation? Of(FormationAI.BehaviorSide side)
    {
        return _formationOfLane.TryGetValue(side, out var formation) ? formation : null;
    }

    /// <summary>The lane's wall formation, made and ordered onto the wall walk the first time.</summary>
    public Formation? Raise(SiegeLane lane, Team team, Vec3 wall, Vec2 inside, float drop)
    {
        if (_formationOfLane.TryGetValue(lane.LaneSide, out var formation))
        {
            KeepInLine(formation);
            return formation;
        }

        formation = FreeFormation(team);

        if (formation == null)
        {
            return null;
        }

        // The line stands on the walk's unbroken stretch through the wall point: Coventry's left walk is
        // broken at a tower door, and the line's places over the break sent its men to rear ranks below
        // the wall, five ranks deep (run 32).
        var mission = TaleWorlds.MountAndBlade.Mission.Current;
        var outward = Outward(lane, wall, inside);
        var ladderFaces = new HashSet<int>(mission.ActiveMissionObjects.OfType<SiegeLadder>().Select(ladder => ladder.OnWallNavMeshId));
        var stretch = _wallSpace.StretchAlong(mission.Scene, wall, outward.LeftVec(), LineWidthMetres / 2f + WalkEndMetres, drop, ladderFaces,
            BridgedGapMetres);
        var width = MathF.Min(LineWidthMetres, MathF.Max(stretch.Length - 2f * WalkEndMetres, 4f));
        _widthOf[formation] = width;
        // The order position is the front rank's middle and the ranks stand behind it, inward: on the
        // wall point, Coventry's left line had its second rank 1.5 m in, off the walk, and 14 of its 40
        // men had no place, filed in a column down to the street (run 34). The front rank stands by the
        // parapet, so that the walk's whole depth lies behind it.
        var toParapet = _wallSpace.ReachAlong(mission.Scene, stretch.Middle, outward, WalkDepthReach, drop, ladderFaces);
        var front = stretch.Middle + (outward * MathF.Max(0f, toParapet - ParapetMetres)).ToVec3();

        formation.SetControlledByAI(false, enforceNotSplittableByAI: true);
        formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
        formation.SetPositioning(null, null, WallSpacing);
        formation.SetFormOrder(FormOrder.FormOrderCustom(width));
        formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(outward));
        formation.SetMovementOrder(MovementOrder.MovementOrderMove(new WorldPosition(mission.Scene, UIntPtr.Zero, front, false)));
        _formationOfLane[lane.LaneSide] = formation;

        return formation;
    }

    // Puts the line back if anything changes its arrangement or spacing. A shield wall, not a line:
    // in a line the men by a ladder top left their places to swarm the first climbers, up to 29
    // defenders within 4 m of one man against 2-4 attackers (Coventry, run 35).
    private void KeepInLine(Formation formation)
    {
        if (formation.ArrangementOrder.OrderEnum != ArrangementOrder.ArrangementOrderEnum.ShieldWall)
        {
            formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
        }

        if (formation.UnitSpacing != WallSpacing)
        {
            formation.SetPositioning(null, null, WallSpacing);
        }

        // The width keeps its men a rank, not its metres: tightened after it was set, 40 men stood
        // 12.9 m wide in 4-5 ranks (run 31).
        if (_widthOf.TryGetValue(formation, out var width) && formation.Arrangement.RankCount > 1 && formation.Width < width - 1f)
        {
            formation.SetFormOrder(FormOrder.FormOrderCustom(width));
        }
    }

    /// <summary>
    /// Keeps the lane's wall formation to the cap and to infantry: reinforcements the game spawns into
    /// its formation class would join it otherwise. The men over go to the lane's biggest formation.
    /// </summary>
    public void Trim(SiegeLane lane, Team? team, Vec3 wall, int cap, Func<Agent, bool> isInfantry)
    {
        if (Of(lane.LaneSide) is not { } formation || team == null)
        {
            return;
        }

        var members = new List<Agent>();
        formation.ApplyActionOnEachUnit(agent => members.Add(agent));
        var over = members.Where(agent => !isInfantry(agent))
            .Concat(members.Where(isInfantry).OrderBy(agent => agent.Position.DistanceSquared(wall)).Skip(cap))
            .ToList();
        var lanesBiggest = team.FormationsIncludingEmpty
            .Where(other => other.CountOfUnits > 0 && other.AI.Side == lane.LaneSide && !IsWallFormation(other))
            .OrderByDescending(other => other.CountOfUnits)
            .FirstOrDefault();

        if (lanesBiggest == null)
        {
            return;
        }

        foreach (var agent in over)
        {
            agent.Formation = lanesBiggest;
        }
    }

    /// <summary>For the log: the lane's wall formation, its men, and how many stand on the wall.</summary>
    public string Describe(FormationAI.BehaviorSide side, Func<Vec3, bool> isOnWall)
    {
        if (Of(side) is not { } formation)
        {
            return "none";
        }

        var men = new List<Agent>();
        formation.ApplyActionOnEachUnit(agent => men.Add(agent));
        var onWall = men.Count(agent => isOnWall(agent.Position));
        var spread = men.Count == 0 ? "" :
            $" x{men.Min(agent => agent.Position.x):F0}..{men.Max(agent => agent.Position.x):F0} y{men.Min(agent => agent.Position.y):F0}..{men.Max(agent => agent.Position.y):F0}";
        var direction = formation.Direction;
        return $"{formation.FormationIndex}x{formation.CountOfUnits}/onWall={onWall} unplaced={formation.Arrangement.GetUnpositionedUnits()?.Count ?? 0} at=({formation.OrderPosition.x:F0},{formation.OrderPosition.y:F0}) ordered={(_widthOf.TryGetValue(formation, out var ordered) ? ordered : 0f):F1} arrangement={formation.ArrangementOrder.OrderEnum} spacing={formation.UnitSpacing} width={formation.Width:F1} depth={formation.Depth:F1} ranks={formation.Arrangement.RankCount} " +
               $"facing=({direction.x:F2},{direction.y:F2}){spread}";
    }

    public void Clear()
    {
        _formationOfLane.Clear();
        _widthOf.Clear();
    }

    // Over the wall: square to the run of the wall at the defence point nearest the wall point, away
    // from the lane's reserve in the court.
    private static Vec2 Outward(SiegeLane lane, Vec3 wall, Vec2 inside)
    {
        var along = lane.DefensePoints
            .OrderBy(point => point.MiddleFrame.Origin.AsVec2.Distance(wall.AsVec2))
            .First()
            .MiddleFrame.Rotation.s.AsVec2.Normalized();
        var outward = new Vec2(along.y, -along.x);

        return outward.DotProduct(wall.AsVec2 - inside) < 0f ? -outward : outward;
    }

    // An empty regular formation, or else the smallest one, its men moved into the biggest formation
    // of their side.
    private Formation? FreeFormation(Team team)
    {
        var regular = team.FormationsIncludingEmpty
            .Where(formation => formation.FormationIndex < FormationClass.NumberOfRegularFormations && !IsWallFormation(formation))
            .ToList();
        var empty = regular.FirstOrDefault(formation => formation.CountOfUnits == 0);

        if (empty != null)
        {
            return empty;
        }

        var smallest = regular.OrderBy(formation => formation.CountOfUnits).FirstOrDefault();
        var others = regular.Where(formation => formation != smallest).OrderByDescending(formation => formation.CountOfUnits).ToList();
        var target = others.FirstOrDefault(formation => formation.AI.Side == smallest?.AI.Side) ?? others.FirstOrDefault();

        if (smallest == null || target == null)
        {
            return null;
        }

        var men = new List<Agent>();
        smallest.ApplyActionOnEachUnit(agent => men.Add(agent));

        foreach (var agent in men)
        {
            agent.Formation = target;
        }

        return smallest.CountOfUnits == 0 ? smallest : null;
    }
}
