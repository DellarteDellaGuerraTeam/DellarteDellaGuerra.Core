using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class RoundGossipTests
{
    private readonly Rig _rig = new();

    public RoundGossipTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("warwick", "lancaster", ShireFixtures.Village("stoneleigh")));
        _rig.World.LordBySettlement["stoneleigh"] = "clarence";
    }

    private static Indenture Bound(string retainer, string lord) => new(retainer, lord, 2000, 0f);

    private IEnumerable<(RumourKind, string, string?)> Told() =>
        _rig.Rumours.Rumours.Select(rumour => (rumour.Kind, rumour.HouseId, rumour.OtherHouseId));

    [Fact]
    public void OfRetaining_TellsAHouseThatChangedLordsOnce_AsAChangeOfLivery()
    {
        var round = new RetainingRound(new[] { Bound("beaumont", "warwick_house") }, new[] { Bound("beaumont", "willoughby") });

        _rig.RoundGossip.OfRetaining(round, 7f);

        Rumour rumour = Assert.Single(_rig.Rumours.Rumours);
        Assert.Equal((RumourKind.LiveryChanged, "beaumont", "warwick_house", "willoughby"),
            (rumour.Kind, rumour.HouseId, rumour.OtherHouseId, rumour.ThingId));
    }

    [Fact]
    public void OfRetaining_TellsAHouseThatServedNobody_AsTakingTheLordsFee()
    {
        var round = new RetainingRound(new[] { Bound("beaumont", "willoughby") }, Array.Empty<Indenture>());

        _rig.RoundGossip.OfRetaining(round, 7f);

        Assert.Equal(new[] { (RumourKind.LiveryTaken, "beaumont", (string?)"willoughby") }, Told());
    }

    [Fact]
    public void OfReview_TellsEachHouseThatLeft_AndOnceOfEachLordWhoseNameSank()
    {
        var review = new AffinityReview(
            new[] { Bound("beaumont", "willoughby"), Bound("grey", "willoughby") },
            new[] { Bound("percy", "neville") },
            Array.Empty<Indenture>(),
            new[] { Bound("gone", "neville") },
            Array.Empty<Indenture>());

        _rig.RoundGossip.OfReview(review, 7f);

        Assert.Equal(
            new[]
            {
                (RumourKind.LiveryLeft, "beaumont", (string?)"willoughby"),
                (RumourKind.LiveryLeft, "grey", (string?)"willoughby"),
                (RumourKind.LiveryLeft, "percy", (string?)"neville"),
                (RumourKind.NameSunk, "willoughby", (string?)null)
            },
            Told());
    }

    [Fact]
    public void OfVacancies_TellsWhoseGiftTheOfficeIsToday_AndNothingOfAnOfficeWithdrawn()
    {
        var bailiff = new Office("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh", "warwick", "beaumont", "old_lord");

        _rig.RoundGossip.OfVacancies(
            new[] { new Vacancy(bailiff, VacancyReason.NewPatron), new Vacancy(bailiff, VacancyReason.Withdrawn) }, 7f);

        Rumour rumour = Assert.Single(_rig.Rumours.Rumours);
        Assert.Equal((RumourKind.OfficeVacant, "clarence", "stoneleigh", "stoneleigh:Bailiff", "warwick"),
            (rumour.Kind, rumour.HouseId, rumour.PlaceId, rumour.ThingId, rumour.ShireId));
    }

    [Fact]
    public void OfOfficesGiven_TellsTheHolderAndThePatron()
    {
        var bailiff = new Office("stoneleigh:Bailiff", OfficeKind.Bailiff, "stoneleigh", "warwick", "beaumont", "clarence");

        _rig.RoundGossip.OfOfficesGiven(new[] { bailiff }, 7f);

        Assert.Equal(new[] { (RumourKind.OfficeGiven, "beaumont", (string?)"clarence") }, Told());
    }

    [Fact]
    public void OfManorsBought_TellsTheBuyerAndTheVillage()
    {
        _rig.RoundGossip.OfManorsBought(new[] { new Manor("hall", "Hall", "stoneleigh", "beaumont", 600, false) }, 7f);

        Rumour rumour = Assert.Single(_rig.Rumours.Rumours);
        Assert.Equal((RumourKind.ManorBought, "beaumont", "stoneleigh", "hall"), (rumour.Kind, rumour.HouseId, rumour.PlaceId, rumour.ThingId));
    }

    [Fact]
    public void OfDubbings_TellsTheHouseDubbedAndItsLord()
    {
        _rig.RoundGossip.OfDubbings(new[] { Bound("beaumont", "willoughby") }, 7f);

        Assert.Equal(new[] { (RumourKind.Dubbed, "beaumont", (string?)"willoughby") }, Told());
    }

    [Fact]
    public void OfPromisesSettled_TellsAWordKeptOrBroken_AndNothingOfAVoidOne()
    {
        _rig.RoundGossip.OfPromisesSettled(
            new[]
            {
                new Promise("p1", "willoughby", "h1", "beaumont", "okehampton", "w", 0f, PromiseStatus.Kept),
                new Promise("p2", "willoughby", "h2", "grey", "launceston", "w", 0f, PromiseStatus.Broken),
                new Promise("p3", "willoughby", "h3", "percy", "lydford", "w", 0f, PromiseStatus.Void)
            },
            7f);

        Assert.Equal(
            new[] { (RumourKind.PromiseKept, "beaumont", (string?)"willoughby"), (RumourKind.PromiseBroken, "grey", (string?)"willoughby") },
            Told());
        Assert.Equal("okehampton", _rig.Rumours.Rumours[0].ThingId);
    }
}
