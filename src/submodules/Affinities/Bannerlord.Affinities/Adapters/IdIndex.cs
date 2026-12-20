using System;
using System.Collections.Generic;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Finds objects by id in a dictionary drawn up from the lists that hold them, instead of walking
/// the lists on every lookup. The caller stamps the lists each time it asks, with anything that
/// changes when they may have changed, and the dictionary is drawn up afresh whenever the stamp
/// differs from the one it was drawn up under. Where an id is in the lists twice, the first one
/// is found, as a walk through the lists would find it.
/// </summary>
/// <remarks>
/// A dictionary is never changed once drawn up; a new stamp gets a new one. The game may ask from
/// its parallel party ticks, and readers on other threads then only ever see a whole dictionary.
/// </remarks>
public sealed class IdIndex<T> where T : class
{
    private readonly Func<IEnumerable<T>> _source;
    private readonly Func<T, string?> _idOf;
    private Drawing? _drawing;

    public IdIndex(Func<IEnumerable<T>> source, Func<T, string?> idOf)
    {
        _source = source;
        _idOf = idOf;
    }

    public T? Find(string id, IdIndexStamp stamp)
    {
        Drawing? drawing = _drawing;

        if (drawing is null || drawing.Stamp != stamp)
        {
            drawing = new Drawing(stamp, DrawUp());
            _drawing = drawing;
        }

        return drawing.ById.TryGetValue(id, out T? found) ? found : null;
    }

    private Dictionary<string, T> DrawUp()
    {
        var byId = new Dictionary<string, T>();

        foreach (T item in _source())
        {
            string? id = _idOf(item);

            if (id is not null && !byId.ContainsKey(id))
            {
                byId[id] = item;
            }
        }

        return byId;
    }

    private sealed class Drawing
    {
        public Drawing(IdIndexStamp stamp, Dictionary<string, T> byId)
        {
            Stamp = stamp;
            ById = byId;
        }

        public IdIndexStamp Stamp { get; }

        public Dictionary<string, T> ById { get; }
    }
}
