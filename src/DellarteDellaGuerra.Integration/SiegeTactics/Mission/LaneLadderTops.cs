using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>The tops of each ladder lane's ladders (see LadderTops), found once a mission.</summary>
public class LaneLadderTops
{
    private readonly LadderTops _ladderTops;
    private readonly Dictionary<FormationAI.BehaviorSide, List<Vec3>> _tops = new();
    private LadderFaceCentres? _faceCentres;

    public LaneLadderTops(LadderTops ladderTops)
    {
        _ladderTops = ladderTops;
    }

    public IReadOnlyList<Vec3> Of(SiegeLane lane)
    {
        if (!_tops.TryGetValue(lane.LaneSide, out var tops))
        {
            _faceCentres ??= new LadderFaceCentres(TaleWorlds.MountAndBlade.Mission.Current.Scene);
            tops = lane.PrimarySiegeWeapons.OfType<SiegeLadder>()
                .Select(ladder => _ladderTops.TopOf(ladder, _faceCentres))
                .Where(top => top != null)
                .Select(top => top!.Value)
                .ToList();
            _tops[lane.LaneSide] = tops;
        }

        return tops;
    }
}
