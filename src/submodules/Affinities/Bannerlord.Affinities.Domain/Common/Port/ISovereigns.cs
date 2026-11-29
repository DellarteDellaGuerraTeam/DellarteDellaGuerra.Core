namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>Which houses rule a realm of their own.</summary>
public interface ISovereigns
{
    bool RulesARealm(string clanId);
}
