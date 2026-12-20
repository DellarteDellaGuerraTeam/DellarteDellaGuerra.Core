using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Tests.Fakes;

public sealed class FakePetitionBars : IPetitionBars
{
    public Dictionary<(string ClanId, string OfficeId, string PatronId), float> Until { get; } = new();

    public float? BarredUntil(string clanId, string officeId, string patronId) =>
        Until.TryGetValue((clanId, officeId, patronId), out float until) ? until : null;

    public void Bar(string clanId, string officeId, string patronId, float untilDay) => Until[(clanId, officeId, patronId)] = untilDay;

    public void LiftBy(float day)
    {
        foreach (var key in Until.Where(pair => pair.Value <= day).Select(pair => pair.Key).ToList())
        {
            Until.Remove(key);
        }
    }
}
