using System.Collections.Generic;
using DellarteDellaGuerra.Integration.SiegeTactics.Mission;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.SiegeTactics;

/// <summary>Sets the wall caps of the experiment (see WallCapRule) from the console, in a siege.</summary>
public class WallCapCommands
{
    [CommandLineFunctionality.CommandLineArgumentFunction("wall_cap", "dadg")]
    public static string WallCap(List<string> args)
    {
        var wallCap = TaleWorlds.MountAndBlade.Mission.Current?.GetMissionBehavior<WallCapMissionLogic>();

        if (wallCap == null)
        {
            return "Run it in a siege battle.";
        }

        if (args.Count != 2 || !int.TryParse(args[0], out var attackerCap) || !int.TryParse(args[1], out var defenderCap))
        {
            return "Usage: dadg.wall_cap <attackers per lane wall> <defenders per lane wall>; 0 turns a cap off.";
        }

        wallCap.SetCaps(attackerCap, defenderCap);
        return $"Wall caps: attackers {attackerCap}, defenders {defenderCap} per ladder lane wall (kept for later battles).";
    }
}
