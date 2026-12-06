using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class EstateAffairsTests
{
    private readonly EstateAffairs _estateAffairs;

    public EstateAffairsTests()
    {
        var rig = new Rig();
        _estateAffairs = new EstateAffairs(
            new CampaignLookup(), rig.Manors, rig.PurchaseManor, rig.SellManor, rig.TenantLevy, rig.SueLivery,
            rig.EstateIncome, rig.EstateRules);
    }

    [Fact]
    public void HowLandIsHad_SaysWhoBuysLandWhoGrantsItAndThatASeatBringsItsDemesne()
    {
        Assert.Equal(
            "Land is sold to an esquire or better, and a lord grants it to his own men. "
            + "A seat brings with it the demesne of its villages.",
            _estateAffairs.HowLandIsHad);
    }
}
