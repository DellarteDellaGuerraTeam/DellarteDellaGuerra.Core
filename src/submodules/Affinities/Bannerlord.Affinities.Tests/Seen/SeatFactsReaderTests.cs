using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Seen;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class SeatFactsReaderTests
{
    private const string Player = "player_faction";

    private readonly Rig _rig = new();
    private readonly SeatFactsReader _seatFactsReader;

    public SeatFactsReaderTests()
    {
        _seatFactsReader = new SeenParts(_rig).SeatFactsReader;
        ShireFixtures.Govern(_rig, ShireFixtures.Royal(
            "kent", "york", ShireFixtures.Town("dover"), ShireFixtures.Castle("rochester"), ShireFixtures.Village("ash")));
        _rig.World.LordBySettlement["dover"] = "cobham";
        _rig.World.LordBySettlement["ash"] = "cobham";
        _rig.Offices.Save(new Office("kent:Sheriff", OfficeKind.Sheriff, "kent", "kent", "beaumont", "york"));
        _rig.Offices.Save(new Office("dover:Steward", OfficeKind.Steward, "dover", "kent"));
        _rig.Offices.Save(new Office("ash:Bailiff", OfficeKind.Bailiff, "ash", "kent", Player, "cobham"));
    }

    private void Manor(string id, string? holderClanId, bool isDemesne = false, bool isChurchLand = false) =>
        _rig.Manors.Save(new Manor(id, id, "ash", holderClanId, 100, isDemesne, isChurchLand));

    [Fact]
    public void Read_GivesTheShireAndWhoGovernsIt()
    {
        SeatFacts seat = _seatFactsReader.Read("dover", Player)!;

        Assert.Equal("kent", seat.ShireName);
        Assert.Equal("Royal shire", seat.Government);
        Assert.Equal("york", seat.GovernorName);
    }

    [Fact]
    public void Read_GivesTheSheriffOfTheShire()
    {
        OfficeHeld sheriff = _seatFactsReader.Read("dover", Player)!.Sheriff!;

        Assert.Equal("beaumont", sheriff.HolderName);
        Assert.Equal("york", sheriff.PatronName);
    }

    [Fact]
    public void Read_GivesTheOfficerOfThePlace_VacantWhenNobodyHoldsIt()
    {
        OfficeHeld steward = _seatFactsReader.Read("dover", Player)!.PlaceOfficer!;

        Assert.Equal(OfficeKind.Steward, steward.Kind);
        Assert.True(steward.IsVacant);
        Assert.Equal("cobham", steward.PatronName);
    }

    [Fact]
    public void Read_KnowsAnOfficeThePlayerHolds()
    {
        Assert.True(_seatFactsReader.Read("ash", Player)!.PlaceOfficer!.HeldByYou);
    }

    [Fact]
    public void Read_CountsTheManorsHeldOfTheLord_AndWhoHoldsMost()
    {
        Manor("ash:demesne", "cobham", isDemesne: true);
        Manor("ash:grange", "beaumont");
        Manor("ash:hall", "beaumont");
        Manor("ash:mill", "cobham");

        ManorsHeld manors = _seatFactsReader.Read("ash", Player)!.Manors!;

        Assert.Equal(4, manors.Count);
        Assert.Equal(2, manors.HeldOfTheLord);
        Assert.Equal("beaumont", manors.MostHeldBy);
    }

    [Fact]
    public void Read_KnowsChurchLand()
    {
        Manor("ash:demesne", null, isDemesne: true, isChurchLand: true);

        Assert.True(_seatFactsReader.Read("ash", Player)!.Manors!.IsChurchLand);
    }

    [Fact]
    public void Read_GivesNoManors_ForATownOrCastle()
    {
        Assert.Null(_seatFactsReader.Read("rochester", Player)!.Manors);
    }

    [Fact]
    public void Read_GivesNothing_ForAPlaceInNoShire()
    {
        Assert.Null(_seatFactsReader.Read("hideout_1", Player));
    }

    [Fact]
    public void Read_NeverTakesTheSheriffForTheOfficerOfThePlace_WhenTheShireShareItsSeatsId()
    {
        var rig = new Rig();
        ShireFixtures.Govern(rig, ShireFixtures.Royal("dover", "york", ShireFixtures.Town("dover")));
        rig.Offices.Save(new Office("dover:Sheriff", OfficeKind.Sheriff, "dover", "dover", "beaumont", "york"));
        rig.Offices.Save(new Office("dover:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "dover", "dover"));

        SeatFacts seat = new SeenParts(rig).SeatFactsReader.Read("dover", Player)!;

        Assert.Equal(OfficeKind.Sheriff, seat.Sheriff!.Kind);
        Assert.Null(seat.PlaceOfficer);
    }
}
