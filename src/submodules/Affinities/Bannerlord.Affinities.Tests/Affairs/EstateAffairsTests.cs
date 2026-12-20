using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class EstateAffairsTests
{
    private readonly EstateAffairs _estateAffairs;

    public EstateAffairsTests()
    {
        var rig = new Rig();
        var parts = new AffairsParts(rig);
        _estateAffairs = new EstateAffairs(
            parts.CampaignLookup, rig.Manors, rig.PurchaseManor, rig.SellManor, rig.TenantLevy, rig.SueLivery,
            rig.EstateIncome, rig.EstateRules, parts.DistraintOfficers, parts.Names, rig.TalkOfTheShire,
            new HoldingAtLawWords(
                new QuarrelRegistry(new SaveLine()),
                new QuarrelThingWords(parts.Names, new OfficePlaceWords(parts.Names), rig.Manors, rig.Offices), parts.Names, parts.Names));
    }

    [Fact]
    public void HowLandIsHad_SaysWhoBuysLandWhoGrantsItAndThatASeatBringsItsDemesne()
    {
        Assert.Equal(
            "Land is sold to an esquire or better, and a lord grants it to his own men. "
            + "A seat brings with it the demesne of its villages.",
            _estateAffairs.HowLandIsHad);
    }

    [Theory]
    [InlineData(1, "1 of your tenants at Aylesbury answers your summons.")]
    [InlineData(2, "2 of your tenants at Aylesbury answer your summons.")]
    public void TenantsAnswer_AgreesWithHowManyAnswer(int men, string tiding)
    {
        Assert.Equal(tiding, _estateAffairs.TenantsAnswer(men, "Aylesbury"));
    }

    [Fact]
    public void ByService_NamesTheLordWhoHoldsTheManorInLivery()
    {
        Assert.Equal(
            "Serve clan_hastings as a soldier: 20 days still owed.",
            _estateAffairs.ByService(InLiveryOf("clan_hastings"), 20));
    }

    [Fact]
    public void ByService_SaysItsLord_WhenNoHouseHoldsTheManorInLivery()
    {
        Assert.Equal("Serve its lord as a soldier: 20 days still owed.", _estateAffairs.ByService(InLiveryOf(null), 20));
    }

    [Fact]
    public void ServiceStillOwed_NamesTheLordsCompany()
    {
        Assert.Equal(
            "You still owe 20 days in clan_hastings's company.",
            _estateAffairs.ServiceStillOwed(InLiveryOf("clan_hastings"), 20));
    }

    private static Manor InLiveryOf(string? guardianClanId) =>
        new("manor-1", "Hawkhurst Grange", "village-1", "player", 3000, false,
            Status: ManorStatus.InLivery, GuardianClanId: guardianClanId);
}
