using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Tests.Fakes;

/// <summary>
/// Stands in for everything the game and the host know: who heads which house, who lords over
/// what, who is at war, what a settlement yields, the shires and the baronies. A test sets up the
/// facts it needs through the public members and reads back what the rules did to it.
/// </summary>
public sealed class FakeWorld :
    IPurse, IHouseholds, IHostilities, ISeats, IPeerage, IRenown, IStandingHerald, IAttendance,
    IVillageState, ISettlementRevenue, IRealms, IOverlords, IShireProvider, IBaronies, IFeuds, ISovereigns,
    IChurchLands, IExtantHouses, ILivingHeroes, IShireAuthority
{
    public Dictionary<string, int> Gold { get; } = new();
    public Dictionary<string, string> HeadByClan { get; } = new();
    public Dictionary<string, string> ClanByHero { get; } = new();
    public HashSet<(string, string)> Wars { get; } = new();
    public Dictionary<string, string> LordBySettlement { get; } = new();
    public Dictionary<string, Dignity> PeerageByClan { get; } = new();
    public Dictionary<string, float> RenownByHero { get; } = new();
    public List<(string HeroId, Dignity Previous, Dignity Current)> Proclamations { get; } = new();
    public HashSet<(string HeroId, string LordHeroId)> Attending { get; } = new();
    public HashSet<string> LordsWithoutCompany { get; } = new();
    public HashSet<string> Sovereigns { get; } = new();
    public HashSet<string> RavagedVillages { get; } = new();
    public HashSet<string> ChurchVillages { get; } = new();
    public HashSet<string> FallenHouses { get; } = new();
    public HashSet<string> DeadHeroes { get; } = new();
    public HashSet<string> HeldHeroes { get; } = new();
    public Dictionary<string, int> TaxBySettlement { get; } = new();
    public Dictionary<string, string> RealmByClan { get; } = new();
    public HashSet<string> Mercenaries { get; } = new();
    public bool ShiresAreAuthoritative { get; set; } = true;
    public Dictionary<(string, string), int> Relations { get; } = new();
    public Dictionary<string, string> OverlordByClan { get; } = new();
    public List<string> Houses { get; } = new();
    public IReadOnlyList<Shire> Shires { get; set; } = new List<Shire>();
    public Dictionary<(string PatronClanId, string EnemyClanId), string> PromisableBaronies { get; } = new();
    public HashSet<string> HousesHoldingOnlyTheirTitle { get; } = new();
    public Dictionary<string, List<Feud>> Feuds { get; } = new();
    public HashSet<string> UngrantableTitles { get; } = new();
    public Dictionary<string, string> SeatHolders { get; } = new();
    public List<(string TitleId, string HeroId, float Day)> Grants { get; } = new();
    public List<(string TitleId, string ClanId, string HeroId)> PromiseClaims { get; } = new();

    /// <summary>Adds a house with its head, and gives the head some gold.</summary>
    public FakeWorld AddHouse(string clanId, string headHeroId, int gold = 0)
    {
        HeadByClan[clanId] = headHeroId;
        ClanByHero[headHeroId] = clanId;
        Gold[headHeroId] = gold;

        if (!Houses.Contains(clanId))
        {
            Houses.Add(clanId);
        }

        return this;
    }

    /// <summary>Opens a private war the house leads, after those it leads already.</summary>
    public FakeWorld AddFeud(string clanId, Feud feud)
    {
        if (!Feuds.TryGetValue(clanId, out List<Feud>? feuds))
        {
            feuds = new List<Feud>();
            Feuds[clanId] = feuds;
        }

        feuds.Add(feud);
        return this;
    }

    public FakeWorld SetAtWar(string clanId, string otherClanId)
    {
        Wars.Add((clanId, otherClanId));
        return this;
    }

    public FakeWorld SetAtPeace(string clanId, string otherClanId)
    {
        Wars.Remove((clanId, otherClanId));
        Wars.Remove((otherClanId, clanId));
        return this;
    }

    public int GoldOf(string heroId) => Gold.TryGetValue(heroId, out int gold) ? gold : 0;

    public void Take(string heroId, int amount) => Gold[heroId] = GoldOf(heroId) - amount;

    public void Give(string heroId, int amount) => Gold[heroId] = GoldOf(heroId) + amount;

    public string? HeadOf(string clanId) => HeadByClan.TryGetValue(clanId, out string? heroId) ? heroId : null;

    public string? ClanOf(string heroId) => ClanByHero.TryGetValue(heroId, out string? clanId) ? clanId : null;

    public bool AreHostile(string clanId, string otherClanId) =>
        Wars.Contains((clanId, otherClanId)) || Wars.Contains((otherClanId, clanId));

    public string? LordClanOf(string settlementId) =>
        LordBySettlement.TryGetValue(settlementId, out string? clanId) ? clanId : null;

    public bool IsChurchLand(string villageId) => ChurchVillages.Contains(villageId);

    public bool Stands(string clanId) => !FallenHouses.Contains(clanId);

    public bool IsAlive(string heroId) => !DeadHeroes.Contains(heroId);

    public bool IsHeld(string heroId) => HeldHeroes.Contains(heroId);

    public Dignity? PeerageOf(string clanId) =>
        PeerageByClan.TryGetValue(clanId, out Dignity dignity) ? dignity : null;

    public float RenownOf(string heroId) => RenownByHero.TryGetValue(heroId, out float renown) ? renown : 0f;

    public void Proclaim(string heroId, Dignity previous, Dignity current) =>
        Proclamations.Add((heroId, previous, current));

    public bool IsAttending(string heroId, string lordHeroId) => Attending.Contains((heroId, lordHeroId));

    public bool KeepsCompany(string lordHeroId) => !LordsWithoutCompany.Contains(lordHeroId);

    public bool RulesARealm(string clanId) => Sovereigns.Contains(clanId);

    public bool IsRavaged(string villageId) => RavagedVillages.Contains(villageId);

    public int DailyTaxOf(string settlementId) =>
        TaxBySettlement.TryGetValue(settlementId, out int tax) ? tax : 0;

    public string? RealmOf(string clanId) => RealmByClan.TryGetValue(clanId, out string? realmId) ? realmId : null;

    public string? SwornRealmOf(string clanId) => Mercenaries.Contains(clanId) ? null : RealmOf(clanId);

    public int RelationBetween(string clanId, string otherClanId) =>
        Relations.TryGetValue((clanId, otherClanId), out int relation) ? relation :
        Relations.TryGetValue((otherClanId, clanId), out relation) ? relation :
        0;

    public IReadOnlyList<string> GetHouses() => Houses;

    public string? OverlordOf(string clanId) =>
        OverlordByClan.TryGetValue(clanId, out string? overlordClanId) ? overlordClanId : null;

    public IReadOnlyList<Shire> GetShires() => Shires;

    public bool IsAuthoritative() => ShiresAreAuthoritative;

    public string? FindPromisable(string patronClanId, string enemyClanId) =>
        PromisableBaronies.TryGetValue((patronClanId, enemyClanId), out string? titleId) ? titleId : null;

    public bool HoldsOnlyHouseTitle(string enemyClanId) => HousesHoldingOnlyTheirTitle.Contains(enemyClanId);

    public IReadOnlyList<Feud> FeudsOf(string clanId) =>
        Feuds.TryGetValue(clanId, out List<Feud>? feuds) ? feuds : new List<Feud>();

    public bool IsWaged(string warId) => Feuds.Values.Any(feuds => feuds.Any(feud => feud.WarId == warId));

    public string? NameOf(string titleId) => "Barony of " + titleId;

    public string? SeatHolderOf(string titleId) =>
        SeatHolders.TryGetValue(titleId, out string? clanId) ? clanId : null;

    public bool Grant(string titleId, string heroId, float day)
    {
        if (UngrantableTitles.Contains(titleId))
        {
            return false;
        }

        Grants.Add((titleId, heroId, day));
        return true;
    }

    public void GrantPromiseClaim(string titleId, string clanId, string heroId) =>
        PromiseClaims.Add((titleId, clanId, heroId));
}
