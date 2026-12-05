using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Tests.Fakes;

public sealed class FakeStandingRepository : IStandingRepository
{
    private readonly Dictionary<string, GentryStanding> _standings = new();

    public GentryStanding? Find(string heroId) =>
        _standings.TryGetValue(heroId, out GentryStanding? standing) ? standing : null;

    public IReadOnlyList<GentryStanding> GetAll() => _standings.Values.ToList();

    public void Save(GentryStanding standing) => _standings[standing.HeroId] = standing;

    public void Remove(string heroId) => _standings.Remove(heroId);
}

public sealed class FakeDeedLog : IDeedLog
{
    public List<Deed> Deeds { get; } = new();

    public void Record(Deed deed) => Deeds.Add(deed);

    public IReadOnlyList<Deed> DeedsOf(string heroId) => Deeds.Where(deed => deed.HeroId == heroId).ToList();
}

public sealed class FakeFavourLedger : IFavourLedger
{
    private readonly Dictionary<(string HeroId, string PatronId), int> _favour = new();

    public int FavourWith(string heroId, string patronId) =>
        _favour.TryGetValue((heroId, patronId), out int favour) ? favour : 0;

    public void Set(string heroId, string patronId, int favour) => _favour[(heroId, patronId)] = favour;

    public IReadOnlyList<string> PatronsOf(string heroId) =>
        _favour.Keys.Where(key => key.HeroId == heroId).Select(key => key.PatronId).ToList();
}

public sealed class FakeFavourHistory : IFavourHistory
{
    public List<FavourChange> Changes { get; } = new();

    public void Record(FavourChange change) => Changes.Add(change);

    public IReadOnlyList<FavourChange> ChangesOf(string heroId) =>
        Changes.Where(change => change.HeroId == heroId).Reverse().ToList();
}

/// <summary>Writes a day plainly: the game's calendar needs a running campaign.</summary>
public sealed class FakeCalendar : ICalendar
{
    public string Date(float day) => "day " + day;
}

public sealed class FakeEnlistmentRepository : IEnlistmentRepository
{
    private readonly Dictionary<string, Enlistment> _enlistments = new();

    public Enlistment? Find(string heroId) =>
        _enlistments.TryGetValue(heroId, out Enlistment? enlistment) ? enlistment : null;

    public void Save(Enlistment enlistment) => _enlistments[enlistment.HeroId] = enlistment;

    public void Remove(string heroId) => _enlistments.Remove(heroId);
}

public sealed class FakeServiceRoll : IServiceRoll
{
    private readonly Dictionary<(string, string), int> _days = new();

    public int DaysServed(string heroId, string lordClanId) =>
        _days.TryGetValue((heroId, lordClanId), out int days) ? days : 0;

    public int TotalDaysServed(string heroId) => _days.Where(entry => entry.Key.Item1 == heroId).Sum(entry => entry.Value);

    public void AddDay(string heroId, string lordClanId) =>
        _days[(heroId, lordClanId)] = DaysServed(heroId, lordClanId) + 1;

    public void Set(string heroId, string lordClanId, int days) => _days[(heroId, lordClanId)] = days;
}

public sealed class FakeIndentureRepository : IIndentureRepository
{
    private readonly Dictionary<string, Indenture> _indentures = new();

    public Indenture? FindByRetainer(string retainerClanId) =>
        _indentures.TryGetValue(retainerClanId, out Indenture? indenture) ? indenture : null;

    public IReadOnlyList<Indenture> GetByLord(string lordClanId) =>
        _indentures.Values.Where(indenture => indenture.LordClanId == lordClanId).ToList();

    public IReadOnlyList<Indenture> GetAll() => _indentures.Values.ToList();

    public void Save(Indenture indenture) => _indentures[indenture.RetainerClanId] = indenture;

    public void Remove(string retainerClanId) => _indentures.Remove(retainerClanId);
}

public sealed class FakeGoodLordshipLedger : IGoodLordshipLedger
{
    private readonly Dictionary<string, int> _scores = new();

    public int? Find(string lordClanId) => _scores.TryGetValue(lordClanId, out int score) ? score : null;

    public int Writes { get; private set; }

    public void Set(string lordClanId, int score)
    {
        _scores[lordClanId] = score;
        Writes++;
    }
}

public sealed class FakeManorRepository : IManorRepository
{
    private readonly Dictionary<string, Manor> _manors = new();

    public Manor? Find(string manorId) => _manors.TryGetValue(manorId, out Manor? manor) ? manor : null;

    public IReadOnlyList<Manor> GetAll() => _manors.Values.ToList();

    public IReadOnlyList<Manor> InVillage(string villageId) =>
        _manors.Values.Where(manor => manor.VillageId == villageId).ToList();

    public IReadOnlyList<Manor> HeldBy(string clanId) =>
        _manors.Values.Where(manor => manor.HolderClanId == clanId).ToList();

    public void Save(Manor manor) => _manors[manor.Id] = manor;
}

public sealed class FakeOfficeRepository : IOfficeRepository
{
    private readonly Dictionary<string, Office> _offices = new();

    public Office? Find(string officeId) => _offices.TryGetValue(officeId, out Office? office) ? office : null;

    public IReadOnlyList<Office> GetAll() => _offices.Values.ToList();

    public IReadOnlyList<Office> InShire(string shireId) =>
        _offices.Values.Where(office => office.ShireId == shireId).ToList();

    public IReadOnlyList<Office> HeldBy(string clanId) =>
        _offices.Values.Where(office => office.HolderClanId == clanId).ToList();

    public void Save(Office office) => _offices[office.Id] = office;

    public void Remove(string officeId) => _offices.Remove(officeId);
}

public sealed class FakeSeeTreasury : ISeeTreasury
{
    private readonly Dictionary<string, int> _balances = new();

    public int BalanceOf(string seeId) => _balances.TryGetValue(seeId, out int balance) ? balance : 0;

    public void Deposit(string seeId, int amount) => _balances[seeId] = BalanceOf(seeId) + amount;
}

public sealed class FakePromiseRepository : IPromiseRepository
{
    private readonly Dictionary<string, Promise> _promises = new();

    public IReadOnlyList<Promise> GetAll() => _promises.Values.ToList();

    public void Save(Promise promise) => _promises[promise.Id] = promise;
}

public sealed class FakeVictoryRoll : IVictoryRoll
{
    private readonly Dictionary<string, SharedVictory> _victories = new();

    public SharedVictory? Find(string retainerClanId) =>
        _victories.TryGetValue(retainerClanId, out SharedVictory? victory) ? victory : null;

    public void Save(SharedVictory sharedVictory) => _victories[sharedVictory.RetainerClanId] = sharedVictory;
}

public sealed class FakeLesserGentry : ILesserGentry
{
    public List<string> EsquireHouses { get; } = new();

    public IReadOnlyList<string> GetEsquireHouses() => EsquireHouses;
}
