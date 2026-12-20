namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// One cavalry formation's charge cycle. Native ChargeToTarget rides a formation through its target
    /// but turns it about 50 m out, too close for the horses to reach a gallop again, and it turns as a
    /// formation while the stragglers are still riding out. Here a formation that has passed through, or
    /// has bogged down in the melee, rides out to <see cref="WithdrawDistance"/>. It charges back as
    /// soon as most riders have a run-up of <see cref="RunUpDistance"/>, after a few seconds at most,
    /// or at once if an enemy comes near.
    ///
    /// Fights against other horsemen are left alone: riding out of a cavalry melee only hands the enemy
    /// a free chase.
    /// </summary>
    public sealed class CavalryChargeCycle
    {
        /// <summary>How far from the target the formation reforms.</summary>
        public const float WithdrawDistance = 150f;

        /// <summary>How far from the target a rider must be to count as having a full run-up.</summary>
        public const float RunUpDistance = 100f;

        private const float ContactDistance = 20f;
        private const float PassedThroughDistance = 35f;
        private const float StalledSpeedRatio = 0.3f;
        private const float MinimumStalledSeconds = 6f;
        private const float MaximumContactSeconds = 15f;
        private const float HalfOutRatio = 0.5f;
        private const float MaximumWithdrawSeconds = 20f;
        /// <summary>How close an enemy may come to a reforming formation before it charges at once.</summary>
        public const float EnemyNearDistance = 50f;

        private const float ReadyRatio = 0.6f;
        private const float MinimumReformSeconds = 1f;
        private const float MaximumReformSeconds = 4f;

        private float? _contactSince;
        private float _phaseSince;

        public CavalryChargePhase Phase { get; private set; } = CavalryChargePhase.Charging;

        /// <summary>Seconds the current charge has been in contact, or 0 when it is not.</summary>
        public float ContactSeconds(float time) => _contactSince.HasValue ? time - _contactSince.Value : 0f;

        /// <summary>Starts over with a charge, as a fresh charge order does.</summary>
        public void Restart(float time)
        {
            Phase = CavalryChargePhase.Charging;
            _phaseSince = time;
            _contactSince = null;
        }

        public CavalryChargePhase Advance(CavalryChargeSituation situation)
        {
            var next = Phase switch
            {
                CavalryChargePhase.Charging => AfterCharging(situation),
                CavalryChargePhase.Withdrawing => AfterWithdrawing(situation),
                _ => AfterReforming(situation)
            };

            if (next != Phase)
            {
                Phase = next;
                _phaseSince = situation.Time;
                _contactSince = null;
            }

            return Phase;
        }

        private CavalryChargePhase AfterCharging(CavalryChargeSituation situation)
        {
            if (situation.TargetIsMounted)
            {
                _contactSince = null;
                return CavalryChargePhase.Charging;
            }

            if (situation.DistanceToTarget <= ContactDistance)
            {
                _contactSince ??= situation.Time;
            }

            if (!_contactSince.HasValue)
            {
                return CavalryChargePhase.Charging;
            }

            // Once a charge has reached its target, coming out the other side ends it, as does
            // bogging down or simply staying in the melee too long.
            var contact = situation.Time - _contactSince.Value;
            var passedThrough = situation.DistanceToTarget > PassedThroughDistance;
            var stalled = situation.SpeedRatio < StalledSpeedRatio && contact >= MinimumStalledSeconds;

            return passedThrough || stalled || contact >= MaximumContactSeconds
                ? CavalryChargePhase.Withdrawing
                : CavalryChargePhase.Charging;
        }

        // The ride-out ends once half the riders are clear. CavalryRideOut only picks reachable points,
        // so a formation that never gets there is a rare case the time limit covers.
        private CavalryChargePhase AfterWithdrawing(CavalryChargeSituation situation)
        {
            var withdrawing = situation.Time - _phaseSince;

            return situation.RunUpRatio >= HalfOutRatio || withdrawing >= MaximumWithdrawSeconds
                ? CavalryChargePhase.Reforming
                : CavalryChargePhase.Withdrawing;
        }

        // A brief turn for most of the stragglers to come out, never a halt: parked horsemen are what
        // pursuing infantry catches, so any enemy coming near sends them in at once.
        private CavalryChargePhase AfterReforming(CavalryChargeSituation situation)
        {
            var reforming = situation.Time - _phaseSince;
            var ready = situation.RunUpRatio >= ReadyRatio && reforming >= MinimumReformSeconds;

            return ready || situation.EnemyNear || reforming >= MaximumReformSeconds
                ? CavalryChargePhase.Charging
                : CavalryChargePhase.Reforming;
        }
    }
}
