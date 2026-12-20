using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Seen;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class WhoHoldsFactsReaderTests
{
    private const string Player = "player_faction";

    private readonly Rig _rig = new();
    private readonly SeenParts _seenParts;

    public WhoHoldsFactsReaderTests()
    {
        _seenParts = new SeenParts(_rig);
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("kent", "york", ShireFixtures.Town("dover"), ShireFixtures.Village("ash")));
        _rig.World.LordBySettlement["dover"] = "cobham";
        _rig.World.LordBySettlement["ash"] = "cobham";
        _rig.Offices.Save(new Office("kent:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "kent", "kent"));
        _rig.Offices.Save(new Office("kent:Sheriff", OfficeKind.Sheriff, "kent", "kent", "beaumont", "york"));
        _rig.Offices.Save(new Office("dover:Steward", OfficeKind.Steward, "dover", "kent"));
        _rig.Offices.Save(new Office("ash:Bailiff", OfficeKind.Bailiff, "ash", "kent"));
    }

    [Fact]
    public void Read_GivesTheOfficesOfTheShireGreatestFirst()
    {
        WhoHoldsFacts facts = _seenParts.WhoHoldsFactsReader.Read("dover", Player);

        Assert.Equal(new[] { "kent:Sheriff", "kent:JusticeOfThePeace" }, facts.ShireOffices.Select(office => office.OfficeId));
    }

    [Fact]
    public void Read_GivesOnlyTheOfficesOfThePlaceAsked()
    {
        WhoHoldsFacts facts = _seenParts.WhoHoldsFactsReader.Read("dover", Player);

        Assert.Equal(new[] { "dover:Steward" }, facts.PlaceOffices.Select(office => office.OfficeId));
    }

    [Fact]
    public void Read_WeighsAVacantPlaceForThePlayersPetition()
    {
        _seenParts.PetitionCheck.RefusalByOfficeId["kent:JusticeOfThePeace"] = "It asks favour of 30.";

        WhoHoldsFacts facts = _seenParts.WhoHoldsFactsReader.Read("dover", Player);

        OfficeHeld justice = facts.ShireOffices.Single(office => office.Kind == OfficeKind.JusticeOfThePeace);
        OfficeHeld steward = facts.PlaceOffices.Single();
        Assert.Equal("It asks favour of 30.", justice.Refusal);
        Assert.Null(steward.Refusal);
        Assert.Equal(7, steward.FavourSpent);
    }

    [Fact]
    public void Read_DoesNotWeighAPlaceThatIsHeld()
    {
        _seenParts.PetitionCheck.RefusalByOfficeId["kent:Sheriff"] = "It asks favour of 70.";

        OfficeHeld sheriff = _seenParts.WhoHoldsFactsReader.Read("dover", Player).ShireOffices.First();

        Assert.Null(sheriff.Refusal);
        Assert.Equal(0, sheriff.FavourSpent);
    }

    [Fact]
    public void Read_NamesTheGiftAsItStandsToday_TheLordOfThePlace()
    {
        OfficeHeld steward = _seenParts.WhoHoldsFactsReader.Read("dover", Player).PlaceOffices.Single();

        Assert.Equal("cobham", steward.PatronName);
        Assert.False(steward.InYourGift);
    }

    [Fact]
    public void Read_KnowsAPlaceInThePlayersOwnGift()
    {
        _rig.World.LordBySettlement["dover"] = Player;

        Assert.True(_seenParts.WhoHoldsFactsReader.Read("dover", Player).PlaceOffices.Single().InYourGift);
    }

    [Fact]
    public void Read_GivesNoShireAndNoOffices_ForAPlaceInNoShire()
    {
        WhoHoldsFacts facts = _seenParts.WhoHoldsFactsReader.Read("hideout_1", Player);

        Assert.Null(facts.ShireName);
        Assert.Empty(facts.ShireOffices);
        Assert.Empty(facts.PlaceOffices);
    }

    [Fact]
    public void Read_SortsOfficesByKind_WhenTheShireShareItsSeatsId()
    {
        var rig = new Rig();
        var parts = new SeenParts(rig);
        ShireFixtures.Govern(rig, ShireFixtures.Royal("dover", "york", ShireFixtures.Town("dover")));
        rig.Offices.Save(new Office("dover:Sheriff", OfficeKind.Sheriff, "dover", "dover", "beaumont", "york"));
        rig.Offices.Save(new Office("dover:Steward", OfficeKind.Steward, "dover", "dover"));

        WhoHoldsFacts facts = parts.WhoHoldsFactsReader.Read("dover", Player);

        Assert.Equal(OfficeKind.Sheriff, facts.ShireOffices.Single().Kind);
        Assert.Equal(OfficeKind.Steward, facts.PlaceOffices.Single().Kind);
    }
}
