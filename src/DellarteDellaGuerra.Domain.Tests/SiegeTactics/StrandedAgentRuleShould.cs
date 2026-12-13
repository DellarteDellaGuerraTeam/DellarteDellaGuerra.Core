using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class StrandedAgentRuleShould
{
    private readonly StrandedAgentRule _strandedAgentRule = new();

    [Fact]
    public void PutBackAManLongStuckFarBelowHisFace()
    {
        Assert.True(_strandedAgentRule.ShouldPutBackOnNavmesh(metresToHisFace: 13f, secondsStill: 12f));
    }

    [Fact]
    public void LeaveAManStandingOnHisFace()
    {
        Assert.False(_strandedAgentRule.ShouldPutBackOnNavmesh(metresToHisFace: 0.2f, secondsStill: 60f));
    }

    [Fact]
    public void LeaveAManOnlyBrieflyOffHisFace()
    {
        Assert.False(_strandedAgentRule.ShouldPutBackOnNavmesh(metresToHisFace: 13f, secondsStill: 3f));
    }
}
