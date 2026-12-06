using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class SuccessionTidingsTests
{
    private readonly Rig _rig = new();
    private readonly SuccessionTidings _successionTidings;

    public SuccessionTidingsTests()
    {
        _rig.World.AddHouse("player", "widow");
        _successionTidings = new SuccessionTidings(_rig.DignityRoll, new Notifier(NullLogger<Notifier>.Instance));
    }

    [Fact]
    public void Wording_SaysHeSucceedsAsDuke_WhenTheLadderSaysBaronButTheHouseHoldsADukedom()
    {
        _rig.StandingLadder.Place("widow", Dignity.Baron, 0f);
        _rig.World.PeerageByClan["player"] = Dignity.Duke;

        var tidings = _successionTidings.Wording("player", new SuccessionOutcome(Dignity.Baron, 0, 0, 0, 0));

        Assert.Equal(new[] { "You succeed as duke." }, tidings);
    }

    [Fact]
    public void Wording_SaysHeSucceedsAsHisRung_WhenTheHouseHoldsNoTitle()
    {
        _rig.StandingLadder.Place("widow", Dignity.Esquire, 0f);

        var tidings = _successionTidings.Wording("player", new SuccessionOutcome(Dignity.Esquire, 2, 0, 0, 1));

        Assert.Equal(
            new[]
            {
                "You succeed as esquire.",
                "2 of your manors await livery: pay the relief, or serve their lord as a soldier.",
                "The offices your predecessor held have fallen vacant."
            },
            tidings);
    }

    [Fact]
    public void Wording_SpeaksOfOneManorInTheSingular()
    {
        _rig.StandingLadder.Place("widow", Dignity.Esquire, 0f);

        var tidings = _successionTidings.Wording("player", new SuccessionOutcome(Dignity.Esquire, 1, 1, 0, 0));

        Assert.Equal(
            new[]
            {
                "You succeed as esquire.",
                "1 of your manors awaits livery: pay the relief, or serve its lord as a soldier.",
                "1 of your manors is held in wardship until you come of age."
            },
            tidings);
    }
}
