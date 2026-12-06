using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class FeudBaroniesTests
{
    private readonly Rig _rig = new();
    private readonly Feud _kennedyWar = new("war-1", "kennedy");
    private readonly Feud _maxwellWar = new("war-2", "maxwell");

    public FeudBaroniesTests()
    {
        _rig.World.RealmByClan["neville"] = "england";
    }

    [Fact]
    public void MostTelling_IsNull_WhenTheLordIsAtPeace()
    {
        Assert.Null(_rig.FeudBaronies.MostTelling("neville"));
    }

    [Fact]
    public void MostTelling_IsTheSecondWar_WhenTheFirstEnemyHoldsNoBaronyAndTheSecondOneOfHisRealm()
    {
        OpenBothWars();
        HoldBarony("maxwell", "caerlaverock", "england");

        Assert.Equal(_maxwellWar, _rig.FeudBaronies.MostTelling("neville"));
    }

    [Fact]
    public void MostTelling_IsTheWarWithABaronyAbroad_WhenNoEnemyHoldsOneOfHisRealm()
    {
        OpenBothWars();
        HoldBarony("maxwell", "caerlaverock", "scotland");

        Assert.Equal(_maxwellWar, _rig.FeudBaronies.MostTelling("neville"));
    }

    [Fact]
    public void MostTelling_IsTheFirstWar_WhenNoEnemyHoldsAnyBarony()
    {
        OpenBothWars();

        Assert.Equal(_kennedyWar, _rig.FeudBaronies.MostTelling("neville"));
    }

    [Fact]
    public void MostTelling_PrefersABaronyOfHisRealm_ToAnEarlierOneAbroad()
    {
        OpenBothWars();
        HoldBarony("kennedy", "dunure", "scotland");
        HoldBarony("maxwell", "caerlaverock", "england");

        Assert.Equal(_maxwellWar, _rig.FeudBaronies.MostTelling("neville"));
    }

    [Fact]
    public void FirstGivable_PassesOverAWarWhoseBaronyIsPassedOver()
    {
        OpenBothWars();
        HoldBarony("kennedy", "dunure", "england");
        HoldBarony("maxwell", "caerlaverock", "england");

        Feud? feud = _rig.FeudBaronies.FirstGivable("neville", (war, _) => war.WarId == "war-1");

        Assert.Equal(_maxwellWar, feud);
    }

    [Fact]
    public void MakePromise_PromisesTheSecondEnemysBarony_WhenTheFirstEnemyHoldsNone()
    {
        ArrangeKnightOfNeville();
        OpenBothWars();
        HoldBarony("maxwell", "caerlaverock", "england");

        PromiseResult result = AskOnTheMostTellingWar();

        Assert.Equal(PromiseResult.Promised, result);
        Assert.Equal("caerlaverock", Assert.Single(_rig.Promises.GetAll()).TitleId);
    }

    [Fact]
    public void MakePromise_RefusesAsOutsideHisRealm_WhenTheFirstEnemyHoldsNoBaronyAndTheSecondOneAbroad()
    {
        ArrangeKnightOfNeville();
        OpenBothWars();
        HoldBarony("maxwell", "caerlaverock", "scotland");

        PromiseResult result = AskOnTheMostTellingWar();

        Assert.Equal(PromiseResult.OutsideHisRealm, result);
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void MakePromise_RefusesAsNothingToPromise_WhenNoEnemyHoldsAnyBarony()
    {
        ArrangeKnightOfNeville();
        OpenBothWars();

        PromiseResult result = AskOnTheMostTellingWar();

        Assert.Equal(PromiseResult.NothingToPromise, result);
    }

    [Fact]
    public void MostTelling_IsTheWarWithAnEnemyWhoHoldsHisHouseTitle_WhenNoEnemyHoldsABaronyHeCouldGive()
    {
        OpenBothWars();
        _rig.World.HousesHoldingOnlyTheirTitle.Add("maxwell");

        Assert.Equal(_maxwellWar, _rig.FeudBaronies.MostTelling("neville"));
    }

    [Fact]
    public void MostTelling_PrefersAnEnemyWhoHoldsOnlyHisHouseTitle_ToOneWhoseBaronyLiesAbroad()
    {
        OpenBothWars();
        HoldBarony("kennedy", "dunure", "scotland");
        _rig.World.HousesHoldingOnlyTheirTitle.Add("maxwell");

        Assert.Equal(_maxwellWar, _rig.FeudBaronies.MostTelling("neville"));
    }

    [Fact]
    public void MakePromise_RefusesAsOnlyHouseTitle_WhenEveryEnemyHoldsOnlyTheTitleHisHouseIsKnownBy()
    {
        ArrangeKnightOfNeville();
        OpenBothWars();
        _rig.World.HousesHoldingOnlyTheirTitle.Add("kennedy");
        _rig.World.HousesHoldingOnlyTheirTitle.Add("maxwell");

        PromiseResult result = AskOnTheMostTellingWar();

        Assert.Equal(PromiseResult.OnlyHouseTitle, result);
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void EveryEnemyHoldsOnlyHouseTitle_IsTrue_WhenEachEnemyHoldsOnlyTheTitleHisHouseIsKnownBy()
    {
        OpenBothWars();
        _rig.World.HousesHoldingOnlyTheirTitle.Add("kennedy");
        _rig.World.HousesHoldingOnlyTheirTitle.Add("maxwell");

        Assert.True(_rig.FeudBaronies.EveryEnemyHoldsOnlyHouseTitle("neville"));
    }

    [Fact]
    public void EveryEnemyHoldsOnlyHouseTitle_IsFalse_WhenOnlyOneOfTheEnemiesDoes()
    {
        OpenBothWars();
        _rig.World.HousesHoldingOnlyTheirTitle.Add("maxwell");

        Assert.False(_rig.FeudBaronies.EveryEnemyHoldsOnlyHouseTitle("neville"));
    }

    [Fact]
    public void EveryEnemyHoldsOnlyHouseTitle_IsFalse_WhenTheLordHasASingleEnemyWhoDoes()
    {
        _rig.World.AddFeud("neville", _maxwellWar);
        _rig.World.HousesHoldingOnlyTheirTitle.Add("maxwell");

        Assert.False(_rig.FeudBaronies.EveryEnemyHoldsOnlyHouseTitle("neville"));
    }

    [Fact]
    public void EveryEnemyHoldsOnlyHouseTitle_IsFalse_WhenTheLordIsAtPeace()
    {
        Assert.False(_rig.FeudBaronies.EveryEnemyHoldsOnlyHouseTitle("neville"));
    }

    private PromiseResult AskOnTheMostTellingWar()
    {
        Feud feud = _rig.FeudBaronies.MostTelling("neville")!.Value;

        return _rig.MakePromise.Execute("hero", "clan", "neville", feud.EnemyClanId, feud.WarId, 14f);
    }

    private void OpenBothWars()
    {
        _rig.World.AddFeud("neville", _kennedyWar).AddFeud("neville", _maxwellWar);
    }

    private void HoldBarony(string enemyClanId, string titleId, string realmId)
    {
        _rig.World.PromisableBaronies[("neville", enemyClanId)] = titleId;
        _rig.World.SeatHolders[titleId] = enemyClanId;
        _rig.World.RealmByClan[enemyClanId] = realmId;
    }

    private void ArrangeKnightOfNeville()
    {
        new HouseBuilder(_rig).House("clan", Dignity.Knight);
        _rig.World.ClanByHero["hero"] = "clan";
        _rig.StandingLadder.Place("hero", Dignity.Knight, 0f);
        new HouseBuilder(_rig).Retain("clan", "neville");
        _rig.Favour.Set("hero", "neville", 100);
    }
}
