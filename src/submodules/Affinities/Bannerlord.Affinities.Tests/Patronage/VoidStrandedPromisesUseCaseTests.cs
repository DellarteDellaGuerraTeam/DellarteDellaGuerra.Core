using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class VoidStrandedPromisesUseCaseTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Execute_VoidsAnOpenPromise_WhenItsWarIsNoLongerWaged()
    {
        ArrangePromise(PromiseStatus.Open);

        var voided = VoidStranded().Execute();

        Assert.Equal(PromiseStatus.Void, Assert.Single(voided).Status);
        Assert.Equal(PromiseStatus.Void, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_LeavesAnOpenPromise_WhileItsWarIsStillWaged()
    {
        ArrangePromise(PromiseStatus.Open);
        _rig.World.AddFeud("patron", new Feud("war-1", "enemy"));

        var voided = VoidStranded().Execute();

        Assert.Empty(voided);
        Assert.Equal(PromiseStatus.Open, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_VoidsOnlyThePromisesOfTheWarThatIsOver_WhenAnotherIsStillWaged()
    {
        ArrangePromise(PromiseStatus.Open);
        _rig.Promises.Save(new Promise("war-2:other", "ally", "other", "other-clan", "barony-2", "war-2", 6f));
        _rig.World.AddFeud("ally", new Feud("war-2", "foe"));

        var voided = VoidStranded().Execute();

        Assert.Equal("war-1:hero", Assert.Single(voided).Id);
        Assert.Equal(PromiseStatus.Open, _rig.Promises.GetAll().Single(promise => promise.WarId == "war-2").Status);
    }

    [Fact]
    public void Execute_JudgesNobodyAndLeavesNoClaim_WhenItVoidsAPromise()
    {
        ArrangePromise(PromiseStatus.Open);

        VoidStranded().Execute();

        Assert.Null(_rig.GoodLordshipLedger.Find("patron"));
        Assert.Empty(_rig.World.PromiseClaims);
        Assert.Empty(_rig.World.Grants);
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_LeavesASettledPromiseAlone_ThoughItsWarIsOver(PromiseStatus status)
    {
        ArrangePromise(status);

        var voided = VoidStranded().Execute();

        Assert.Empty(voided);
        Assert.Equal(status, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_FreesTheHouseFromTheLordItWasHeldTo_OnceTheStrandedWordIsVoid()
    {
        _rig.World.AddHouse("clan", "hero");
        _rig.Indentures.Save(new Indenture("clan", "patron", 500, 1f));
        ArrangePromise(PromiseStatus.Open);
        Assert.True(_rig.PromiseBond.Holds("clan"));

        VoidStranded().Execute();

        Assert.False(_rig.PromiseBond.Holds("clan"));
    }

    private VoidStrandedPromisesUseCase VoidStranded() => new(_rig.Promises, _rig.World);

    private void ArrangePromise(PromiseStatus status)
    {
        _rig.Promises.Save(new Promise("war-1:hero", "patron", "hero", "clan", "barony-1", "war-1", 5f, status));
    }
}
