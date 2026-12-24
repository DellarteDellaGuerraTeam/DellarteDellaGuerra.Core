namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// Bills, poleaxes and halberds carry hooks and beaks to pull a man off his horse. DADG's crafted
    /// polearms lack vanilla's hook flag, and vanilla's chance needs about 30 damage against a knight's
    /// 5-9 a swing, so 50 knights killed 60 men-at-arms without losing one (2026-12-24 set-piece test).
    /// A rider whose horse has stopped among men on foot is pulled down by one polearm swing in five;
    /// a rider still moving is not.
    /// </summary>
    public sealed class HookDismount
    {
        public const float StalledSpeed = 3f;
        public const float Chance = 0.2f;

        public bool PullsOff(bool polearmSwingOnFoot, float horseSpeed, float roll) =>
            polearmSwingOnFoot && horseSpeed < StalledSpeed && roll < Chance;
    }
}
