using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class RumourWordsTests
{
    private readonly Rig _rig = new();
    private readonly TalkWordsParts _parts;

    public RumourWordsTests()
    {
        _parts = new TalkWordsParts(_rig);
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("Warwickshire", "lancaster", ShireFixtures.Village("kenilworth")));
        _rig.Offices.Save(new Office("kenilworth:Bailiff", OfficeKind.Bailiff, "kenilworth", "Warwickshire"));
        _rig.Offices.Save(new Office("Warwickshire:Sheriff", OfficeKind.Sheriff, "Warwickshire", "Warwickshire"));
        _rig.Manors.Save(new Manor("hall", "Hall manor", "kenilworth", "beaumont", 600, false));
    }

    private string Said(RumourKind kind, string house, string? other = null, string? thing = null) =>
        _parts.RumourWords.Sentence(new Rumour(1, 1f, kind, house, other, ThingId: thing));

    [Fact]
    public void Sentence_TellsOfLiveries_TakenChangedLeftAndCastOff()
    {
        Assert.Equal("They say beaumont has taken willoughby's fee.", Said(RumourKind.LiveryTaken, "beaumont", "willoughby"));
        Assert.Equal("They say beaumont has left willoughby's livery for warwick's.",
            Said(RumourKind.LiveryChanged, "beaumont", "warwick", "willoughby"));
        Assert.Equal("They say beaumont has given back willoughby's livery.", Said(RumourKind.LiveryLeft, "beaumont", "willoughby"));
        Assert.Equal("They say willoughby has cast off beaumont.", Said(RumourKind.CastOff, "beaumont", "willoughby"));
    }

    [Fact]
    public void Sentence_TellsOfAHeadOfHouseDubbed_AtHisLordsHand()
    {
        Assert.Equal("They say the head of beaumont was dubbed knight at willoughby's hand.",
            Said(RumourKind.Dubbed, "beaumont", "willoughby"));
    }

    [Fact]
    public void Sentence_TellsOfAnOfficeEmpty_AndWhoseGiftItIs()
    {
        Assert.Equal("The bailiff's place at kenilworth stands empty; it is clarence's to give.",
            Said(RumourKind.OfficeVacant, "clarence", thing: "kenilworth:Bailiff"));
    }

    [Fact]
    public void Sentence_TellsOfAnOfficeGivenOrTakenBack()
    {
        Assert.Equal("They say beaumont has the place of Sheriff of Warwickshire, by lancaster's gift.",
            Said(RumourKind.OfficeGiven, "beaumont", "lancaster", "Warwickshire:Sheriff"));
        Assert.Equal("They say clarence has taken the bailiff's place at kenilworth back from beaumont.",
            Said(RumourKind.OfficeTakenBack, "beaumont", "clarence", "kenilworth:Bailiff"));
    }

    [Fact]
    public void Sentence_TellsOfAManorBought_ByItsNameAndVillage()
    {
        Assert.Equal("They say beaumont has bought Hall manor at kenilworth.", Said(RumourKind.ManorBought, "beaumont", thing: "hall"));
    }

    [Fact]
    public void Sentence_TellsOfABaronyPromised_KeptOrBroken()
    {
        Assert.Equal("They say willoughby has promised beaumont Barony of okehampton when the feud is won.",
            Said(RumourKind.BaronyPromised, "beaumont", "willoughby", "okehampton"));
        Assert.Equal("They say willoughby has kept the word given: beaumont holds Barony of okehampton now.",
            Said(RumourKind.PromiseKept, "beaumont", "willoughby", "okehampton"));
        Assert.Equal("They say willoughby has broken faith with beaumont over Barony of okehampton.",
            Said(RumourKind.PromiseBroken, "beaumont", "willoughby", "okehampton"));
    }

    [Fact]
    public void Sentence_TellsOfALordWhoseNameSankBelowTheLeavingMark()
    {
        Assert.Equal("They say willoughby is an ill lord to those who wear the badge, and they are leaving.",
            Said(RumourKind.NameSunk, "willoughby"));
    }

    [Fact]
    public void Sentence_TellsOfAMusterCalled_AndWhomItRidesAgainst()
    {
        Assert.Equal("They say warwick has called out the affinity against willoughby.",
            Said(RumourKind.MusterCalled, "warwick", "willoughby"));
        Assert.Equal("They say warwick has called out the affinity.", Said(RumourKind.MusterCalled, "warwick"));
    }

    [Fact]
    public void Sentence_NeverSpeaksOfAnotherHeroAsHeOrShe()
    {
        foreach (RumourKind kind in Enum.GetValues(typeof(RumourKind)))
        {
            Assert.DoesNotMatch(@"\b(he|his|him|she|her)\b", Said(kind, "beaumont", "willoughby", "hall"));
        }
    }

    [Fact]
    public void Sentence_GivesEveryKindItsOwnWords()
    {
        foreach (RumourKind kind in Enum.GetValues(typeof(RumourKind)))
        {
            Assert.DoesNotContain("something of", Said(kind, "beaumont", "willoughby", "hall"));
        }
    }
}
