using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class VoidLapsedPromisesUseCaseTests
{
    private readonly Rig _rig = new();

    public VoidLapsedPromisesUseCaseTests()
    {
        _rig.World.RealmByClan["patron"] = "scotland";
        _rig.World.RealmByClan["clan"] = "scotland";
    }

    [Fact]
    public void Execute_VoidsAnOpenPromise_WhenThePromisedManIsDead()
    {
        ArrangePromise(PromiseStatus.Open);
        _rig.World.DeadHeroes.Add("hero");

        var voided = VoidLapsed().Execute();

        Assert.Equal(PromiseStatus.Void, Assert.Single(voided).Status);
        Assert.Equal(PromiseStatus.Void, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_VoidsAnOpenPromise_WhenThePromisedHouseHasFallen()
    {
        ArrangePromise(PromiseStatus.Open);
        _rig.World.FallenHouses.Add("clan");

        Assert.Equal(PromiseStatus.Void, Assert.Single(VoidLapsed().Execute()).Status);
    }

    [Fact]
    public void Execute_VoidsAnOpenPromise_WhenThePromisedHouseIsSwornToAnotherRealm()
    {
        ArrangePromise(PromiseStatus.Open);
        _rig.World.RealmByClan["clan"] = "england";

        Assert.Equal(PromiseStatus.Void, Assert.Single(VoidLapsed().Execute()).Status);
    }

    [Fact]
    public void Execute_LeavesAnOpenPromise_WhileThePromisedHouseCanStillTakeTheBarony()
    {
        ArrangePromise(PromiseStatus.Open);

        var voided = VoidLapsed().Execute();

        Assert.Empty(voided);
        Assert.Equal(PromiseStatus.Open, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_LeavesTheWordWithTheHeir_WhenTheHeadshipPassedBeforeTheRound()
    {
        ArrangePromise(PromiseStatus.Open);
        _rig.World.DeadHeroes.Add("hero");
        new PassOnPromisesUseCase(_rig.Promises).Execute("hero", "heir");

        Assert.Empty(VoidLapsed().Execute());
        Assert.Equal("heir", Assert.Single(_rig.Promises.GetAll()).HeroId);
    }

    [Fact]
    public void Execute_JudgesNobodyAndLeavesNoClaim_WhenItVoidsAPromise()
    {
        ArrangePromise(PromiseStatus.Open);
        _rig.World.DeadHeroes.Add("hero");

        VoidLapsed().Execute();

        Assert.Null(_rig.GoodLordshipLedger.Find("patron"));
        Assert.Empty(_rig.World.PromiseClaims);
        Assert.Empty(_rig.World.Grants);
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_LeavesASettledPromiseAlone_ThoughThePromisedManIsDead(PromiseStatus status)
    {
        ArrangePromise(status);
        _rig.World.DeadHeroes.Add("hero");

        Assert.Empty(VoidLapsed().Execute());
        Assert.Equal(status, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_FreesTheHouseFromItsLord_OnceTheWordIsVoid()
    {
        _rig.World.AddHouse("clan", "hero");
        _rig.Indentures.Save(new Indenture("clan", "patron", 500, 1f));
        ArrangePromise(PromiseStatus.Open);
        _rig.World.RealmByClan["clan"] = "england";

        VoidLapsed().Execute();

        Assert.False(_rig.PromiseBond.Holds("clan"));
    }

    private VoidLapsedPromisesUseCase VoidLapsed() => new(_rig.Promises, _rig.PromisedHouse);

    private void ArrangePromise(PromiseStatus status)
    {
        _rig.Promises.Save(new Promise("war-1:hero", "patron", "hero", "clan", "barony-1", "war-1", 5f, status));
    }
}
