using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class ServiceAffairsTests
{
    private readonly ServiceAffairs _serviceAffairs;

    public ServiceAffairsTests()
    {
        var rig = new Rig();
        var parts = new AffairsParts(rig);
        _serviceAffairs = new ServiceAffairs(
            parts.CampaignLookup, rig.Enlistments, rig.Favour, rig.World, rig.Enlist, rig.Discharge, rig.TickEnlistment,
            rig.StandingLadder, new SoldierCompany(new CampaignPlayerRealm()), rig.ServiceRules, parts.Names);
    }

    [Fact]
    public void Release_SaysHeRemainsSwornToTheRealm_WhenHeIsReleasedForLeadingMenOfHisOwn()
    {
        Assert.Equal(
            "You lead men of your own now. You are released from neville's company, and remain sworn to the realm.",
            _serviceAffairs.Release(EnlistmentDay.LeadsOwnCompany, "neville"));
    }

    [Fact]
    public void Release_SaysNothingOfTheRealm_WhenTheLordOfTheCompanyIsDead()
    {
        Assert.Equal(
            "The lord you soldiered for is dead. You are released from neville's company.",
            _serviceAffairs.Release(EnlistmentDay.LordDied, "neville"));
    }
}
