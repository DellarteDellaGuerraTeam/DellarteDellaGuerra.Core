using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class PatronageAffairsTests
{
    private readonly PatronageAffairs _patronageAffairs;

    public PatronageAffairsTests()
    {
        var rig = new Rig();
        var parts = new AffairsParts(rig);
        _patronageAffairs = new PatronageAffairs(
            parts.CampaignLookup, rig.FeudBaronies, rig.World, rig.Promises, rig.Affinity, rig.SeekIndenture,
            rig.BreakIndenture, rig.DubKnight, rig.PetitionManor, rig.MakePromise, rig.PatronageRules, rig.StandingRules,
            parts.DistraintOfficers, parts.Names);
    }

    [Fact]
    public void PromiseRefusal_NamesTheEnemyWhoseLandsLieInAnotherRealm()
    {
        Assert.Equal(
            "courtenay's lands lie in another realm, and no barony there could be held of him.",
            _patronageAffairs.PromiseRefusal(PromiseResult.OutsideHisRealm, "courtenay"));
    }
}
