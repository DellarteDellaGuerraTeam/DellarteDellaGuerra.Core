namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>Moves how the head of a house, or another hero, thinks of a hero, by some points.</summary>
public interface IRegard
{
    void Change(string heroId, string clanId, int points);

    /// <summary>Moves how another hero (a notable, say) thinks of the hero.</summary>
    void ChangeWithHero(string heroId, string otherHeroId, int points);
}
