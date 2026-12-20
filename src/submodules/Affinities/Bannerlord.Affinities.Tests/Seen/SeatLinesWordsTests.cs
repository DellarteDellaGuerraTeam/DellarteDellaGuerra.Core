using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Seen;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class SeatLinesWordsTests
{
    private readonly SeatLinesWords _seatLinesWords = new();

    private static OfficeHeld Office(OfficeKind kind, string? holder, bool heldByYou = false) =>
        new(kind.ToString(), kind, kind + " of somewhere", holder, heldByYou, "Warwick", false);

    private static SeatFacts Seat(OfficeHeld? sheriff = null, OfficeHeld? placeOfficer = null, ManorsHeld? manors = null) =>
        new("Kenilworth", "Warwickshire", "Royal shire", "York", sheriff, placeOfficer, manors);

    [Fact]
    public void Lines_GiveTheShireAndWhoGovernsIt()
    {
        IReadOnlyList<MapLine> lines = _seatLinesWords.Lines(Seat());

        Assert.Equal(
            new[] { new MapLine("Shire", "Warwickshire (Royal shire)"), new MapLine("Governed by", "York") },
            lines);
    }

    [Fact]
    public void Lines_GiveTheSheriffAndTheOfficerOfThePlace()
    {
        IReadOnlyList<MapLine> lines = _seatLinesWords.Lines(Seat(
            Office(OfficeKind.Sheriff, "Beaumont"), Office(OfficeKind.Constable, null)));

        Assert.Contains(new MapLine("Sheriff", "Beaumont"), lines);
        Assert.Contains(new MapLine("Constable", "vacant"), lines);
    }

    [Fact]
    public void Lines_SayYou_ForAnOfficeThePlayerHolds()
    {
        IReadOnlyList<MapLine> lines = _seatLinesWords.Lines(Seat(placeOfficer: Office(OfficeKind.Bailiff, "Player", heldByYou: true)));

        Assert.Contains(new MapLine("Bailiff", "you"), lines);
    }

    [Theory]
    [InlineData(3, 2, "Beaumont", false, "3 manors, 2 held of the lord, most by Beaumont")]
    [InlineData(1, 0, null, false, "1 manor, all in the lord's hand")]
    [InlineData(2, 0, null, true, "2 manors, church land")]
    public void Lines_TellAVillagesManors(int count, int held, string? most, bool church, string expected)
    {
        IReadOnlyList<MapLine> lines = _seatLinesWords.Lines(Seat(manors: new ManorsHeld(count, held, most, church)));

        Assert.Contains(new MapLine("Manors", expected), lines);
    }
}
