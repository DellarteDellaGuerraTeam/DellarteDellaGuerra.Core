namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>Whether a settlement is under siege, and whether a village is being raided or lies looted.</summary>
public interface ISieges
{
    bool IsBesieged(string settlementId);
    bool IsRaided(string settlementId);
}
