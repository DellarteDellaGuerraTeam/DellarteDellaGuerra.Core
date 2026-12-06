using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Ledger;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.UI;

/// <summary>
/// Data source of the ledger screen: the tabs, the lines of the open page, and the answer to the
/// last thing the player did. Every action rewrites the page, since it may have changed anything.
/// </summary>
public sealed class LedgerVM : ViewModel
{
    private readonly IReadOnlyList<ILedgerPage> _ledgerPages;
    private readonly Func<string> _headline;
    private readonly Action _close;

    private int _openPage;
    private string _subtitleText = "";
    private string _noticeText = "";

    public LedgerVM(IReadOnlyList<ILedgerPage> ledgerPages, Func<string> headline, int firstPage, Action close)
    {
        _ledgerPages = ledgerPages;
        _headline = headline;
        _close = close;
        Tabs = new MBBindingList<LedgerTabVM>();
        Rows = new MBBindingList<LedgerRowVM>();

        for (int index = 0; index < ledgerPages.Count; index++)
        {
            Tabs.Add(new LedgerTabVM(ledgerPages[index].Name, index, Open));
        }

        Open(firstPage);
    }

    [DataSourceProperty] public MBBindingList<LedgerTabVM> Tabs { get; }
    [DataSourceProperty] public MBBindingList<LedgerRowVM> Rows { get; }
    [DataSourceProperty] public string TitleText => "The Ledger";
    [DataSourceProperty] public string CloseText => "Close";

    [DataSourceProperty]
    public string SubtitleText
    {
        get => _subtitleText;
        set
        {
            if (value != _subtitleText)
            {
                _subtitleText = value;
                OnPropertyChangedWithValue(value, nameof(SubtitleText));
            }
        }
    }

    [DataSourceProperty]
    public string NoticeText
    {
        get => _noticeText;
        set
        {
            if (value != _noticeText)
            {
                _noticeText = value;
                OnPropertyChangedWithValue(value, nameof(NoticeText));
            }
        }
    }

    public void ExecuteClose()
    {
        _close();
    }

    private void Open(int page)
    {
        _openPage = page;

        for (int index = 0; index < Tabs.Count; index++)
        {
            Tabs[index].IsSelected = index == page;
        }

        Rewrite();
    }

    private void Rewrite()
    {
        SubtitleText = _headline();
        Rows.Clear();

        foreach (LedgerRow ledgerRow in _ledgerPages[_openPage].Rows())
        {
            Rows.Add(new LedgerRowVM(ledgerRow, Act));
        }
    }

    private void Act(LedgerRow ledgerRow)
    {
        if (ledgerRow.Action is null)
        {
            return;
        }

        Outcome outcome = ledgerRow.Action();
        NoticeText = outcome.Message;
        Rewrite();
        outcome.FollowOn();
    }
}
