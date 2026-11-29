namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>One-off payments in gold, outside the daily accounts.</summary>
public interface IPurse
{
    int GoldOf(string heroId);
    void Take(string heroId, int amount);
    void Give(string heroId, int amount);
}
