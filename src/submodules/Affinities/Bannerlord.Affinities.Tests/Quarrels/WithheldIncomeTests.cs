using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

/// <summary>Croft manor pays 840 a year, 10 a day; the quarrel over it begins on day 10.</summary>
public class WithheldIncomeTests
{
    private readonly QuarrelParts _parts = new();
    private readonly Manor _manor;
    private readonly Quarrel _quarrel;

    public WithheldIncomeTests()
    {
        _parts.Retain(QuarrelParts.Player, "warwick");
        _manor = _parts.PlayersManor();
        _quarrel = _parts.BeaumontAndClinton(day: 10f, holdingId: _manor.Id, first: QuarrelParts.Player, second: "clinton");
        _parts.Rig.Favour.Set(QuarrelParts.Hero, "warwick", 30);
    }

    [Fact]
    public void SoFar_CountsTheRentsOfEachWholeDayOfTheQuarrel()
    {
        Assert.Equal(50, _parts.Withheld.SoFar(_quarrel, 15.5f));
        Assert.Null(_parts.EstateIncome.CollectorOf(_manor));
    }

    [Fact]
    public void Won_PaysTheWithheldSumToThePlayer_AndTheRentsRunAgain()
    {
        QuarrelOutcome outcome = _parts.HisHolding.AskLord(_quarrel, QuarrelParts.Player, 17f);

        Assert.Equal(new HoldingIncome(70, false, null), outcome.End!.Income);
        Assert.Equal(5070, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Equal(QuarrelParts.Player, _parts.EstateIncome.CollectorOf(_manor));
        Assert.Null(_parts.EstateIncome.WhyNoRent(_manor));
    }

    [Fact]
    public void Lost_ForfeitsTheWithheldSum_AndTheOtherHouseDrawsTheRentsForASeason()
    {
        _parts.Draw.Then(99);

        QuarrelOutcome outcome = _parts.HisHolding.Sue(_quarrel, QuarrelParts.Player, 17f);

        Assert.Equal("clinton", outcome.End!.WinnerId);
        Assert.Equal(new HoldingIncome(70, true, 45f), outcome.End.Income);
        Assert.Equal(4700, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Equal(RentBar.KeptByNeighbour, _parts.EstateIncome.WhyNoRent(_manor));
        Assert.Equal(new ForfeitSeason("croft", "clinton", 45f), _parts.EstateIncome.SeasonOf(_manor));
    }

    [Fact]
    public void Accounts_PayTheRentsToTheHouseThatKeepsThem_DuringTheSeason()
    {
        _parts.HisHolding.LetItLie(_quarrel, QuarrelParts.Player, 12f);
        var accounts = new EstateAccounts(_parts.Rig.Manors, _parts.Rig.World, _parts.EstateIncome, _parts.Rig.DailyRate);

        AccountLine rents = Assert.Single(accounts.Draw(), line => line.Kind == AccountKind.ManorRents && line.Amount == 10);

        Assert.Equal("clinton", rents.PartyId);
    }

    [Fact]
    public void Round_EndsTheSeasonOnItsDay_AndTheRentsComeBackToThePlayer()
    {
        _parts.HisHolding.LetItLie(_quarrel, QuarrelParts.Player, 12f);

        _parts.Round.Execute(QuarrelParts.Player, 39f);
        Assert.Equal("clinton", _parts.EstateIncome.CollectorOf(_manor));

        _parts.Round.Execute(QuarrelParts.Player, 40f);
        Assert.Equal(QuarrelParts.Player, _parts.EstateIncome.CollectorOf(_manor));
        Assert.Empty(_parts.Roll.Seasons());
    }

    [Fact]
    public void Unanswered_AtItsLastDay_IsLetLie_AndTheSumIsForfeit()
    {
        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 31f));

        Assert.Equal(new HoldingIncome(210, true, 59f), outcome.End!.Income);
        Assert.Equal(5f, outcome.RenownLost);
    }

    [Fact]
    public void Dropped_PaysTheWithheldSumBack()
    {
        _parts.Retain("clinton", QuarrelParts.Player);

        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 14f));

        Assert.Equal(QuarrelEndKind.Dropped, outcome.End!.Kind);
        Assert.Equal(new HoldingIncome(40, false, null), outcome.End.Income);
        Assert.Equal(5040, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
    }

    [Fact]
    public void AnOfficesFee_GoesToTheHouseThatKeepsIt_DuringTheSeason()
    {
        Office office = _parts.Appoint(OfficeKind.JusticeOfThePeace, QuarrelParts.Player);
        _parts.Roll.Forfeit(new ForfeitSeason(office.Id, "clinton", 40f));
        var accounts = new OfficeAccounts(_parts.Rig.Offices, _parts.Rig.OfficeCatalogue, _parts.Rig.DailyRate, _parts.Roll);

        AccountLine fee = Assert.Single(accounts.Draw(), line => line.Kind == AccountKind.OfficeFees);

        Assert.Equal("clinton", fee.PartyId);
    }
}
