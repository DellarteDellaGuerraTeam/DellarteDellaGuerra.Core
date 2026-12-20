namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>Moves how the head of a house thinks of a hero, by some points.</summary>
public interface IRegard
{
    void Change(string heroId, string clanId, int points);
}
