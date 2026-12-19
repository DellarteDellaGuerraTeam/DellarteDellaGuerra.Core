namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// Whether an infantry formation halts to receive a cavalry charge. Spearmen and pikemen only brace
    /// while their line stands still, and vanilla's own brace in BehaviorTacticalCharge never takes
    /// effect, so AI infantry ran into every charge with its pikes unbraced.
    ///
    /// A formation halts once cavalry riding straight at it is a few seconds out. It keeps holding while
    /// the charge still comes on or the horsemen are in among it, and lets go once they ride off, or
    /// after <see cref="MaximumHoldSeconds"/> at most so it is never pinned to the spot.
    /// </summary>
    public sealed class InfantryBrace
    {
        /// <summary>The longest a formation holds for one charge.</summary>
        public const float MaximumHoldSeconds = 15f;

        private const float BraceSecondsOut = 6f;
        private const float BraceHeading = 0.5f;
        private const float KeepSecondsOut = 8f;
        private const float KeepHeading = 0.33f;
        private const float MinimumChargeSpeed = 3f;
        private const float InContactDistance = 15f;
        private const float RestAfterHoldSeconds = 3f;

        private float _holdingSince;
        private float? _restUntil;

        public bool IsHolding { get; private set; }

        public bool Advance(BraceSituation situation)
        {
            IsHolding = IsHolding ? KeepsHolding(situation) : StartsHolding(situation);
            return IsHolding;
        }

        private bool StartsHolding(BraceSituation situation)
        {
            if (_restUntil.HasValue && situation.Time < _restUntil.Value)
            {
                return false;
            }

            if (!IsChargingAt(situation, BraceSecondsOut, BraceHeading))
            {
                return false;
            }

            _holdingSince = situation.Time;
            return true;
        }

        // A hold that has run its course rests a moment before it can start again, so a formation the
        // horsemen keep circling still gets to fight back.
        private bool KeepsHolding(BraceSituation situation)
        {
            if (situation.Time - _holdingSince >= MaximumHoldSeconds)
            {
                _restUntil = situation.Time + RestAfterHoldSeconds;
                return false;
            }

            return IsChargingAt(situation, KeepSecondsOut, KeepHeading)
                   || situation.DistanceToCavalry <= InContactDistance;
        }

        private static bool IsChargingAt(BraceSituation situation, float secondsOut, float heading)
        {
            if (situation.CavalrySpeed < MinimumChargeSpeed || situation.Heading <= heading)
            {
                return false;
            }

            return situation.DistanceToCavalry / situation.CavalrySpeed <= secondsOut;
        }
    }
}
