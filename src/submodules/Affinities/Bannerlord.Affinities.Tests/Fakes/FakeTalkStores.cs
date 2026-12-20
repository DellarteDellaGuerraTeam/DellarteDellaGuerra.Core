using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Tests.Fakes;

public sealed class FakeRumourLog : IRumourLog
{
    public List<Rumour> Rumours { get; } = new();

    public IReadOnlyList<Rumour> All() => Rumours.ToList();

    public void Add(Rumour rumour) => Rumours.Add(rumour);

    public void Forget(int serial) => Rumours.RemoveAll(rumour => rumour.Serial == serial);
}

public sealed class FakeHeardRumours : IHeardRumours
{
    public HashSet<int> Heard { get; } = new();

    public bool HasHeard(int serial) => Heard.Contains(serial);

    public void Hear(int serial) => Heard.Add(serial);
}
