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
            "Your duty as Sheriff of warwickshire: hold the county court at warwick, before day 13. Ride there and take it up "
            + "from the town's menu. Done, it earns 4 favour with york and 600 denars; left undone, it costs 6 favour.",
            Told(DutyEventKind.Laid));
    }

    [Theory]
    [InlineData("kenilworth", "castle")]
    [InlineData("stoneleigh", "village")]
    public void Of_ADutyLaid_SaysWhoseMenuItIsTakenUpFrom(string placeId, string kindOfPlace)
    {
        var laid = new DutyEvent(DutyEventKind.Laid, _sheriff, _court with { PlaceId = placeId }, DutyRig.Crown);

        Assert.Contains("Ride there and take it up from the " + kindOfPlace + "'s menu.", _parts.DutyTidingWords.Of(laid));
    }

    [Fact]
    public void Of_ADutyOfTheFieldLaid_SaysToFindABandAndBeatIt()
    {
        var laid = new DutyEvent(DutyEventKind.Laid, _sheriff, _court with { Kind = DutyKind.TakeOutlaw, PlaceId = null }, DutyRig.Crown);

        Assert.Contains(", before day 13. Find a band in the shire and beat it. Done,", _parts.DutyTidingWords.Of(laid));
    }

    [Fact]
    public void Of_TheWallsDutyLaid_SaysWhatPayingForTheRepairCosts()
    {
        var laid = new DutyEvent(
            DutyEventKind.Laid, _sheriff, _court with { Kind = DutyKind.SeeToWalls, PlaceId = "kenilworth", Amount = 1000 }, DutyRig.Crown);

        Assert.EndsWith("Paying for the repair yourself costs 1,000 denars.", _parts.DutyTidingWords.Of(laid));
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
    [InlineData(DeedKind.JusticeSold, "Known to be corrupt in office")]
    [InlineData(DeedKind.LordsOwnCauseUpheld, "Your lord's own cause upheld at law")]
    [InlineData(DeedKind.LordsOwnCauseFailed, "Your lord's own cause found against at law")]
    [InlineData(DeedKind.ClerkNamed, "A shortfall laid on the clerk who took it")]
    [InlineData(DeedKind.RentsRemitted, "The rents of the poor remitted")]
    public void DeedWords_NameTheDeedsOfDuty(DeedKind kind, string expected)
    {
        Assert.Equal(expected, new DeedWords().Describe(kind));
    }
}
