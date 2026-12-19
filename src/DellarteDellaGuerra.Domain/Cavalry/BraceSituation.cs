namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// What an infantry formation sees of the closest enemy cavalry formation at one check.
    /// - Distance runs between the two formations' median positions.
    /// - Cavalry speed is the cavalry formation's own speed in metres per second.
    /// - Heading is the cosine between the cavalry's direction of travel and the line from the cavalry
    ///   to the infantry: 1 when it rides straight at them, 0 or less when it rides past or away.
    /// </summary>
    public readonly struct BraceSituation
    {
        public BraceSituation(float time, float distanceToCavalry, float cavalrySpeed, float heading)
        {
            Time = time;
            DistanceToCavalry = distanceToCavalry;
            CavalrySpeed = cavalrySpeed;
            Heading = heading;
        }

        public float Time { get; }

        public float DistanceToCavalry { get; }

        public float CavalrySpeed { get; }

        public float Heading { get; }
    }
}
