using DellarteDellaGuerra.Domain.PrisonBreak.Noise;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Noise;

public class FootstepNoiseTests
{
    private readonly FootstepNoise _footstepNoise = new();

    [Fact]
    public void StandingStill_IsSilent()
    {
        Assert.Equal(0f, _footstepNoise.Loudness(Step(isMoving: false)));
    }

    [Fact]
    public void RunningAtFullSpeedTwoMetresAway_Is125Over30()
    {
        Assert.Equal(125f / 30f, _footstepNoise.Loudness(Step(distance: 2f)), 4);
    }

    [Theory]
    [InlineData(Gait.Walking, 0.7f)]
    [InlineData(Gait.CrouchRunning, 0.25f)]
    [InlineData(Gait.Other, 1f)]
    public void Gait_ScalesTheNoise(Gait gait, float multiplier)
    {
        Assert.Equal(125f / 30f * multiplier, _footstepNoise.Loudness(Step(gait: gait, distance: 2f)), 4);
    }

    [Fact]
    public void CrouchWalking_IsSilent()
    {
        Assert.Equal(0f, _footstepNoise.Loudness(Step(gait: Gait.CrouchWalking, distance: 1f)));
    }

    [Fact]
    public void Touching_IsTwelveTimesLouderWhateverTheGait()
    {
        Assert.Equal(125f * 12f / 20.1f, _footstepNoise.Loudness(Step(gait: Gait.CrouchWalking, distance: 0.2f, isTouching: true)), 3);
    }

    [Fact]
    public void Roguery_MuffleTheNoise()
    {
        Assert.Equal(125f / 30f * 0.9f, _footstepNoise.Loudness(Step(distance: 2f, roguery: 1000)), 4);
    }

    [Fact]
    public void FullMuffling_IsSilent()
    {
        Assert.Equal(0f, _footstepNoise.Loudness(Step(distance: 1f, roguery: 10000)));
    }

    [Fact]
    public void TooFaintToHear_IsSilent()
    {
        Assert.Equal(0f, _footstepNoise.Loudness(Step(distance: 20f)));
    }

    [Fact]
    public void FasterThanTopSpeed_CountsAsTopSpeed()
    {
        Assert.Equal(_footstepNoise.Loudness(Step(distance: 2f)), _footstepNoise.Loudness(Step(distance: 2f, speedRatio: 1.5f)));
    }

    private static Footstep Step(bool isMoving = true, float speedRatio = 1f, Gait gait = Gait.Running, float distance = 2f,
        bool isTouching = false, int roguery = 0) =>
        new(isMoving, speedRatio, gait, distance, isTouching, roguery, 0f);
}
