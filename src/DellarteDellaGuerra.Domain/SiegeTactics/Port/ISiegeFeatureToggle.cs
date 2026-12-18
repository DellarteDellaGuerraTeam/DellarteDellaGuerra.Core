namespace DellarteDellaGuerra.Domain.SiegeTactics.Port
{
    public interface ISiegeFeatureToggle
    {
        /// <summary>Whether sieges use DADG's siege AI; off, they keep vanilla's.</summary>
        bool IsSiegeAiEnabled { get; }

        /// <summary>Whether the siege AI keeps each ladder lane's wall to its caps (see WallCapRule).</summary>
        bool AreWallCapsEnabled { get; }

        /// <summary>Whether sieges write their diagnostic lines (falls, ladders, melee, ladder-top trace) to the log.</summary>
        bool IsSiegeDiagnosticsEnabled { get; }
    }
}
