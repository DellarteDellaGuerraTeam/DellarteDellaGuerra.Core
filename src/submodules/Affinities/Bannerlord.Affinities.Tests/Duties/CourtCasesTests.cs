using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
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
