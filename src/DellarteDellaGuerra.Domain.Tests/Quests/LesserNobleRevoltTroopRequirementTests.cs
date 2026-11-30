using DellarteDellaGuerra.Domain.Quests;

namespace DellarteDellaGuerra.Domain.Tests.Quests;

public class LesserNobleRevoltTroopRequirementTests
{
    private readonly LesserNobleRevoltTroopRequirement _lesserNobleRevoltTroopRequirement = new();

    [Fact]
    public void ATreeReachingTierSix_IsAccepted()
    {
        Assert.True(_lesserNobleRevoltTroopRequirement.IsMetBy(new[] { 3, 4, 5, 5, 6, 6 }));
    }

    [Fact]
    public void ATreeStoppingAtTierFive_IsRefused()
    {
        Assert.False(_lesserNobleRevoltTroopRequirement.IsMetBy(new[] { 3, 4, 4, 5, 5 }));
    }

    [Fact]
    public void ATreeSkippingTierFive_IsRefused()
    {
        Assert.False(_lesserNobleRevoltTroopRequirement.IsMetBy(new[] { 3, 4, 6 }));
    }

    [Fact]
    public void AnEmptyTree_IsRefused()
    {
        Assert.False(_lesserNobleRevoltTroopRequirement.IsMetBy(new int[0]));
    }
}
