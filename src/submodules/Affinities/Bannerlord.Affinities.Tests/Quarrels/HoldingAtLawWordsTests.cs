using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

/// <summary>The words the Offices and Estates pages use for a holding at law.</summary>
public class HoldingAtLawWordsTests
{
    private readonly QuarrelParts _parts = new();
    private readonly HoldingAtLawWords _words;

    public HoldingAtLawWordsTests()
    {
        var names = new Names(new CampaignLookup(), _parts.Rig.ShireMap, new PlaceNames());
        _words = new HoldingAtLawWords(_parts.Roll, _parts.ThingWords(names), new FakeCalendar(), names);
    }

    [Fact]
    public void AnOfficeDisputed_SaysItsFeeIsWithheld_WhileTheQuarrelLasts()
    {
        Office office = _parts.Appoint(OfficeKind.JusticeOfThePeace, QuarrelParts.Player);
        _parts.BeaumontAndClinton(day: 10f, holdingId: office.Id, first: QuarrelParts.Player);

        Assert.Equal("a neighbour disputes it at law, and its fee is withheld while the quarrel lasts", _words.StandingOf(office.Id));
        Assert.Equal("withheld", _words.Withheld(office.Id));
    }

    [Fact]
    public void AHoldingLost_SaysWhoKeepsItsIncome_AndUntilWhen()
    {
        _parts.PlayersManor();
        _parts.Roll.Forfeit(new ForfeitSeason("croft", "clinton", 40f));

        Assert.StartsWith("you lost it at law, and its rents are withheld until ", _words.StandingOf("croft"));
        Assert.EndsWith(": clinton keeps them till then", _words.StandingOf("croft"));
        Assert.StartsWith("withheld until ", _words.Withheld("croft"));
    }

    [Fact]
    public void AHoldingNotAtLaw_SaysNothing()
    {
        _parts.PlayersManor();

        Assert.Null(_words.StandingOf("croft"));
        Assert.Null(_words.Withheld("croft"));
    }
}
