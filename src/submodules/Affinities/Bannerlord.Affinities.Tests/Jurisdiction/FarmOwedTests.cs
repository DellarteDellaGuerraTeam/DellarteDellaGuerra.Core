using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class FarmOwedTests
{
    private readonly Rig _rig = new();
    private readonly FarmOwed _farmOwed;

    public FarmOwedTests()
    {
        _farmOwed = new FarmOwed(_rig.ShireMap, _rig.World, _rig.World, _rig.World, _rig.PowerRules);
    }

    private Shire Hold(string lordClanId, params (ShireSeat Seat, int Tax)[] seats)
    {
        Shire shire = ShireFixtures.Royal("essex", "york", seats.Select(held => held.Seat).ToArray());
        ShireFixtures.Govern(_rig, shire);

        foreach ((ShireSeat seat, int tax) in seats)
        {
            _rig.World.LordBySettlement[seat.SettlementId] = lordClanId;
            _rig.World.TaxBySettlement[seat.SettlementId] = tax;
        }

        return shire;
    }

    [Fact]
    public void SettlementsOf_AreTheTownsAndVillagesTheLordHoldsInAShireAnotherGoverns()
    {
        Shire shire = Hold("clan_a", (ShireFixtures.Town("t1"), 1000), (ShireFixtures.Village("v1"), 200));

        Assert.Equal(new[] { "t1", "v1" }, _farmOwed.SettlementsOf(shire, "clan_a"));
    }

    [Fact]
    public void SettlementsOf_LeaveOutACastle_ButCountItsVillages()
    {
        Shire shire = Hold("clan_a", (ShireFixtures.Castle("c1"), 500), (ShireFixtures.Village("v1"), 200));

        Assert.Equal(new[] { "v1" }, _farmOwed.SettlementsOf(shire, "clan_a"));
    }

    [Fact]
    public void SettlementsOf_AreNone_WhenTheLordIsTheGovernor()
    {
        Shire shire = Hold("york", (ShireFixtures.Town("t1"), 1000));

        Assert.Empty(_farmOwed.SettlementsOf(shire, "york"));
    }

    [Fact]
    public void SettlementsOf_AreNone_WhenTheShireHasNoGovernor()
    {
        Shire shire = ShireFixtures.Royal("essex", null, ShireFixtures.Town("t1"));
        ShireFixtures.Govern(_rig, shire);
        _rig.World.LordBySettlement["t1"] = "clan_a";
        _rig.World.TaxBySettlement["t1"] = 1000;

        Assert.Empty(_farmOwed.SettlementsOf(shire, "clan_a"));
    }

    [Fact]
    public void SettlementsOf_AreNone_WhenTheLordIsAtWarWithTheGovernor()
    {
        Shire shire = Hold("clan_a", (ShireFixtures.Town("t1"), 1000));
        _rig.World.SetAtWar("clan_a", "york");

        Assert.Empty(_farmOwed.SettlementsOf(shire, "clan_a"));
    }

    [Fact]
    public void SettlementsOf_KeepASeatThatYieldsNoTaxToday()
    {
        Shire shire = Hold("clan_a", (ShireFixtures.Town("t1"), 1000), (ShireFixtures.Village("v1"), 0));

        Assert.Equal(new[] { "t1", "v1" }, _farmOwed.SettlementsOf(shire, "clan_a"));
    }

    [Fact]
    public void FarmOn_IsNothing_OnASeatThatYieldsTooLittleTaxToOweAnything()
    {
        Shire shire = Hold("clan_a", (ShireFixtures.Village("v1"), 3));

        Assert.Equal(0, _farmOwed.FarmOn(shire.Seats[0], "clan_a", "york"));
    }

    [Fact]
    public void SettlementsOf_LeaveOutSeatsOfOtherLords()
    {
        Shire shire = Hold("clan_a", (ShireFixtures.Town("t1"), 1000));
        _rig.World.LordBySettlement["t1"] = "clan_b";

        Assert.Empty(_farmOwed.SettlementsOf(shire, "clan_a"));
    }
}
