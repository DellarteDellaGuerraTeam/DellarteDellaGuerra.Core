using System;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The player gives judgement in a case at his court; it does not matter where the case came from.
/// Found as the right lies, the duty is done in the patron's sight and the loser thinks the less
/// of him. Found against the right for a house, the judgement is sold: that house pays a douceur
/// (nothing, when its head has no gold) and thinks the better of him, the loser the less, and the
/// talk of the shire hears of it; when enough of the last duties of that office were done
/// corruptly, the patron hears too and his favour falls. Found against the right for the commons,
/// it is mercy: nobody pays and the patron is not pleased. When one party is on the side of the
/// player's own lord (his own house or his man) and still is when judgement is given, finding for
/// it earns that lord's favour, whatever the right, and finding against it costs it.
/// </summary>
public sealed class JudgeCaseUseCase
{
    private readonly CorruptionHabit _corruptionHabit;
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly IRegard _regard;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly DutyDischarge _dutyDischarge;
    private readonly IRumourMill _rumourMill;
    private readonly Affinity _affinity;
    private readonly DutyRules _dutyRules;

    public JudgeCaseUseCase(
        IJudgementRoll judgementRoll,
        IHouseholds households,
        IPurse purse,
        IRegard regard,
        RecordDeedUseCase recordDeedUseCase,
        DutyDischarge dutyDischarge,
        IRumourMill rumourMill,
        DutyRules dutyRules,
        Affinity affinity)
    {
        // Made here rather than injected, so that callers of this use case build it as before.
        _corruptionHabit = new CorruptionHabit(judgementRoll, dutyRules);
        _households = households;
        _purse = purse;
        _regard = regard;
        _recordDeedUseCase = recordDeedUseCase;
        _dutyDischarge = dutyDischarge;
        _rumourMill = rumourMill;
        _affinity = affinity;
        _dutyRules = dutyRules;
    }

    /// <summary>
    /// Whether the player's lord still leans in the case: the player still wears the lord's livery,
    /// and the party is still the lord's own house or his man.
    /// </summary>
    public bool Leans(CourtCase courtCase, string playerClanId) =>
        courtCase.LordId is not null && courtCase.LordsManId is not null
        && _affinity.LordOf(playerClanId) == courtCase.LordId
        && (courtCase.LordsManId == courtCase.LordId || _affinity.LordOf(courtCase.LordsManId) == courtCase.LordId);

    /// <summary>
    /// What the judgement would bring. Without the player's house the lord's lean is taken as the
    /// case has it; without the office no habit is counted. A judgement given outside the office's
    /// duty (a quarrel brought to the player when no court of his is due) does not earn the patron's
    /// favour for a duty done; everything else it brings, it brings as at a court.
    /// </summary>
    public CaseStakes Stakes(
        CourtCase courtCase, bool forFirst, string? playerClanId = null, string? officeId = null, bool asDuty = true)
    {
        string? winnerId = courtCase.Party(forFirst);
        bool isJust = forFirst == courtCase.RightWithFirst;
        bool isSold = !isJust && (winnerId is not null || courtCase.BetweenTenants);
        bool makesAHabit = isSold && _corruptionHabit.WouldMakeAHabit(officeId);
        int patronFavour = isJust ? (asDuty ? _dutyRules.FavourForDutyDone : 0) : makesAHabit ? _dutyRules.FavourForSoldJustice : 0;
        bool leans = playerClanId is null ? courtCase.LordsManId is not null : Leans(courtCase, playerClanId);
        int lordFavour =
            !leans ? 0 :
            courtCase.LordsManId == winnerId ? _dutyRules.FavourForMaintainingLordsMan :
            _dutyRules.FavourForFailingLordsMan;

        return new CaseStakes(
            forFirst, winnerId, courtCase.Party(!forFirst), isJust, isSold,
            !isSold ? 0 : courtCase.BetweenTenants ? _dutyRules.TenantsGift : DouceurFrom(winnerId!),
            makesAHabit, patronFavour, lordFavour);
    }

    public CaseStakes Execute(
        string heroId, string clanId, Office office, CourtCase courtCase, bool forFirst, float day, bool asDuty = true)
    {
        CaseStakes stakes = Stakes(courtCase, forFirst, clanId, office.Id, asDuty);
        _corruptionHabit.Record(office.Id, stakes.IsSold);

        if (stakes.IsJust && asDuty)
        {
            _dutyDischarge.Deed(heroId, office, clanId, DeedKind.DutyDone, day);
        }
        else if (stakes.MakesAHabit)
        {
            _dutyDischarge.Deed(heroId, office, clanId, DeedKind.JusticeSold, day);
        }

        if (courtCase.LordId is not null && stakes.LordFavour != 0)
        {
            _recordDeedUseCase.Execute(heroId, courtCase.LordId, LordsDeed(courtCase, stakes.LordFavour > 0), day);
        }

        if (stakes.LoserId is not null)
        {
            _regard.Change(heroId, stakes.LoserId, _dutyRules.RegardLost);
        }

        if (stakes.IsSold)
        {
            Sell(heroId, clanId, office, courtCase, stakes, day);
        }

        return stakes;
    }

    private void Sell(string heroId, string clanId, Office office, CourtCase courtCase, CaseStakes stakes, float day)
    {
        // Tenants give their gift in kind among themselves: no house pays, nobody is beholden, and no house's name is talked of.
        if (stakes.WinnerId is null)
        {
            _purse.Give(heroId, stakes.Douceur);
            return;
        }

        _regard.Change(heroId, stakes.WinnerId, _dutyRules.RegardWon);
        string? payerId = _households.HeadOf(stakes.WinnerId!);

        if (payerId is not null && stakes.Douceur > 0)
        {
            _purse.Take(payerId, stakes.Douceur);
            _purse.Give(heroId, stakes.Douceur);
        }

        _rumourMill.Spread(RumourKind.JudgementSold, day, clanId, stakes.WinnerId, courtCase.PlaceId, office.Id);
    }

    private static DeedKind LordsDeed(CourtCase courtCase, bool upheld) =>
        courtCase.LordsManId == courtCase.LordId
            ? upheld ? DeedKind.LordsOwnCauseUpheld : DeedKind.LordsOwnCauseFailed
            : upheld ? DeedKind.LordsManMaintained : DeedKind.LordsManFailed;

    private int DouceurFrom(string houseId)
    {
        string? headId = _households.HeadOf(houseId);

        return headId is null ? 0 : Math.Max(0, Math.Min(_dutyRules.Douceur, _purse.GoldOf(headId)));
    }
}
