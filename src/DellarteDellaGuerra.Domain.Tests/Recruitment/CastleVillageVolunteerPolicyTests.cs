using DellarteDellaGuerra.Domain.Recruitment;

namespace DellarteDellaGuerra.Domain.Tests.Recruitment;

public class CastleVillageVolunteerPolicyTests
{
    private readonly CastleVillageVolunteerPolicy _castleVillageVolunteerPolicy = new();

    [Fact]
    public void ARollBelowTheEliteChanceKeepsTheEliteTroop()
    {
        Assert.True(_castleVillageVolunteerPolicy.KeepsEliteTroop(0f));
        Assert.True(_castleVillageVolunteerPolicy.KeepsEliteTroop(CastleVillageVolunteerPolicy.EliteChance - 0.01f));
    }

    [Fact]
    public void ARollAtOrAboveTheEliteChanceGivesTheBasicTroop()
    {
        Assert.False(_castleVillageVolunteerPolicy.KeepsEliteTroop(CastleVillageVolunteerPolicy.EliteChance));
        Assert.False(_castleVillageVolunteerPolicy.KeepsEliteTroop(0.99f));
    }
}
