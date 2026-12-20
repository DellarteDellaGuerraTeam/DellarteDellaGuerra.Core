using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Tests.TalkTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyTidingWordsTests
{
    private readonly DutyRig _duty = new();
    private readonly DutyWordsParts _parts;
    private readonly Office _sheriff;
    private readonly Duty _court;

    public DutyTidingWordsTests()
    {
        _parts = new DutyWordsParts(_duty);
        _sheriff = _duty.MakeSheriff();
        _court = new Duty(DutyRig.Sheriff, DutyKind.HoldCountyCourt, 3f, 13f, "warwick");
    }

    private string Told(DutyEventKind kind, int? favour = null, DutyHindrance hindrance = DutyHindrance.None, string? patronId = DutyRig.Crown) =>
        _parts.DutyTidingWords.Of(new DutyEvent(kind, _sheriff, _court, patronId, favour, hindrance));

    [Fact]
    public void Of_ADutyLaid_SaysWhatItAsks_ByWhen_AndWhatItEarnsAndCosts()
    {
        Assert.Equal(
            "Your duty as Sheriff of warwickshire: hold the county court at warwick, before day 13. Done, it earns 4 favour "
            + "with york and 600 denars; left undone, it costs 6 favour.",
            Told(DutyEventKind.Laid));
    }

    [Fact]
    public void Of_ADutyNearItsDay_SaysHowFewDaysRemain()
    {
        Assert.Equal("2 days remain to hold the county court at warwick, your duty as Sheriff of warwickshire.", Told(DutyEventKind.Warned));
    }

    [Fact]
    public void Of_ADutyHinderedByCaptivity_SaysItIsLaidAgain()
    {
        Assert.Equal(
            "You were held captive, so your duty as Sheriff of warwickshire is laid on you again: hold the county court at warwick, before day 13.",
            Told(DutyEventKind.Hindered, hindrance: DutyHindrance.Captive));
    }

    [Theory]
    [InlineData(DutyHindrance.Besieged, "warwick was under siege")]
    [InlineData(DutyHindrance.HeldByEnemy, "warwick was held by your enemies")]
    [InlineData(DutyHindrance.Raided, "warwick was raided")]
    public void Of_ADutySetAside_SaysWhatHinderedIt_AndThatItIsNoBlame(DutyHindrance hindrance, string opening)
    {
        Assert.Equal(
            opening + ", so your duty as Sheriff of warwickshire (hold the county court at warwick) is set aside without blame. "
            + "Another will be laid in its turn.",
            Told(DutyEventKind.SetAside, hindrance: hindrance));
    }

    [Theory]
    [InlineData(DutyKind.TakeOutlaw, "No outlaws were")]
    [InlineData(DutyKind.RideTheMarch, "No outlaws or enemies were")]
    public void Of_ADutyOfTheFieldWithNobodyToFight_SaysItIsDischargedWithoutBlame(DutyKind kind, string opening)
    {
        var field = new DutyEvent(DutyEventKind.SetAside, _sheriff, _court with { Kind = kind, PlaceId = null }, Hindrance: DutyHindrance.NoOutlaws);

        Assert.Equal(
            opening + " to be found in warwickshire; your duty as Sheriff of warwickshire is discharged without blame, "
            + "and without its perquisites.",
            _parts.DutyTidingWords.Of(field));
    }

    [Fact]
    public void Of_ADutyNeglected_SaysTheFavourLost_AndWhatTheNextNeglectWouldCost()
    {
        Assert.Equal(
            "You did not hold the county court at warwick, and your duty as Sheriff of warwickshire has lapsed. Your favour with "
            + "york falls to 24. Leave the next one undone and you will be turned out of the office.",
            Told(DutyEventKind.Neglected, 24));
    }

    [Fact]
    public void Of_AnOfficeLostForNeglect_SaysWhoTurnedThePlayerOut()
    {
        Assert.Equal(
            "You did not hold the county court at warwick. york has turned you out of the office of Sheriff of warwickshire "
            + "for neglect. Your favour with york falls to 18.",
            Told(DutyEventKind.TurnedOut, 18));
    }

    [Fact]
    public void LordLeans_TellsThatThePlayersLordWouldSeeHisManWin()
    {
        Duty duty = _court with { Case = new CourtCase("beaumont", "clinton", "mill", "warwick", true, "clinton", "beauchamp") };

        Assert.Equal("beauchamp lets you know that clinton, who wears the same badge as you, should win at the county court.",
            _parts.DutyTidingWords.LordLeans(duty));
        Assert.Equal("", _parts.DutyTidingWords.LordLeans(_court));
    }

    [Fact]
    public void LordLeans_TellsThatTheLordsOwnHouseIsAtLaw()
    {
        Duty duty = _court with { Case = new CourtCase("beaumont", "clinton", "mill", "warwick", true, "clinton", "clinton") };

        Assert.Equal("clinton lets you know that his own house is at law at the county court, and he would see it win.",
            _parts.DutyTidingWords.LordLeans(duty));
    }

    [Fact]
    public void RumourWords_TellOfAnOfficerTurnedOut_AndOfAJudgementSold()
    {
        var talk = new TalkWordsParts(_duty.Rig);

        Assert.Equal("They say york has turned player out of the place of Sheriff of warwickshire for neglect.",
            talk.RumourWords.Sentence(new Rumour(1, 1f, RumourKind.TurnedOutForNeglect, DutyRig.Player, DutyRig.Crown, ThingId: DutyRig.Sheriff)));
        Assert.Equal("They say the Sheriff of warwickshire packed the jury for clinton.",
            talk.RumourWords.Sentence(new Rumour(2, 1f, RumourKind.JudgementSold, DutyRig.Player, "clinton", ThingId: DutyRig.Sheriff)));
    }

    [Theory]
    [InlineData(DeedKind.DutyDone, "A duty of office done")]
    [InlineData(DeedKind.DutyNeglected, "A duty of office neglected")]
    [InlineData(DeedKind.LordsManMaintained, "Your lord's man upheld at law")]
    [InlineData(DeedKind.LordsManFailed, "Your lord's man found against at law")]
    [InlineData(DeedKind.JusticeSold, "Known to sell judgements")]
    public void DeedWords_NameTheDeedsOfDuty(DeedKind kind, string expected)
    {
        Assert.Equal(expected, new DeedWords().Describe(kind));
    }
}
