using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.TalkTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class QuarrelWordsTests
{
    private readonly QuarrelParts _parts = new();
    private readonly QuarrelWords _words;
    private readonly QuarrelTidingWords _tidingWords;

    public QuarrelWordsTests()
    {
        _words = _parts.Words();
        _tidingWords = new QuarrelTidingWords(new Names(new CampaignLookup(), _parts.Rig.ShireMap, new PlaceNames()), _words, _parts.Rig.Affinity, new QuarrelRules());
        _parts.Retain("beaumont", QuarrelParts.Player);
    }

    [Fact]
    public void Text_TellsTheLordOfHisMansQuarrel_AndHowTheLawOfTheShireStands()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);

        Assert.Equal(
            "Your man beaumont is at law with clinton, who wears willoughby's badge, over the mill at stoneleigh. beaumont asks your "
            + "maintenance. It lasts until day 31 at most. The sheriff's and the justice's places in warwickshire stand empty; the weight is even.",
            _words.Text(quarrel, _parts.HisMans.Maintained(quarrel, QuarrelParts.Player), null));
    }

    [Fact]
    public void Law_NamesWhoHoldsTheSheriffsPlace_AndTheHouseTheWeightIsWith()
    {
        _parts.Appoint(OfficeKind.Sheriff, "willoughby");
        Quarrel quarrel = _parts.BeaumontAndClinton();

        Assert.Equal("willoughby holds the sheriff's place in warwickshire; the weight is with clinton.",
            _words.Law(quarrel, _parts.HisMans.Maintained(quarrel, QuarrelParts.Player)));
    }

    [Fact]
    public void Law_NeverSpeaksOfThePlayer_InAQuarrelHeIsNoPartyTo_ButAsTheHolderOfThePlace()
    {
        _parts.Rig.Indentures.Remove("beaumont");
        _parts.Retain("beaumont", "warwick");
        Quarrel quarrel = _parts.BeaumontAndClinton() with { Part = QuarrelPart.None };
        var scales = new QuarrelScales(0f, 0f, 30, QuarrelParts.Player, null);

        Assert.Equal("You hold the sheriff's place in warwickshire; the weight is with clinton.", _words.Law(quarrel, scales, QuarrelParts.Player));
        Assert.EndsWith("the weight is with beaumont.", _words.Law(quarrel, new QuarrelScales(0f, 0f, 70, null, null), QuarrelParts.Player));
    }

    [Fact]
    public void Law_SaysTheWeightIsWithThePlayer_WhenHisManIsTheFavouredSide()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton();
        var scales = new QuarrelScales(0f, 0f, 70, null, null);

        Assert.EndsWith("the weight is with you.", _words.Law(quarrel, scales));
    }

    [Fact]
    public void Choice_StatesWhatEachWayCosts_AndWhatDecidesIt()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton();
        IReadOnlyList<ChoiceStakes> stakes = _parts.HisMans.Stakes(quarrel, QuarrelParts.Player);

        Assert.Equal(
            "Maintain beaumont (500 denars): your weight goes with beaumont's, about 5 in 10 to win; your name for good lordship rises by 1, "
            + "by 3 if beaumont wins; willoughby thinks the less of you",
            _words.Choice(quarrel, stakes[0], QuarrelParts.Player));
        Assert.Equal("Send them to a love-day (250 denars): half of what maintaining costs; they are made friends and nobody loses, "
                     + "but beaumont takes it as half a loaf, and your name for good lordship neither rises nor falls",
            _words.Choice(quarrel, stakes[1], QuarrelParts.Player));
        Assert.Equal(
            "Leave beaumont to the law: beaumont goes alone, about 7 in 10 to win; your name falls by 2, and beaumont will not forget it",
            _words.Choice(quarrel, stakes[2], QuarrelParts.Player));
    }

    [Fact]
    public void Choice_ToSue_ShowsTheChanceOfTheOneWeightRule_EvenWhenTheOtherSideHoldsTheLawOfTheShire()
    {
        _parts.Rig.Indentures.Remove("beaumont");
        _parts.Retain(QuarrelParts.Player, "warwick");
        _parts.Appoint(OfficeKind.Sheriff, "willoughby");
        Quarrel quarrel = _parts.BeaumontAndClinton(holdingId: _parts.PlayersManor().Id, first: QuarrelParts.Player);
        ChoiceStakes sue = _parts.HisHolding.Stakes(quarrel, QuarrelParts.Player)[1];

        Assert.Equal("Sue at the sessions yourself (300 denars): the weight of your own house and offices against willoughby's, "
                     + _words.Odds(sue.Chance), _words.Choice(quarrel, sue, QuarrelParts.Player));
        Assert.StartsWith("willoughby holds the sheriff's place", _words.Law(quarrel, _parts.HisHolding.Alone(quarrel)));
        Assert.StartsWith("Clinton, who wears willoughby's badge, disputes your right to Croft manor at stoneleigh.",
            _words.Text(quarrel, _parts.Settle.Scales(quarrel), null));
    }

    [Fact]
    public void Tiding_TellsHowAMaintainedQuarrelEnded_WithHisNameAfter()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton();

        QuarrelOutcome outcome = _parts.HisMans.Maintain(quarrel, QuarrelParts.Player, 12f);

        Assert.Equal("You maintain beaumont at law, and clinton gives way over the mill at stoneleigh. It cost you 500 denars. "
                     + "willoughby thinks the less of you (-5). Your name for good lordship is now 53.",
            _tidingWords.Of(outcome, QuarrelParts.Player));
    }

    [Fact]
    public void Tiding_OfAManLeftToTheLaw_SaysHeThinksTheLessOfThePlayer()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton();

        string? told = _tidingWords.Of(_parts.HisMans.LeaveToTheLaw(quarrel, QuarrelParts.Player, 12f), QuarrelParts.Player);

        Assert.Contains("beaumont thinks the less of you (-5).", told);
    }

    [Fact]
    public void Words_NameTheLord_AndNeverCallHimHeOrHim_SoTheyFitALady()
    {
        _parts.Rig.Indentures.Remove("beaumont");
        _parts.Retain(QuarrelParts.Player, "warwick");
        Quarrel quarrel = _parts.BeaumontAndClinton(holdingId: _parts.PlayersManor().Id, first: QuarrelParts.Player);
        ChoiceStakes ask = _parts.HisHolding.Stakes(quarrel, QuarrelParts.Player)[0];

        string said = _words.Choice(quarrel, ask, QuarrelParts.Player);

        Assert.EndsWith("Ride to warwick and ask in person", said);
        Assert.DoesNotContain(" him", said);
        Assert.DoesNotContain(" his ", said);
    }

    [Fact]
    public void Tiding_OfAHoldingLetLie_SaysWhatWasForfeit_AndUntilWhenTheOtherHouseKeepsIt()
    {
        _parts.Rig.Indentures.Remove("beaumont");
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f, holdingId: _parts.PlayersManor().Id, first: QuarrelParts.Player);

        string? told = _tidingWords.Of(_parts.HisHolding.LetItLie(quarrel, QuarrelParts.Player, 12f), QuarrelParts.Player);

        Assert.StartsWith("You let clinton have the better of you over Croft manor at stoneleigh. The 20 denars withheld are forfeit, "
                          + "and clinton keeps the rents until ", told);
        Assert.EndsWith(" You lose 5 renown.", told);
    }

    [Fact]
    public void Tiding_OfAHoldingWon_SaysWhatWasPaidBack()
    {
        _parts.Rig.Indentures.Remove("beaumont");
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f, holdingId: _parts.PlayersManor().Id, first: QuarrelParts.Player);

        string? told = _tidingWords.Of(_parts.HisHolding.Sue(quarrel, QuarrelParts.Player, 13f), QuarrelParts.Player);

        Assert.Equal("You sue clinton at the sessions over Croft manor at stoneleigh, and win. It cost you 300 denars. The 30 denars withheld are paid to you, "
                     + "and the rents come to you again.", told);
    }

    [Fact]
    public void Tiding_TellsNothing_OfAQuarrelBetweenOthers()
    {
        _parts.Rig.Indentures.Remove("beaumont");
        _parts.Retain("beaumont", "warwick");
        Quarrel quarrel = _parts.BeaumontAndClinton();

        Assert.Null(_tidingWords.Of(_parts.Settle.Execute(quarrel, QuarrelParts.Player, 17f), QuarrelParts.Player));
    }

    [Fact]
    public void RumourWords_TellOfAQuarrelBegun_Settled_AndMadeUpAtALoveDay()
    {
        RumourWords rumourWords = new TalkWordsParts(_parts.Rig).RumourWords;

        Assert.Equal("They say beaumont and clinton are at law over the mill at stoneleigh.",
            rumourWords.Sentence(new Rumour(1, 1f, RumourKind.QuarrelBegun, "beaumont", "clinton", "stoneleigh", "mill")));
        Assert.Equal("They say clinton has had the better of beaumont over Hall manor at stoneleigh.",
            rumourWords.Sentence(new Rumour(2, 1f, RumourKind.QuarrelSettled, "clinton", "beaumont", "stoneleigh", "hall")));
        Assert.Equal("They say beaumont and clinton were made friends at a love-day over the bounds of their lands at stoneleigh.",
            rumourWords.Sentence(new Rumour(3, 1f, RumourKind.QuarrelLoveDay, "beaumont", "clinton", "stoneleigh", "boundary")));
    }
}
