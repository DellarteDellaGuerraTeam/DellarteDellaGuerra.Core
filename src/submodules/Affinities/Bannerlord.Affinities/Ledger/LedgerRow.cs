using System;
using Bannerlord.Affinities.Affairs;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// One line of the player's ledger: what it is, a note under it, a figure, and sometimes something
/// the player can do about it. A heading has only a title.
/// </summary>
public sealed class LedgerRow
{
    public LedgerRow(string title, string detail = "", string value = "", string? actionText = null, Func<Outcome>? action = null)
    {
        Title = title;
        Detail = detail;
        Value = value;
        ActionText = actionText;
        Action = action;
    }

    private LedgerRow(string title)
    {
        Title = title;
        Detail = "";
        Value = "";
        IsHeading = true;
    }

    public string Title { get; }
    public string Detail { get; }
    public string Value { get; }
    public string? ActionText { get; }
    public Func<Outcome>? Action { get; }
    public bool IsHeading { get; }

    public static LedgerRow Heading(string title) => new(title);
}
