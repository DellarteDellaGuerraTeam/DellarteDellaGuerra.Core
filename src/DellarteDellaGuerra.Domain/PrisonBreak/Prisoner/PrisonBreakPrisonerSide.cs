namespace DellarteDellaGuerra.Domain.PrisonBreak.Prisoner
{
    /// <summary>
    /// When the prisoner fights and whose side they are on. A freed prisoner fights beside the player while any guard
    /// is alarmed. They are on the player's side only while fighting, or once every guard is down: guards raise their
    /// alarm on seeing an enemy, so a prisoner on the player's side would be attacked on sight by the guards still
    /// standing.
    /// </summary>
    public sealed class PrisonBreakPrisonerSide
    {
        public bool ShouldFight(bool isFreed, bool isAnyGuardAlarmed) => isFreed && isAnyGuardAlarmed;

        public bool IsOnPlayerSide(bool isFreed, bool isFighting, bool areGuardsDown) =>
            isFreed && (isFighting || areGuardsDown);
    }
}
