namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>
/// The host's feudal titles: the highest peerage rank a house holds, or null for an untitled house.
/// </summary>
public interface IPeerage
{
    Dignity? PeerageOf(string clanId);
}
