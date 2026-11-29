using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficePatronsTests
{
    private readonly Rig _rig = new();

    [Theory]
    [InlineData(OfficeKind.Bailiff)]
    [InlineData(OfficeKind.Steward)]
    [InlineData(OfficeKind.Constable)]
    public void PatronOf_IsTheLordOfTheSeat_ForSeatOfficesInARoyalShire(OfficeKind kind)
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york", ShireFixtures.Town("seat")));
        _rig.World.LordBySettlement["seat"] = "clan_lord";

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", kind, "seat", "essex"));

        Assert.Equal("clan_lord", patron);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff)]
    [InlineData(OfficeKind.Steward)]
    [InlineData(OfficeKind.Constable)]
    public void PatronOf_IsTheLordOfTheSeat_ForSeatOfficesInAPalatinate(OfficeKind kind)
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Palatine("durham", "york", "clan_palatine", ShireFixtures.Town("seat")));
        _rig.World.LordBySettlement["seat"] = "clan_lord";

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", kind, "seat", "durham"));

        Assert.Equal("clan_lord", patron);
    }

    [Fact]
    public void PatronOf_IsTheLordOfTheSeat_ForSeatOfficesInAnEcclesiasticalShire()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely", ShireFixtures.Town("seat")));
        _rig.World.LordBySettlement["seat"] = "clan_lord";

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", OfficeKind.Steward, "seat", "ely"));

        Assert.Equal("clan_lord", patron);
    }

    [Fact]
    public void PatronOf_IsNull_WhenTheSeatHasNoLord()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york", ShireFixtures.Town("seat")));

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", OfficeKind.Steward, "seat", "essex"));

        Assert.Null(patron);
    }

    [Theory]
    [InlineData(OfficeKind.JusticeOfThePeace)]
    [InlineData(OfficeKind.Sheriff)]
    [InlineData(OfficeKind.WardenOfTheMarches)]
    public void PatronOf_IsTheCrown_ForShireOfficesInARoyalShire(OfficeKind kind)
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york"));

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", kind, "essex", "essex"));

        Assert.Equal("york", patron);
    }

    [Theory]
    [InlineData(OfficeKind.JusticeOfThePeace)]
    [InlineData(OfficeKind.Sheriff)]
    [InlineData(OfficeKind.WardenOfTheMarches)]
    public void PatronOf_IsThePalatineLord_ForShireOfficesInAPalatinate(OfficeKind kind)
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Palatine("durham", "york", "clan_palatine"));

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", kind, "durham", "durham"));

        Assert.Equal("clan_palatine", patron);
    }

    [Fact]
    public void PatronOf_IsTheCrown_WhenThePalatinateHasNoPalatineLord()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Palatine("durham", "york", null));

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", OfficeKind.Sheriff, "durham", "durham"));

        Assert.Equal("york", patron);
    }

    [Theory]
    [InlineData(OfficeKind.JusticeOfThePeace)]
    [InlineData(OfficeKind.Sheriff)]
    [InlineData(OfficeKind.WardenOfTheMarches)]
    public void PatronOf_IsTheSee_ForShireOfficesInAnEcclesiasticalShire(OfficeKind kind)
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely"));

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", kind, "ely", "ely"));

        Assert.Equal("see_ely", patron);
    }

    [Fact]
    public void PatronOf_IsNull_WhenTheShireIsUnknown()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york"));

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", OfficeKind.Sheriff, "nowhere", "nowhere"));

        Assert.Null(patron);
    }

    [Fact]
    public void PatronOf_IsNull_WhenTheRealmHasNoCrown()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", null));

        string? patron = _rig.OfficePatrons.PatronOf(new Office("o", OfficeKind.Sheriff, "essex", "essex"));

        Assert.Null(patron);
    }
}
