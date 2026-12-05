using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class FavourBookTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Move_SetsTheFavourAndRemembersTheChange()
    {
        _rig.Favour.Set("hero", "lord", 30);

        _rig.FavourBook.Move("hero", "lord", 75, FavourCause.Console, 4f);

        Assert.Equal(75, _rig.Favour.FavourWith("hero", "lord"));
        Assert.Equal(
            new FavourChange("hero", "lord", 30, 75, FavourCause.Console, null, 4f),
            Assert.Single(_rig.FavourHistory.Changes));
    }

    [Fact]
    public void Move_RemembersNothing_WhenTheFavourIsSetToTheSameNumber()
    {
        _rig.Favour.Set("hero", "lord", 30);

        _rig.FavourBook.Move("hero", "lord", 30, FavourCause.Console, 4f);

        Assert.Equal(30, _rig.Favour.FavourWith("hero", "lord"));
        Assert.Empty(_rig.FavourHistory.Changes);
    }

    [Fact]
    public void MoveByDeed_NamesTheDeedAsTheCause()
    {
        _rig.FavourBook.MoveByDeed("hero", "york", 5, DeedKind.Offering, 9f);

        Assert.Equal(
            new FavourChange("hero", "york", 0, 5, FavourCause.Deed, DeedKind.Offering, 9f),
            Assert.Single(_rig.FavourHistory.Changes));
    }
}
