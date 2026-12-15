using System.Collections.Generic;
using System.Globalization;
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

        var squareMetresPerMan = 3.5f;

        if (args.Count is < 2 or > 3 || !int.TryParse(args[0], out var attackerCap) || !int.TryParse(args[1], out var defenderCap) ||
            args.Count == 3 && !float.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out squareMetresPerMan))
        {
            return "Usage: dadg.wall_cap <most attackers per lane wall> <most defenders per lane wall> [m2 of wall walk per man, both sides counted, default 3.5]; 0 turns a cap off.";
        }

        wallCap.SetCaps(attackerCap, defenderCap, squareMetresPerMan);
        return $"Wall caps: at most {attackerCap} attackers and {defenderCap} defenders per ladder lane wall, one man per {squareMetresPerMan:F1} m2 (kept for later battles).";
    }
}
