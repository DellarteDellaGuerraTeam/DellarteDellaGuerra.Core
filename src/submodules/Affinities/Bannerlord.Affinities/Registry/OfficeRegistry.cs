using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The offices of the realm, indexed by shire because power and the farm are worked out shire by
/// shire, and by holder because every candidate for an office is asked how many he holds. A
/// holder's list is drawn up when it is first asked for and kept until one of his offices
/// changes; reading draws lists up, so they are kept in a concurrent dictionary, as the
/// indentures are. Line: Id|Kind|SeatId|ShireId|HolderClanId|GrantedByPatronId|HeldSinceDay|TermEndsDay.
/// </summary>
public sealed class OfficeRegistry : IOfficeRepository, ISavedState
{
    private static readonly IReadOnlyList<Office> NoOffices = new Office[0];

    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Office> _offices = new();
    private readonly Dictionary<string, List<string>> _officeIdsByShireId = new();
    private readonly ConcurrentDictionary<string, List<Office>> _officesByHolderClanId = new();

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

    public IReadOnlyList<Office> HeldBy(string clanId)
    {
        if (!_officesByHolderClanId.TryGetValue(clanId, out List<Office>? held))
        {
            // The list keeps the order of the offices themselves, as a full scan would.
            held = _offices.Values.Where(office => office.HolderClanId == clanId).ToList();
            _officesByHolderClanId[clanId] = held;
        }

        return held.ToList();
    }

    public void Save(Office office)
    {
        Office? known = Find(office.Id);
        string? knownShireId = known?.ShireId;
        ForgetHolder(known?.HolderClanId);
        ForgetHolder(office.HolderClanId);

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

        ForgetHolder(office.HolderClanId);
        _officeIdsByShireId[office.ShireId].Remove(officeId);
        _offices.Remove(officeId);
    }

    /// <summary>Drops the holder's list, so that it is drawn up afresh when next asked for.</summary>
    private void ForgetHolder(string? clanId)
    {
        if (clanId is not null)
        {
            _officesByHolderClanId.TryRemove(clanId, out _);
        }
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
        _officesByHolderClanId.Clear();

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
