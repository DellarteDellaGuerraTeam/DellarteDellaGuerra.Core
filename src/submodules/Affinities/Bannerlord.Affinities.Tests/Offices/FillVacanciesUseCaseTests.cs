using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class FillVacanciesUseCaseTests
{
    private const string Crown = "york";

    private readonly Rig _rig = new();

    public FillVacanciesUseCaseTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1")));
        _rig.World.LordBySettlement["v1"] = Crown;
    }

    private void Retain(string retainerClanId, string lordClanId = Crown)
    {
        _rig.Indentures.Save(new Indenture(retainerClanId, lordClanId, 0, 0f));
    }

    private void Vacant(string id, OfficeKind kind)
    {
        _rig.Offices.Save(new Office(id, kind, kind == OfficeKind.Bailiff ? "v1" : "essex", "essex"));
    }

    private void Hold(string id, string holderClanId)
    {
        _rig.Offices.Save(new Office(id, OfficeKind.Constable, "c9", "essex", holderClanId, Crown));
    }

    [Fact]
    public void Execute_FillsTheOfficeWithARetainerOfThePatron_WhenOneQualifies()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal("clan_a", saved.HolderClanId);
        Assert.Equal(Crown, saved.GrantedByPatronId);
        Assert.Equal(5f, saved.HeldSinceDay);
        Assert.Equal("clan_a", Assert.Single(filled).HolderClanId);
    }

    [Fact]
    public void Execute_StartsTheTerm_WhenTheOfficeHasOne()
    {
        Vacant("o", OfficeKind.Sheriff);
        Retain("clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal(89f, _rig.Offices.Find("o")!.TermEndsDay);
    }

    [Fact]
    public void Execute_ReturnsTheOfficesAsFilled_WithHolderAndPatron()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Office office = Assert.Single(filled);
        Assert.Equal("o", office.Id);
        Assert.Equal(Crown, office.GrantedByPatronId);
    }

    [Fact]
    public void Execute_FillsASeatOfficeFromTheRetainersOfTheLordOfTheSeat_WhenThereIsOne()
    {
        _rig.World.LordBySettlement["v1"] = "clan_lord";
        Vacant("o", OfficeKind.Bailiff);
        Retain("clan_a", "clan_lord");
        Retain("clan_crown_man", Crown);

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_ChoosesTheRetainerWithTheFewestOffices_WhenSeveralQualify()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");
        Retain("clan_b");
        Hold("held", "clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_ChoosesTheLowestId_WhenRetainersHoldEquallyManyOffices()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_c");
        Retain("clan_b");
        Retain("clan_d");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_SpreadsTheOfficesAmongRetainers_WhenSeveralAreVacant()
    {
        Vacant("o1", OfficeKind.JusticeOfThePeace);
        Vacant("o2", OfficeKind.Sheriff);
        Retain("clan_a");
        Retain("clan_b");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Single(_rig.Offices.HeldBy("clan_a"));
        Assert.Single(_rig.Offices.HeldBy("clan_b"));
    }

    [Fact]
    public void Execute_SkipsTheExemptHouse_EvenWhenItWouldBeTheBestChoice()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");
        Retain("clan_b");
        Hold("held", "clan_b");

        _rig.FillVacancies.Execute(5f, "clan_a");

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheOfficeVacant_WhenTheOnlyRetainerIsTheExemptHouseAndThePatronIsTheOnlyLordOfTheShire()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, "clan_a");

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_SkipsARetainerBelowTheOfficesDegree_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Gentleman);
        Retain("clan_a");
        Retain("clan_b");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_SkipsARetainerWithTwoOfficesAlready_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");
        Retain("clan_b");
        Hold("held1", "clan_a");
        Hold("held2", "clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_SkipsARetainerAtWarWithThePatron_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");
        Retain("clan_b");
        _rig.World.SetAtWar("clan_a", Crown);

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheOfficeVacant_WhenNoRetainerQualifiesAndThePatronIsTheOnlyLordOfTheShire()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Commoner);
        Retain("clan_a");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheOfficeVacant_WhenThePatronHasNoRetainersAndIsTheOnlyLordOfTheShire()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
    }

    [Fact]
    public void Execute_IgnoresTheRetainersOfOtherLords_WhenThePatronIsTheOnlyLordOfTheShire()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a", "lancaster");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
    }

    [Fact]
    public void Execute_LeavesTheOfficeVacant_WhenThereIsNoPatron()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", null));
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
    }

    [Fact]
    public void Execute_NeverFillsTheOfficeOfASee_EvenWhenTheSeeHasRetainers()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("ely", Crown, "see_ely", "Ely"));
        _rig.Offices.Save(new Office("o", OfficeKind.Sheriff, "ely", "ely"));
        Retain("clan_a", "see_ely");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesAHeldOfficeAlone_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.OfficeRegister.Appoint(_rig.Offices.Find("o")!, "clan_a", Crown, 1f);
        Retain("clan_b");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    private void SeatLord(string seatId, string lordClanId, Dignity rank = Dignity.Knight)
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1"), ShireFixtures.Village(seatId)));
        _rig.World.LordBySettlement[seatId] = lordClanId;
        ShireFixtures.AddHouseOfRank(_rig, lordClanId, rank);
    }

    private void TwoSeatLords(string firstClanId, string secondClanId)
    {
        _rig.World.LordBySettlement["v2"] = firstClanId;
        _rig.World.LordBySettlement["v3"] = secondClanId;
        ShireFixtures.AddHouseOfRank(_rig, firstClanId, Dignity.Knight);
        ShireFixtures.AddHouseOfRank(_rig, secondClanId, Dignity.Knight);
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal(
                "essex", Crown, ShireFixtures.Village("v1"), ShireFixtures.Village("v2"), ShireFixtures.Village("v3")));
    }

    [Fact]
    public void Execute_AppointsTheLordOfASeatOfTheShire_WhenThePatronHasNoRetainers()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal("clan_seat", saved.HolderClanId);
        Assert.Equal(Crown, saved.GrantedByPatronId);
        Assert.Equal("clan_seat", Assert.Single(filled).HolderClanId);
    }

    [Fact]
    public void Execute_PrefersARetainer_WhenASeatLordIsAlsoAvailable()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");
        Retain("clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_PrefersARetainerWithAnOfficeAlready_OverASeatLordWithNone()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");
        Retain("clan_a");
        Hold("held", "clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_TurnsToTheSeatLord_WhenTheOnlyRetainerIsFullyBooked()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");
        Retain("clan_a");
        Hold("held1", "clan_a");
        Hold("held2", "clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_seat", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_DoesNotAppointThePatronToHisOwnOffice_WhenHeLordsOverASeatOfTheShire()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);

        _rig.FillVacancies.Execute(5f, null);

        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_PassesOverASeatLordAtWarWithThePatron_WhenAnotherSeatLordIsFree()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        TwoSeatLords("clan_enemy", "clan_friend");
        _rig.World.SetAtWar("clan_enemy", Crown);

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_friend", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheOfficeVacant_WhenTheOnlySeatLordIsAtWarWithThePatron()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_enemy");
        _rig.World.SetAtWar("clan_enemy", Crown);

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_PassesOverTheExemptHouse_WhenItIsASeatLord()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, "clan_seat");

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_PassesOverASeatLordBelowTheOfficesDegree_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat", Dignity.Gentleman);

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
    }

    [Fact]
    public void Execute_PassesOverASeatLordWithTwoOfficesAlready_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");
        Hold("held1", "clan_seat");
        Hold("held2", "clan_seat");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
    }

    [Fact]
    public void Execute_SkipsARetainerOfGreaterDegreeThanThePatron_AndTakesTheNextOne()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.World.PeerageByClan["clan_great"] = Dignity.King;
        Retain("clan_great");
        Retain("clan_b");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheOfficeVacant_WhenTheOnlyRetainerIsOfGreaterDegreeThanThePatron()
    {
        Vacant("o", OfficeKind.Constable);
        _rig.World.PeerageByClan["clan_great"] = Dignity.King;
        Retain("clan_great");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_AppointsARetainerOfEqualDegreeToThePatron_WhenHeQualifies()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        ShireFixtures.AddHouseOfRank(_rig, Crown, Dignity.Knight);
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Knight);
        Retain("clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_AppointsARetainerOfLesserDegreeThanThePatron_WhenHeQualifies()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.World.PeerageByClan[Crown] = Dignity.Duke;
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Esquire);
        Retain("clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_PassesOverASeatLordOfGreaterDegreeThanThePatron_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");
        _rig.World.PeerageByClan["clan_seat"] = Dignity.King;

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_TurnsToALesserSeatLord_WhenAnotherSeatLordIsOfGreaterDegreeThanThePatron()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        TwoSeatLords("clan_a", "clan_b");
        _rig.World.PeerageByClan["clan_a"] = Dignity.King;

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_AppointsASeatLordOfLesserDegreeThanThePatron_WhenHeQualifies()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.World.PeerageByClan[Crown] = Dignity.King;
        SeatLord("v2", "clan_seat");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_seat", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_IgnoresALordOfASeatInAnotherShire_Always()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.World.LordBySettlement["far"] = "clan_far";
        ShireFixtures.AddHouseOfRank(_rig, "clan_far", Dignity.Knight);
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1")),
            ShireFixtures.Royal("kent", Crown, ShireFixtures.Village("far")));

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
    }

    [Fact]
    public void Execute_ChoosesTheSeatLordWithTheFewestOffices_WhenSeveralLordSeats()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        TwoSeatLords("clan_a", "clan_b");
        Hold("held", "clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_RaisesThePatronsGoodLordshipByTheRewardedChange_WhenHeAppointsAHouseHeRetains()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal(53, _rig.GoodLordship.ScoreOf(Crown));
    }

    [Fact]
    public void Execute_RewardsThePatronAtMostThreeTimes_WhenHeAppointsMoreOfHisMenInOneRound()
    {
        string[] clans = { "clan_a", "clan_b", "clan_c", "clan_d", "clan_e", "clan_f" };

        foreach (string clan in clans)
        {
            Retain(clan);
        }

        for (int index = 1; index <= 5; index++)
        {
            Vacant("o" + index, OfficeKind.JusticeOfThePeace);
        }

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Equal(5, filled.Count);
        Assert.Equal(59, _rig.GoodLordship.ScoreOf(Crown));
    }

    [Fact]
    public void Execute_RewardsThePatronOnceForEachOfTheFirstThreeAppointments()
    {
        Retain("clan_a");
        Retain("clan_b");
        Vacant("o1", OfficeKind.JusticeOfThePeace);
        Vacant("o2", OfficeKind.JusticeOfThePeace);

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal(56, _rig.GoodLordship.ScoreOf(Crown));
    }

    [Fact]
    public void Execute_CountsTheRewardsAfresh_WhenItRunsAgainAWeekLater()
    {
        foreach (string clan in new[] { "clan_a", "clan_b", "clan_c", "clan_d", "clan_e", "clan_f", "clan_g", "clan_h" })
        {
            Retain(clan);
        }

        for (int index = 1; index <= 4; index++)
        {
            Vacant("first" + index, OfficeKind.JusticeOfThePeace);
        }

        _rig.FillVacancies.Execute(5f, null);

        for (int index = 1; index <= 4; index++)
        {
            Vacant("second" + index, OfficeKind.JusticeOfThePeace);
        }

        _rig.FillVacancies.Execute(12f, null);

        Assert.Equal(68, _rig.GoodLordship.ScoreOf(Crown));
    }

    [Fact]
    public void Execute_ChangesNoGoodLordship_WhenTheHouseAppointedIsGentryOfTheShireAndNotHisRetainer()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_seat", _rig.Offices.Find("o")!.HolderClanId);
        Assert.Null(_rig.GoodLordshipLedger.Find(Crown));
    }

    [Fact]
    public void Execute_ChangesNoGoodLordship_WhenTheHouseAppointedIsTheRetainerOfAnotherLord()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");
        Retain("clan_seat", "lancaster");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Null(_rig.GoodLordshipLedger.Find(Crown));
        Assert.Null(_rig.GoodLordshipLedger.Find("lancaster"));
    }

    [Fact]
    public void Execute_AppointsTheGentryInNobodysLivery_BeforeAnotherLordsMan()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        TwoSeatLords("clan_a_another", "clan_b_free");
        Retain("clan_a_another", "lancaster");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_b_free", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_AppointsAnotherLordsMan_WhenNoOtherHouseOfTheShireCanTakeTheOffice()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        SeatLord("v2", "clan_seat");
        Retain("clan_seat", "lancaster");

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal("clan_seat", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_ChangesNoGoodLordship_WhenNothingIsAppointed()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);

        _rig.FillVacancies.Execute(5f, null);

        Assert.Null(_rig.GoodLordshipLedger.Find(Crown));
    }

    [Fact]
    public void Execute_CountsTwoPatronsSeparately_WhenEachAppointsHisOwnMen()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1")),
            ShireFixtures.Royal("kent", "lancaster", ShireFixtures.Village("v9")));

        for (int index = 1; index <= 4; index++)
        {
            Retain("york_man_" + index);
            Retain("lancaster_man_" + index, "lancaster");
            Vacant("essex" + index, OfficeKind.JusticeOfThePeace);
            _rig.Offices.Save(new Office("kent" + index, OfficeKind.JusticeOfThePeace, "kent", "kent"));
        }

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal((59, 59), (_rig.GoodLordship.ScoreOf(Crown), _rig.GoodLordship.ScoreOf("lancaster")));
    }

    [Fact]
    public void Execute_NeverFillsTheOfficeOfASee_EvenWhenASeatLordIsFree()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Ecclesiastical("ely", Crown, "see_ely", "Ely", ShireFixtures.Village("v2")));
        _rig.World.LordBySettlement["v2"] = "clan_seat";
        ShireFixtures.AddHouseOfRank(_rig, "clan_seat", Dignity.Knight);
        _rig.Offices.Save(new Office("o", OfficeKind.Sheriff, "ely", "ely"));

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, null);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheOfficeVacant_WhenItsPatronIsTheExemptHouse()
    {
        Vacant("o", OfficeKind.JusticeOfThePeace);
        Retain("clan_a");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(5f, Crown);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
        Assert.Null(_rig.GoodLordshipLedger.Find(Crown));
    }

    [Fact]
    public void Execute_StillFillsTheOfficesOfOtherPatrons_WhenOnePatronIsTheExemptHouse()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1")),
            ShireFixtures.Royal("kent", "lancaster", ShireFixtures.Village("v9")));
        Vacant("o", OfficeKind.JusticeOfThePeace);
        _rig.Offices.Save(new Office("kent-o", OfficeKind.JusticeOfThePeace, "kent", "kent"));
        Retain("clan_a");
        Retain("clan_b", "lancaster");

        _rig.FillVacancies.Execute(5f, Crown);

        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
        Assert.Equal("clan_b", _rig.Offices.Find("kent-o")!.HolderClanId);
    }
}
