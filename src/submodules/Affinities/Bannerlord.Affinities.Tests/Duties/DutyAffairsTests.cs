using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Ledger;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyAffairsTests
{
    private readonly DutyRig _duty = new();
    private readonly DutyAffairs _dutyAffairs;

    public DutyAffairsTests()
    {
        var parts = new DutyWordsParts(_duty);
        _dutyAffairs = new DutyAffairs(
            new CampaignLookup(), _duty.Duties, _duty.Rig.Offices, _duty.Options, _duty.Do, _duty.Judge, _duty.Discharge,
            parts.DutyChoiceWords, parts.DutyWords, new Pronouns());
    }

    private Duty Lay(Office office, DutyKind kind, float day) => _duty.Lay.Execute(office, _duty.Round.CycleOf(office, day), DutyRig.Player, day, kind)!;

    [Fact]
    public void DueAtFor_GivesEveryOpenDutyAtTheSettlement_TheSoonestDueFirst()
    {
        Office sheriff = _duty.MakeSheriff();
        Office steward = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        Lay(sheriff, DutyKind.HoldCountyCourt, 4f);
        Lay(steward, DutyKind.VictualHousehold, 1f);

        IReadOnlyList<(Duty Duty, Office Office)> due = _dutyAffairs.DueAtFor(DutyRig.Player, "warwick");

        Assert.Equal(new[] { "warwick:Steward", DutyRig.Sheriff }, due.Select(pair => pair.Office.Id));
        Assert.Empty(_dutyAffairs.DueAtFor(DutyRig.Player, "kenilworth"));
    }

    [Fact]
    public void RowsOf_GivesEachOfficeItsOwnDutyRow_ToStandUnderTheOffice()
    {
        var parts = new DutyWordsParts(_duty);
        var dutyRows = new DutyRows(_dutyAffairs, _duty.Discharge, _duty.Duties, parts.DutyWords);
        Office sheriff = _duty.MakeSheriff();
        Office steward = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        Lay(sheriff, DutyKind.HoldCountyCourt, 4f);
        Lay(steward, DutyKind.VictualHousehold, 1f);

        LedgerRow sheriffsRow = Assert.Single(dutyRows.RowsOf(DutyRig.Player, DutyRig.Sheriff));
        LedgerRow stewardsRow = Assert.Single(dutyRows.RowsOf(DutyRig.Player, "warwick:Steward"));

        Assert.Equal("Duty: hold the county court at warwick", sheriffsRow.Title);
        Assert.StartsWith("Duty: victual the household at warwick", stewardsRow.Title);
        Assert.Empty(dutyRows.RowsOf(DutyRig.Player, "kenilworth:Constable"));
    }

    [Fact]
    public void Touched_NamesThePlacesWhoseMenuGainedOrLostADuty_ButNotForAWarning()
    {
        Office steward = _duty.Appoint("warwick:Steward", OfficeKind.Steward, "warwick");
        Office constable = _duty.Appoint("kenilworth:Constable", OfficeKind.Constable, "kenilworth");
        Duty food = Lay(steward, DutyKind.VictualHousehold, 1f);
        Duty walls = Lay(constable, DutyKind.SeeToWalls, 1f);

        IReadOnlyList<string> touched = new DutyMenuPlaces().Touched(new[]
        {
            new DutyEvent(DutyEventKind.Laid, steward, food),
            new DutyEvent(DutyEventKind.Warned, constable, walls),
            new DutyEvent(DutyEventKind.Neglected, steward, food)
        });

        Assert.Equal(new[] { "warwick" }, touched);
    }
}
