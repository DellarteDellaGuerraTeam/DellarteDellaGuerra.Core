namespace DellarteDellaGuerra.Domain.PrisonBreak.Noise
{
    public enum Gait
    {
        Running,
        Walking,
        CrouchRunning,
        CrouchWalking,
        Other
    }

    /// <summary>One agent's movement as a listener hears it.</summary>
    public readonly struct Footstep
    {
        public Footstep(bool isMoving, float speedRatio, Gait gait, float distance, bool isTouching, int roguery,
            float equipmentStealthBonus)
        {
            IsMoving = isMoving;
            SpeedRatio = speedRatio;
            Gait = gait;
            Distance = distance;
            IsTouching = isTouching;
            Roguery = roguery;
            EquipmentStealthBonus = equipmentStealthBonus;
        }

        public bool IsMoving { get; }

        /// <summary>Average speed over the agent's top forward speed.</summary>
        public float SpeedRatio { get; }

        public Gait Gait { get; }

        /// <summary>Metres between the listener's and the agent's eyes.</summary>
        public float Distance { get; }

        /// <summary>Close enough to bump into the listener.</summary>
        public bool IsTouching { get; }

        public int Roguery { get; }

        public float EquipmentStealthBonus { get; }
    }
}
