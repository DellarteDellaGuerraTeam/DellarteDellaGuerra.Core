namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// When the last defenders of a lost siege are killed off so that the battle can end. A siege
    /// ends only when the last defender is dead: the game never counts defenders as fleeing while
    /// they pull back inside the castle. A few stragglers nobody can reach keep it going for ever.
    /// Coventry, t1578: 2 defenders against 143 attackers, with none left to spawn. Every attacker
    /// targeted a fled archer on the gatehouse floor and stood 9 m above him, at the top of a
    /// navmesh link nobody could walk down. The other straggler was never even targeted.
    ///
    /// It applies once the defenders have no men left to spawn, and either:
    ///   - the few that are left are stragglers against a far larger army, or
    ///   - every one of them is fleeing.
    /// The attackers get 30 s to finish them as usual before they are killed off.
    /// </summary>
    public sealed class DefenderMopUpRule
    {
        private const int StragglerMen = 5;
        private const int ArmySizeRatio = 10;
        private const float SecondsBeforeMopUp = 30f;

        public bool IsLost(int defendersActive, int defendersToSpawn, int defendersFleeing, int attackersActive)
        {
            if (defendersActive == 0 || defendersToSpawn > 0)
            {
                return false;
            }

            var areStragglers = defendersActive <= StragglerMen && attackersActive >= defendersActive * ArmySizeRatio;
            var allFleeing = defendersFleeing == defendersActive;

            return areStragglers || allFleeing;
        }

        public bool ShouldMopUp(float secondsLost)
        {
            return secondsLost >= SecondsBeforeMopUp;
        }
    }
}
