using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// For the wall cap's log: the biggest crowd on a lane's wall walk, the most men of both sides within
/// CrowdMetres of one man there, how many of each side are in it, how many of its defenders are of
/// the lane's wall formation, and how far it stands from the nearest ladder top.
/// </summary>
public class WallCrowdReport
{
    private const float CrowdMetres = 4f;
    // A pile: two ranks shoulder to shoulder hold about 9 men within 2 m of one; a blob holds far more.
    private const float PileMetres = 2f;

    public string Describe(List<Agent> onWall, IEnumerable<Vec3> ladderTops, Formation? wallFormation)
    {
        Agent? middle = null;
        var crowd = new List<Agent>();

        foreach (var agent in onWall)
        {
            var around = onWall.Where(other => other.Position.Distance(agent.Position) <= CrowdMetres).ToList();

            if (around.Count > crowd.Count)
            {
                crowd = around;
                middle = agent;
            }
        }

        if (middle == null)
        {
            return "crowd=0";
        }

        var attackers = crowd.Count(agent => agent.Team?.Side == BattleSideEnum.Attacker);
        var defenders = crowd.Count - attackers;
        var ofTheWallFormation = crowd.Count(agent => agent.Formation == wallFormation && wallFormation != null);
        var tops = ladderTops.ToList();
        var toTop = tops.Count > 0 ? tops.Min(top => top.AsVec2.Distance(middle.Position.AsVec2)) : -1f;

        var pile = onWall.Max(agent => onWall.Count(other => other.Position.Distance(agent.Position) <= PileMetres));

        return $"crowd={crowd.Count}(att{attackers}/def{defenders}/wallFormation{ofTheWallFormation})@({middle.Position.x:F0},{middle.Position.y:F0}) toLadderTop={toTop:F1} pile2m={pile}";
    }
}
