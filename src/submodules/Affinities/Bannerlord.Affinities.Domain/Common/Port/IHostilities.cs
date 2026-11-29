namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>Whether two houses are at war, be it a war between realms or a private war.</summary>
public interface IHostilities
{
    bool AreHostile(string clanId, string otherClanId);
}
