using DellarteDellaGuerra.Domain.Combat;

namespace DellarteDellaGuerra.Domain.Tests.Combat;

public class FirearmArmourPiercingTests
{
    private readonly FirearmArmourPiercing _firearmArmourPiercing = new();

    [Fact]
    public void ABulletMeetsHalfTheArmour()
    {
        Assert.Equal(30f, _firearmArmourPiercing.EffectiveArmour(60f, BlowType.Firearm));
    }

    [Fact]
    public void OtherBlowsMeetAllOfIt()
    {
        Assert.Equal(60f, _firearmArmourPiercing.EffectiveArmour(60f, BlowType.Pierce));
    }
}
