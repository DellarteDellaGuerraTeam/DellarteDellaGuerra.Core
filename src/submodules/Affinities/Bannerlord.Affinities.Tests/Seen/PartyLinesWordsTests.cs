using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Seen;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class PartyLinesWordsTests
{
    private readonly PartyLinesWords _partyLinesWords = new();

    private static HouseFacts House(
        string? lordName = null, string[]? retainers = null, string[]? offices = null, Circle circle = Circle.None) =>
        new("Beaumont", Dignity.Knight, false, lordName, retainers ?? new string[0], offices ?? new string[0],
            Repute.Middling, circle);

    [Fact]
    public void Lines_TellWhoseBadgeTheLordWears()
    {
        IReadOnlyList<MapLine> lines = _partyLinesWords.Lines(House(lordName: "Warwick"));

        Assert.Equal(new[] { new MapLine("Livery", "wears the badge of Warwick") }, lines);
    }

    [Fact]
    public void Lines_CountTheHousesALordOfNoLiveryRetains()
    {
        IReadOnlyList<MapLine> lines = _partyLinesWords.Lines(House(retainers: new[] { "Clinton", "Ferrers", "Grey" }));

        Assert.Equal(new[] { new MapLine("Livery", "retains 3 houses") }, lines);
    }

    [Fact]
    public void Lines_NameTheGreatestOffice_AndCountTheRest()
    {
        IReadOnlyList<MapLine> lines = _partyLinesWords.Lines(House(offices: new[] { "Sheriff of Warwickshire", "Constable of Kenilworth" }));

        Assert.Equal(new[] { new MapLine("Office", "Sheriff of Warwickshire +1 more") }, lines);
    }

    [Theory]
    [InlineData(Circle.YourLord, "Your lord")]
    [InlineData(Circle.YourRetainer, "Your retainer")]
    [InlineData(Circle.OfYourAffinity, "Of your affinity")]
    public void Lines_EndWithHowTheLordStandsToThePlayer(Circle circle, string expected)
    {
        IReadOnlyList<MapLine> lines = _partyLinesWords.Lines(House(lordName: "Warwick", offices: new[] { "Sheriff of Kent" }, circle: circle));

        Assert.Equal(3, lines.Count);
        Assert.Equal(new MapLine("", expected), lines[2]);
    }

    [Fact]
    public void Lines_AreNone_ForALordOfNoLiveryNoRetainersAndNoOffice()
    {
        Assert.Empty(_partyLinesWords.Lines(House(circle: Circle.Yourself)));
    }
}
