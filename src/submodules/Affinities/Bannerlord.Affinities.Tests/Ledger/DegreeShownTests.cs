using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class DegreeShownTests
{
    private const string Player = "player";
    private const string PlayerHero = "player-hero";

    private readonly Rig _rig = new();
    private readonly DegreeShown _degreeShown;

    public DegreeShownTests()
    {
        _rig.World.AddHouse(Player, PlayerHero);
        _rig.StandingLadder.Place(PlayerHero, Dignity.Baron, 0f);
        _degreeShown = new DegreeShown(
            _rig.DignityRoll, _rig.Affinity, new Names(new CampaignLookup(), _rig.ShireMap, new PlaceNames()));
    }

    [Fact]
    public void Of_IsAnEarl_ForABaronWhoseHouseHoldsACounty()
    {
        _rig.World.PeerageByClan[Player] = Dignity.Earl;

        Assert.Equal(Dignity.Earl, _degreeShown.Of(Player));
        Assert.Equal(Dignity.Baron, _rig.StandingLadder.RankOf(PlayerHero));
    }

    [Fact]
    public void Headline_NamesTheDegreeOfHisHouse_WhenItsTitleCountsAboveHisRung()
    {
        _rig.World.PeerageByClan[Player] = Dignity.Earl;

        Assert.Equal("Robert, earl, no lord's man", _degreeShown.Headline("Robert", Player));
    }

    [Fact]
    public void Headline_NamesHisRung_WhenHisHouseHoldsNoGreaterTitle()
    {
        _rig.World.PeerageByClan[Player] = Dignity.Baron;

        Assert.Equal("Robert, baron, no lord's man", _degreeShown.Headline("Robert", Player));
    }

    [Fact]
    public void Headline_NamesTheLordWhoseLiveryHeWears()
    {
        _rig.World.PeerageByClan[Player] = Dignity.Earl;
        new HouseBuilder(_rig).Retain(Player, "york");

        Assert.Equal("Robert, earl, of the affinity of york", _degreeShown.Headline("Robert", Player));
    }
}
