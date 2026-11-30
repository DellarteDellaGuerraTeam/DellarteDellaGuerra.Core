using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class JudgeUnpaidFeesUseCaseTests
{
    private readonly Rig _rig = new();
    private readonly HouseBuilder _houses;

    public JudgeUnpaidFeesUseCaseTests()
    {
        _houses = new HouseBuilder(_rig);
        _houses.House("lord", Dignity.Earl);
        _houses.Retain("knight", "lord", 3500);
        _houses.Retain("gentleman", "lord", 1000);
    }

    [Fact]
    public void Execute_LowersTheLordsGoodLordshipByThree_WhenHeHoldsLessThanAWeekOfHisFees()
    {
        _rig.World.Gold["lord-head"] = 374;

        IReadOnlyList<string> judged = _rig.JudgeUnpaidFees.Execute();

        Assert.Equal(new[] { "lord" }, judged);
        Assert.Equal(47, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_LeavesTheLordAlone_WhenHeHoldsExactlyAWeekOfHisFees()
    {
        _rig.World.Gold["lord-head"] = 375;

        IReadOnlyList<string> judged = _rig.JudgeUnpaidFees.Execute();

        Assert.Empty(judged);
        Assert.Null(_rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Execute_JudgesTheLordOnce_HoweverManyHousesHeRetains()
    {
        _houses.Retain("third", "lord", 1000);

        _rig.JudgeUnpaidFees.Execute();

        Assert.Equal(47, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_JudgesEveryLordWhoCannotPay_AndNoOthers()
    {
        _houses.House("rich", Dignity.Earl);
        _houses.House("poor", Dignity.Earl);
        _houses.Retain("a", "rich", 1000);
        _houses.Retain("b", "poor", 1000);
        _rig.World.Gold["rich-head"] = 10000;

        IReadOnlyList<string> judged = _rig.JudgeUnpaidFees.Execute();

        Assert.Equal(new[] { "lord", "poor" }, judged.OrderBy(clanId => clanId));
        Assert.Null(_rig.GoodLordshipLedger.Find("rich"));
    }

    [Fact]
    public void Execute_JudgesNoHouseThatRetainsNobody_ThoughItHoldsNoGold()
    {
        _houses.House("alone", Dignity.Earl);

        IReadOnlyList<string> judged = _rig.JudgeUnpaidFees.Execute();

        Assert.DoesNotContain("alone", judged);
        Assert.DoesNotContain("knight", judged);
        Assert.Null(_rig.GoodLordshipLedger.Find("alone"));
    }

    [Fact]
    public void Execute_TakesNoGoldAndEndsNoIndenture()
    {
        _rig.World.Gold["lord-head"] = 100;

        _rig.JudgeUnpaidFees.Execute();

        Assert.Equal(100, _rig.World.GoldOf("lord-head"));
        Assert.Equal(2, _rig.Indentures.GetByLord("lord").Count);
    }

    [Fact]
    public void Execute_JudgesALordWhoseHouseHasNoHead()
    {
        _houses.Retain("orphan", "headless", 1000);

        IReadOnlyList<string> judged = _rig.JudgeUnpaidFees.Execute();

        Assert.Contains("headless", judged);
    }

    [Fact]
    public void Execute_LetsTheRetainersLeaveAtTheReview_WhenTheUnpaidFeesSinkTheLordsNameBelowTwentyFive()
    {
        _rig.GoodLordshipLedger.Set("lord", 27);

        _rig.JudgeUnpaidFees.Execute();
        AffinityReview review = _rig.ReviewAffinities.Execute(null);

        Assert.Equal(24, _rig.GoodLordship.ScoreOf("lord"));
        Assert.Equal(2, review.NameSunk.Count);
    }
}
