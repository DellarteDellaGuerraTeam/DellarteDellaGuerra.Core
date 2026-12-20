namespace Bannerlord.Affinities.Domain.Talk.Port;

/// <summary>
/// Spreads a rumour: what any rule calls when something happens that people would talk of. The
/// fields each kind fills are listed on <see cref="RumourKind"/>. The mill finds the shire and the
/// realm it is talked of in, and may let it drop when the day already has its fill of that kind.
/// </summary>
public interface IRumourMill
{
    void Spread(
        RumourKind kind,
        float day,
        string houseId,
        string? otherHouseId = null,
        string? placeId = null,
        string? thingId = null);
}
