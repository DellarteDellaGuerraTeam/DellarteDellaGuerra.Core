using DellarteDellaGuerra.Domain.Navigation;

namespace DellarteDellaGuerra.Domain.Tests.Navigation;

public class DeadEndsTests
{
    [Fact]
    public void ASearchNeverSeenToFailIsNotKnown()
    {
        var deadEnds = new DeadEnds();

        Assert.False(deadEnds.IsKnown(10, 20, 1, 3, 100));
    }

    [Fact]
    public void ASearchThatFoundNoWayIsKnownForADay()
    {
        var deadEnds = new DeadEnds();

        deadEnds.Remember(10, 20, 1, 3, 100);

        Assert.True(deadEnds.IsKnown(10, 20, 1, 3, 100));
        Assert.True(deadEnds.IsKnown(10, 20, 1, 3, 123.9));
        Assert.False(deadEnds.IsKnown(10, 20, 1, 3, 124));
    }

    [Theory]
    [InlineData(11, 20, 1, 3)]
    [InlineData(10, 21, 1, 3)]
    [InlineData(10, 20, 3, 3)]
    [InlineData(10, 20, 1, 1)]
    [InlineData(20, 10, 1, 3)]
    public void AnotherSearchIsNotKnown(int fromFace, int toFace, int travel, int ability)
    {
        var deadEnds = new DeadEnds();

        deadEnds.Remember(10, 20, 1, 3, 100);

        Assert.False(deadEnds.IsKnown(fromFace, toFace, travel, ability, 101));
    }

    [Fact]
    public void AGameLoadedFromAnEarlierHourSearchesAfresh()
    {
        var deadEnds = new DeadEnds();

        deadEnds.Remember(10, 20, 1, 3, 100);

        Assert.False(deadEnds.IsKnown(10, 20, 1, 3, 50));
    }

    [Fact]
    public void AFailureSeenAgainIsKnownForADayMore()
    {
        var deadEnds = new DeadEnds();

        deadEnds.Remember(10, 20, 1, 3, 100);
        deadEnds.Remember(10, 20, 1, 3, 124);

        Assert.True(deadEnds.IsKnown(10, 20, 1, 3, 140));
    }

    [Fact]
    public void AFullMemoryStartsAgainAndKeepsTheNewestFailure()
    {
        var deadEnds = new DeadEnds();

        for (int face = 0; face <= 4096; face++)
        {
            deadEnds.Remember(face, 20, 1, 3, 100);
        }

        Assert.False(deadEnds.IsKnown(0, 20, 1, 3, 101));
        Assert.True(deadEnds.IsKnown(4096, 20, 1, 3, 101));
    }
}
