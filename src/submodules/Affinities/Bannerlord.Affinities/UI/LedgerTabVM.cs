using System;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.UI;

/// <summary>The tab that opens one page of the ledger.</summary>
public sealed class LedgerTabVM : ViewModel
{
    private readonly int _index;
    private readonly Action<int> _onSelect;
    private bool _isSelected;

    public LedgerTabVM(string name, int index, Action<int> onSelect)
    {
        Name = name;
        _index = index;
        _onSelect = onSelect;
    }

    [DataSourceProperty] public string Name { get; }

    [DataSourceProperty]
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (value != _isSelected)
            {
                _isSelected = value;
                OnPropertyChangedWithValue(value, nameof(IsSelected));
            }
        }
    }

    public void ExecuteSelect()
    {
        _onSelect(_index);
    }
}
