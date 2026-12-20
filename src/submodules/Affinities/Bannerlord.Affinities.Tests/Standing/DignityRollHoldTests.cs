using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class DignityRollHoldTests
{
    private readonly Rig _rig = new();
    private readonly CountingPeerage _countingPeerage;
    private readonly DignityRoll _dignityRoll;

    public DignityRollHoldTests()
    {
        _countingPeerage = new CountingPeerage(_rig.World);
        _dignityRoll = new DignityRoll(_rig.Standings, _rig.World, _countingPeerage);
        _rig.World.AddHouse("house", "head");
        _rig.StandingLadder.Place("head", Dignity.Gentleman, 1f);
    }

    [Fact]
    public void Of_ReadsTheDegreeEveryTime_WhenTheRollIsNotHeld()
    {
        _dignityRoll.Of("house");
        _dignityRoll.Of("house");
        _dignityRoll.Of("house");

        Assert.Equal(3, _countingPeerage.Asked);
    }

    [Fact]
    public void Of_ReadsEachHouseOnce_WhileTheRollIsHeld()
    {
        _rig.World.AddHouse("other", "other-head");

        using (_dignityRoll.HoldStill())
        {
            _dignityRoll.Of("house");
            _dignityRoll.Of("house");
            _dignityRoll.Of("other");
            _dignityRoll.Of("other");
        }

        Assert.Equal(2, _countingPeerage.Asked);
    }

    [Fact]
    public void Of_GivesTheSameDegree_WhileTheRollIsHeld()
    {
        Dignity unheld = _dignityRoll.Of("house");

        using (_dignityRoll.HoldStill())
        {
            Assert.Equal(unheld, _dignityRoll.Of("house"));
            Assert.Equal(unheld, _dignityRoll.Of("house"));
        }
    }

    [Fact]
    public void Of_ReadsARankChangeAfresh_OnceTheHoldIsLetGo()
    {
        using (_dignityRoll.HoldStill())
        {
            _dignityRoll.Of("house");
        }

        _rig.StandingLadder.Place("head", Dignity.Esquire, 2f);

        Assert.Equal(Dignity.Esquire, _dignityRoll.Of("house"));
    }

    [Fact]
    public void Of_ReadsAfreshInANewHold_WhatTheLastHoldRead()
    {
        using (_dignityRoll.HoldStill())
        {
            _dignityRoll.Of("house");
        }

        _rig.StandingLadder.Place("head", Dignity.Esquire, 2f);

        using (_dignityRoll.HoldStill())
        {
            Assert.Equal(Dignity.Esquire, _dignityRoll.Of("house"));
        }
    }

    [Fact]
    public void HoldStill_KeepsTheDegreesHeld_UntilTheOutermostHoldIsLetGo()
    {
        using (_dignityRoll.HoldStill())
        {
            using (_dignityRoll.HoldStill())
            {
                _dignityRoll.Of("house");
            }

            _dignityRoll.Of("house");
        }

        _dignityRoll.Of("house");

        Assert.Equal(2, _countingPeerage.Asked);
    }

    [Fact]
    public void HoldStill_LetsGoOnlyOnce_WhenAHoldIsDisposedTwice()
    {
        using (_dignityRoll.HoldStill())
        {
            IDisposable inner = _dignityRoll.HoldStill();
            inner.Dispose();
            inner.Dispose();

            _dignityRoll.Of("house");
            _dignityRoll.Of("house");
        }

        Assert.Equal(1, _countingPeerage.Asked);
    }
}
