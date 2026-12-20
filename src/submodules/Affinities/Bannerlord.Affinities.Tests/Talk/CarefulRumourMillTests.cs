using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;
using Bannerlord.Affinities.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class CarefulRumourMillTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void Spread_WritesTheRumour_ThroughTheTalkOfTheShire()
    {
        var mill = new CarefulRumourMill(_rig.TalkOfTheShire, NullLogger<CarefulRumourMill>.Instance);

        mill.Spread(RumourKind.LiveryTaken, 3f, "beaumont", "lancaster");

        Assert.Single(_rig.Rumours.Rumours);
    }

    [Fact]
    public void Spread_LetsTheRumourDrop_WhenItCannotBeWritten()
    {
        var talk = new TalkOfTheShire(new BrokenRumourLog(), _rig.ShireMap, _rig.World, new RumourRules());
        var mill = new CarefulRumourMill(talk, NullLogger<CarefulRumourMill>.Instance);

        Exception? thrown = Record.Exception(() => mill.Spread(RumourKind.LiveryTaken, 3f, "beaumont", "lancaster"));

        Assert.Null(thrown);
    }

    [Fact]
    public void Build_SendsEveryRumourThroughTheCarefulMill()
    {
        IServiceProvider serviceProvider = new AffinitiesServiceContainer().Build();

        Assert.IsType<CarefulRumourMill>(serviceProvider.GetRequiredService<IRumourMill>());
    }

    private sealed class BrokenRumourLog : IRumourLog
    {
        public IReadOnlyList<Rumour> All() => throw new InvalidOperationException("The log is broken.");

        public void Add(Rumour rumour) => throw new InvalidOperationException("The log is broken.");

        public void Forget(int serial) => throw new InvalidOperationException("The log is broken.");
    }
}
