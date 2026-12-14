namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The wall caps (see WallCapRule), changed with dadg.wall_cap; 0 is off. Attackers are uncapped:
/// capping them halved the climbs and made the wall fight slower, not smaller (run 79). Defenders
/// are capped at 40 a lane wall: Lincoln kept its uncapped pace while its largest lane's wall stayed
/// at 40 with the rest waiting below (run 86); 15 and 25 sped the assaults up.
/// </summary>
public class WallCapSettings
{
    public int AttackerCap { get; set; }

    public int DefenderCap { get; set; } = 40;
}
