using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// Whose gift an office is. A bailiff, steward or constable answers to the lord of the settlement
/// he serves in; a justice, sheriff or warden answers to whoever governs the shire. The bailiff of
/// a village on church land is the one exception: that land has no lay lord, so he answers to the
/// see that governs its shire.
/// </summary>
public sealed class OfficePatrons
{
    private readonly ISeats _seats;
    private readonly ShireMap _shireMap;
    private readonly IChurchLands _churchLands;

    public OfficePatrons(ISeats seats, ShireMap shireMap, IChurchLands churchLands)
    {
        _seats = seats;
        _shireMap = shireMap;
        _churchLands = churchLands;
    }

    /// <summary>The house or see that appoints to the office today, or null when nobody can.</summary>
    public string? PatronOf(Office office)
    {
        Shire? shire = _shireMap.Find(office.ShireId);

        if (IsSeatOffice(office.Kind))
        {
            return SeeOfAChurchBailiff(office, shire) ?? _seats.LordClanOf(office.SeatId);
        }

        return shire is null ? null : _shireMap.GovernorOf(shire);
    }

    /// <summary>
    /// The see a bailiff answers to when his village is church land, or null for any other office.
    /// Church land is what the manor survey takes it to be.
    /// </summary>
    private string? SeeOfAChurchBailiff(Office office, Shire? shire) =>
        office.Kind == OfficeKind.Bailiff
        && shire is { Kind: JurisdictionKind.Ecclesiastical }
        && _churchLands.IsChurchLand(office.SeatId)
            ? shire.SeeId
            : null;

    private static bool IsSeatOffice(OfficeKind kind) =>
        kind == OfficeKind.Bailiff || kind == OfficeKind.Steward || kind == OfficeKind.Constable;
}
