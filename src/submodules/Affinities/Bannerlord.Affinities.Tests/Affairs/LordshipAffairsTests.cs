using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class LordshipAffairsTests
{
    private readonly Rig _rig = new();
    private readonly LordshipAffairs _lordshipAffairs;

    public LordshipAffairsTests()
    {
        var campaignLookup = new CampaignLookup();
        var names = new Names(campaignLookup, _rig.ShireMap, new PlaceNames());
        _lordshipAffairs = new LordshipAffairs(
            campaignLookup, _rig.Offices, _rig.Affinity, _rig.Suitors, _rig.GoodLordship,
            _rig.SealIndenture, _rig.RetainSuitor, _rig.BreakIndenture, _rig.PromiseBond,
            new OfficesGivenBack(_rig.Offices, new Notifier(NullLogger<Notifier>.Instance), names), names, _rig.TalkOfTheShire);
        ArrangeRealm("baron", Dignity.Baron);
    }

    [Theory]
    [InlineData(0, " They give back the livery of courtenay.")]
    [InlineData(1, " They give back the livery of courtenay and the office courtenay gave them.")]
    [InlineData(2, " They give back the livery of courtenay and the 2 offices courtenay gave them.")]
    public void GivenBack_CallsTheHouseTheyAndNamesItsOldLord(int offices, string expected)
    {
        Assert.Equal(expected, _lordshipAffairs.GivenBack("courtenay", offices));
    }

    [Fact]
    public void GivenBack_IsEmpty_ForAHouseThatServedNobody()
    {
        Assert.Equal("", _lordshipAffairs.GivenBack(null, 0));
    }

    private void ArrangeRealm(string clanId, Dignity dignity)
    {
        new HouseBuilder(_rig).House(clanId, dignity);
        _rig.World.RealmByClan[clanId] = "realm";
    }
}
