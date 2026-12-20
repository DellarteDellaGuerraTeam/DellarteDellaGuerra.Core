using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// An office as people speak of its place: "the bailiff's place at Kenilworth" for an office of a
/// settlement, "the place of Sheriff of Warwickshire" for an office of a shire.
/// </summary>
public sealed class OfficePlaceWords
{
    private readonly Names _names;

    public OfficePlaceWords(Names names)
    {
        _names = names;
    }

    public string Of(Office office) =>
        office.SeatId == office.ShireId
            ? "the place of " + _names.Office(office)
            : "the " + _names.Office(office.Kind).ToLowerInvariant() + "'s place at " + _names.Settlement(office.SeatId);

    /// <summary>The same, opening a sentence.</summary>
    public string OpeningOf(Office office)
    {
        string place = Of(office);

        return char.ToUpperInvariant(place[0]) + place.Substring(1);
    }
}
