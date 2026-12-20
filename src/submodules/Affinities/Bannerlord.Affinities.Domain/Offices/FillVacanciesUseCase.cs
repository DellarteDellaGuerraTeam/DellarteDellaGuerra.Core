using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// Patrons fill their vacant offices with their own men first: the retainer of the right degree
/// who holds the fewest offices gets it, and the patron is thought a better lord for rewarding
/// him (counted a few times a week at most, with the offices he gives by his own hand). A patron with no such man turns to the gentry of the
/// shire, the houses that lord over its seats, but never to one greater than himself. A see
/// appoints nobody unasked, so its offices stay open to whoever petitions. One house can be left
/// out, the player's: it is given no office unasked, so that he has to ask for what he wants, and
/// the offices in its own gift are left vacant, so that he fills them himself.
/// </summary>
public sealed class FillVacanciesUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly OfficeRegister _officeRegister;
    private readonly OfficeCandidates _officeCandidates;
    private readonly ShireMap _shireMap;
    private readonly OfficeRewards _officeRewards;
    private readonly DignityRoll _dignityRoll;

    public FillVacanciesUseCase(
        IOfficeRepository officeRepository,
        OfficePatrons officePatrons,
        OfficeRegister officeRegister,
        OfficeCandidates officeCandidates,
        ShireMap shireMap,
        OfficeRewards officeRewards,
        DignityRoll dignityRoll)
    {
        _officeRepository = officeRepository;
        _officePatrons = officePatrons;
        _officeRegister = officeRegister;
        _officeCandidates = officeCandidates;
        _shireMap = shireMap;
        _officeRewards = officeRewards;
        _dignityRoll = dignityRoll;
    }

    /// <summary>Returns the offices as filled.</summary>
    public IReadOnlyList<Office> Execute(float day, string? exemptClanId)
    {
        // Giving offices raises and lowers nobody, so each house's degree is read once for the round.
        using (_dignityRoll.HoldStill())
        {
            return Fill(day, exemptClanId);
        }
    }

    private IReadOnlyList<Office> Fill(float day, string? exemptClanId)
    {
        var filled = new List<Office>();

        foreach (Office office in _officeRepository.GetAll())
        {
            if (office.HolderClanId is not null)
            {
                continue;
            }

            string? patronId = _officePatrons.PatronOf(office);

            if (patronId is null || patronId == exemptClanId || _shireMap.IsSee(patronId))
            {
                continue;
            }

            string? chosenClanId = _officeCandidates.For(office, patronId)
                .FirstOrDefault(clanId => clanId != exemptClanId);

            if (chosenClanId is null)
            {
                continue;
            }

            _officeRegister.Appoint(office, chosenClanId, patronId, day);
            _officeRewards.Reward(patronId, chosenClanId, day);
            filled.Add(office with { HolderClanId = chosenClanId, GrantedByPatronId = patronId });
        }

        return filled;
    }
}
