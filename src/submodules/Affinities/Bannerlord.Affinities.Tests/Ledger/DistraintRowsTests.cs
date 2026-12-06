using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Tests.AffairsTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class DistraintRowsTests
{
    private readonly Rig _rig = new();
    private readonly AffairsParts _affairsParts;
    private readonly DistraintRows _distraintRows;

    public DistraintRowsTests()
    {
        _affairsParts = new AffairsParts(_rig);
        _distraintRows = new DistraintRows(
            _rig.Distraint, _rig.Standings, _affairsParts.DistraintSummons, _affairsParts.LadderAffairs,
            _rig.StandingRules, new FakeCalendar());
        _rig.World.AddHouse("house", "hero");
        _rig.StandingLadder.Place("hero", Dignity.Esquire, 1f);
        _rig.Manors.Save(new Manor("manor-1", "First", "village-1", "house", 18000, false));
    }

    [Fact]
    public void Rows_OfferTheFineBesideKnighthood_WhenTheEsquireIsLiable()
    {
        _affairsParts.DistraintSummons.Called(10.3f);

        IReadOnlyList<LedgerRow> rows = Rows(10.3f);

        Assert.Equal(2, rows.Count);
        Assert.Equal(
            "Your manors make you liable to knighthood. Fees: 30000 denars. The king's officers come again in 7 days. "
            + "A fine keeps them away for a year.",
            rows[0].Detail);
        Assert.Equal("Take knighthood", rows[0].ActionText);
        Assert.Equal("Distraint fine", rows[1].Title);
        Assert.Equal("Or pay the fine now, and the king's officers leave you in peace for a year.", rows[1].Detail);
        Assert.Equal("15000 denars", rows[1].Value);
        Assert.Equal("Pay the fine (15000)", rows[1].ActionText);
        Assert.NotNull(rows[1].Action);
    }

    [Fact]
    public void Rows_SayUntilWhenTheFineKeepsTheOfficersAway_WhenTheEsquireHasPaidIt()
    {
        _rig.World.Gold["hero"] = 15000;
        _rig.Distraint.PayFine("hero", "house", 10f);

        LedgerRow row = Assert.Single(Rows(12f));

        Assert.Equal(
            "An esquire worth 12000 a year is distrained to knighthood. Your fine keeps the king's officers away until day "
            + (10f + FeudalYear.Days) + ".",
            row.Detail);
        Assert.Null(row.Action);
    }

    [Fact]
    public void Rows_SayNothingOfAFine_WhenTheFineHasRunOut()
    {
        _rig.World.Gold["hero"] = 15000;
        _rig.Distraint.PayFine("hero", "house", 10f);

        // The rents fall below the line, so the year's end brings no new liability to hide the note.
        _rig.Manors.Save(new Manor("manor-1", "First", "village-1", "house", 6000, false));

        LedgerRow row = Assert.Single(Rows(10f + FeudalYear.Days + 1f));

        Assert.Equal("An esquire worth 12000 a year is distrained to knighthood.", row.Detail);
    }

    [Fact]
    public void Rows_SayWhatTheManorsAreWorth_ToAKnight()
    {
        _rig.StandingLadder.Raise("hero", Dignity.Knight, 2f);

        LedgerRow row = Assert.Single(_distraintRows.Rows("hero", "house", Dignity.Knight, "18000 a year", 12f));

        Assert.Equal("What all your manors are worth in a year, which counts toward distraint. Rent from manors in other lords' villages comes to you in the daily accounts; your demesne pays no rent, its yield comes with the village's taxes.", row.Detail);
    }

    private IReadOnlyList<LedgerRow> Rows(float today) =>
        _distraintRows.Rows("hero", "house", Dignity.Esquire, "18000 a year", today);
}
