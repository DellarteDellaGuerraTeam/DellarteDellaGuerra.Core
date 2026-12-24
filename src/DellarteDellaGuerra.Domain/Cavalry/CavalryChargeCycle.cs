namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// One cavalry formation's charge cycle. Native ChargeToTarget rides a formation through its target
    /// but turns it about 50 m out, too close for the horses to reach a gallop again, and it turns as a
    /// formation while the stragglers are still riding out. Here a formation that has passed through, or
    /// has bogged down in the melee, rides out to <see cref="WithdrawDistance"/>. It charges back only
    /// once most riders are out there: riders who got clear early and charged back alone rode into
    /// their own comrades still stuck in the enemy. A reforming formation charges at once if an enemy
    /// comes near.
    ///
    /// Fights against other horsemen are left alone: riding out of a cavalry melee only hands the enemy
    /// a free chase.
    /// </summary>
    public sealed class CavalryChargeCycle
    {
        /// <summary>How far from the target the formation reforms.</summary>
        public const float WithdrawDistance = 150f;

        private const float ContactDistance = 20f;
        private const float PassedThroughDistance = 35f;
        private const float StalledSpeedRatio = 0.3f;
        private const float MinimumStalledSeconds = 6f;
        private const float MaximumContactSeconds = 15f;

        /// <summary>Clear ground a formation needs around its target to ride out and charge back.</summary>
        private const float MinimumRideOutReach = 100f;

        /// <summary>The share of riders that must be out before the formation charges again.</summary>
        private const float AllOutRatio = 0.8f;

        /// <summary>How close an enemy may come to a reforming formation before it charges at once.</summary>
        public const float EnemyNearDistance = 50f;

        /// <summary>Below this share of riders out, a reforming formation rides out again.</summary>
        private const float DriftedOffRatio = 0.6f;

        private const float MinimumReformSeconds = 1f;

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
            // A cavalry melee, or a target among houses and clutter with no room to wheel, stays a melee.
            if (situation.TargetIsMounted || situation.RideOutReach < MinimumRideOutReach)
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

        // No time limit: one sent the free riders back in onto their stuck comrades.
        private CavalryChargePhase AfterWithdrawing(CavalryChargeSituation situation)
        {
            return situation.RunUpRatio >= AllOutRatio
                ? CavalryChargePhase.Reforming
                : CavalryChargePhase.Withdrawing;
        }

        // Another behaviour can take the formation mid-reform and scatter it, so drifted riders ride out again.
        private CavalryChargePhase AfterReforming(CavalryChargeSituation situation)
        {
            if (situation.EnemyNear)
            {
                return CavalryChargePhase.Charging;
            }

            if (situation.RunUpRatio < DriftedOffRatio)
            {
                return CavalryChargePhase.Withdrawing;
            }

            var reforming = situation.Time - _phaseSince;

            return situation.RunUpRatio >= AllOutRatio && reforming >= MinimumReformSeconds
                ? CavalryChargePhase.Charging
                : CavalryChargePhase.Reforming;
        }
    }
}
