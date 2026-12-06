using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class SuitorTidingsTests
{
    private readonly Rig _rig = new();
    private readonly SuitorTidings _suitorTidings;

    public SuitorTidingsTests()
    {
        _suitorTidings = new SuitorTidings(_rig.Suitors, new Notifier(NullLogger<Notifier>.Instance));
        ArrangeRealm("player", Dignity.Duke);
    }

    [Fact]
    public void Count_SaysOneHouseWouldTakeHisFee_WhenOneHouseWould()
    {
        ArrangeRealm("willoughby", Dignity.Knight);

        Assert.Equal("1 house would take your fee.", _suitorTidings.Count("player"));
    }

    [Fact]
    public void Count_SaysNothing_WhenNoMoreHousesWouldTakeHisFeeThanAtTheLastCount()
    {
        ArrangeRealm("willoughby", Dignity.Knight);
        _suitorTidings.Count("player");

        Assert.Null(_suitorTidings.Count("player"));
    }

    [Fact]
    public void Count_CountsOnlyTheHousesTheLedgerListsNow_WhenTheWeeksFadeHasTakenOneAway()
    {
        ArrangeRealm("courtenay", Dignity.Duke);
        ArrangeRealm("beaumont", Dignity.Knight);
        new HouseBuilder(_rig).Retain("beaumont", "courtenay");
        _rig.GoodLordshipLedger.Set("player", 60);
        _rig.GoodLordshipLedger.Set("courtenay", 50);
        Assert.Equal(new[] { "beaumont" }, _rig.Suitors.Of("player"));

        new FadeGoodLordshipUseCase(_rig.GoodLordship, _rig.RetainingRules).Execute(new[] { "player", "courtenay" });

        Assert.Empty(_rig.Suitors.Of("player"));
        Assert.Null(_suitorTidings.Count("player"));
    }

    [Fact]
    public void TellIfDue_CountsNothing_UntilTheWeekIsDone()
    {
        ArrangeRealm("willoughby", Dignity.Knight);

        _suitorTidings.TellIfDue("player");

        Assert.Equal("1 house would take your fee.", _suitorTidings.Count("player"));
    }

    private void ArrangeRealm(string clanId, Dignity dignity)
    {
        new HouseBuilder(_rig).House(clanId, dignity);
        _rig.World.RealmByClan[clanId] = "lancaster";
    }
}
