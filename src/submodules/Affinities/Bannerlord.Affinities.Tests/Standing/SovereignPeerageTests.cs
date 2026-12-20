using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class SovereignPeerageTests
{
    private readonly Rig _rig = new();

    private SovereignPeerage Peerage() => new(_rig.World, _rig.World);

    private DignityRoll Roll() => new(_rig.Standings, _rig.World, Peerage());

    private SealIndentureUseCase Seal() =>
        new(_rig.Indentures, _rig.World, Roll(), _rig.Affinity, _rig.RetainingRules);

    private Suitors Suitors() =>
        new(_rig.World, _rig.World, _rig.Indentures, Seal(), _rig.RetainerWillingness, _rig.RetainingRules, Roll());

    private LordsRetainUseCase LordsRetain() =>
        new(_rig.Indentures, _rig.World, Seal(), Suitors(), _rig.GoodLordship, _rig.RetainingRules, _rig.OfficeRegister,
            Roll());

    [Fact]
    public void PeerageOf_IsKing_WhenTheHouseRulesARealmWithoutAnyTitle()
    {
        _rig.World.Sovereigns.Add("crown");

        Dignity? peerage = Peerage().PeerageOf("crown");

        Assert.Equal(Dignity.King, peerage);
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    public void PeerageOf_IsKing_WhenTheHouseRulesARealmWhateverTitleItHolds(Dignity title)
    {
        _rig.World.Sovereigns.Add("crown");
        _rig.World.PeerageByClan["crown"] = title;

        Dignity? peerage = Peerage().PeerageOf("crown");

        Assert.Equal(Dignity.King, peerage);
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    [InlineData(Dignity.King)]
    public void PeerageOf_IsWhatTheTitlesGive_WhenTheHouseRulesNoRealm(Dignity title)
    {
        _rig.World.PeerageByClan["house"] = title;

        Dignity? peerage = Peerage().PeerageOf("house");

        Assert.Equal(title, peerage);
    }

    [Fact]
    public void PeerageOf_IsNull_WhenTheHouseRulesNoRealmAndHoldsNoTitle()
    {
        Dignity? peerage = Peerage().PeerageOf("house");

        Assert.Null(peerage);
    }

    [Fact]
    public void PeerageOf_LeavesOtherHousesAlone_WhenOneHouseRulesARealm()
    {
        _rig.World.Sovereigns.Add("crown");
        _rig.World.PeerageByClan["duke"] = Dignity.Duke;

        Dignity? peerage = Peerage().PeerageOf("duke");

        Assert.Equal(Dignity.Duke, peerage);
    }

    [Fact]
    public void DignityRoll_ReadsAKing_WhenTheRulingHouseHoldsOnlyAnEarlsTitle()
    {
        new HouseBuilder(_rig).House("crown", Dignity.Earl);
        _rig.World.Sovereigns.Add("crown");

        Dignity dignity = Roll().Of("crown");

        Assert.Equal(Dignity.King, dignity);
    }

    [Fact]
    public void DignityRoll_ReadsAKing_WhenTheRulingHouseHoldsNoTitleAtAll()
    {
        new HouseBuilder(_rig).House("crown", Dignity.Gentleman);
        _rig.World.Sovereigns.Add("crown");

        Dignity dignity = Roll().Of("crown");

        Assert.Equal(Dignity.King, dignity);
    }

    [Fact]
    public void DignityRoll_ReadsTheEarl_WhenTheHouseRulesNoRealm()
    {
        new HouseBuilder(_rig).House("earl", Dignity.Earl);

        Dignity dignity = Roll().Of("earl");

        Assert.Equal(Dignity.Earl, dignity);
    }

    [Fact]
    public void Seal_RefusesALordNotGreater_WhenTheRetainerRulesARealmAndTheLordIsADuke()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("crown", Dignity.Earl);
        houses.House("duke", Dignity.Duke);
        _rig.World.Sovereigns.Add("crown");

        IndentureResult result = Seal().Execute("crown", "duke", 0f);

        Assert.Equal(IndentureResult.LordNotGreater, result);
        Assert.Null(_rig.Affinity.LordOf("crown"));
    }

    [Fact]
    public void Seal_AllowsTheDuke_WhenTheRetainerRulesNoRealm()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("earl", Dignity.Earl);
        houses.House("duke", Dignity.Duke);

        IndentureResult result = Seal().Execute("earl", "duke", 0f);

        Assert.Equal(IndentureResult.Sealed, result);
    }

    [Fact]
    public void Execute_NeverRetainsTheRuler_WhenADukeOfBetterNameIsInTheRealm()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("crown", Dignity.Earl);
        houses.House("duke", Dignity.Duke);
        _rig.World.RealmByClan["crown"] = "realm";
        _rig.World.RealmByClan["duke"] = "realm";
        _rig.World.Sovereigns.Add("crown");
        _rig.GoodLordshipLedger.Set("duke", 100);

        RetainingRound round = LordsRetain().Execute(new[] { "crown", "duke" }, null, 0f);

        Assert.DoesNotContain(round.Sealed, indenture => indenture.RetainerClanId == "crown");
        Assert.Null(_rig.Affinity.LordOf("crown"));
        Assert.Equal("crown", _rig.Affinity.LordOf("duke"));
    }

    [Fact]
    public void Execute_RetainsTheEarl_WhenADukeIsInTheRealmAndNoHouseRulesIt()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("earl", Dignity.Earl);
        houses.House("duke", Dignity.Duke);
        _rig.World.RealmByClan["earl"] = "realm";
        _rig.World.RealmByClan["duke"] = "realm";

        LordsRetain().Execute(new[] { "earl", "duke" }, null, 0f);

        Assert.Equal("duke", _rig.Affinity.LordOf("earl"));
    }
}
