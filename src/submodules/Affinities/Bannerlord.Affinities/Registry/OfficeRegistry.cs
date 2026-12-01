using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The offices of the realm, indexed by shire because power and the farm are worked out shire by
/// shire. Line: Id|Kind|SeatId|ShireId|HolderClanId|GrantedByPatronId|HeldSinceDay|TermEndsDay.
/// </summary>
public sealed class OfficeRegistry : IOfficeRepository, ISavedState
{
    private static readonly IReadOnlyList<Office> NoOffices = new Office[0];

    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Office> _offices = new();
    private readonly Dictionary<string, List<string>> _officeIdsByShireId = new();

    public OfficeRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesOffices";

    public Office? Find(string officeId) => _offices.TryGetValue(officeId, out Office? office) ? office : null;

    public IReadOnlyList<Office> GetAll() => _offices.Values.ToList();

    public IReadOnlyList<Office> InShire(string shireId) =>
        _officeIdsByShireId.TryGetValue(shireId, out List<string>? officeIds)
            ? officeIds.Select(officeId => _offices[officeId]).ToList()
            : NoOffices;

    public IReadOnlyList<Office> HeldBy(string clanId) =>
        _offices.Values.Where(office => office.HolderClanId == clanId).ToList();

    public void Save(Office office)
    {
        string? knownShireId = Find(office.Id)?.ShireId;

        if (knownShireId != office.ShireId)
        {
            if (knownShireId is not null)
            {
                _officeIdsByShireId[knownShireId].Remove(office.Id);
            }

            ListUnderItsShire(office);
        }

        _offices[office.Id] = office;
    }

    public void Remove(string officeId)
    {
        if (!_offices.TryGetValue(officeId, out Office? office))
        {
            return;
        }

        _officeIdsByShireId[office.ShireId].Remove(officeId);
        _offices.Remove(officeId);
    }

    private void ListUnderItsShire(Office office)
    {
        if (!_officeIdsByShireId.TryGetValue(office.ShireId, out List<string>? officeIds))
        {
            officeIds = new List<string>();
            _officeIdsByShireId[office.ShireId] = officeIds;
        }

        officeIds.Add(office.Id);
    }

    public List<string> Write() =>
        _offices.Values
            .Select(office => _saveLine.Write(
                office.Id, office.Kind, office.SeatId, office.ShireId, office.HolderClanId,
                office.GrantedByPatronId, office.HeldSinceDay, office.TermEndsDay))
            .ToList();

    public void Read(List<string> lines)
    {
        _offices.Clear();
        _officeIdsByShireId.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            OfficeKind? kind = fields.Length < 8 ? null : _saveLine.Enum<OfficeKind>(fields[1]);

            if (kind is null)
            {
                continue;
            }

            Save(new Office(
                fields[0], kind.Value, fields[2], fields[3], _saveLine.Text(fields[4]),
                _saveLine.Text(fields[5]), _saveLine.Number(fields[6]), _saveLine.Number(fields[7])));
        }
    }
}
