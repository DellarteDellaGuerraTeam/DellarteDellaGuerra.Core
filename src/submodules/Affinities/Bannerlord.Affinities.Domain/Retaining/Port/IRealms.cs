namespace Bannerlord.Affinities.Domain.Retaining.Port;

/// <summary>The realm a house belongs to, and how two houses stand with each other.</summary>
public interface IRealms
{
    string? RealmOf(string clanId);

    /// <summary>The realm the house is sworn to: none while it only serves a realm for pay.</summary>
    string? SwornRealmOf(string clanId);
    int RelationBetween(string clanId, string otherClanId);
}
