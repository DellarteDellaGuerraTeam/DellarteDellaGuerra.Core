using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>Reads what a lord says of his own house from the registries, and how he and the player stand.</summary>
public sealed class HouseFactsReader
{
    private const int MostNamed = 3;

    private readonly Affinity _affinity;
    private readonly IOfficeRepository _officeRepository;
    private readonly ISovereigns _sovereigns;
    private readonly IFeuds _feuds;
    private readonly Names _names;

    public HouseFactsReader(Affinity affinity, IOfficeRepository officeRepository, ISovereigns sovereigns, IFeuds feuds, Names names)
    {
        _affinity = affinity;
        _officeRepository = officeRepository;
        _sovereigns = sovereigns;
        _feuds = feuds;
        _names = names;
    }

    public HouseFacts Read(string clanId, string? playerClanId)
    {
        string? lordClanId = _affinity.LordOf(clanId);
        var offices = _officeRepository.HeldBy(clanId)
            .OrderBy(office => office.Id, System.StringComparer.Ordinal)
            .Select(office => (_names.Office(office),
                playerClanId is not null && office.GrantedByPatronId == playerClanId ? HouseWords.YourGift : _names.Patron(office.GrantedByPatronId)))
            .ToList();
        var retainers = _affinity.RetainersOf(clanId).OrderBy(id => id, System.StringComparer.Ordinal).ToList();
        bool yourHouseWearsMyBadge = playerClanId is not null && retainers.Remove(playerClanId);

        var facts = new HouseFacts(
            lordClanId is null ? null : _names.Patron(lordClanId),
            _sovereigns.RulesARealm(clanId),
            offices,
            retainers.Count,
            _names.Patrons(retainers, MostNamed),
            Bond.None,
            LordIsYou: playerClanId is not null && lordClanId == playerClanId,
            YourHouseWearsMyBadge: yourHouseWearsMyBadge);

        return playerClanId is null ? facts : WithBond(facts, clanId, lordClanId, playerClanId);
    }

    private HouseFacts WithBond(HouseFacts facts, string clanId, string? lordClanId, string playerClanId)
    {
        string? playerLordClanId = _affinity.LordOf(playerClanId);

        if (lordClanId == playerClanId)
        {
            return facts with { Bond = Bond.PlayerIsHisLord };
        }

        if (playerLordClanId == clanId)
        {
            return facts with { Bond = Bond.HeIsPlayersLord };
        }

        if (lordClanId is not null && lordClanId == playerLordClanId)
        {
            return facts with { Bond = Bond.SameLord };
        }

        string hisSide = lordClanId ?? clanId;
        string yourSide = playerLordClanId ?? playerClanId;

        return AtFeud(hisSide, yourSide)
            ? facts with { Bond = Bond.AtFeud, HisSideIsHisLord = lordClanId is not null, YourSideIsYourLord = playerLordClanId is not null }
            : facts;
    }

    private bool AtFeud(string clanId, string otherClanId) =>
        _feuds.FeudsOf(clanId).Any(feud => feud.EnemyClanId == otherClanId)
        || _feuds.FeudsOf(otherClanId).Any(feud => feud.EnemyClanId == clanId);
}
