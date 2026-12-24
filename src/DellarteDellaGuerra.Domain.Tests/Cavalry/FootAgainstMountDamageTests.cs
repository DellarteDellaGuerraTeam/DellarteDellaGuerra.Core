using DellarteDellaGuerra.Domain.Cavalry;

namespace DellarteDellaGuerra.Domain.Tests.Cavalry;

public class FootAgainstMountDamageTests
{
    private readonly FootAgainstMountDamage _footAgainstMountDamage = new();

    [Fact]
    public void AManOnFootHitsAHorseThreeTimesAsHard()
    {
        Assert.Equal(300f, _footAgainstMountDamage.Apply(100f, attackerOnFoot: true, victimIsMount: true));
    }

    [Fact]
    public void AManOnFootHitsARiderAsVanillaDoes()
    {
        Assert.Equal(100f, _footAgainstMountDamage.Apply(100f, attackerOnFoot: true, victimIsMount: false));
    }

    [Fact]
    public void ARiderHitsAHorseAsVanillaDoes()
    {
        Assert.Equal(100f, _footAgainstMountDamage.Apply(100f, attackerOnFoot: false, victimIsMount: true));
    }
}
