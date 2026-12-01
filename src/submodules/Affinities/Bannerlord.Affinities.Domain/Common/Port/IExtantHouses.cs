namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>Whether a house still stands: the map knows it and it has not been destroyed.</summary>
public interface IExtantHouses
{
    bool Stands(string clanId);
}
