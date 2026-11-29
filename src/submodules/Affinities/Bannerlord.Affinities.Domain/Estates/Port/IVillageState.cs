namespace Bannerlord.Affinities.Domain.Estates.Port;

public interface IVillageState
{
    /// <summary>A village that is being raided or lies looted pays no rent.</summary>
    bool IsRavaged(string villageId);
}
