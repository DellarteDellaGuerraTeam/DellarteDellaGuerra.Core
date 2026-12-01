using System.Linq;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// A patron is thought a better lord for giving an office to his own man, whether the weekly round
/// gives it or his own hand. Only the first few he gives in a week count: the offices his men hold
/// of his gift since less than a week ago are counted, so the tally is read off the offices
/// themselves and is the same for both ways of giving.
/// </summary>
public sealed class OfficeRewards
{
    private const float DaysInAWeek = 7f;

    private readonly IOfficeRepository _officeRepository;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;

    public OfficeRewards(
        IOfficeRepository officeRepository,
        Affinity affinity,
        GoodLordship goodLordship,
        RetainingRules retainingRules)
    {
        _officeRepository = officeRepository;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
    }

    /// <summary>
    /// Judges the patron for an office he has just given the house. Returns whether his name rose
    /// for it. It is asked once the appointment is written down, so the office counts itself.
    /// </summary>
    public bool Reward(string patronId, string clanId, float day)
    {
        if (_affinity.LordOf(clanId) != patronId)
        {
            return false;
        }

        int givenThisWeek = _officeRepository.GetAll().Count(office =>
            office.GrantedByPatronId == patronId
            && office.HolderClanId is not null
            && office.HeldSinceDay > day - DaysInAWeek
            && _affinity.LordOf(office.HolderClanId) == patronId);

        if (givenThisWeek > _retainingRules.OfficeRewardsCountedPerRound)
        {
            return false;
        }

        _goodLordship.Judge(patronId, LordshipEvent.RetainerRewarded);

        return true;
    }
}
