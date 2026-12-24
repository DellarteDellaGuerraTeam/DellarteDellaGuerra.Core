using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.Diplomacy.Port;

namespace DellarteDellaGuerra.Domain.Diplomacy
{
    /// <summary>
    /// The kingdoms that stay at war with each other for as long as both exist. Their quarrel is over
    /// a crown only one of them can wear, so no vote, offer or barter makes peace between them.
    /// </summary>
    public sealed class ConstantWarPolicy
    {
        private readonly IReadOnlyList<ConstantWar> _constantWars;

        public ConstantWarPolicy(IConstantWarRepository constantWarRepository)
        {
            _constantWars = constantWarRepository.LoadConstantWars();
        }

        public bool AreAtConstantWar(string kingdomId, string otherKingdomId) =>
            _constantWars.Any(constantWar =>
                (constantWar.KingdomId == kingdomId && constantWar.OtherKingdomId == otherKingdomId) ||
                (constantWar.KingdomId == otherKingdomId && constantWar.OtherKingdomId == kingdomId));
    }
}
