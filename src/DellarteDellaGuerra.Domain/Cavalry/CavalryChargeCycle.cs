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
        private const float HaltedSpeedRatio = 0.15f;
        private const float MinimumWithdrawSeconds = 4f;
        private const float MinimumHaltedSeconds = 2f;
        private const float MaximumWithdrawSeconds = 20f;
        /// <summary>How close an enemy may come to a reforming formation before it charges at once.</summary>
        public const float EnemyNearDistance = 50f;

        private const float ReadyRatio = 0.6f;
        private const float SettledSpeedRatio = 0.25f;
        private const float MinimumReformSeconds = 1f;
        private const float MaximumReformSeconds = 4f;

        private float? _contactSince;
        private float? _haltedSince;
        private float _phaseSince;

        public CavalryChargePhase Phase { get; private set; } = CavalryChargePhase.Charging;

        /// <summary>Seconds the current charge has been in contact, or 0 when it is not.</summary>
        public float ContactSeconds(float time) => _contactSince.HasValue ? time - _contactSince.Value : 0f;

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
                _haltedSince = null;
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

        // The ride-out ends once half the riders are clear. A formation that has come to a halt short of
        // that (blocked, or held back by the map edge) is clear enough: standing still is the one thing
        // it must not do. A formation wheeling round slows for a moment too, so only a halt that lasts
        // counts.
        private CavalryChargePhase AfterWithdrawing(CavalryChargeSituation situation)
        {
            var withdrawing = situation.Time - _phaseSince;
            var halfOut = situation.RunUpRatio >= HalfOutRatio;
            var halted = HaltedFor(situation) >= MinimumHaltedSeconds && withdrawing >= MinimumWithdrawSeconds;

            return halfOut || halted || withdrawing >= MaximumWithdrawSeconds
                ? CavalryChargePhase.Reforming
                : CavalryChargePhase.Withdrawing;
        }

        private float HaltedFor(CavalryChargeSituation situation)
        {
            if (situation.SpeedRatio >= HaltedSpeedRatio)
            {
                _haltedSince = null;
                return 0f;
            }

            _haltedSince ??= situation.Time;
            return situation.Time - _haltedSince.Value;
        }

        // A brief turn for most of the stragglers to come out, never a halt: parked horsemen are what
        // pursuing infantry catches, so any enemy coming near sends them in at once. A formation that has
        // all but stopped has no stragglers left to wait for.
        private CavalryChargePhase AfterReforming(CavalryChargeSituation situation)
        {
            var reforming = situation.Time - _phaseSince;
            var ready = situation.RunUpRatio >= ReadyRatio && reforming >= MinimumReformSeconds;
            var settled = situation.SpeedRatio < SettledSpeedRatio;

            return ready || settled || situation.EnemyNear || reforming >= MaximumReformSeconds
                ? CavalryChargePhase.Charging
                : CavalryChargePhase.Reforming;
        }
    }
}
