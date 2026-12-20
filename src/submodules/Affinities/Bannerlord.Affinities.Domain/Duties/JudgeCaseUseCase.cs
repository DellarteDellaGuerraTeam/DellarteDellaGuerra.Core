using System;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The player gives judgement in a case at his court; it does not matter where the case came from.
/// Found as the right lies, the duty is done in the patron's sight and the loser thinks the less
/// of him. Found against the right for a house, the judgement is sold: that house pays a douceur
/// and thinks the better of him, the loser the less, and the talk of the shire hears of it; when
/// enough of his last judgements were sold, the patron hears too and his favour falls. Found
/// against the right for the commons, it is mercy: nobody pays and the patron is not pleased.
/// When one party is the man of the player's own lord, finding for him earns that lord's favour,
/// whatever the right, and finding against him costs it.
/// </summary>
public sealed class JudgeCaseUseCase
{
    private readonly IJudgementRoll _judgementRoll;
    private readonly IHouseholds _households;
    private readonly IPurse _purse;
    private readonly IRegard _regard;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly DutyDischarge _dutyDischarge;
    private readonly IRumourMill _rumourMill;
    private readonly DutyRules _dutyRules;

    public JudgeCaseUseCase(
        IJudgementRoll judgementRoll,
        IHouseholds households,
        IPurse purse,
        IRegard regard,
        RecordDeedUseCase recordDeedUseCase,
        DutyDischarge dutyDischarge,
        IRumourMill rumourMill,
        DutyRules dutyRules)
    {
        _judgementRoll = judgementRoll;
        _households = households;
        _purse = purse;
        _regard = regard;
        _recordDeedUseCase = recordDeedUseCase;
        _dutyDischarge = dutyDischarge;
        _rumourMill = rumourMill;
        _dutyRules = dutyRules;
    }

    public CaseStakes Stakes(CourtCase courtCase, bool forFirst)
    {
        string? winnerId = courtCase.Party(forFirst);
        bool isJust = forFirst == courtCase.RightWithFirst;
        bool isSold = !isJust && winnerId is not null;
        bool makesAHabit = isSold && SoldWithThisOne() >= _dutyRules.SoldJudgementsForAHabit;
        int patronFavour = isJust ? _dutyRules.FavourForDutyDone : makesAHabit ? _dutyRules.FavourForSoldJustice : 0;
        int lordFavour =
            courtCase.LordsManId is null ? 0 :
            courtCase.LordsManId == winnerId ? _dutyRules.FavourForMaintainingLordsMan :
            _dutyRules.FavourForFailingLordsMan;

        return new CaseStakes(
            forFirst, winnerId, courtCase.Party(!forFirst), isJust, isSold, isSold ? DouceurFrom(winnerId!) : 0,
            makesAHabit, patronFavour, lordFavour);
    }

    public CaseStakes Execute(string heroId, string clanId, Office office, CourtCase courtCase, bool forFirst, float day)
    {
        CaseStakes stakes = Stakes(courtCase, forFirst);
        _judgementRoll.Record(stakes.IsSold);

        if (stakes.IsJust)
        {
            _dutyDischarge.Deed(heroId, office, clanId, DeedKind.DutyDone, day);
        }
        else if (stakes.MakesAHabit)
        {
            _dutyDischarge.Deed(heroId, office, clanId, DeedKind.JusticeSold, day);
        }

        if (courtCase.LordId is not null && stakes.LordFavour != 0)
        {
            _recordDeedUseCase.Execute(
                heroId, courtCase.LordId, stakes.LordFavour > 0 ? DeedKind.LordsManMaintained : DeedKind.LordsManFailed, day);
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
        _regard.Change(heroId, stakes.WinnerId!, _dutyRules.RegardWon);
        string? payerId = _households.HeadOf(stakes.WinnerId!);

        if (payerId is not null && stakes.Douceur > 0)
        {
            _purse.Take(payerId, stakes.Douceur);
            _purse.Give(heroId, stakes.Douceur);
        }

        _rumourMill.Spread(RumourKind.JudgementSold, day, clanId, stakes.WinnerId, courtCase.PlaceId, office.Id);
    }

    /// <summary>How many of the judgements remembered would be sold, counting one more sold now.</summary>
    private int SoldWithThisOne() =>
        _judgementRoll.Recent()
            .Skip(Math.Max(0, _judgementRoll.Recent().Count - (_dutyRules.JudgementsRemembered - 1)))
            .Count(sold => sold) + 1;

    private int DouceurFrom(string houseId)
    {
        string? headId = _households.HeadOf(houseId);

        return headId is null ? 0 : Math.Max(0, Math.Min(_dutyRules.Douceur, _purse.GoldOf(headId)));
    }
}
