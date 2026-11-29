using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The manors of the realm, indexed by village because the daily accounts ask village by village.
/// Line: Id|Name|VillageId|HolderClanId|AnnualRent|IsDemesne|IsChurchLand|Status|GuardianClanId|
/// HostileSinceDay|LastLevyDay|LiveryServiceBaseline.
/// </summary>
public sealed class ManorRegistry : IManorRepository, ISavedState
{
    private static readonly IReadOnlyList<Manor> NoManors = new Manor[0];

    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Manor> _manors = new();
    private readonly Dictionary<string, List<string>> _manorIdsByVillageId = new();

    public ManorRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesManors";

    public Manor? Find(string manorId) => _manors.TryGetValue(manorId, out Manor? manor) ? manor : null;

    public IReadOnlyList<Manor> GetAll() => _manors.Values.ToList();

    public IReadOnlyList<Manor> InVillage(string villageId) =>
        _manorIdsByVillageId.TryGetValue(villageId, out List<string>? manorIds)
            ? manorIds.Select(manorId => _manors[manorId]).ToList()
            : NoManors;

    public IReadOnlyList<Manor> HeldBy(string clanId) =>
        _manors.Values.Where(manor => manor.HolderClanId == clanId).ToList();

    public void Save(Manor manor)
    {
        if (!_manors.ContainsKey(manor.Id))
        {
            if (!_manorIdsByVillageId.TryGetValue(manor.VillageId, out List<string>? manorIds))
            {
                manorIds = new List<string>();
                _manorIdsByVillageId[manor.VillageId] = manorIds;
            }

            manorIds.Add(manor.Id);
        }

        _manors[manor.Id] = manor;
    }

    public List<string> Write() =>
        _manors.Values
            .Select(manor => _saveLine.Write(
                manor.Id, manor.Name, manor.VillageId, manor.HolderClanId, manor.AnnualRent,
                manor.IsDemesne, manor.IsChurchLand, manor.Status, manor.GuardianClanId,
                manor.HostileSinceDay, manor.LastLevyDay, manor.LiveryServiceBaseline))
            .ToList();

    public void Read(List<string> lines)
    {
        _manors.Clear();
        _manorIdsByVillageId.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            ManorStatus? status = fields.Length < 12 ? null : _saveLine.Enum<ManorStatus>(fields[7]);

            if (status is null)
            {
                continue;
            }

            Save(new Manor(
                fields[0], fields[1], fields[2], _saveLine.Text(fields[3]), _saveLine.Whole(fields[4]),
                _saveLine.Flag(fields[5]), _saveLine.Flag(fields[6]), status.Value, _saveLine.Text(fields[8]),
                _saveLine.Number(fields[9]), _saveLine.Number(fields[10]), _saveLine.Whole(fields[11])));
        }
    }
}
