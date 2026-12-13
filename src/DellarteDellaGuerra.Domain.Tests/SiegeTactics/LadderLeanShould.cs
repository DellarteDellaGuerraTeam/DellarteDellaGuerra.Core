using DellarteDellaGuerra.Domain.SiegeTactics;

namespace DellarteDellaGuerra.Domain.Tests.SiegeTactics;

public class LadderLeanShould
{
    private readonly LadderLean _ladderLean = new();

    [Fact]
    public void LeanTowardsItsOneFace()
    {
        // Coventry's R52: one face, its centre 2.8 m in and 5.2 m up; the walk is at 11.
        var lean = _ladderLean.Lean((489.9f, 146.4f, 2.1f), new[] { (489.9f, 149.2f, 7.3f) }, walkHeight: 11f)!.Value;

        Assert.Equal(0f, lean.Inward.X, 2);
        Assert.Equal(1f, lean.Inward.Y, 2);
        Assert.Equal(151.2f, lean.Top.Y, 1);
    }

    [Fact]
    public void LeanTowardsTheMiddleOfTwoFaces()
    {
        // Stokesay's L213 leans west onto its wall walk, not north to its wall's middle.
        var lean = _ladderLean.Lean((267.0f, 218.3f, 8.2f), new[] { (265.8f, 218.6f, 12.2f), (264.3f, 219.1f, 15.3f) },
            walkHeight: 14.4f)!.Value;

        Assert.True(lean.Inward.X < -0.9f);
        Assert.Equal(264.8f, lean.Top.X, 1);
    }

    [Fact]
    public void GiveNoLeanWithoutFaces()
    {
        Assert.Null(_ladderLean.Lean((0f, 0f, 0f), new (float, float, float)[0], walkHeight: 10f));
    }

    [Fact]
    public void GiveNoLeanForAnUprightLadder()
    {
        Assert.Null(_ladderLean.Lean((0f, 0f, 0f), new[] { (0.1f, 0f, 5f) }, walkHeight: 10f));
    }
}
