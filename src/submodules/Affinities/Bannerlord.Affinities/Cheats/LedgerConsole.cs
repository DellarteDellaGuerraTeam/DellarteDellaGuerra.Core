using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.UI;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Reads the ledger from the console: the same pages and the same actions as the screen, as text,
/// so a test can check what the player would see and press what he would press.
/// </summary>
public sealed class LedgerConsole
{
    private readonly LedgerOpener _ledgerOpener;
    private readonly Notifier _notifier;

    public LedgerConsole(LedgerOpener ledgerOpener, Notifier notifier)
    {
        _ledgerOpener = ledgerOpener;
        _notifier = notifier;
    }

    public string Status()
    {
        _ledgerOpener.BringUpToDate();

        return _ledgerOpener.Headline() + "\nPages: " + string.Join(", ", _ledgerOpener.Pages.Select(page => page.Name));
    }

    public string Page(List<string> args)
    {
        _ledgerOpener.BringUpToDate();
        ILedgerPage? page = Find(args);

        if (page is null)
        {
            return "Usage: affinities.page <" + string.Join("|", _ledgerOpener.Pages.Select(each => each.Name)) + ">";
        }

        var text = new StringBuilder();
        IReadOnlyList<LedgerRow> rows = page.Rows();

        for (int index = 0; index < rows.Count; index++)
        {
            LedgerRow row = rows[index];
            text.AppendLine(row.IsHeading
                ? "== " + row.Title + " =="
                : "[" + index + "] " + row.Title + " | " + row.Value + " | " + row.Detail
                  + (row.Action is null ? "" : " | <" + row.ActionText + ">"));
        }

        return text.ToString();
    }

    public string Press(List<string> args)
    {
        _ledgerOpener.BringUpToDate();
        ILedgerPage? page = Find(args);

        if (page is null || args.Count < 2 || !int.TryParse(args[1], out int index))
        {
            return "Usage: affinities.press <page> <row index>";
        }

        IReadOnlyList<LedgerRow> rows = page.Rows();

        if (index < 0 || index >= rows.Count || rows[index].Action is null)
        {
            return "Row " + index + " of " + page.Name + " has nothing to press.";
        }

        Outcome outcome = rows[index].Action!();
        outcome.FollowOn();

        // A place asked for or given from the ledger leaves an open list of places to petition for stale.
        if (outcome.Succeeded)
        {
            _notifier.Settled(WindowMatters.Petition);
        }

        return (outcome.Succeeded ? "OK: " : "REFUSED: ") + outcome.Message;
    }

    public string Open(List<string> args)
    {
        _ledgerOpener.Open(args.Count == 0 ? null : args[0]);

        return _ledgerOpener.IsOpen ? "The ledger is open." : "The ledger did not open.";
    }

    private ILedgerPage? Find(List<string> args) =>
        args.Count == 0
            ? null
            : _ledgerOpener.Pages.FirstOrDefault(page => page.Name.Equals(args[0], StringComparison.OrdinalIgnoreCase));
}
