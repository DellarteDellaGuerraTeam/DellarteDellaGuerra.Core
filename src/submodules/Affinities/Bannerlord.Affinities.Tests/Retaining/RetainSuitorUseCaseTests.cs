using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class RetainSuitorUseCaseTests
{
    private readonly Rig _rig = new();

    public RetainSuitorUseCaseTests()
    {
        ArrangeRealm("lord", Dignity.Earl);
        ArrangeRealm("old-lord", Dignity.Earl);
        ArrangeRealm("knight", Dignity.Knight);
        _rig.World.Gold["lord-head"] = 875;
    }

    [Fact]
    public void Execute_Refuses_WhenTheLordCannotShowASeasonOfTheHousesFee()
    {
        _rig.World.Gold["lord-head"] = 874;

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.CannotPay, result);
        Assert.Null(_rig.Affinity.LordOf("knight"));
    }

    [Fact]
    public void Refusal_TellsBeforehand_WhatExecuteWouldRefuse()
    {
        Assert.Null(_rig.RetainSuitor.Refusal("knight", "lord"));

        _rig.World.Gold["lord-head"] = 874;

        Assert.Equal(RetainSuitorResult.CannotPay, _rig.RetainSuitor.Refusal("knight", "lord"));
        Assert.Null(_rig.Affinity.LordOf("knight"));
    }

    [Fact]
    public void Execute_TakesNoGoldFromTheLord_WhenHeRetainsTheHouse()
    {
        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.Retained, result);
        Assert.Equal(875, _rig.World.GoldOf("lord-head"));
    }

    [Fact]
    public void Execute_LeavesTheHouseWithItsOldLordAndHisOffices_WhenTheNewLordCannotPay()
    {
        new HouseBuilder(_rig).Retain("knight", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 60);
        _rig.Offices.Save(new Office("gift", OfficeKind.Bailiff, "v1", "essex", "knight", "old-lord"));
        _rig.World.Gold["lord-head"] = 0;

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.CannotPay, result);
        Assert.Equal("old-lord", _rig.Affinity.LordOf("knight"));
        Assert.Equal("knight", _rig.Offices.Find("gift")!.HolderClanId);
    }

    [Fact]
    public void Execute_TellsWhyTheHouseIsNoSuitor_BeforeItAsksForTheGold()
    {
        _rig.World.Gold["lord-head"] = 0;
        _rig.World.Relations[("knight", "lord")] = -1;

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.Unwilling, result);
    }

    [Theory]
    [InlineData(Dignity.Gentleman, 250)]
    [InlineData(Dignity.Esquire, 500)]
    [InlineData(Dignity.Knight, 875)]
    [InlineData(Dignity.Baron, 1250)]
    public void SeasonFeeOf_IsASeasonOfTheFeeOfTheHousesDegree(Dignity dignity, int expected)
    {
        ArrangeRealm("house", dignity);

        int seasonFee = _rig.RetainSuitor.SeasonFeeOf("house");

        Assert.Equal(expected, seasonFee);
    }

    [Fact]
    public void Execute_SealsTheIndentureForTheHousesFeeOnTheDay_WhenTheHouseIsASuitor()
    {
        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.Retained, result);
        Assert.Equal(new Indenture("knight", "lord", 3500, 6f), _rig.Indentures.FindByRetainer("knight"));
    }

    [Fact]
    public void Execute_RetainsAHouseTheWeeklyRoundLeavesAlone_WhenTheLordIsTheExemptHouse()
    {
        _rig.LordsRetain.Execute(new[] { "knight", "lord" }, "lord", 0f);
        bool leftAloneByTheRound = _rig.Affinity.LordOf("knight") is null;

        _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.True(leftAloneByTheRound);
        Assert.Equal("lord", _rig.Affinity.LordOf("knight"));
    }

    [Fact]
    public void Execute_KeepsOnlyTheNewIndenture_WhenTheHouseServedAnotherLord()
    {
        new HouseBuilder(_rig).Retain("knight", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 60);

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.Retained, result);
        Assert.Equal("lord", _rig.Affinity.LordOf("knight"));
        Assert.Empty(_rig.Indentures.GetByLord("old-lord"));
    }

    [Fact]
    public void Execute_GivesBackTheOfficesTheOldLordGave_WhenTheHouseServedAnotherLord()
    {
        new HouseBuilder(_rig).Retain("knight", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 60);
        _rig.Offices.Save(new Office("gift", OfficeKind.Bailiff, "v1", "essex", "knight", "old-lord"));
        _rig.Offices.Save(new Office("kept", OfficeKind.Bailiff, "v2", "essex", "knight", "crown"));

        _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Null(_rig.Offices.Find("gift")!.HolderClanId);
        Assert.Equal("knight", _rig.Offices.Find("kept")!.HolderClanId);
    }

    [Fact]
    public void Execute_JudgesNeitherLord_WhenTheHouseChangesLords()
    {
        new HouseBuilder(_rig).Retain("knight", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 60);

        _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(60, _rig.GoodLordship.ScoreOf("lord"));
        Assert.Null(_rig.GoodLordshipLedger.Find("old-lord"));
    }

    [Fact]
    public void Execute_Refuses_WhenTheHouseServesALordWhoseNameIsNotClearlyWorse()
    {
        new HouseBuilder(_rig).Retain("knight", "old-lord");
        _rig.GoodLordshipLedger.Set("lord", 59);
        _rig.Offices.Save(new Office("gift", OfficeKind.Bailiff, "v1", "essex", "knight", "old-lord"));

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.Unwilling, result);
        Assert.Equal("old-lord", _rig.Affinity.LordOf("knight"));
        Assert.Equal("knight", _rig.Offices.Find("gift")!.HolderClanId);
    }

    [Fact]
    public void Execute_Refuses_WhenTheHouseDislikesTheLord()
    {
        _rig.World.Relations[("knight", "lord")] = -1;

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.Unwilling, result);
        Assert.Null(_rig.Affinity.LordOf("knight"));
    }

    [Fact]
    public void Execute_Refuses_WhenTheHouseIsOfAnotherRealm()
    {
        _rig.World.RealmByClan["knight"] = "other-realm";

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.OtherRealm, result);
        Assert.Null(_rig.Affinity.LordOf("knight"));
    }

    [Fact]
    public void Execute_Refuses_WhenTheLordCouldNeverRetainTheHouse()
    {
        RetainSuitorResult result = _rig.RetainSuitor.Execute("old-lord", "lord", 6f);

        Assert.Equal(RetainSuitorResult.Unfit, result);
        Assert.Null(_rig.Affinity.LordOf("old-lord"));
    }

    [Fact]
    public void Execute_Refuses_WhenTheLordsLiveryIsFull()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("man-1", "knight");
        new HouseBuilder(_rig).Retain("man-2", "knight");

        RetainSuitorResult result = _rig.RetainSuitor.Execute("gentleman", "knight", 6f);

        Assert.Equal(RetainSuitorResult.LiveryFull, result);
        Assert.Null(_rig.Affinity.LordOf("gentleman"));
    }

    [Fact]
    public void Execute_Refuses_WhenTheHouseWearsTheLordsLiveryAlready()
    {
        new HouseBuilder(_rig).Retain("knight", "lord", 3500);

        RetainSuitorResult result = _rig.RetainSuitor.Execute("knight", "lord", 6f);

        Assert.Equal(RetainSuitorResult.AlreadyYours, result);
        Assert.Equal(new Indenture("knight", "lord", 3500, 0f), _rig.Indentures.FindByRetainer("knight"));
    }

    private void ArrangeRealm(string clanId, Dignity dignity, string realmId = "realm")
    {
        new HouseBuilder(_rig).House(clanId, dignity);
        _rig.World.RealmByClan[clanId] = realmId;
    }
}
