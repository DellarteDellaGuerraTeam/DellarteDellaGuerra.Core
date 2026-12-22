namespace DellarteDellaGuerra.Domain.SiegeTactics
{
    /// <summary>
    /// The ladder lanes' wall caps' numbers a player may set (see WallCapRule). Each lane's caps come
    /// from its wall's space at SquareMetresPerMan a man, both sides counted, and the defenders' cap at
    /// DefenderSquareMetresPerMan: denser, so that a town's wall holds out with 40 men a lane. Attackers
    /// count against their lane's cap while within LadderTopRadius of one of its ladder tops.
    /// </summary>
    public sealed class WallCapLimits
    {
        public WallCapLimits(float squareMetresPerMan, float defenderSquareMetresPerMan, float ladderTopRadius)
        {
            SquareMetresPerMan = squareMetresPerMan;
            DefenderSquareMetresPerMan = defenderSquareMetresPerMan;
            LadderTopRadius = ladderTopRadius;
        }

        public float SquareMetresPerMan { get; }

        public float DefenderSquareMetresPerMan { get; }

        public float LadderTopRadius { get; }
    }
}
