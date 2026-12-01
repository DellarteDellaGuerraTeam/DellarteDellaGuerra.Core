using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class PassOnPromisesUseCaseTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Execute_GivesTheNewHeadTheOpenPromiseOfTheFormerHead()
    {
        ArrangePromise("father", PromiseStatus.Open);

        int passed = PassOn().Execute("father", "son");

        Assert.Equal(1, passed);
        Assert.Equal(
            new Promise("war-1:father", "lord", "son", "house", "barony-1", "war-1", 5f),
            Assert.Single(_rig.Promises.GetAll()));
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_LeavesASettledPromiseWithTheFormerHead(PromiseStatus status)
    {
        ArrangePromise("father", status);

        int passed = PassOn().Execute("father", "son");

        Assert.Equal(0, passed);
        Assert.Equal("father", Assert.Single(_rig.Promises.GetAll()).HeroId);
    }

    [Fact]
    public void Execute_LeavesThePromiseOfAnotherManAlone()
    {
        ArrangePromise("stranger", PromiseStatus.Open);

        int passed = PassOn().Execute("father", "son");

        Assert.Equal(0, passed);
        Assert.Equal("stranger", Assert.Single(_rig.Promises.GetAll()).HeroId);
    }

    [Fact]
    public void Execute_KeepsTheHouseBoundToItsLord_OnceTheNewHeadHoldsThePromise()
    {
        _rig.World.AddHouse("house", "father");
        _rig.Indentures.Save(new Indenture("house", "lord", 500, 1f));
        ArrangePromise("father", PromiseStatus.Open);
        _rig.World.HeadByClan["house"] = "son";
        Assert.False(_rig.PromiseBond.Holds("house"));

        PassOn().Execute("father", "son");

        Assert.True(_rig.PromiseBond.Holds("house"));
    }

    [Fact]
    public void Execute_LetsTheLordKeepHisWordToTheNewHead_WhenTheWarIsWon()
    {
        ArrangePromise("father", PromiseStatus.Open);
        _rig.World.DeadHeroes.Add("father");
        _rig.StandingLadder.Place("son", Dignity.Esquire, 20f);
        PassOn().Execute("father", "son");

        var settled = _rig.SettlePromises.Execute("war-1", new[] { "lord" }, 30f, null);

        Assert.Equal(PromiseStatus.Kept, Assert.Single(settled).Status);
        Assert.Equal(("barony-1", "son", 30f), Assert.Single(_rig.World.Grants));
        Assert.Equal(Dignity.Baron, _rig.StandingLadder.RankOf("son"));
    }

    private PassOnPromisesUseCase PassOn() => new(_rig.Promises);

    private void ArrangePromise(string heroId, PromiseStatus status)
    {
        _rig.Promises.Save(new Promise("war-1:" + heroId, "lord", heroId, "house", "barony-1", "war-1", 5f, status));
    }
}
