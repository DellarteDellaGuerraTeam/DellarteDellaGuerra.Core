using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The indentures in force, indexed by lord because the party-size model asks for a lord's
/// retainers on every calculation. Line: RetainerClanId|LordClanId|AnnualFee|SealedDay.
/// </summary>
public sealed class IndentureRegistry : IIndentureRepository, ISavedState
{
    private static readonly IReadOnlyList<Indenture> NoIndentures = new Indenture[0];

    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Indenture> _indentures = new();
    private Dictionary<string, List<Indenture>>? _indenturesByLordClanId;

    public IndentureRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesIndentures";

    public Indenture? FindByRetainer(string retainerClanId) =>
        _indentures.TryGetValue(retainerClanId, out Indenture? indenture) ? indenture : null;

    public IReadOnlyList<Indenture> GetByLord(string lordClanId)
    {
        _indenturesByLordClanId ??= _indentures.Values
            .GroupBy(indenture => indenture.LordClanId)
            .ToDictionary(lord => lord.Key, lord => lord.ToList());

        return _indenturesByLordClanId.TryGetValue(lordClanId, out List<Indenture>? indentures)
            ? indentures
            : NoIndentures;
    }

    public IReadOnlyList<Indenture> GetAll() => _indentures.Values.ToList();

    /// <summary>Changes whenever any house gains, changes or loses its lord.</summary>
    public long Revision { get; private set; }

    public void Save(Indenture indenture)
    {
        _indentures[indenture.RetainerClanId] = indenture;
        Changed();
    }

    public void Remove(string retainerClanId)
    {
        _indentures.Remove(retainerClanId);
        Changed();
    }

    private void Changed()
    {
        _indenturesByLordClanId = null;
        Revision++;
    }

    public List<string> Write() =>
        _indentures.Values
            .Select(indenture => _saveLine.Write(
                indenture.RetainerClanId, indenture.LordClanId, indenture.AnnualFee, indenture.SealedDay))
            .ToList();

    public void Read(List<string> lines)
    {
        _indentures.Clear();
        Changed();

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
