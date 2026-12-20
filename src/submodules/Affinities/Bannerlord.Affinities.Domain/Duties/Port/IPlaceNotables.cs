namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>The notables of a place: the headmen, merchants and the like a duty there may touch.</summary>
public interface IPlaceNotables
{
    /// <summary>A notable of the settlement, the same one each time it is asked, or null when it has none.</summary>
    string? NotableOf(string settlementId);
}
