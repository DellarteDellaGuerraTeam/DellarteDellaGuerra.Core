using DellarteDellaGuerra.Domain.SiegeTactics.Port;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The ladder lanes' wall caps' numbers in use. SquareMetresPerMan and LadderTopRadius come from the
/// configuration (see WallCapLimits) the first time a siege asks; the caps can be changed for the
/// rest of the game with dadg.wall_cap, where 0 turns a cap off. 3.5 m2 a man puts about 14 a side on
/// Framlingham's cramped left lane.
///
/// The rest is fixed. 40 a side at most: with men on their way counted, Lincoln's lanes held 40 and
/// fell for 53 attackers against 95 uncapped (run 89); in every scene since, the space cap was lower.
/// An attacker counts only while a defender is within FightRadius; defenders count within WallRadius
/// of the lane's defence point; both within WallHeightBand of the wall walk's height.
/// </summary>
public class WallCapSettings
{
    private const int MaxMenOnWall = 40;

    public WallCapSettings(IWallCapConfiguration wallCapConfiguration)
    {
        var limits = wallCapConfiguration.WallCapLimits;
        SquareMetresPerMan = limits.SquareMetresPerMan;
        DefenderSquareMetresPerMan = limits.DefenderSquareMetresPerMan;
        LadderTopRadius = limits.LadderTopRadius;
    }

    public int AttackerCap { get; set; } = MaxMenOnWall;

    public int DefenderCap { get; set; } = MaxMenOnWall;

    public float SquareMetresPerMan { get; set; }

    public float DefenderSquareMetresPerMan { get; set; }

    public float LadderTopRadius { get; }

    public float FightRadius => 6f;

    public float WallRadius => 15f;

    public float WallHeightBand => 2.5f;
}
