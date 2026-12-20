using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class LayDutyUseCaseTests
{
    private readonly DutyRig _duty = new();

    private Duty? Lay(Office office, DutyKind? kind = null) =>
        _duty.Lay.Execute(office, _duty.Round.CycleOf(office, 1f), DutyRig.Player, 1f, kind);

    [Theory]
    [InlineData(OfficeKind.Bailiff, DutyKind.HoldManorCourt, DutyKind.GatherRents)]
    [InlineData(OfficeKind.Steward, DutyKind.AuditAccounts, DutyKind.VictualHousehold)]
    [InlineData(OfficeKind.Constable, DutyKind.StrengthenGarrison, DutyKind.SeeToWalls)]
    [InlineData(OfficeKind.JusticeOfThePeace, DutyKind.HoldSessions, DutyKind.KeepThePeace)]
    [InlineData(OfficeKind.Sheriff, DutyKind.HoldCountyCourt, DutyKind.TakeOutlaw)]
    [InlineData(OfficeKind.WardenOfTheMarches, DutyKind.RideTheMarch, DutyKind.StrengthenMarchCastle)]
    public void KindsOf_GivesEveryOfficeTwoDuties_InTurn(OfficeKind office, DutyKind first, DutyKind second)
    {
        Assert.Equal(new[] { first, second }, _duty.Plans.KindsOf(office));
    }

    [Fact]
    public void Execute_LaysTheDutyAtTheOfficersOwnSeat_WithWhatItAsksAndItsDay()
    {
        Office office = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");

        Duty duty = Lay(office, DutyKind.VictualHousehold)!;

        Assert.Equal("warwick", duty.PlaceId);
        Assert.Equal(20, duty.Amount);
        Assert.Equal(1f, duty.LaidDay);
        Assert.Equal(11f, duty.DueDay);
        Assert.Equal(15f, _duty.Duties.FindCycle(office.Id)!.NextLayDay);
    }

    [Fact]
    public void Execute_SeatsTheShiresCourt_AtATown_AndADutyOfTheFieldNowhere()
    {
        Office office = _duty.MakeSheriff();

        Duty court = Lay(office)!;
        Duty outlaw = Lay(office)!;

        Assert.Equal("warwick", court.PlaceId);
        Assert.NotNull(court.Case);
        Assert.Equal(DutyKind.TakeOutlaw, outlaw.Kind);
        Assert.Null(outlaw.PlaceId);
    }

    [Fact]
    public void Execute_NeverSeatsTheNextCase_AtTheSamePlace_OrOverTheSameThing_AsTheLast()
    {
        ShireFixtures.Govern(_duty.Rig, ShireFixtures.Royal(
            DutyRig.Shire, DutyRig.Crown, ShireFixtures.Town("warwick"), ShireFixtures.Town("coventry"), ShireFixtures.Village("stoneleigh")));
        Office office = _duty.MakeSheriff();

        Duty first = Lay(office, DutyKind.HoldCountyCourt)!;
        DutyCycle cycle = _duty.Duties.FindCycle(office.Id)!;
        Duty second = _duty.Lay.Execute(office, cycle, DutyRig.Player, 16f, DutyKind.HoldCountyCourt)!;

        Assert.Equal(first.PlaceId, cycle.LastCasePlaceId);
        Assert.Equal(first.Case!.ThingId, cycle.LastCaseThingId);
        Assert.NotEqual(first.PlaceId, second.PlaceId);
        Assert.NotEqual(first.Case.ThingId, second.Case!.ThingId);
    }

    [Fact]
    public void Execute_SeatsTheShiresCourt_AtACastle_WhenTheShireHasNoTown()
    {
        ShireFixtures.Govern(_duty.Rig, ShireFixtures.Royal(
            DutyRig.Shire, DutyRig.Crown, ShireFixtures.Castle("kenilworth"), ShireFixtures.Village("stoneleigh")));
        Office office = _duty.MakeSheriff();

        Assert.Equal("kenilworth", Lay(office)!.PlaceId);
    }

    [Fact]
    public void Execute_DrawsWhichCastleOfTheMarchToStrengthen()
    {
        ShireFixtures.Govern(_duty.Rig, ShireFixtures.March(
            DutyRig.Shire, DutyRig.Crown, ShireFixtures.Castle("kenilworth"), ShireFixtures.Castle("warkworth")));
        Office office = _duty.Appoint("warwickshire:Warden", OfficeKind.WardenOfTheMarches, DutyRig.Shire);
        _duty.Draw.Next.Enqueue(1);

        Assert.Equal("warkworth", Lay(office, DutyKind.StrengthenMarchCastle)!.PlaceId);
    }

    [Fact]
    public void Execute_GivesACourtWithNoHouseAtLaw_WayToTheNextDuty()
    {
        Office office = _duty.MakeSheriff();
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("hall")! with { HolderClanId = DutyRig.Player });
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("grange")! with { HolderClanId = DutyRig.Player });

        Assert.Equal(DutyKind.TakeOutlaw, Lay(office)!.Kind);
        Assert.Null(Lay(office, DutyKind.HoldCountyCourt));
    }

    [Fact]
    public void Execute_GivesAManorCourtWhereOnlyThePatronHoldsAnything_WayToTheRents()
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("hall")! with { HolderClanId = DutyRig.Player });
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("grange")! with { HolderClanId = DutyRig.Player });

        Assert.Equal(DutyKind.GatherRents, Lay(office)!.Kind);
    }

    [Fact]
    public void Execute_SeatsTheShiresCourt_AwayFromATownUnderSiege()
    {
        _duty.Sieges.Besieged.Add("warwick");
        Office office = _duty.MakeSheriff();

        Assert.Equal("kenilworth", Lay(office, DutyKind.HoldCountyCourt)!.PlaceId);
    }

    [Fact]
    public void Execute_GivesADutyWhoseOnlyPlaceIsRaided_WayToTheNextDuty()
    {
        _duty.Sieges.Raided.Add("stoneleigh");
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");

        Assert.Null(Lay(office));
    }

    [Fact]
    public void Execute_KeepsWhatWasDrawn_WhenTheDutyIsLookedAtAgain()
    {
        Office office = _duty.MakeSheriff();
        _duty.Draw.Next.Enqueue(0);
        _duty.Draw.Next.Enqueue(1);
        Duty laid = Lay(office)!;

        _duty.Draw.Next.Enqueue(1);
        _duty.Draw.Next.Enqueue(0);
        IReadOnlyList<DutyOption> options = _duty.Options.Of(_duty.Duties.Find(office.Id)!, office, DutyRig.Hero);

        Assert.Equal(laid, _duty.Duties.Find(office.Id));
        Assert.Equal("clinton", laid.Case!.FirstHouseId);
        Assert.Equal("clinton", options[0].Stakes!.Value.WinnerId);
        Assert.Equal(2, _duty.Draw.Next.Count);
    }
}
