using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class OpeningWordsTests
{
    private const string Lord = "clarence";

    private readonly Rig _rig = new();
    private readonly TalkWordsParts _parts;

    public OpeningWordsTests()
    {
        _parts = new TalkWordsParts(_rig);
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("Warwickshire", "lancaster", ShireFixtures.Village("kenilworth")));
        _rig.Offices.Save(new Office("kenilworth:Bailiff", OfficeKind.Bailiff, "kenilworth", "Warwickshire"));
        _rig.Offices.Save(new Office("Warwickshire:Sheriff", OfficeKind.Sheriff, "Warwickshire", "Warwickshire"));
        _rig.Manors.Save(new Manor("hall", "Hall manor", "kenilworth", "beaumont", 600, false));
    }

    private string Said(Opening opening, int favour = 0) => _parts.OpeningWords.Answer(new[] { opening }, Lord, favour);

    [Fact]
    public void Answer_TellsOfAnOfficeInHisGift_AndTheFavourItWants()
    {
        var bailiwick = new Opening(OpeningKind.OfficeInHisGift, Lord, "kenilworth:Bailiff", 15);

        Assert.Equal("The bailiff's place at kenilworth is mine to give, and it stands empty. Earn 15 of my favour and ask me for it.",
            Said(bailiwick));
        Assert.EndsWith("You have favour enough with me: ask me for it.", Said(bailiwick, favour: 15));
    }

    [Fact]
    public void Answer_TellsOfHisLiveryAndHisCompany()
    {
        Assert.Equal("I would take you into my livery. Earn 20 of my favour and ask me.",
            Said(new Opening(OpeningKind.Livery, Lord, Amount: 20)));
        Assert.Equal("I would take you into my company, for wages.", Said(new Opening(OpeningKind.Company, Lord)));
    }

    [Fact]
    public void Answer_TellsOfAFeudWithBaroniesToPromise_HisOwnOrHisLords()
    {
        Assert.Equal("I am at feud with mowbray, and have baronies to promise to the knights of my livery who serve me in it.",
            Said(new Opening(OpeningKind.BaroniesToPromise, Lord, "mowbray")));
        Assert.Equal("york is at feud with mowbray, and has baronies to promise to the knights of that livery who serve in it.",
            Said(new Opening(OpeningKind.BaroniesToPromise, "york", "mowbray")));
    }

    [Fact]
    public void Answer_SaysWhoToSee_ForAnOfficeOfTheShireOrAManor()
    {
        Assert.Equal("The place of Sheriff of Warwickshire stands empty; see lancaster, whose gift it is.",
            Said(new Opening(OpeningKind.OfficeOfTheShire, "lancaster", "Warwickshire:Sheriff", 50)));
        Assert.Equal("Hall manor at kenilworth is to be had for 6000 denars; see beaumont, who holds it.",
            Said(new Opening(OpeningKind.ManorForSale, "beaumont", "hall", 6000)));
    }

    [Fact]
    public void Answer_NeverSendsThePlayerToTheLordHimself_ForHisOwnManorOrOfficeOfHisGift()
    {
        Assert.Equal("Hall manor at kenilworth is to be had for 6000 denars; it is mine to sell, so speak to me of it.",
            Said(new Opening(OpeningKind.ManorForSale, Lord, "hall", 6000)));
        Assert.Equal("The place of Sheriff of Warwickshire stands empty, and it is mine to give; speak to me of it.",
            Said(new Opening(OpeningKind.OfficeOfTheShire, Lord, "Warwickshire:Sheriff", 50)));
    }

    [Fact]
    public void Answer_IsNoneThatIKnow_WhenNothingIsGoing()
    {
        Assert.Equal("None that I know.", _parts.OpeningWords.Answer(Array.Empty<Opening>(), Lord, 0));
    }

    [Fact]
    public void Answer_TellsEachOpening_InTheOrderGiven()
    {
        string said = _parts.OpeningWords.Answer(
            new[] { new Opening(OpeningKind.Company, Lord), new Opening(OpeningKind.ManorForSale, null, "hall", 6000) }, Lord, 0);

        Assert.Equal("I would take you into my company, for wages. Hall manor at kenilworth is to be had for 6000 denars.", said);
    }
}
