using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The part of the Service page that says why the player's favour rose or fell: his latest
/// changes of favour, newest first, each with its cause, the patron, the day, and the favour
/// before and after. It has no rows when nothing is remembered.
/// </summary>
public sealed class FavourHistorySection
{
    private const int ChangesShown = 8;

    private readonly IFavourHistory _favourHistory;
    private readonly DeedWords _deedWords;
    private readonly Names _names;
    private readonly ICalendar _calendar;

    public FavourHistorySection(IFavourHistory favourHistory, DeedWords deedWords, Names names, ICalendar calendar)
    {
        _favourHistory = favourHistory;
        _deedWords = deedWords;
        _names = names;
        _calendar = calendar;
    }

    public IReadOnlyList<LedgerRow> Rows(string heroId)
    {
        List<FavourChange> changes = _favourHistory.ChangesOf(heroId).Take(ChangesShown).ToList();

        if (changes.Count == 0)
        {
            return new List<LedgerRow>();
        }

        var rows = new List<LedgerRow> { LedgerRow.Heading("Favour won and spent") };
        rows.AddRange(changes.Select(change => new LedgerRow(
            Cause(change),
            "With " + _names.Patron(change.PatronId) + ", " + _calendar.Date(change.Day) + ". From "
            + change.Before + " to " + change.After + ".",
            Signed(change.After - change.Before))));

        return rows;
    }

    private string Cause(FavourChange change) =>
        change.Cause == FavourCause.Deed && change.Deed is not null ? _deedWords.Describe(change.Deed.Value) :
        change.Cause == FavourCause.Knighthood ? "Knighthood at his hand" :
        change.Cause == FavourCause.Office ? "An office asked and given" :
        change.Cause == FavourCause.Manor ? "A manor asked and given" :
        change.Cause == FavourCause.Promise ? "A barony promised" :
        change.Cause == FavourCause.IndentureBroken ? "Your indenture broken" :
        change.Cause == FavourCause.ReleaseGranted ? "Released from your indenture at your asking" :
        change.Cause == FavourCause.Inheritance ? "Inherited from the last head of your house" :
        change.Cause == FavourCause.Maintenance ? "His maintenance asked in a quarrel at law" :
        "Set by console";

    private static string Signed(int change) => change > 0 ? "+" + change : change.ToString();
}
