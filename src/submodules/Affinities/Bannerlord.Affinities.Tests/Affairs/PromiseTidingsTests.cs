using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class PromiseTidingsTests
{
    private static readonly Promise LindsaysWord =
        new("war-1:walter", "lindsay", "walter", "player", "okehampton", "war-1", 5f, PromiseStatus.Void);

    private readonly PromiseTidings _promiseTidings;

    public PromiseTidingsTests()
    {
        var rig = new Rig();
        var campaignLookup = new CampaignLookup();
        _promiseTidings = new PromiseTidings(
            campaignLookup, rig.World, new Notifier(NullLogger<Notifier>.Instance),
            new Names(campaignLookup, rig.ShireMap, new PlaceNames()));
    }

    [Fact]
    public void OutOfRealm_TellsTheKnightHisLordCannotGiveABaronyAbroad()
    {
        Assert.Equal(
            "lindsay cannot give you Barony of okehampton: it lies outside his realm. His word to you is void.",
            _promiseTidings.OutOfRealm(LindsaysWord, asTheLord: false));
    }

    [Fact]
    public void OutOfRealm_TellsTheLordHisWordToTheHouseIsVoid()
    {
        Assert.Equal(
            "Barony of okehampton lies outside your realm and could not be held of you. Your word to player is void.",
            _promiseTidings.OutOfRealm(LindsaysWord, asTheLord: true));
    }
}
