using System;
using Bannerlord.Affinities.Ledger;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.UI;

/// <summary>One line of the ledger as the screen shows it.</summary>
public sealed class LedgerRowVM : ViewModel
{
    private readonly LedgerRow _ledgerRow;
    private readonly Action<LedgerRow> _onAction;

    public LedgerRowVM(LedgerRow ledgerRow, Action<LedgerRow> onAction)
    {
        _ledgerRow = ledgerRow;
        _onAction = onAction;
    }

    [DataSourceProperty] public string Title => _ledgerRow.Title;
    [DataSourceProperty] public string Detail => _ledgerRow.Detail;
    [DataSourceProperty] public string Value => _ledgerRow.Value;
    [DataSourceProperty] public string ActionText => _ledgerRow.ActionText ?? "";
    [DataSourceProperty] public bool HasAction => _ledgerRow.Action is not null;
    [DataSourceProperty] public bool IsHeading => _ledgerRow.IsHeading;
    [DataSourceProperty] public bool IsEntry => !_ledgerRow.IsHeading;

    public void ExecuteAction()
    {
        _onAction(_ledgerRow);
    }
}
