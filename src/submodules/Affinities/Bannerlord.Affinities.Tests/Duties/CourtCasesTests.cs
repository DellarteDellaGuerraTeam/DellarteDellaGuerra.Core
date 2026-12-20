using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class CourtCasesTests
{
    private readonly DutyRig _duty = new();

    [Fact]
    public void Make_NamesThePartyWhoWearsThePlayersLordsLivery_AndTheLord()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");

        CourtCase courtCase = _duty.Cases.Make("beaumont", "clinton", "mill", "stoneleigh", true, DutyRig.Player);

        Assert.Equal("clinton", courtCase.LordsManId);
        Assert.Equal("beauchamp", courtCase.LordId);
    }

    [Fact]
    public void Make_NamesNoLordsMan_WhenBothOrNeitherPartyWearsHisLivery()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");

        CourtCase neither = _duty.Cases.Make("beaumont", "clinton", "mill", "stoneleigh", true, DutyRig.Player);
        _duty.Retain("beaumont", "beauchamp");
        _duty.Retain("clinton", "beauchamp");
        CourtCase both = _duty.Cases.Make("beaumont", "clinton", "mill", "stoneleigh", true, DutyRig.Player);

        Assert.Null(neither.LordsManId);
        Assert.Null(both.LordsManId);
        Assert.Null(both.LordId);
    }

    [Fact]
    public void Make_TakesAnyTwoHouses_SoAQuarrelCanBeBroughtToCourtAsItStands()
    {
        CourtCase courtCase = _duty.Cases.Make("percy", "neville", "boundary", "warwick", false, DutyRig.Player);

        Assert.Equal("percy", courtCase.FirstHouseId);
        Assert.Equal("neville", courtCase.SecondHouseId);
        Assert.Equal("boundary", courtCase.ThingId);
        Assert.False(courtCase.RightWithFirst);
    }

    [Fact]
    public void Draw_AtAManorCourt_SetsTwoHousesOfTheVillageAtLaw_AsTheDrawSays()
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");
        _duty.Draw.Next.Enqueue(1);
        _duty.Draw.Next.Enqueue(0);
        _duty.Draw.Next.Enqueue(2);
        _duty.Draw.Next.Enqueue(1);

        CourtCase courtCase = _duty.Cases.Draw(office, DutyKind.HoldManorCourt, "stoneleigh", DutyRig.Player)!;

        Assert.Equal("clinton", courtCase.FirstHouseId);
        Assert.Equal("beaumont", courtCase.SecondHouseId);
        Assert.Equal("boundary", courtCase.ThingId);
        Assert.False(courtCase.RightWithFirst);
    }

    [Fact]
    public void Draw_SetsAHouseAgainstTheCommons_WhenItStandsAloneThere()
    {
        Office office = _duty.MakeSheriff();
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("grange")! with { HolderClanId = "beaumont" });

        CourtCase courtCase = _duty.Cases.Draw(office, DutyKind.HoldCountyCourt, "warwick", DutyRig.Player)!;

        Assert.Equal("beaumont", courtCase.FirstHouseId);
        Assert.Null(courtCase.SecondHouseId);
        Assert.Equal("common", courtCase.ThingId);
    }

    [Fact]
    public void Draw_FindsNoCase_WhereNoHouseButThePlayersHoldsAnything()
    {
        Office office = _duty.MakeSheriff();
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("hall")! with { HolderClanId = DutyRig.Player });
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("grange")! with { HolderClanId = DutyRig.Player });

        Assert.Null(_duty.Cases.Draw(office, DutyKind.HoldCountyCourt, "warwick", DutyRig.Player));
    }

    private void GiveTheShireASecondVillage() =>
        ShireFixtures.Govern(_duty.Rig, ShireFixtures.Royal(
            DutyRig.Shire, DutyRig.Crown, ShireFixtures.Town("warwick"), ShireFixtures.Castle("kenilworth"),
            ShireFixtures.Village("stoneleigh"), ShireFixtures.Village("ashow")));

    private void LeaveNoHouseButThePlayers()
    {
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("hall")! with { HolderClanId = DutyRig.Player });
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("grange")! with { HolderClanId = DutyRig.Player });
    }

    [Fact]
    public void Draw_SetsTheTenantsOfTwoVillagesAtLaw_WhenNoHouseCouldBe()
    {
        Office office = _duty.MakeSheriff();
        GiveTheShireASecondVillage();
        LeaveNoHouseButThePlayers();

        CourtCase courtCase = _duty.Cases.Draw(office, DutyKind.HoldCountyCourt, "warwick", DutyRig.Player)!;

        Assert.True(courtCase.BetweenTenants);
        Assert.Equal("ashow", courtCase.FirstHouseId);
        Assert.Equal("stoneleigh", courtCase.SecondHouseId);
        Assert.Null(courtCase.LordsManId);
        Assert.Null(courtCase.Party(true));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    public void Draw_SetsTheTenantsAtLaw_ByADraw_WhenOneHouseAloneCouldBe(int tenantsDraw, bool betweenTenants)
    {
        Office office = _duty.MakeSheriff();
        GiveTheShireASecondVillage();
        _duty.Rig.Manors.Save(_duty.Rig.Manors.Find("hall")! with { HolderClanId = DutyRig.Player });
        foreach (int draw in new[] { 0, 0, 0, tenantsDraw })
        {
            _duty.Draw.Next.Enqueue(draw);
        }

        CourtCase courtCase = _duty.Cases.Draw(office, DutyKind.HoldCountyCourt, "warwick", DutyRig.Player)!;

        Assert.Equal(betweenTenants, courtCase.BetweenTenants);
    }

    [Fact]
    public void Draw_NeverRepeatsTheThingOfTheLastCase()
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");

        for (int draw = 0; draw < 5; draw++)
        {
            _duty.Draw.Next.Enqueue(0);
            _duty.Draw.Next.Enqueue(0);
            _duty.Draw.Next.Enqueue(draw);
            CourtCase courtCase = _duty.Cases.Draw(office, DutyKind.HoldManorCourt, "stoneleigh", DutyRig.Player, lastThingId: "mill")!;

            Assert.NotEqual("mill", courtCase.ThingId);
        }
    }

    [Fact]
    public void Make_TakesTheLordsOwnHouse_AsOnHisSide()
    {
        _duty.Retain(DutyRig.Player, "clinton");

        CourtCase courtCase = _duty.Cases.Make("beaumont", "clinton", "mill", "stoneleigh", true, DutyRig.Player);

        Assert.Equal("clinton", courtCase.LordsManId);
        Assert.Equal("clinton", courtCase.LordId);
    }

    [Fact]
    public void Draw_NeverPutsThePatronOfTheOfficeToLaw_BeforeHisOwnOfficer()
    {
        Office office = _duty.Appoint("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh");

        for (int draw = 0; draw < 3; draw++)
        {
            _duty.Draw.Next.Enqueue(draw);
            _duty.Draw.Next.Enqueue(draw);
            CourtCase courtCase = _duty.Cases.Draw(office, DutyKind.HoldManorCourt, "stoneleigh", DutyRig.Player)!;

            Assert.NotEqual(DutyRig.Crown, courtCase.FirstHouseId);
            Assert.NotEqual(DutyRig.Crown, courtCase.SecondHouseId);
        }
    }
}
