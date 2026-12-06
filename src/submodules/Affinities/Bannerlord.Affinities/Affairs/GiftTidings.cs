using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player when offices he gave leave his gift with their seats: a seat passed to another
/// house, so the offices he gave there fall vacant, his own retainers' among them. One tiding for
/// the day's review: it names each office and its holder when there are few, and counts them with
/// their places when there are many, naming the retainers who lost what he gave them.
/// </summary>
public sealed class GiftTidings
{
    private const int NamedAtMost = 3;

    private readonly CampaignLookup _campaignLookup;
    private readonly Affinity _affinity;
    private readonly Notifier _notifier;
    private readonly Names _names;

    public GiftTidings(CampaignLookup campaignLookup, Affinity affinity, Notifier notifier, Names names)
    {
        _campaignLookup = campaignLookup;
        _affinity = affinity;
        _notifier = notifier;
        _names = names;
    }

    public void Tell(IReadOnlyList<Vacancy> vacancies)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;
        string? tiding = playerClanId is null ? null : Wording(playerClanId, vacancies);

        if (tiding is not null)
        {
            _notifier.Announce(tiding);
        }
    }

    /// <summary>The tiding for the patron, or null when no office he gave has left his gift.</summary>
    public string? Wording(string patronClanId, IReadOnlyList<Vacancy> vacancies)
    {
        List<Office> lost = vacancies
            .Where(vacancy => vacancy.Reason == VacancyReason.NewPatron && vacancy.Office.GrantedByPatronId == patronClanId)
            .Select(vacancy => vacancy.Office)
            .ToList();

        if (lost.Count == 0)
        {
            return null;
        }

        if (lost.Count == 1)
        {
            return "An office of your gift has passed from you with its seat and falls vacant: "
                   + Held(lost[0], patronClanId) + ".";
        }

        if (lost.Count <= NamedAtMost)
        {
            return lost.Count + " offices of your gift have passed from you with their seats and fall vacant: "
                   + string.Join("; ", lost.Select(office => Held(office, patronClanId))) + ".";
        }

        return lost.Count + " offices of your gift have passed from you with "
               + Sentence(lost.Select(Place).Distinct().ToList()) + ", and fall vacant." + Retainers(lost, patronClanId);
    }

    private string Held(Office office, string patronClanId) =>
        _names.Office(office) + ", held by " + (_affinity.LordOf(office.HolderClanId!) == patronClanId ? "your retainer " : "")
        + _names.Patron(office.HolderClanId);

    private string Place(Office office) =>
        office.SeatId == office.ShireId ? _names.Shire(office.ShireId) : _names.Settlement(office.SeatId);

    private string Retainers(IReadOnlyList<Office> lost, string patronClanId)
    {
        List<string> retainers = lost
            .Select(office => office.HolderClanId!)
            .Where(holderClanId => _affinity.LordOf(holderClanId) == patronClanId)
            .Distinct()
            .Select(_names.Patron)
            .ToList();

        if (retainers.Count == 0)
        {
            return "";
        }

        return " " + Sentence(retainers) + (retainers.Count == 1 ? ", your retainer, loses" : ", your retainers, lose")
               + " what you gave them.";
    }

    private static string Sentence(IReadOnlyList<string> parts) =>
        parts.Count <= 1
            ? string.Join("", parts)
            : string.Join(", ", parts.Take(parts.Count - 1)) + " and " + parts[parts.Count - 1];
}
