namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// Whether the enemy is broken: fewer than <see cref="BrokenShare"/> of the most fighters it ever had
    /// are still fighting, the dead and the routing counted out. Cavalry then stop charging in cycles
    /// and run down the survivors.
    /// </summary>
    public sealed class EnemyStrength
    {
        public const float BrokenShare = 0.15f;

        private int _mostFighting;
        private int _fighting;

        // shortcut: the most fighters seen stands in for the starting strength, so reserves still
        // waiting to spawn are not counted; read the spawn logic's totals if that matters.
        public void Observe(int fighting)
        {
            _fighting = fighting;

            if (fighting > _mostFighting)
            {
                _mostFighting = fighting;
            }
        }

        public bool IsBroken => _mostFighting > 0 && _fighting < _mostFighting * BrokenShare;
    }
}
