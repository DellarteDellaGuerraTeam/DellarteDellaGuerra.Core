using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class VoidForeignPromisesUseCaseTests
{
    private readonly Rig _rig = new();

    public VoidForeignPromisesUseCaseTests()
    {
        _rig.World.RealmByClan["patron"] = "scotland";
        _rig.World.RealmByClan["enemy"] = "england";
        _rig.World.RealmByClan["ally"] = "scotland";
    }

    [Fact]
    public void Execute_VoidsAnOpenPromise_WhenItsBaronyLiesOutsideThePatronsRealm()
    {
        ArrangePromise(PromiseStatus.Open, seatHolderClanId: "enemy");

        var voided = VoidForeign().Execute();

        Assert.Equal(PromiseStatus.Void, Assert.Single(voided).Status);
        Assert.Equal(PromiseStatus.Void, Assert.Single(_rig.Promises.GetAll()).Status);
        Assert.Null(_rig.GoodLordshipLedger.Find("patron"));
        Assert.Empty(_rig.World.PromiseClaims);
    }

    [Fact]
    public void Execute_LeavesAnOpenPromise_WhenItsBaronyLiesInThePatronsRealm()
    {
        ArrangePromise(PromiseStatus.Open, seatHolderClanId: "ally");

        var voided = VoidForeign().Execute();

        Assert.Empty(voided);
        Assert.Equal(PromiseStatus.Open, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_LeavesAnOpenPromise_WhenNobodyHoldsTheSeat()
    {
        ArrangePromise(PromiseStatus.Open, seatHolderClanId: null);

        Assert.Empty(VoidForeign().Execute());
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    public void Execute_LeavesASettledPromiseAlone_ThoughItsBaronyLiesAbroad(PromiseStatus status)
    {
        ArrangePromise(status, seatHolderClanId: "enemy");

        Assert.Empty(VoidForeign().Execute());
        Assert.Equal(status, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_FreesTheHouseFromItsLord_OnceTheWordIsVoid()
    {
        _rig.World.AddHouse("clan", "hero");
        _rig.Indentures.Save(new Indenture("clan", "patron", 500, 1f));
        ArrangePromise(PromiseStatus.Open, seatHolderClanId: "enemy");

        VoidForeign().Execute();

        Assert.False(_rig.PromiseBond.Holds("clan"));
    }

    private VoidForeignPromisesUseCase VoidForeign() => new(_rig.Promises, _rig.BaronyRealm);

    private void ArrangePromise(PromiseStatus status, string? seatHolderClanId)
    {
        if (seatHolderClanId is not null)
        {
            _rig.World.SeatHolders["barony-1"] = seatHolderClanId;
        }

        _rig.Promises.Save(new Promise("war-1:hero", "patron", "hero", "clan", "barony-1", "war-1", 5f, status));
    }
}
