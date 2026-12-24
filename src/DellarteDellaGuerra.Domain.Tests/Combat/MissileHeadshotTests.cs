using DellarteDellaGuerra.Domain.Combat;

namespace DellarteDellaGuerra.Domain.Tests.Combat;

public class MissileHeadshotTests
{
    private readonly MissileHeadshot _missileHeadshot = new();

    [Fact]
    public void AnArrowInAPlateHelmetLosesTheHeadshotDoubling()
    {
        Assert.Equal(20f, _missileHeadshot.Apply(40f, CombatWeaponClass.Arrow, headOrNeck: true, ArmourMaterial.Plate));
    }

    [Fact]
    public void ABoltInAPlateHelmetLosesTheHeadshotDoubling()
    {
        Assert.Equal(20f, _missileHeadshot.Apply(40f, CombatWeaponClass.Bolt, headOrNeck: true, ArmourMaterial.Plate));
    }

    [Fact]
    public void AnArrowInAMailCoifKeepsIt()
    {
        Assert.Equal(40f, _missileHeadshot.Apply(40f, CombatWeaponClass.Arrow, headOrNeck: true, ArmourMaterial.Mail));
    }

    [Fact]
    public void AnArrowInBodyPlateKeepsVanillaDamage()
    {
        Assert.Equal(40f, _missileHeadshot.Apply(40f, CombatWeaponClass.Arrow, headOrNeck: false, ArmourMaterial.Plate));
    }

    [Fact]
    public void AMeleeBlowToAPlateHelmetKeepsVanillaDamage()
    {
        Assert.Equal(40f, _missileHeadshot.Apply(40f, CombatWeaponClass.Default, headOrNeck: true, ArmourMaterial.Plate));
    }
}
