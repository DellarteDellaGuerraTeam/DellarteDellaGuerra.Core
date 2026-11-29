using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// Whose gift an office is. A bailiff, steward or constable answers to the lord of the settlement
/// he serves in; a justice, sheriff or warden answers to whoever governs the shire.
/// </summary>
public sealed class OfficePatrons
{
    private readonly ISeats _seats;
    private readonly ShireMap _shireMap;

    public OfficePatrons(ISeats seats, ShireMap shireMap)
    {
        _seats = seats;
        _shireMap = shireMap;
    }

    /// <summary>The house or see that appoints to the office today, or null when nobody can.</summary>
    public string? PatronOf(Office office)
    {
        if (IsSeatOffice(office.Kind))
        {
            return _seats.LordClanOf(office.SeatId);
        }

        Shire? shire = _shireMap.Find(office.ShireId);

        return shire is null ? null : _shireMap.GovernorOf(shire);
    }

    private static bool IsSeatOffice(OfficeKind kind) =>
        kind == OfficeKind.Bailiff || kind == OfficeKind.Steward || kind == OfficeKind.Constable;
}
