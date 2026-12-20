using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Talk;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyRoundUseCaseTests
{
    private readonly DutyRig _duty = new();

    [Fact]
    public void Execute_LaysTheFirstDuty_ThreeDaysAfterTheOfficeIsTaken()
    {
        _duty.MakeSheriff(day: 10f);

        IReadOnlyList<DutyEvent> early = _duty.RoundOn(12f);
        IReadOnlyList<DutyEvent> onTheDay = _duty.RoundOn(13f);

        Assert.Empty(early);
        DutyEvent laid = Assert.Single(onTheDay);
        Assert.Equal(DutyEventKind.Laid, laid.Kind);
        Assert.Equal(DutyKind.HoldCountyCourt, laid.Duty.Kind);
        Assert.Equal(23f, laid.Duty.DueDay);
        Assert.Equal(DutyRig.Crown, laid.PatronId);
    }

    [Fact]
    public void Execute_LaysTheNextDuty_ACadenceAfterTheLast_AndTheOtherKindInTurn()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.Do.Execute(DutyRig.Hero, DutyRig.Player, DutyRig.Sheriff, DutyChoice.ForFirst, 4f);

        IReadOnlyList<DutyEvent> before = _duty.RoundOn(16f);
        IReadOnlyList<DutyEvent> after = _duty.RoundOn(17f);

        Assert.Empty(before);
        Assert.Equal(DutyKind.TakeOutlaw, Assert.Single(after).Duty.Kind);
    }

    [Fact]
    public void Execute_LaysNoDuty_ForAnOfficeTheHouseOfAnotherHolds()
    {
        _duty.Appoint(DutyRig.Sheriff, OfficeKind.Sheriff, DutyRig.Shire, holderClanId: "beaumont");

        Assert.Empty(_duty.RoundOn(5f));
        Assert.Empty(_duty.Duties.Cycles());
    }

    [Fact]
    public void Execute_StartsAnOldOfficeOfASaveMadeBeforeDuties_AFewDaysFromNow()
    {
        _duty.MakeSheriff(day: 0f);

        Assert.Empty(_duty.RoundOn(100f));
        Assert.Equal(103f, _duty.Duties.FindCycle(DutyRig.Sheriff)!.NextLayDay);
    }

    [Fact]
    public void Execute_WarnsOnce_TwoDaysBeforeTheDutyLapses()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);

        IReadOnlyList<DutyEvent> warned = _duty.RoundOn(11f);
        IReadOnlyList<DutyEvent> again = _duty.RoundOn(12f);

        Assert.Equal(DutyEventKind.Warned, Assert.Single(warned).Kind);
        Assert.Empty(again);
    }

    [Fact]
    public void Execute_CountsADutyPastItsDay_AsNeglect_ThatCostsFavourWithThePatron()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.Rig.Favour.Set(DutyRig.Hero, DutyRig.Crown, 30);
        _duty.RoundOn(3f);

        DutyEvent neglected = Assert.Single(_duty.RoundOn(13f));

        Assert.Equal(DutyEventKind.Neglected, neglected.Kind);
        Assert.Equal(24, neglected.FavourAfter);
        Assert.Equal(DeedKind.DutyNeglected, _duty.Rig.DeedLog.DeedsOf(DutyRig.Hero).Last().Kind);
        Assert.Null(_duty.Duties.Find(DutyRig.Sheriff));
        Assert.Equal(1, _duty.Duties.FindCycle(DutyRig.Sheriff)!.NeglectedInARow);
    }

    [Fact]
    public void Execute_TurnsTheOfficerOut_AtTheSecondNeglectInARow_AndTheShireTalksOfIt()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);
        _duty.RoundOn(17f);

        DutyEvent turnedOut = Assert.Single(_duty.RoundOn(27f));

        Assert.Equal(DutyEventKind.TurnedOut, turnedOut.Kind);
        Assert.Null(_duty.Rig.Offices.Find(DutyRig.Sheriff)!.HolderClanId);
        Assert.Null(_duty.Duties.FindCycle(DutyRig.Sheriff));
        Rumour rumour = Assert.Single(_duty.Rig.Rumours.Rumours);
        Assert.Equal(RumourKind.TurnedOutForNeglect, rumour.Kind);
        Assert.Equal(DutyRig.Player, rumour.HouseId);
        Assert.Equal(DutyRig.Crown, rumour.OtherHouseId);
        Assert.Equal(DutyRig.Sheriff, rumour.ThingId);
    }

    [Fact]
    public void Execute_BarsTheHouseTurnedOut_FromThatOfficeOfThatPatron_ForAYear_AndLiftsTheBarAfter()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);
        _duty.RoundOn(17f);

        _duty.RoundOn(27f);

        Assert.Equal(27f + _duty.Rules.BarredForNeglectDays, _duty.Rig.PetitionBars.BarredUntil(DutyRig.Player, DutyRig.Sheriff, DutyRig.Crown));

        _duty.RoundOn(27f + _duty.Rules.BarredForNeglectDays);

        Assert.Null(_duty.Rig.PetitionBars.BarredUntil(DutyRig.Player, DutyRig.Sheriff, DutyRig.Crown));
    }

    [Fact]
    public void Execute_DoesNotBlameThePatron_ForTurningOutANeglectfulOfficer()
    {
        _duty.MakeSheriff(day: 0f);
        int before = _duty.Rig.GoodLordship.ScoreOf(DutyRig.Crown);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);
        _duty.RoundOn(17f);

        _duty.RoundOn(27f);

        Assert.Equal(before, _duty.Rig.GoodLordship.ScoreOf(DutyRig.Crown));
    }

    [Fact]
    public void Execute_ForgivesTheLastNeglect_OnceADutyIsDone()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);
        _duty.RoundOn(17f);
        _duty.Do.Execute(DutyRig.Hero, DutyRig.Player, DutyRig.Sheriff, DutyChoice.Fight, 18f);

        Assert.Equal(0, _duty.Duties.FindCycle(DutyRig.Sheriff)!.NeglectedInARow);
    }

    [Fact]
    public void Execute_LaysADutyAgain_WhenThePlayerWasCaptive_InsteadOfCountingItNeglect()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.Rig.World.HeldHeroes.Add(DutyRig.Hero);

        DutyEvent hindered = Assert.Single(_duty.RoundOn(13f));

        Assert.Equal(DutyEventKind.Hindered, hindered.Kind);
        Assert.Equal(DutyHindrance.Captive, hindered.Hindrance);
        Assert.Equal(23f, _duty.Duties.Find(DutyRig.Sheriff)!.DueDay);
        Assert.Equal(0, _duty.Duties.FindCycle(DutyRig.Sheriff)!.NeglectedInARow);
        Assert.Empty(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero));
    }

    [Theory]
    [InlineData("besieged", DutyHindrance.Besieged)]
    [InlineData("enemy", DutyHindrance.HeldByEnemy)]
    public void Execute_SetsAsideADutyWhosePlaceCannotBeReached_WithoutBlame_AndLaysTheNextInItsTurn(
        string hindrance, DutyHindrance expected)
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        string placeId = _duty.Duties.Find(DutyRig.Sheriff)!.PlaceId!;

        if (hindrance == "besieged")
        {
            _duty.Sieges.Besieged.Add(placeId);
        }
        else
        {
            _duty.Rig.World.LordBySettlement[placeId] = "beauchamp";
            _duty.Rig.World.SetAtWar(DutyRig.Player, "beauchamp");
        }

        DutyEvent setAside = Assert.Single(_duty.RoundOn(13f));
        DutyEvent next = Assert.Single(_duty.RoundOn(17f));

        Assert.Equal(DutyEventKind.SetAside, setAside.Kind);
        Assert.Equal(expected, setAside.Hindrance);
        Assert.Equal(0, _duty.Duties.FindCycle(DutyRig.Sheriff)!.NeglectedInARow);
        Assert.Empty(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero));
        Assert.Equal(DutyEventKind.Laid, next.Kind);
        Assert.Equal(DutyKind.TakeOutlaw, next.Duty.Kind);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Execute_SetsAsideADutyAtAVillageRaidedOrLooted_WithoutBlame(bool raided)
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");
        _duty.Lay.Execute(office, _duty.Round.CycleOf(office, 1f), DutyRig.Player, 1f, DutyKind.GatherRents);

        if (raided)
        {
            _duty.Sieges.Raided.Add("stoneleigh");
        }

        DutyEvent lapsed = Assert.Single(_duty.RoundOn(11f));

        Assert.Equal(raided ? DutyEventKind.SetAside : DutyEventKind.Neglected, lapsed.Kind);
        Assert.Equal(raided ? DutyHindrance.Raided : DutyHindrance.None, lapsed.Hindrance);
        Assert.Equal(raided ? 0 : 1, _duty.Duties.FindCycle(office.Id)!.NeglectedInARow);
    }

    [Fact]
    public void Execute_DischargesADutyOfTheField_WithoutBlameOrPerquisites_WhenNoBandIsAbroadInTheShire()
    {
        Office office = _duty.MakeSheriff(day: 0f);
        _duty.Lay.Execute(office, _duty.Round.CycleOf(office, 1f), DutyRig.Player, 1f, DutyKind.TakeOutlaw);
        _duty.Outlaws.OutlawShires.Clear();

        DutyEvent lapsed = Assert.Single(_duty.RoundOn(11f));

        Assert.Equal(DutyEventKind.SetAside, lapsed.Kind);
        Assert.Equal(DutyHindrance.NoOutlaws, lapsed.Hindrance);
        Assert.Equal(10, _duty.Outlaws.AskedAtLeast.Single());
        Assert.Null(_duty.Duties.Find(DutyRig.Sheriff));
        Assert.Equal(0, _duty.Duties.FindCycle(DutyRig.Sheriff)!.NeglectedInARow);
        Assert.Empty(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero));
        Assert.Equal(5000, _duty.Rig.World.GoldOf(DutyRig.Hero));
    }

    [Fact]
    public void Execute_CountsADutyOfTheField_AsNeglect_WhenABandWasAbroadInTheShire()
    {
        Office office = _duty.MakeSheriff(day: 0f);
        _duty.Lay.Execute(office, _duty.Round.CycleOf(office, 1f), DutyRig.Player, 1f, DutyKind.TakeOutlaw);

        Assert.Equal(DutyEventKind.Neglected, Assert.Single(_duty.RoundOn(11f)).Kind);
    }

    [Fact]
    public void Execute_DropsTheCycle_OfAnOfficeLostAndGotBackOnTheSameDay()
    {
        Office office = _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);
        _duty.Rig.OfficeRegister.Vacate(office);
        _duty.Rig.OfficeRegister.Appoint(_duty.Rig.Offices.Find(DutyRig.Sheriff)!, DutyRig.Player, DutyRig.Crown, 0f);

        Assert.Empty(_duty.Duties.Cycles());
        Assert.Empty(_duty.Duties.All());
    }

    [Fact]
    public void Execute_DropsTheDutyAndCycle_OfAnOfficeGivenStraightToAnotherHouse()
    {
        Office office = _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);

        _duty.Rig.OfficeRegister.Appoint(office, "beaumont", DutyRig.Crown, 4f);

        Assert.Empty(_duty.Duties.Cycles());
        Assert.Empty(_duty.Duties.All());
    }

    [Fact]
    public void Execute_DropsTheDutyOfAnOfficeLost_Unspoken()
    {
        Office office = _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.Rig.OfficeRegister.Vacate(office);

        Assert.Empty(_duty.RoundOn(13f));
        Assert.Empty(_duty.Duties.All());
        Assert.Empty(_duty.Duties.Cycles());
    }

    [Fact]
    public void Execute_StartsAfresh_ForAnOfficeLostAndGotBack()
    {
        Office office = _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);
        _duty.RoundOn(13f);
        _duty.Rig.OfficeRegister.Vacate(office);
        _duty.Rig.OfficeRegister.Appoint(_duty.Rig.Offices.Find(DutyRig.Sheriff)!, DutyRig.Player, DutyRig.Crown, 14f);

        IReadOnlyList<DutyEvent> events = _duty.RoundOn(15f);

        Assert.Empty(events);
        Assert.Null(_duty.Duties.Find(DutyRig.Sheriff));
        DutyCycle cycle = _duty.Duties.FindCycle(DutyRig.Sheriff)!;
        Assert.Equal(0, cycle.NeglectedInARow);
        Assert.Equal(17f, cycle.NextLayDay);
    }

    [Fact]
    public void Execute_KeepsOneCycleForEachOfficeThePlayerHolds()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick", day: 5f);

        IReadOnlyList<DutyEvent> first = _duty.RoundOn(3f);
        IReadOnlyList<DutyEvent> second = _duty.RoundOn(8f);

        Assert.Equal(DutyRig.Sheriff, Assert.Single(first).Office.Id);
        Assert.Equal("warwick:Steward", Assert.Single(second).Office.Id);
        Assert.Equal(2, _duty.Duties.All().Count);
    }

    [Fact]
    public void LapseNow_LapsesTheOpenDuty_AsTheRoundWouldOnItsDay()
    {
        _duty.MakeSheriff(day: 0f);
        _duty.RoundOn(3f);

        DutyEvent? lapsed = _duty.Round.LapseNow(DutyRig.Hero, DutyRig.Player, DutyRig.Sheriff, 5f);

        Assert.Equal(DutyEventKind.Neglected, lapsed!.Kind);
        Assert.Null(_duty.Round.LapseNow(DutyRig.Hero, DutyRig.Player, DutyRig.Sheriff, 5f));
    }
}
