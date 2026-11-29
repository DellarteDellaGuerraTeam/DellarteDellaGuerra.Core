namespace Bannerlord.Affinities.Domain.Retaining.Port;

/// <summary>The realm a house belongs to, and how two houses stand with each other.</summary>
public interface IRealms
{
    string? RealmOf(string clanId);
    int RelationBetween(string clanId, string otherClanId);
}
