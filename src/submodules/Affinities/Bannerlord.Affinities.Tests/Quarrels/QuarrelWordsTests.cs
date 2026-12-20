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
        _tidingWords = new QuarrelTidingWords(new Names(new CampaignLookup(), _parts.Rig.ShireMap, new PlaceNames()), _words, _parts.Rig.Affinity);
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
    public void Law_NamesWhoHoldsTheSheriffsPlace_AndThatTheWeightIsAgainstThePlayer()
    {
        _parts.Appoint(OfficeKind.Sheriff, "willoughby");
        Quarrel quarrel = _parts.BeaumontAndClinton();

        Assert.Equal("willoughby holds the sheriff's place in warwickshire; the weight is against you.",
            _words.Law(quarrel, _parts.HisMans.Maintained(quarrel, QuarrelParts.Player)));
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
        Assert.Equal("Send them to a love-day (100 denars): they are made friends, and nobody loses", _words.Choice(quarrel, stakes[1], QuarrelParts.Player));
        Assert.Equal(
            "Leave beaumont to the law: beaumont goes alone, about 4 in 10 to win; your name falls by 2, and beaumont will not forget it",
            _words.Choice(quarrel, stakes[2], QuarrelParts.Player));
    }

    [Fact]
    public void Choice_ToSue_SaysTheSuitIsLost_WhenTheOtherSideHoldsTheLawOfTheShire()
    {
        _parts.Rig.Indentures.Remove("beaumont");
        _parts.Retain(QuarrelParts.Player, "warwick");
        _parts.Appoint(OfficeKind.Sheriff, "willoughby");
        Quarrel quarrel = _parts.BeaumontAndClinton(holdingId: _parts.PlayersManor().Id, first: QuarrelParts.Player);
        ChoiceStakes sue = _parts.HisHolding.Stakes(quarrel, QuarrelParts.Player)[1];

        Assert.Equal("Sue at the sessions yourself (300 denars): the law of the shire is in willoughby's hands, and you will lose",
            _words.Choice(quarrel, sue, QuarrelParts.Player));
        Assert.StartsWith("Clinton, who wears willoughby's badge, disputes your right to Croft manor at stoneleigh.",
            _words.Text(quarrel, _parts.Settle.Scales(quarrel), null));
    }

    [Fact]
    public void Tiding_TellsHowAMaintainedQuarrelEnded_WithHisNameAfter()
    {
        Quarrel quarrel = _parts.BeaumontAndClinton();

        QuarrelOutcome outcome = _parts.HisMans.Maintain(quarrel, QuarrelParts.Player, 12f);

        Assert.Equal("You maintain beaumont at law, and clinton gives way over the mill at stoneleigh. Your name for good lordship is now 53.",
            _tidingWords.Of(outcome, QuarrelParts.Player));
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
