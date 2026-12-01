using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class ShireFarmHostilityTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Draw_TakesNoFarm_FromALordAtWarWithTheGovernor()
    {
        _rig.World.SetAtWar("clan_a", "york");

        IReadOnlyList<AccountLine> lines = Draw(RoyalShire());

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.ShireFarmPaid));
        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_GivesTheSheriffNoCut_WhenTheLordPaysNoFarmToAnEnemyGovernor()
    {
        _rig.Offices.Save(new Office("essex:Sheriff", OfficeKind.Sheriff, "essex", "essex", "clan_sheriff", "york"));
        _rig.World.SetAtWar("clan_a", "york");

        IReadOnlyList<AccountLine> lines = Draw(RoyalShire());

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.SheriffProfits));
    }

    [Fact]
    public void Draw_StillTakesTheFarm_FromALordOfAnotherRealmAtPeaceWithTheGovernor()
    {
        _rig.World.RealmByClan["clan_a"] = "lancaster";
        _rig.World.RealmByClan["york"] = "york";

        IReadOnlyList<AccountLine> lines = Draw(RoyalShire());

        Assert.Equal(-150, ShireFixtures.Amount(lines, "clan_a", AccountKind.ShireFarmPaid));
        Assert.Equal(150, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesTheFarmForASee_FromALordAtWarWithTheCrown()
    {
        _rig.World.SetAtWar("clan_a", "york");

        IReadOnlyList<AccountLine> lines = Draw(
            ShireFixtures.Ecclesiastical("essex", "york", "see_ely", "Ely", ShireFixtures.Town("t1")));

        Assert.Equal(150, ShireFixtures.Amount(lines, "see_ely", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesNoDouceur_FromALordAtWarWithTheDominantHouse()
    {
        _rig.Manors.Save(new Manor("m", "m", "v1", "clan_dominant", 50000, false));
        _rig.World.SetAtWar("clan_a", "clan_dominant");

        IReadOnlyList<AccountLine> lines = Draw(ShireWithAVillage());

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.DouceursPaid));
        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.Douceurs));
    }

    [Fact]
    public void Draw_StillTakesTheFarm_FromALordAtWarWithTheDominantHouseOnly()
    {
        _rig.Manors.Save(new Manor("m", "m", "v1", "clan_dominant", 50000, false));
        _rig.World.SetAtWar("clan_a", "clan_dominant");

        IReadOnlyList<AccountLine> lines = Draw(ShireWithAVillage());

        Assert.Equal(-150, ShireFixtures.Amount(lines, "clan_a", AccountKind.ShireFarmPaid));
    }

    [Fact]
    public void Draw_StillTakesDouceurs_FromALordAtWarWithTheGovernorOnly()
    {
        _rig.Manors.Save(new Manor("m", "m", "v1", "clan_dominant", 50000, false));
        _rig.World.SetAtWar("clan_a", "york");

        IReadOnlyList<AccountLine> lines = Draw(ShireWithAVillage());

        Assert.Equal(-50, ShireFixtures.Amount(lines, "clan_a", AccountKind.DouceursPaid));
        Assert.Equal(50, ShireFixtures.Amount(lines, "clan_dominant", AccountKind.Douceurs));
        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.ShireFarmPaid));
    }

    private static Shire RoyalShire() => ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"));

    private static Shire ShireWithAVillage() =>
        ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Village("v1"));

    private IReadOnlyList<AccountLine> Draw(Shire shire)
    {
        ShireFixtures.Govern(_rig, shire);
        _rig.World.LordBySettlement["t1"] = "clan_a";
        _rig.World.TaxBySettlement["t1"] = 1000;

        return _rig.ShireFarm.Draw();
    }
}
