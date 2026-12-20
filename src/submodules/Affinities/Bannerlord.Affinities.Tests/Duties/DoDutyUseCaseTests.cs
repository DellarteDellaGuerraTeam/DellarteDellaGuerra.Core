using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DoDutyUseCaseTests
{
    private readonly DutyRig _duty = new();

    private Duty LayOn(Office office, DutyKind kind)
    {
        DutyCycle cycle = _duty.Round.CycleOf(office, 1f);

        return _duty.Lay.Execute(office, cycle, DutyRig.Player, 1f, kind)!;
    }

    private DutyResult Do(string officeId, DutyChoice choice) =>
        _duty.Do.Execute(DutyRig.Hero, DutyRig.Player, officeId, choice, 2f);

    [Fact]
    public void Execute_KeepingTheRollsTrue_PaysThePerquisites_AndEarnsFavourWithThePatron()
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");
        LayOn(office, DutyKind.GatherRents);

        DutyResult result = Do(office.Id, DutyChoice.Faithfully);

        Assert.Equal(DutyResultKind.Done, result.Kind);
        Assert.Equal(5150, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Equal(4, result.FavourAfter);
        Assert.Equal(DeedKind.DutyDone, _duty.Rig.DeedLog.DeedsOf(DutyRig.Hero).Single().Kind);
        Assert.Null(_duty.Duties.Find(office.Id));
    }

    [Fact]
    public void Execute_TakingPickings_PaysMore_AndEarnsNoFavour()
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");
        LayOn(office, DutyKind.GatherRents);

        DutyResult result = Do(office.Id, DutyChoice.TakePickings);

        Assert.Equal(DutyResultKind.Done, result.Kind);
        Assert.Equal(5300, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Empty(_duty.Rig.DeedLog.DeedsOf(DutyRig.Hero));
    }

    [Fact]
    public void Execute_RefusesToVictualTheHousehold_WithTooLittleFood_AndKeepsTheDutyOpen()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.VictualHousehold);
        _duty.Provisions.Food[DutyRig.Hero] = 12;

        DutyResult result = Do(office.Id, DutyChoice.HandOver);

        Assert.Equal(DutyResultKind.TooLittle, result.Kind);
        Assert.Equal(20, result.Option!.Value.Needs);
        Assert.Equal(12, result.Option!.Value.Has);
        Assert.Empty(_duty.Provisions.FoodHandedOver);
        Assert.NotNull(_duty.Duties.Find(office.Id));
    }

    [Fact]
    public void Execute_VictualsTheHousehold_FromTheBaggage_AtTheTown()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.VictualHousehold);
        _duty.Provisions.Food[DutyRig.Hero] = 30;

        DutyResult result = Do(office.Id, DutyChoice.HandOver);

        Assert.Equal(DutyResultKind.Done, result.Kind);
        Assert.Equal((DutyRig.Hero, "warwick", 20), _duty.Provisions.FoodHandedOver.Single());
    }

    [Fact]
    public void Execute_LeavesMenOfTheParty_InTheGarrison_OnlyWhenThereAreEnough()
    {
        Office office = _duty.Appoint("kenilworth:Constable", OfficeKind.Constable, "kenilworth");
        LayOn(office, DutyKind.StrengthenGarrison);
        _duty.Provisions.Men[DutyRig.Hero] = 9;

        DutyResult tooFew = Do(office.Id, DutyChoice.HandOver);
        _duty.Provisions.Men[DutyRig.Hero] = 10;
        DutyResult enough = Do(office.Id, DutyChoice.HandOver);

        Assert.Equal(DutyResultKind.TooLittle, tooFew.Kind);
        Assert.Equal(DutyResultKind.Done, enough.Kind);
        Assert.Equal((DutyRig.Hero, "kenilworth", 10), _duty.Provisions.MenHandedOver.Single());
    }

    [Fact]
    public void Execute_PayingForTheWalls_CostsTheRepair_AndEarnsFavour_WhileReportingItEarnsNone()
    {
        Office office = _duty.Appoint("kenilworth:Constable", OfficeKind.Constable, "kenilworth");
        LayOn(office, DutyKind.SeeToWalls);

        DutyResult paid = Do(office.Id, DutyChoice.Pay);
        LayOn(office, DutyKind.SeeToWalls);
        DutyResult reported = Do(office.Id, DutyChoice.Report);

        Assert.Equal(DutyResultKind.Done, paid.Kind);
        Assert.Equal(DutyResultKind.Done, reported.Kind);
        Assert.Equal(5000 - 1000 + 400 + 400, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Equal(4, _duty.Rig.Favour.FavourWith(DutyRig.Hero, DutyRig.Crown));
    }

    [Fact]
    public void Execute_RefusesToPayForTheWalls_FromAPurseTooLight()
    {
        Office office = _duty.Appoint("kenilworth:Constable", OfficeKind.Constable, "kenilworth");
        LayOn(office, DutyKind.SeeToWalls);
        _duty.Rig.World.Gold[DutyRig.Hero] = 999;

        Assert.Equal(DutyResultKind.TooLittle, Do(office.Id, DutyChoice.Pay).Kind);
    }

    [Fact]
    public void Execute_RefusesAWayTheDutyIsNotDone_AndADutyThatIsNotOpen()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");

        Assert.Equal(DutyResultKind.NoDuty, Do(office.Id, DutyChoice.Faithfully).Kind);

        LayOn(office, DutyKind.AuditAccounts);

        Assert.Equal(DutyResultKind.NoSuchChoice, Do(office.Id, DutyChoice.Pay).Kind);
    }

    [Fact]
    public void Execute_DoesNoDuty_OfAnOfficeThePlayerNoLongerHolds()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.AuditAccounts);
        _duty.Rig.OfficeRegister.Vacate(office);

        Assert.Equal(DutyResultKind.NoDuty, Do(office.Id, DutyChoice.Faithfully).Kind);
    }

    private DutyResult? Fought(string shireId, bool bandits, bool enemies, int beaten = 12) =>
        _duty.Do.FoughtIn(DutyRig.Hero, DutyRig.Player, shireId, bandits, enemies, 2f, beaten);

    [Fact]
    public void FoughtIn_TakesTheSheriffsOutlaw_WithBanditsBeatenInHisShire()
    {
        Office office = _duty.MakeSheriff();
        LayOn(office, DutyKind.TakeOutlaw);

        DutyResult? elsewhere = Fought("kent", true, false);
        DutyResult? enemies = Fought(DutyRig.Shire, false, true);
        DutyResult? bandits = Fought(DutyRig.Shire, true, false);

        Assert.Null(elsewhere);
        Assert.Null(enemies);
        Assert.Equal(DutyKind.TakeOutlaw, bandits!.Value.Duty!.Kind);
        Assert.Equal(5600, _duty.Rig.World.GoldOf(DutyRig.Hero));
    }

    [Fact]
    public void FoughtIn_RidesTheMarch_WithTheRealmsEnemiesBeatenThere()
    {
        Office office = _duty.Appoint("warwickshire:Warden", OfficeKind.WardenOfTheMarches, DutyRig.Shire);
        LayOn(office, DutyKind.RideTheMarch);

        Assert.Equal(DutyKind.RideTheMarch, Fought(DutyRig.Shire, false, true)!.Value.Duty!.Kind);
    }

    [Theory]
    [InlineData(9, false)]
    [InlineData(10, true)]
    public void FoughtIn_DoesADutyOfTheField_OnlyWhenTheBeatenSideWasABandOfTen(int beaten, bool done)
    {
        Office office = _duty.MakeSheriff();
        LayOn(office, DutyKind.TakeOutlaw);

        Assert.Equal(done, Fought(DutyRig.Shire, true, false, beaten).HasValue);
        Assert.Equal(!done, _duty.Duties.Find(office.Id) is not null);
    }

    [Fact]
    public void FoughtIn_DoesOneDutyAFight_TheOneDueSoonest()
    {
        Office sheriff = _duty.MakeSheriff();
        Office warden = _duty.Appoint("warwickshire:Warden", OfficeKind.WardenOfTheMarches, DutyRig.Shire);
        LayOn(sheriff, DutyKind.TakeOutlaw);
        _duty.Duties.Save(_duty.Lay.Execute(warden, _duty.Round.CycleOf(warden, 1f), DutyRig.Player, 1f, DutyKind.RideTheMarch)!
            with { DueDay = 5f });

        DutyResult? first = Fought(DutyRig.Shire, true, false);

        Assert.Equal(warden.Id, first!.Value.Office!.Id);
        Assert.NotNull(_duty.Duties.Find(sheriff.Id));
        Assert.Equal(sheriff.Id, Fought(DutyRig.Shire, true, false)!.Value.Office!.Id);
    }

    [Fact]
    public void Execute_PayingForTheWalls_PutsTheSumIntoThePlacesWorks_WhileReportingItPutsNothing()
    {
        Office office = _duty.Appoint("kenilworth:Constable", OfficeKind.Constable, "kenilworth");
        LayOn(office, DutyKind.SeeToWalls);
        Do(office.Id, DutyChoice.Pay);
        LayOn(office, DutyKind.SeeToWalls);
        Do(office.Id, DutyChoice.Report);

        Assert.Equal(("kenilworth", 1000), _duty.Works.Funded.Single());
    }

    [Fact]
    public void Execute_OffersNoReport_WhenThereIsNoPatronToReportTo()
    {
        Office office = _duty.Appoint("kenilworth:Constable", OfficeKind.Constable, "kenilworth", patronId: DutyRig.Player);
        LayOn(office, DutyKind.SeeToWalls);

        Assert.Equal(DutyResultKind.NoSuchChoice, Do(office.Id, DutyChoice.Report).Kind);
    }

    [Fact]
    public void Execute_TakingPickingsTwiceInTheLastFourDutiesOfTheOffice_CostsThePatronsFavour()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        _duty.Rig.Favour.Set(DutyRig.Hero, DutyRig.Crown, 30);
        _duty.Judgements.Of(office.Id).AddRange(new[] { true, false, false });
        LayOn(office, DutyKind.AuditAccounts);

        DutyResult result = Do(office.Id, DutyChoice.TakePickings);

        Assert.Equal(-8, result.Option!.Value.PatronFavour);
        Assert.Equal(22, _duty.Rig.Favour.FavourWith(DutyRig.Hero, DutyRig.Crown));
        Assert.Equal(DeedKind.JusticeSold, _duty.Rig.DeedLog.DeedsOf(DutyRig.Hero).Single().Kind);
        Assert.True(_duty.Judgements.Of(office.Id).Last());
    }

    [Fact]
    public void Execute_RecordsEveryDutyDone_OnTheOfficesRoll()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.AuditAccounts);

        Do(office.Id, DutyChoice.MakeGood);

        Assert.False(_duty.Judgements.Of(office.Id).Single());
    }

    [Fact]
    public void Execute_TheAuditsShortfall_MadeGoodFromThePurse_IsADutyDone()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.AuditAccounts);

        DutyResult result = Do(office.Id, DutyChoice.MakeGood);

        Assert.Equal(DutyResultKind.Done, result.Kind);
        Assert.Equal(5000 - 300 + 400, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Equal(4, result.FavourAfter);
        Assert.Equal(DeedKind.DutyDone, _duty.Rig.DeedLog.DeedsOf(DutyRig.Hero).Single().Kind);
    }

    [Fact]
    public void Execute_TheAuditsShortfall_CannotBeMadeGood_FromAPurseTooLight()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.AuditAccounts);
        _duty.Rig.World.Gold[DutyRig.Hero] = 299;

        Assert.Equal(DutyResultKind.TooLittle, Do(office.Id, DutyChoice.MakeGood).Kind);
    }

    [Fact]
    public void Execute_TheAuditsShortfall_LaidOnTheClerk_EarnsHalfTheFavour_AndTheNotableThinksTheLess()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.AuditAccounts);
        _duty.Notables.NotableByPlace["warwick"] = "giles";

        DutyResult result = Do(office.Id, DutyChoice.NameTheClerk);

        Assert.Equal(DutyResultKind.Done, result.Kind);
        Assert.Equal(5400, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Equal(2, result.FavourAfter);
        Assert.Equal(DeedKind.ClerkNamed, _duty.Rig.DeedLog.DeedsOf(DutyRig.Hero).Single().Kind);
        Assert.Equal((DutyRig.Hero, "giles", -5), _duty.Regard.HeroChanges.Single());
    }

    [Fact]
    public void Execute_TheClerkNamed_WithNoNotableThere_TheHouseHoldingThePlaceThinksTheLess()
    {
        _duty.Rig.World.LordBySettlement["warwick"] = "beaumont";
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        LayOn(office, DutyKind.AuditAccounts);

        Do(office.Id, DutyChoice.NameTheClerk);

        Assert.Equal(-5, _duty.Regard.Of("beaumont"));
    }

    [Fact]
    public void Execute_TheRentsOfThePoorRemitted_CostThePatronsFavour_AndTheVillageThinksTheBetter()
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");
        LayOn(office, DutyKind.GatherRents);
        _duty.Notables.NotableByPlace["stoneleigh"] = "headman";
        _duty.Rig.Favour.Set(DutyRig.Hero, DutyRig.Crown, 10);

        DutyResult result = Do(office.Id, DutyChoice.RemitRents);

        Assert.Equal(DutyResultKind.Done, result.Kind);
        Assert.Equal(5150, _duty.Rig.World.GoldOf(DutyRig.Hero));
        Assert.Equal(8, result.FavourAfter);
        Assert.Equal(DeedKind.RentsRemitted, _duty.Rig.DeedLog.DeedsOf(DutyRig.Hero).Single().Kind);
        Assert.Equal((DutyRig.Hero, "headman", 5), _duty.Regard.HeroChanges.Single());
    }

    [Fact]
    public void Execute_TheAudit_IsNoLongerFreeMoney_ItsWaysAreTheShortfallsThree()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        Duty duty = LayOn(office, DutyKind.AuditAccounts);

        Assert.Equal(
            new[] { DutyChoice.MakeGood, DutyChoice.NameTheClerk, DutyChoice.TakePickings },
            _duty.Options.Of(duty, office, DutyRig.Hero).Select(option => option.Choice));
        Assert.Equal(DutyResultKind.NoSuchChoice, Do(office.Id, DutyChoice.Faithfully).Kind);
    }
}
