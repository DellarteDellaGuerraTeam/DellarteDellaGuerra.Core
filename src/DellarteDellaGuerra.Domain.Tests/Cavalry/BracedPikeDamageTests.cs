using DellarteDellaGuerra.Domain.Cavalry;

namespace DellarteDellaGuerra.Domain.Tests.Cavalry;

public class BracedPikeDamageTests
{
    private readonly BracedPikeDamage _bracedPikeDamage = new();

    [Fact]
    public void ABracedPikeHitsAHorseTwiceAsHard()
    {
        Assert.Equal(200f, _bracedPikeDamage.Apply(100f, bracedOnFoot: true, victimIsMount: true));
    }

    [Fact]
    public void ABracedPikeHitsARiderAsVanillaDoes()
    {
        Assert.Equal(100f, _bracedPikeDamage.Apply(100f, bracedOnFoot: true, victimIsMount: false));
    }

    [Fact]
    public void AnythingButABracedPikeIsLeftAlone()
    {
        Assert.Equal(100f, _bracedPikeDamage.Apply(100f, bracedOnFoot: false, victimIsMount: true));
    }
}
