using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The indentures in force, indexed by lord because the party-size model asks for a lord's
/// retainers on every calculation. A lord's list is drawn up when it is first asked for and kept
/// until one of his indentures changes, so a change costs only the lords it touches. Reading
/// draws lists up, and the game may read from its parallel party ticks, so they are kept in a
/// concurrent dictionary. Line: RetainerClanId|LordClanId|AnnualFee|SealedDay.
/// </summary>
public sealed class IndentureRegistry : IIndentureRepository, ISavedState
{
    private static readonly IReadOnlyList<Indenture> NoIndentures = new Indenture[0];

    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Indenture> _indentures = new();
    private readonly ConcurrentDictionary<string, List<Indenture>> _indenturesByLordClanId = new();

    public IndentureRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesIndentures";

    public Indenture? FindByRetainer(string retainerClanId) =>
        _indentures.TryGetValue(retainerClanId, out Indenture? indenture) ? indenture : null;

    public IReadOnlyList<Indenture> GetByLord(string lordClanId)
    {
        if (!_indenturesByLordClanId.TryGetValue(lordClanId, out List<Indenture>? indentures))
        {
            // The list keeps the order of the indentures themselves, as a full grouping would.
            indentures = _indentures.Values.Where(indenture => indenture.LordClanId == lordClanId).ToList();
            _indenturesByLordClanId[lordClanId] = indentures;
        }

        return indentures.Count == 0 ? NoIndentures : indentures;
    }

    public IReadOnlyList<Indenture> GetAll() => _indentures.Values.ToList();

    /// <summary>Changes whenever any house gains, changes or loses its lord.</summary>
    public long Revision { get; private set; }

    public void Save(Indenture indenture)
    {
        Forget(FindByRetainer(indenture.RetainerClanId)?.LordClanId);
        Forget(indenture.LordClanId);
        _indentures[indenture.RetainerClanId] = indenture;
        Revision++;
    }

    public void Remove(string retainerClanId)
    {
        Forget(FindByRetainer(retainerClanId)?.LordClanId);
        _indentures.Remove(retainerClanId);
        Revision++;
    }

    /// <summary>Drops the lord's list, so that it is drawn up afresh when next asked for.</summary>
    private void Forget(string? lordClanId)
    {
        if (lordClanId is not null)
        {
            _indenturesByLordClanId.TryRemove(lordClanId, out _);
        }
    }

    public List<string> Write() =>
        _indentures.Values
            .Select(indenture => _saveLine.Write(
                indenture.RetainerClanId, indenture.LordClanId, indenture.AnnualFee, indenture.SealedDay))
            .ToList();

    public void Read(List<string> lines)
    {
        _indentures.Clear();
        _indenturesByLordClanId.Clear();
        Revision++;

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);

            if (fields.Length < 4)
            {
                continue;
            }

            Save(new Indenture(
                fields[0], fields[1], _saveLine.Whole(fields[2]), _saveLine.Number(fields[3]) ?? 0f));
        }
    }
}
