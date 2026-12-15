namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// The anti-blob wall caps' numbers a player may set (see WallCapRule). Each lane's caps come from
    /// its wall's space at SquareMetresPerMan a man, both sides counted. Attackers count against their
    /// lane's cap while within LadderTopRadius of one of its ladder tops.
    /// </summary>
    public sealed class AntiBlobSettings
    {
        public AntiBlobSettings(float squareMetresPerMan, float ladderTopRadius)
        {
            SquareMetresPerMan = squareMetresPerMan;
            LadderTopRadius = ladderTopRadius;
        }

        public float SquareMetresPerMan { get; }

        public float LadderTopRadius { get; }
    }
}
