using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// Patrons fill their vacant offices with their own men first: the retainer of the right degree
/// who holds the fewest offices gets it, and the patron is thought a better lord for rewarding
/// him (counted a few times a round at most). A patron with no such man turns to the gentry of the
/// shire, the houses that lord over its seats, but never to one greater than himself. A see
/// appoints nobody unasked, so its offices stay open to whoever petitions. One house can be left
/// out, so that the player has to ask for what he wants.
/// </summary>
public sealed class FillVacanciesUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeRegister _officeRegister;
    private readonly Affinity _affinity;
    private readonly ShireMap _shireMap;
    private readonly ISeats _seats;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;

    public FillVacanciesUseCase(
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeRegister officeRegister,
        Affinity affinity,
        ShireMap shireMap,
        ISeats seats,
        GoodLordship goodLordship,
        RetainingRules retainingRules)
    {
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeRegister = officeRegister;
        _affinity = affinity;
        _shireMap = shireMap;
        _seats = seats;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
    }

    /// <summary>Returns the offices as filled.</summary>
    public IReadOnlyList<Office> Execute(float day, string? exemptClanId)
    {
        var filled = new List<Office>();
        var rewardsByPatron = new Dictionary<string, int>();

        foreach (Office office in _officeRepository.GetAll())
        {
            if (office.HolderClanId is not null)
            {
                continue;
            }

            string? patronId = _officePatrons.PatronOf(office);

            if (patronId is null || _shireMap.IsSee(patronId))
            {
                continue;
            }

            string? chosenClanId = Choose(office, patronId, exemptClanId);

            if (chosenClanId is null)
            {
                continue;
            }

            _officeRegister.Appoint(office, chosenClanId, patronId, day);
            RewardOwnMan(chosenClanId, patronId, rewardsByPatron);
            filled.Add(office with { HolderClanId = chosenClanId, GrantedByPatronId = patronId });
        }

        return filled;
    }

    private void RewardOwnMan(string chosenClanId, string patronId, Dictionary<string, int> rewardsByPatron)
    {
        rewardsByPatron.TryGetValue(patronId, out int rewards);

        if (_affinity.LordOf(chosenClanId) != patronId || rewards >= _retainingRules.OfficeRewardsCountedPerRound)
        {
            return;
        }

        _goodLordship.Judge(patronId, LordshipEvent.RetainerRewarded);
        rewardsByPatron[patronId] = rewards + 1;
    }

    private string? Choose(Office office, string patronId, string? exemptClanId)
    {
        IReadOnlyList<string> retainerClanIds = _affinity.RetainersOf(patronId);

        return retainerClanIds.Concat(GentryOfTheShire(office))
            .Distinct()
            .Where(clanId => clanId != exemptClanId && clanId != patronId)
            .Where(clanId => _officeRegister.IsOfRank(clanId, office.Kind))
            .Where(clanId => _officeRegister.HasRoomFor(clanId))
            .Where(clanId => _officeRegister.WouldServeUnder(clanId, patronId))
            .Where(clanId => !_officeRegister.IsAtWarWith(clanId, patronId))
            .OrderBy(clanId => retainerClanIds.Contains(clanId) ? 0 : 1)
            .ThenBy(clanId => _officeRepository.HeldBy(clanId).Count)
            .ThenBy(clanId => clanId, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private IEnumerable<string> GentryOfTheShire(Office office)
    {
        Shire? shire = _shireMap.Find(office.ShireId);

        if (shire is null)
        {
            yield break;
        }

        foreach (ShireSeat seat in shire.Seats)
        {
            string? lordClanId = _seats.LordClanOf(seat.SettlementId);

            if (lordClanId is not null)
            {
                yield return lordClanId;
            }
        }
    }
}
