using DellarteDellaGuerra.Domain.Navigation;
using DellarteDellaGuerra.Domain.Navigation.Port;

namespace DellarteDellaGuerra.Domain.Tests.Navigation;

public class LandMassesTests
{
    // Faces 0 and 1 go by Ayr and face 2 by Irvine, all on the mainland; face 3 goes by Kildonan on
    // Arran; face 4 is open sea with no entrance.
    private readonly FakeLandRoutes _fakeLandRoutes = new();

    [Fact]
    public void FacesGoingByEntrancesWithNoWayByLandAreApart()
    {
        var landMasses = new LandMasses(_fakeLandRoutes);

        Assert.True(landMasses.AreApart(0, 3));
        Assert.True(landMasses.AreApart(3, 2));
    }

    [Fact]
    public void FacesGoingByEntrancesJoinedByLandAreNotApart()
    {
        var landMasses = new LandMasses(_fakeLandRoutes);

        Assert.False(landMasses.AreApart(0, 2));
    }

    [Fact]
    public void FacesGoingByTheSameEntranceAreNotApart()
    {
        var landMasses = new LandMasses(_fakeLandRoutes);

        Assert.False(landMasses.AreApart(0, 1));
        Assert.False(landMasses.AreApart(3, 3));
    }

    [Fact]
    public void AFaceWithNoEntranceToGoByIsNotSaidToBeApart()
    {
        var landMasses = new LandMasses(_fakeLandRoutes);

        Assert.False(landMasses.AreApart(4, 3));
        Assert.False(landMasses.AreApart(0, 4));
    }

    [Fact]
    public void TheWayByLandIsNotAskedForFacesGoingByTheSameEntrance()
    {
        var landMasses = new LandMasses(_fakeLandRoutes);

        landMasses.AreApart(0, 1);

        Assert.Equal(0, _fakeLandRoutes.WaysAsked);
    }

    private sealed class FakeLandRoutes : ILandRoutes
    {
        private readonly string?[] _entrances = { "ayr", "ayr", "irvine", "kildonan", null };

        public int WaysAsked { get; private set; }

        public string? FindClosestEntrance(int face) => face >= 0 && face < _entrances.Length ? _entrances[face] : null;

        public bool HasWayByLand(string fromSettlementId, string toSettlementId)
        {
            WaysAsked++;

            return fromSettlementId != "kildonan" && toSettlementId != "kildonan";
        }
    }
}
