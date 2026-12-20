using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Talk;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class JudgeCaseUseCaseTests
{
    private readonly DutyRig _duty = new();
    private readonly Office _office;

    public JudgeCaseUseCaseTests()
    {
        _office = _duty.MakeSheriff();
    }

    private CourtCase Case(bool rightWithFirst = true, string? second = "clinton") =>
        _duty.Cases.Make("beaumont", second, "mill", "warwick", rightWithFirst, DutyRig.Player);

    private CaseStakes Judge(CourtCase courtCase, bool forFirst) =>
        _duty.Judge.Execute(DutyRig.Hero, DutyRig.Player, _office, courtCase, forFirst, 5f);

    [Fact]
    public void Execute_AJustJudgement_EarnsTheDutysFavour_AndTheLoserThinksTheLessOfThePlayer()
    {
        CaseStakes stakes = Judge(Case(), forFirst: true);

        Assert.True(stakes.IsJust);
        Assert.False(stakes.IsSold);
        Assert.Equal(4, _duty.Rig.Favour.FavourWith(DutyRig.Hero, DutyRig.Crown));
        Assert.Equal(-5, _duty.Regard.Of("clinton"));
        Assert.Equal(0, _duty.Regard.Of("beaumont"));
        Assert.Empty(_duty.Rig.Rumours.Rumours);
        Assert.False(_duty.Judgements.Of(DutyRig.Sheriff).Single());
    }

    [Fact]
    public void Execute_ASoldJudgement_TakesTheWinnersDouceur_AndTheShireTalksOfIt()
    {
        CaseStakes stakes = Judge(Case(), forFirst: false);

        Assert.True(stakes.IsSold);
        Assert.Equal(500, stakes.Douceur);
        Assert.Equal(5500, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Equal(1500, _duty.Rig.World.GoldOf("will_clinton"));
        Assert.Equal(5, _duty.Regard.Of("clinton"));
        Assert.Equal(-5, _duty.Regard.Of("beaumont"));
        Assert.Equal(0, _duty.Rig.Favour.FavourWith(DutyRig.Hero, DutyRig.Crown));
        Rumour rumour = Assert.Single(_duty.Rig.Rumours.Rumours);
        Assert.Equal(RumourKind.JudgementSold, rumour.Kind);
        Assert.Equal("clinton", rumour.OtherHouseId);
        Assert.Equal(DutyRig.Sheriff, rumour.ThingId);
        Assert.True(_duty.Judgements.Of(DutyRig.Sheriff).Single());
    }

    [Fact]
    public void Stakes_TakesNoMoreDouceur_ThanTheWinnerHas()
    {
        _duty.Rig.World.Gold["will_clinton"] = 120;

        Assert.Equal(120, _duty.Judge.Stakes(Case(), forFirst: false).Douceur);
    }

    [Fact]
    public void Execute_SellingJudgementsTwiceInTheLastFour_IsAHabit_ThatCostsFavourWithThePatron()
    {
        _duty.Rig.Favour.Set(DutyRig.Hero, DutyRig.Crown, 30);
        _duty.Judgements.Of(DutyRig.Sheriff).AddRange(new[] { true, false, false });

        CaseStakes stakes = Judge(Case(), forFirst: false);

        Assert.True(stakes.MakesAHabit);
        Assert.Equal(-8, stakes.PatronFavour);
        Assert.Equal(22, _duty.Rig.Favour.FavourWith(DutyRig.Hero, DutyRig.Crown));
        Assert.Equal(DeedKind.JusticeSold, _duty.Rig.DeedLog.DeedsOf(DutyRig.Hero).Single().Kind);
    }

    [Fact]
    public void Stakes_ForgetsASaleOlderThanTheLastFourJudgements()
    {
        _duty.Judgements.Of(DutyRig.Sheriff).AddRange(new[] { true, false, false, false });

        Assert.False(_duty.Judge.Stakes(Case(), forFirst: false, DutyRig.Player, DutyRig.Sheriff).MakesAHabit);
    }

    [Fact]
    public void Stakes_CountsPickingsTakenInTheSameOffice_TowardTheHabit()
    {
        _duty.Judgements.Of(DutyRig.Sheriff).AddRange(new[] { false, true, false });

        Assert.True(_duty.Judge.Stakes(Case(), forFirst: false, DutyRig.Player, DutyRig.Sheriff).MakesAHabit);
    }

    [Fact]
    public void Stakes_DoesNotCountWhatWasDoneInAnotherOffice()
    {
        _duty.Judgements.Of("warwick:Constable").AddRange(new[] { true, true, true });

        Assert.False(_duty.Judge.Stakes(Case(), forFirst: false, DutyRig.Player, DutyRig.Sheriff).MakesAHabit);
    }

    [Fact]
    public void Execute_AJudgementSoldToAHouseWithNoGold_PaysNothing_ButIsStillSold()
    {
        _duty.Rig.World.Gold["will_clinton"] = 0;

        CaseStakes stakes = Judge(Case(), forFirst: false);

        Assert.True(stakes.IsSold);
        Assert.Equal(0, stakes.Douceur);
        Assert.Equal(5000, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Equal(5, _duty.Regard.Of("clinton"));
        Assert.Equal(RumourKind.JudgementSold, Assert.Single(_duty.Rig.Rumours.Rumours).Kind);
        Assert.True(_duty.Judgements.Of(DutyRig.Sheriff).Single());
    }

    [Fact]
    public void Execute_WhenTheLordsOwnHouseIsAParty_FindingForItEarnsHisFavour()
    {
        _duty.Retain(DutyRig.Player, "clinton");

        CaseStakes stakes = Judge(Case(rightWithFirst: true), forFirst: false);

        Assert.Equal(5, stakes.LordFavour);
        Assert.Equal(5, _duty.Rig.Favour.FavourWith(DutyRig.Hero, "clinton"));
        Assert.Contains(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero), deed => deed.Kind == DeedKind.LordsOwnCauseUpheld);
    }

    [Fact]
    public void Execute_WhenTheLordsOwnHouseIsFoundAgainst_TheCauseSaysHisOwnCause()
    {
        _duty.Retain(DutyRig.Player, "clinton");
        _duty.Rig.Favour.Set(DutyRig.Hero, "clinton", 20);

        Judge(Case(rightWithFirst: true), forFirst: true);

        Assert.Equal(15, _duty.Rig.Favour.FavourWith(DutyRig.Hero, "clinton"));
        Assert.Contains(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero), deed => deed.Kind == DeedKind.LordsOwnCauseFailed);
    }

    [Fact]
    public void Execute_ACaseBetweenTenants_SoldForAGift_IsCorrupt_ButMovesNoHouse()
    {
        var courtCase = new CourtCase("stoneleigh", "kenilworth", "common", "warwick", true, BetweenTenants: true);

        CaseStakes stakes = Judge(courtCase, forFirst: false);

        Assert.True(stakes.IsSold);
        Assert.Equal(100, stakes.Douceur);
        Assert.Null(stakes.WinnerId);
        Assert.Null(stakes.LoserId);
        Assert.Equal(5100, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Empty(_duty.Regard.Changes);
        Assert.Equal(new[] { true }, _duty.Judgements.Of(DutyRig.Sheriff));
    }

    [Fact]
    public void Execute_ACaseBetweenTenants_JudgedAsTheRightLies_IsADutyDone()
    {
        var courtCase = new CourtCase("stoneleigh", "kenilworth", "common", "warwick", true, BetweenTenants: true);

        CaseStakes stakes = Judge(courtCase, forFirst: true);

        Assert.True(stakes.IsJust);
        Assert.Equal(4, stakes.PatronFavour);
        Assert.Equal(0, stakes.LordFavour);
    }

    [Fact]
    public void Execute_WhenThePlayerHasLeftTheLordSinceTheCaseWasMade_ItIsAnOrdinaryCase()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");
        CourtCase courtCase = Case(rightWithFirst: true);
        _duty.Rig.Indentures.Remove(DutyRig.Player);

        CaseStakes stakes = Judge(courtCase, forFirst: true);

        Assert.Equal("beauchamp", courtCase.LordId);
        Assert.Equal(0, stakes.LordFavour);
        Assert.Equal(0, _duty.Rig.Favour.FavourWith(DutyRig.Hero, "beauchamp"));
    }

    [Fact]
    public void Execute_WhenThePartyHasLeftTheLordSinceTheCaseWasMade_ItIsAnOrdinaryCase()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");
        CourtCase courtCase = Case(rightWithFirst: true);
        _duty.Rig.Indentures.Remove("clinton");

        Assert.Equal(0, Judge(courtCase, forFirst: false).LordFavour);
    }

    [Fact]
    public void Execute_FindingForTheCommonsAgainstTheRight_IsMercy_NobodyPaysAndThePatronIsNotPleased()
    {
        CaseStakes stakes = Judge(Case(rightWithFirst: true, second: null), forFirst: false);

        Assert.False(stakes.IsJust);
        Assert.False(stakes.IsSold);
        Assert.Null(stakes.WinnerId);
        Assert.Equal(0, stakes.Douceur);
        Assert.Equal(-5, _duty.Regard.Of("beaumont"));
        Assert.Empty(_duty.Rig.Rumours.Rumours);
        Assert.Empty(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero));
    }

    [Fact]
    public void Execute_FindingForTheLordsMan_EarnsTheLordsFavour_WhateverTheRight()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");

        CaseStakes stakes = Judge(Case(rightWithFirst: true), forFirst: false);

        Assert.Equal(5, stakes.LordFavour);
        Assert.Equal(5, _duty.Rig.Favour.FavourWith(DutyRig.Hero, "beauchamp"));
        Assert.Contains(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero), deed => deed.Kind == DeedKind.LordsManMaintained);
    }

    [Fact]
    public void Execute_FindingAgainstTheLordsMan_CostsTheLordsFavour_EvenWhenTheRightLiesAgainstHim()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");
        _duty.Rig.Favour.Set(DutyRig.Hero, "beauchamp", 30);

        CaseStakes stakes = Judge(Case(rightWithFirst: true), forFirst: true);

        Assert.Equal(-5, stakes.LordFavour);
        Assert.Equal(25, _duty.Rig.Favour.FavourWith(DutyRig.Hero, "beauchamp"));
        Assert.Equal(4, _duty.Rig.Favour.FavourWith(DutyRig.Hero, DutyRig.Crown));
    }
}
