using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class ShireFarmTests
{
    private readonly Rig _rig = new();

    private IReadOnlyList<AccountLine> DrawWithTownOf(Shire shire, string lordClanId, int tax)
    {
        ShireFixtures.Govern(_rig, shire);
        _rig.World.LordBySettlement["t1"] = lordClanId;
        _rig.World.TaxBySettlement["t1"] = tax;

        return _rig.ShireFarm.Draw();
    }

    private static Shire TownShire(string crownClanId) =>
        ShireFixtures.Royal("essex", crownClanId, ShireFixtures.Town("t1"));

    private void SheriffIs(string clanId)
    {
        _rig.Offices.Save(new Office("essex:Sheriff", OfficeKind.Sheriff, "essex", "essex", clanId, "york"));
    }

    [Fact]
    public void Draw_TakesAFifteenthOfTheTaxForTheCrown_InARoyalShire()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 1000);

        Assert.Equal(-150, ShireFixtures.Amount(lines, "clan_a", AccountKind.ShireFarmPaid));
        Assert.Equal(150, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesTheFarmForThePalatineLord_InACountyPalatine()
    {
        Shire shire = ShireFixtures.Palatine("essex", "york", "clan_palatine", ShireFixtures.Town("t1"));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 1000);

        Assert.Equal(150, ShireFixtures.Amount(lines, "clan_palatine", AccountKind.ShireFarm));
        Assert.Equal(0, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesTheFarmForTheCrown_InACountyPalatineWithNoPalatineLord()
    {
        Shire shire = ShireFixtures.Palatine("essex", "york", null, ShireFixtures.Town("t1"));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 1000);

        Assert.Equal(150, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesTheFarmForTheSee_InAnEcclesiasticalShire()
    {
        Shire shire = ShireFixtures.Ecclesiastical("essex", "york", "see_ely", "Ely", ShireFixtures.Town("t1"));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 1000);

        Assert.Equal(150, ShireFixtures.Amount(lines, "see_ely", AccountKind.ShireFarm));
        Assert.Equal(-150, ShireFixtures.Amount(lines, "clan_a", AccountKind.ShireFarmPaid));
    }

    [Fact]
    public void Draw_TakesTheFarmOfAVillageToo_Always()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"));
        ShireFixtures.Govern(_rig, shire);
        _rig.World.LordBySettlement["v1"] = "clan_a";
        _rig.World.TaxBySettlement["v1"] = 200;

        IReadOnlyList<AccountLine> lines = _rig.ShireFarm.Draw();

        Assert.Equal(30, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesTheFarmOfItsOneVillageForTheSee_InAChurchShireMadeOfAVillage()
    {
        Shire liberty = ShireFixtures.Ecclesiastical(
            "liberty_ely", "york", "see_ely", "the Bishop of Ely", ShireFixtures.Village("v1"));
        ShireFixtures.Govern(_rig, liberty);
        _rig.World.LordBySettlement["v1"] = "clan_a";
        _rig.World.TaxBySettlement["v1"] = 200;

        IReadOnlyList<AccountLine> lines = _rig.ShireFarm.Draw();

        Assert.Equal(30, ShireFixtures.Amount(lines, "see_ely", AccountKind.ShireFarm));
        Assert.Equal(-30, ShireFixtures.Amount(lines, "clan_a", AccountKind.ShireFarmPaid));
        Assert.Equal(0, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_RoundsTheFarmDown_WhenTheTaxDoesNotDivideEvenly()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 999);

        Assert.Equal(149, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesNoFarm_WhenTheTaxIsTooSmallForAWholeCoin()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 6);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.ShireFarm));
        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.ShireFarmPaid));
    }

    [Fact]
    public void Draw_TakesAWholeCoin_WhenTheTaxIsJustEnoughForOne()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 7);

        Assert.Equal(1, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesNoFarm_WhenTheGovernorIsTheLord()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "york", 1000);

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_TakesNoFarm_WhenNobodyGovernsTheShire()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire(null!), "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_SkipsACastle_EvenWhenItReportsTax()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Castle("c1"));
        ShireFixtures.Govern(_rig, shire);
        _rig.World.LordBySettlement["c1"] = "clan_a";
        _rig.World.TaxBySettlement["c1"] = 1000;

        IReadOnlyList<AccountLine> lines = _rig.ShireFarm.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_SkipsASeatThatYieldsNoTax_Always()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 0);

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_SkipsASeatWithANegativeTax_Always()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", -500);

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_SkipsASeatWithNoLord_Always()
    {
        ShireFixtures.Govern(_rig, TownShire("york"));
        _rig.World.TaxBySettlement["t1"] = 1000;

        IReadOnlyList<AccountLine> lines = _rig.ShireFarm.Draw();

        Assert.Empty(lines);
    }

    [Fact]
    public void Draw_TakesTheFarmOfEveryShireForItsOwnGovernor_WhenThereAreSeveral()
    {
        Shire essex = ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"));
        Shire durham = ShireFixtures.Palatine("durham", "york", "clan_palatine", ShireFixtures.Town("t2"));
        ShireFixtures.Govern(_rig, essex, durham);
        _rig.World.LordBySettlement["t1"] = "clan_a";
        _rig.World.LordBySettlement["t2"] = "clan_b";
        _rig.World.TaxBySettlement["t1"] = 1000;
        _rig.World.TaxBySettlement["t2"] = 2000;

        IReadOnlyList<AccountLine> lines = _rig.ShireFarm.Draw();

        Assert.Equal(150, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
        Assert.Equal(300, ShireFixtures.Amount(lines, "clan_palatine", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_GivesTheSheriffAThirdOfTheFarm_WhenHeIsNotTheGovernor()
    {
        SheriffIs("clan_sheriff");

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 1000);

        Assert.Equal(49, ShireFixtures.Amount(lines, "clan_sheriff", AccountKind.SheriffProfits));
        Assert.Equal(101, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
        Assert.Equal(-150, ShireFixtures.Amount(lines, "clan_a", AccountKind.ShireFarmPaid));
    }

    [Fact]
    public void Draw_GivesTheSheriffNoCut_WhenHeIsTheGovernor()
    {
        SheriffIs("york");

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.SheriffProfits));
        Assert.Equal(150, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_GivesNoSheriffCut_WhenTheShireHasNoSheriff()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.SheriffProfits));
    }

    [Fact]
    public void Draw_GivesNoSheriffCut_WhenTheSheriffsOfficeIsVacant()
    {
        _rig.Offices.Save(new Office("essex:Sheriff", OfficeKind.Sheriff, "essex", "essex"));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.SheriffProfits));
    }

    [Fact]
    public void Draw_IgnoresTheOtherOfficers_WhenLookingForTheSheriff()
    {
        _rig.Offices.Save(new Office("essex:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "essex", "essex", "clan_justice", "york"));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.SheriffProfits));
    }

    [Fact]
    public void Draw_GivesNoSheriffLine_WhenAThirdOfTheFarmIsLessThanACoin()
    {
        SheriffIs("clan_sheriff");

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 20);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.SheriffProfits));
        Assert.Equal(3, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesDouceursForTheDominantHouse_FromALordOutsideIt()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Village("v1"));
        _rig.Manors.Save(new Manor("m", "m", "v1", "clan_dominant", 50000, false));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 1000);

        Assert.Equal(-50, ShireFixtures.Amount(lines, "clan_a", AccountKind.DouceursPaid));
        Assert.Equal(50, ShireFixtures.Amount(lines, "clan_dominant", AccountKind.Douceurs));
    }

    [Fact]
    public void Draw_TakesBothTheFarmAndDouceurs_FromTheSameLord()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Village("v1"));
        _rig.Manors.Save(new Manor("m", "m", "v1", "clan_dominant", 50000, false));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 1000);

        Assert.Equal(-150, ShireFixtures.Amount(lines, "clan_a", AccountKind.ShireFarmPaid));
        Assert.Equal(150, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesNoDouceurs_WhenTheLordIsTheDominantHouse()
    {
        IReadOnlyList<AccountLine> lines = DrawWithTownOf(TownShire("york"), "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.Douceurs));
        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.DouceursPaid));
    }

    [Fact]
    public void Draw_TakesNoDouceurs_WhenTheDominantHouseIsTheGovernor()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Village("v1"));
        _rig.Manors.Save(new Manor("m", "m", "v1", "york", 50000, false));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.Douceurs));
        Assert.Equal(150, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesNoDouceurs_WhenNoHouseDominates()
    {
        Shire shire = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Village("v1"), ShireFixtures.Village("v2"));
        _rig.Manors.Save(new Manor("m1", "m1", "v1", "clan_b", 50000, false));
        _rig.Manors.Save(new Manor("m2", "m2", "v2", "clan_c", 50000, false));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 1000);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.Douceurs));
    }

    [Fact]
    public void Draw_TakesNoDouceurs_WhenAFifthOfTheFarmIsLessThanACoin()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Village("v1"));
        _rig.Manors.Save(new Manor("m", "m", "v1", "clan_dominant", 50000, false));

        IReadOnlyList<AccountLine> lines = DrawWithTownOf(shire, "clan_a", 19);

        Assert.Equal(0, ShireFixtures.CountOf(lines, AccountKind.Douceurs));
        Assert.Equal(2, ShireFixtures.Amount(lines, "york", AccountKind.ShireFarm));
    }

    [Fact]
    public void Draw_TakesNoDouceurs_FromACastle()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Castle("c1"), ShireFixtures.Village("v1"));
        ShireFixtures.Govern(_rig, shire);
        _rig.Manors.Save(new Manor("m", "m", "v1", "clan_dominant", 50000, false));
        _rig.World.LordBySettlement["c1"] = "clan_a";
        _rig.World.TaxBySettlement["c1"] = 1000;

        IReadOnlyList<AccountLine> lines = _rig.ShireFarm.Draw();

        Assert.Empty(lines);
    }
}
