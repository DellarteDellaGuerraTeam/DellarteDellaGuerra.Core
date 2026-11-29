namespace Bannerlord.Affinities.Domain.Service.Port;

/// <summary>The days a hero has served each house as a soldier, counted over a lifetime.</summary>
public interface IServiceRoll
{
    int DaysServed(string heroId, string lordClanId);
    void AddDay(string heroId, string lordClanId);
}
