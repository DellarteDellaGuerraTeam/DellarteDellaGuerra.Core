using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Service;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class HisHoldingQuarrelUseCaseTests
{
    private readonly QuarrelParts _parts = new();
    private readonly Manor _manor;
    private readonly Quarrel _quarrel;

    public HisHoldingQuarrelUseCaseTests()
    {
        _parts.Retain(QuarrelParts.Player, "warwick");
        _manor = _parts.PlayersManor();
        _quarrel = _parts.BeaumontAndClinton(day: 10f, holdingId: _manor.Id, first: QuarrelParts.Player, second: "clinton");
        _parts.Rig.Favour.Set(QuarrelParts.Hero, "warwick", 30);
    }

    [Fact]
    public void AskLord_SpendsFavourWithHim_AndHisWeightGoesWithThePlayers()
    {
        QuarrelOutcome outcome = _parts.HisHolding.AskLord(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.Maintained, outcome.End!.Kind);
        Assert.Equal(QuarrelParts.Player, outcome.End.WinnerId);
        Assert.Equal(71, outcome.Chance);
        Assert.Equal(20, outcome.FavourAfter);
        Assert.Equal(20, _parts.Rig.Favour.FavourWith(QuarrelParts.Hero, "warwick"));
        Assert.Equal(FavourCause.Maintenance, _parts.Rig.FavourHistory.Changes.Last().Cause);
        Assert.Equal(51, _parts.Rig.GoodLordship.ScoreOf("warwick"));
        Assert.Equal(49, _parts.Rig.GoodLordship.ScoreOf("willoughby"));
        Assert.Equal(QuarrelParts.Player, _parts.EstateIncome.CollectorOf(_manor));
    }

    [Fact]
    public void AskLord_IsRefused_WithTooLittleFavour_OrWithNoLord()
    {
        _parts.Rig.Favour.Set(QuarrelParts.Hero, "warwick", 9);
        Assert.Equal(QuarrelRefusal.TooLittleFavour, _parts.HisHolding.AskLord(_quarrel, QuarrelParts.Player, 12f).Refusal);

        _parts.Rig.Indentures.Remove(QuarrelParts.Player);
        Assert.Equal(QuarrelRefusal.NoLord, _parts.HisHolding.AskLordRefusal(QuarrelParts.Player));
        Assert.NotNull(_parts.Roll.Find(_quarrel.Id));
    }

    [Fact]
    public void Stakes_OfferNoLordsMaintenance_ToAManWhoWearsNoLivery()
    {
        _parts.Rig.Indentures.Remove(QuarrelParts.Player);

        IReadOnlyList<ChoiceStakes> stakes = _parts.HisHolding.Stakes(_quarrel, QuarrelParts.Player);

        Assert.Equal(new[] { QuarrelChoice.Sue, QuarrelChoice.LetItLie }, stakes.Select(each => each.Choice));
    }

    [Fact]
    public void AskLord_IsRefused_WhileTheLordIsHeldAPrisoner()
    {
        _parts.Rig.World.HeldHeroes.Add("richard_neville");

        Assert.Equal(QuarrelRefusal.LordCaptive, _parts.HisHolding.AskLordRefusal(QuarrelParts.Player));
    }

    [Fact]
    public void Sue_CostsGold_AndTheOneWeightRuleDecides_WithNoLordOnThePlayersSide()
    {
        IReadOnlyList<ChoiceStakes> stakes = _parts.HisHolding.Stakes(_quarrel, QuarrelParts.Player);
        Assert.Equal(_parts.HisHolding.Alone(_quarrel).FirstChance, stakes[1].Chance);
        Assert.Null(_parts.HisHolding.Alone(_quarrel).FirstLordId);

        QuarrelOutcome outcome = _parts.HisHolding.Sue(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.Sued, outcome.End!.Kind);
        Assert.Equal(QuarrelParts.Player, outcome.End.WinnerId);
        Assert.Equal(4700 + 20, _parts.Rig.World.GoldOf(QuarrelParts.Hero));
        Assert.Equal(50, _parts.Rig.GoodLordship.ScoreOf("warwick"));
        Assert.Equal(49, _parts.Rig.GoodLordship.ScoreOf("willoughby"));
    }

    [Fact]
    public void Sue_WhenTheOtherSidesLordHoldsTheSheriffsPlace_IsWeighed_NotLostForCertain()
    {
        _parts.Appoint(OfficeKind.Sheriff, "willoughby");
        QuarrelScales scales = _parts.HisHolding.Alone(_quarrel);

        QuarrelOutcome outcome = _parts.HisHolding.Sue(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(scales.FirstChance, outcome.Chance);
        Assert.InRange(outcome.Chance!.Value, 10, 49);
        Assert.Equal(QuarrelParts.Player, outcome.End!.WinnerId);
    }

    [Fact]
    public void LetItLie_TheOtherSideHasItsWay_HeLosesALittleRenown_AndTheOtherHouseKeepsTheRentsASeason()
    {
        QuarrelOutcome outcome = _parts.HisHolding.LetItLie(_quarrel, QuarrelParts.Player, 12f);

        Assert.Equal(QuarrelEndKind.LeftAlone, outcome.End!.Kind);
        Assert.Equal("clinton", outcome.End.WinnerId);
        Assert.Equal(5f, _parts.Renown.Lost[QuarrelParts.Player]);
        Assert.Equal("clinton", _parts.EstateIncome.CollectorOf(_manor));
        Assert.Equal(new HoldingIncome(20, true, 40f), outcome.End.Income);
    }

    [Fact]
    public void WillAskLord_LeavesTheQuarrelOpen_UntilHeSpeaksToHisLord()
    {
        _parts.HisHolding.WillAskLord(_quarrel);

        Assert.True(_parts.Roll.Find(_quarrel.Id)!.AskedLord);
        Assert.Null(_parts.EstateIncome.CollectorOf(_manor));
    }

    [Fact]
    public void Round_AQuarrelOverHisHolding_UnansweredWhenItsDaysRunOut_IsLetLie()
    {
        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 31f));

        Assert.Equal(QuarrelEndKind.LeftAlone, outcome.End!.Kind);
        Assert.Equal(5f, outcome.RenownLost);
    }

    [Fact]
    public void Round_DropsTheQuarrel_WhenThePlayerNoLongerHoldsTheThing()
    {
        _parts.Rig.Manors.Save(_manor with { HolderClanId = "beauchamp" });

        QuarrelOutcome outcome = Assert.Single(_parts.Round.Execute(QuarrelParts.Player, 11f));

        Assert.Equal(QuarrelEndKind.Dropped, outcome.End!.Kind);
    }
}
