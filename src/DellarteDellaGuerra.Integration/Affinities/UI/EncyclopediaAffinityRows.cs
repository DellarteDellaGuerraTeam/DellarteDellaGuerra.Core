using System;
using System.Collections.Generic;
using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Seen;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.Affinities.UI;

/// <summary>
/// Adds the affinity lines to one of the encyclopedia's label-and-value lists, the one the page
/// already draws, so no prefab is changed. Each call takes back the rows it added before, so a
/// page refreshed twice never shows them twice. A fault shows nothing and is logged once.
/// </summary>
public sealed class EncyclopediaAffinityRows
{
    private readonly List<StringPairItemVM> _added = new();

    public void Show(MBBindingList<StringPairItemVM>? rows, string hook, Func<SeenLines, IReadOnlyList<MapLine>> linesOf)
    {
        IServiceProvider? services = AffinitiesRuntimeServices.Current;

        // The container is missing only before the module has loaded.
        if (rows is null
            || services?.GetService(typeof(SeenLines)) is not SeenLines seenLines
            || services.GetService(typeof(QuietFault)) is not QuietFault quietFault)
        {
            return;
        }

        quietFault.Run(hook, () =>
        {
            Replace(rows, linesOf(seenLines));
            return true;
        }, false);
    }

    private void Replace(MBBindingList<StringPairItemVM> rows, IReadOnlyList<MapLine> lines)
    {
        foreach (StringPairItemVM row in _added)
        {
            rows.Remove(row);
        }

        _added.Clear();

        foreach (MapLine line in lines)
        {
            var row = new StringPairItemVM(line.Label, line.Text);
            rows.Add(row);
            _added.Add(row);
        }
    }
}
