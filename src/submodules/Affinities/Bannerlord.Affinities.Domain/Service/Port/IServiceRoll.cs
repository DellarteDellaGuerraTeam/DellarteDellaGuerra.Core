namespace Bannerlord.Affinities.Domain.Service.Port;

/// <summary>The days a hero has served each house as a soldier, counted over a lifetime.</summary>
public interface IServiceRoll
{
    int DaysServed(string heroId, string lordClanId);

    /// <summary>The days the hero has served as a soldier in all, whoever the lord was.</summary>
    int TotalDaysServed(string heroId);
    void AddDay(string heroId, string lordClanId);
}
