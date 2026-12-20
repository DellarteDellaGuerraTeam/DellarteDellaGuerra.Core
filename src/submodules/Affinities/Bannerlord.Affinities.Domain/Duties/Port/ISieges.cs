namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>Whether a settlement is under siege.</summary>
public interface ISieges
{
    bool IsBesieged(string settlementId);
}
