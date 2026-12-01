using Bannerlord.PrivateWars.Api;
using Bannerlord.PrivateWars.Domain.Port;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Domain.Titles.Port;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class FakeTitleRepository : ITitleRepository
{
    private readonly Dictionary<string, Title> _titles = new();
    private readonly Dictionary<string, string> _clanByTitleId = new();

    public FakeTitleRepository Add(Title title, string? clanId = null)
    {
        _titles[title.Id] = title;

        if (clanId is not null)
        {
            _clanByTitleId[title.Id] = clanId;
        }

        return this;
    }

    public Title? GetTitle(string titleId) => _titles.TryGetValue(titleId, out Title? title) ? title : null;

    public Title? GetTitleBySeat(string settlementId) =>
        _titles.Values.FirstOrDefault(title => title.SeatSettlementId == settlementId);

    public IReadOnlyList<Title> GetTitlesByClan(string clanId) =>
        _titles.Values.Where(title => _clanByTitleId.TryGetValue(title.Id, out string? holder) && holder == clanId).ToList();

    public IReadOnlyList<Title> GetAllTitles() => _titles.Values.ToList();

    public void SaveTitle(Title title) => _titles[title.Id] = title;
}

public sealed class FakeClaimRepository : IClaimRepository
{
    private readonly List<Claim> _claims = new();

    public IReadOnlyList<Claim> AllClaims => _claims;

    public IReadOnlyList<Claim> GetClaimsFor(string claimantClanId) =>
        _claims.Where(claim => claim.ClaimantClanId == claimantClanId).ToList();

    public IReadOnlyList<Claim> GetClaimsOn(string titleId) =>
        _claims.Where(claim => claim.TitleId == titleId).ToList();

    public void AddClaim(Claim claim) => _claims.Add(claim);

    public void RemoveClaim(string claimId) => _claims.RemoveAll(claim => claim.Id == claimId);
}

public sealed class FakeGenealogy : IGenealogy
{
    public HeroNode? GetHero(string heroId) => null;

    public string? GetClanLeaderId(string clanId) => null;

    public string? GetClanOf(string heroId) => null;
}

public sealed class FakeHouseSeats : IHouseSeats
{
    private readonly Dictionary<string, int> _seatCountByClanId = new();

    public FakeHouseSeats Add(string clanId, int seatCount)
    {
        _seatCountByClanId[clanId] = seatCount;

        return this;
    }

    public IReadOnlyList<string> GetHouses() => _seatCountByClanId.Keys.OrderBy(clanId => clanId, StringComparer.Ordinal).ToList();

    public int SeatCountOf(string clanId) => _seatCountByClanId.TryGetValue(clanId, out int seatCount) ? seatCount : 0;
}

public sealed class FakeFeudalStructure : IFeudalStructure
{
    private readonly Dictionary<string, string> _parents = new();
    private readonly Dictionary<string, string> _names = new();

    public FakeFeudalStructure WithParent(string titleId, string parentTitleId)
    {
        _parents[titleId] = parentTitleId;

        return this;
    }

    public FakeFeudalStructure WithName(string titleId, string name)
    {
        _names[titleId] = name;

        return this;
    }

    public string? GetDeJureSuzerainTitleId(string titleId) =>
        _parents.TryGetValue(titleId, out string? parentId) ? parentId : null;

    public string? GetAllegianceSuzerainTitleId(string titleId) => GetDeJureSuzerainTitleId(titleId);

    public IReadOnlyList<string> GetDeJureVassalTitleIds(string titleId) =>
        _parents.Where(entry => entry.Value == titleId).Select(entry => entry.Key).ToList();

    public string? GetTitleIdBySeat(string settlementId) => null;

    public IReadOnlyList<string> GetAllTitleIds() => _parents.Keys.ToList();

    public TitleRank? GetRank(string titleId) => null;

    public TitleRank? GetMapLabelRank(string titleId) => null;

    public string? GetTitleName(string titleId) => _names.TryGetValue(titleId, out string? name) ? name : null;

    public void Reattach(string titleId, string? suzerainTitleId)
    {
        throw new NotSupportedException();
    }
}

public sealed class FakePrivateWarsApi : IPrivateWarsApi
{
    private readonly List<PrivateWarInfo> _wars = new();

    public FakePrivateWarsApi WithWar(PrivateWarInfo war)
    {
        _wars.Add(war);

        return this;
    }

    public IReadOnlyList<PrivateWarInfo> GetAllWars() => _wars;

    public IReadOnlyList<PrivateWarInfo> GetWarsByClan(string clanId) => _wars;

    public void SetSuzerainProvider(ISuzerainProvider provider) => throw new NotSupportedException();

    public void SetNameplateColors(string? enemyArgbHex, string? allyArgbHex) => throw new NotSupportedException();

    public bool AreEnemies(string clanA, string clanB) => throw new NotSupportedException();

    public bool AreAllies(string clanA, string clanB) => throw new NotSupportedException();

    public PrivateWarInfo? DeclareWar(
        string attackerClanId,
        string defenderClanId,
        string casusBelliType,
        string titleId,
        string? mainGoalSettlementId,
        IReadOnlyDictionary<string, string> fiefSnapshot,
        float startDay,
        IReadOnlyCollection<string> attackerSupporters,
        IReadOnlyCollection<string> defenderSupporters,
        IReadOnlyCollection<string>? foreignSupporters = null) => throw new NotSupportedException();

    public bool IsOnAttackerSide(string warId, string clanId) => throw new NotSupportedException();

    public string? GetPreWarOwnerClanId(string warId, string settlementId) => throw new NotSupportedException();

    public bool CanProsecute(
        string attackerClanId,
        string defenderClanId,
        string mainGoalSettlementId,
        IReadOnlyCollection<string> attackerSupporters,
        IReadOnlyCollection<string> defenderSupporters) => throw new NotSupportedException();

    public PrivateWarInfo? ResolveWar(string warId, PrivateWarOutcome outcome) => throw new NotSupportedException();

    public event Action<PrivateWarInfo>? WarDeclared
    {
        add { }
        remove { }
    }

    public event Action<PrivateWarInfo, PrivateWarOutcome>? WarResolved
    {
        add { }
        remove { }
    }

    public event Action? HostilityChanged
    {
        add { }
        remove { }
    }
}
