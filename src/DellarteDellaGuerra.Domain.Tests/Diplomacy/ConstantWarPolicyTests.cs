using DellarteDellaGuerra.Domain.Diplomacy;
using DellarteDellaGuerra.Domain.Diplomacy.Port;

namespace DellarteDellaGuerra.Domain.Tests.Diplomacy
{
    public class ConstantWarPolicyTests
    {
        private readonly ConstantWarPolicy _constantWarPolicy = new ConstantWarPolicy(
            new FakeConstantWarRepository(new ConstantWar("kingdom_lancaster", "kingdom_york")));

        [Fact]
        public void AreAtConstantWar_ThePairAsListed_True()
        {
            Assert.True(_constantWarPolicy.AreAtConstantWar("kingdom_lancaster", "kingdom_york"));
        }

        [Fact]
        public void AreAtConstantWar_ThePairTheOtherWayRound_True()
        {
            Assert.True(_constantWarPolicy.AreAtConstantWar("kingdom_york", "kingdom_lancaster"));
        }

        [Fact]
        public void AreAtConstantWar_OneOfThePairAgainstAThirdKingdom_False()
        {
            Assert.False(_constantWarPolicy.AreAtConstantWar("kingdom_york", "kingdom_scotland"));
        }

        [Fact]
        public void AreAtConstantWar_AKingdomAgainstItself_False()
        {
            Assert.False(_constantWarPolicy.AreAtConstantWar("kingdom_york", "kingdom_york"));
        }

        [Fact]
        public void AreAtConstantWar_NoPairListed_False()
        {
            var noConstantWars = new ConstantWarPolicy(new FakeConstantWarRepository());

            Assert.False(noConstantWars.AreAtConstantWar("kingdom_lancaster", "kingdom_york"));
        }

        private class FakeConstantWarRepository : IConstantWarRepository
        {
            private readonly IReadOnlyList<ConstantWar> _constantWars;

            public FakeConstantWarRepository(params ConstantWar[] constantWars)
            {
                _constantWars = constantWars;
            }

            public IReadOnlyList<ConstantWar> LoadConstantWars() => _constantWars;
        }
    }
}
