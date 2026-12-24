namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// What a cavalry formation sees at one AI tick.
    /// - Distance runs from the formation's average position to the target's median position.
    /// - Speed ratio is the formation's own speed over its top speed, so a formation milling about inside
    ///   an enemy block reads near zero even while its horses still move.
    /// - Run-up ratio is the share of the formation's riders who are out at the reform line, nearly
    ///   <see cref="CavalryChargeCycle.WithdrawDistance"/> from the target.
    /// - Enemy near means some enemy stands within <see cref="CavalryChargeCycle.EnemyNearDistance"/> of
    ///   the formation's average position, whichever enemy formation it belongs to.
    /// </summary>
    public readonly struct CavalryChargeSituation
    {
        public CavalryChargeSituation(float time, float distanceToTarget, float speedRatio, bool targetIsMounted,
            float runUpRatio, bool enemyNear, float rideOutReach)
        {
            Time = time;
            DistanceToTarget = distanceToTarget;
            SpeedRatio = speedRatio;
            TargetIsMounted = targetIsMounted;
            RunUpRatio = runUpRatio;
            EnemyNear = enemyNear;
            RideOutReach = rideOutReach;
        }

        public float Time { get; }

        public float DistanceToTarget { get; }

        public float SpeedRatio { get; }

        public bool TargetIsMounted { get; }

        public float RunUpRatio { get; }

        public bool EnemyNear { get; }

        /// <summary>How far the formation could ride out from the target over clear ground.</summary>
        public float RideOutReach { get; }
    }
}
