using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The ways a duty can be done, each with its price and its reward. Every way pays the office's
/// perquisites. A court is a judgement for one party or the other. The rolls are kept true, which
/// pleases the patron, or the officer takes his pickings, which does not, and which counts toward
/// the habit of corruption as a sold judgement does. Food and men are handed over from the party,
/// as many as are asked. The walls are mended at the officer's cost, which pleases the patron, or
/// their cost is reported to the patron, which does not and is not offered when there is nobody to
/// report to. A duty in the field is done by a fight won in the shire.
/// </summary>
public sealed class DutyOptions
{
    private readonly DutyPlans _dutyPlans;
    private readonly JudgeCaseUseCase _judgeCaseUseCase;
    private readonly CorruptionHabit _corruptionHabit;
    private readonly DutyDischarge _dutyDischarge;
    private readonly IProvisions _provisions;
    private readonly IPurse _purse;
    private readonly DutyRules _dutyRules;
    private readonly DutyFolk _dutyFolk;

    public DutyOptions(
        DutyPlans dutyPlans,
        JudgeCaseUseCase judgeCaseUseCase,
        IProvisions provisions,
        IPurse purse,
        DutyRules dutyRules,
        CorruptionHabit corruptionHabit,
        DutyDischarge dutyDischarge,
        DutyFolk dutyFolk)
    {
        _dutyFolk = dutyFolk;
        _dutyPlans = dutyPlans;
        _judgeCaseUseCase = judgeCaseUseCase;
        _corruptionHabit = corruptionHabit;
        _dutyDischarge = dutyDischarge;
        _provisions = provisions;
        _purse = purse;
        _dutyRules = dutyRules;
    }

    public IReadOnlyList<DutyOption> Of(Duty duty, Office office, string heroId)
    {
        int perquisites = _dutyRules.PerquisitesOf(office.Kind);
        int favour = _dutyRules.FavourForDutyDone;

        if (_dutyPlans.IsCourt(duty.Kind) && duty.Case is not null)
        {
            return new[] { Judgement(duty.Case, office, true, perquisites), Judgement(duty.Case, office, false, perquisites) };
        }

        if (_dutyPlans.IsOfTheRolls(duty.Kind))
        {
            return Rolls(duty, office, heroId, perquisites);
        }

        if (_dutyPlans.WantsFood(duty.Kind))
        {
            return new[] { new DutyOption(DutyChoice.HandOver, perquisites, 0, 0, favour, duty.Amount, _provisions.FoodOf(heroId)) };
        }

        if (_dutyPlans.WantsMen(duty.Kind))
        {
            return new[] { new DutyOption(DutyChoice.HandOver, perquisites, 0, 0, favour, duty.Amount, _provisions.MenOf(heroId)) };
        }

        if (duty.Kind == DutyKind.SeeToWalls)
        {
            var pay = new DutyOption(DutyChoice.Pay, perquisites, 0, duty.Amount, favour, duty.Amount, _purse.GoldOf(heroId));
            var report = new DutyOption(DutyChoice.Report, perquisites, 0, 0, 0, 0, 0);

            return HasPatron(office) ? new[] { pay, report } : new[] { pay };
        }

        return new[] { new DutyOption(DutyChoice.Fight, perquisites, 0, 0, favour, 0, 0) };
    }

    /// <summary>
    /// The audit finds a shortfall: made good from his purse (the duty done), laid on the clerk who
    /// took it (half the favour; the place thinks the less of him), or his own pickings taken. The
    /// rents: the poor's remitted (the patron is the poorer, the village thinks the better of him),
    /// all gathered, or his pickings taken.
    /// </summary>
    private IReadOnlyList<DutyOption> Rolls(Duty duty, Office office, string heroId, int perquisites)
    {
        int favour = _dutyRules.FavourForDutyDone;
        int habit = _corruptionHabit.WouldMakeAHabit(office.Id) ? _dutyRules.FavourForSoldJustice : 0;
        var pickings = new DutyOption(DutyChoice.TakePickings, perquisites, _dutyRules.PickingsOf(office.Kind), 0, habit, 0, 0);
        (string? folkHeroId, string? folkClanId) = office.HolderClanId is null
            ? (null, null)
            : _dutyFolk.At(duty.PlaceId, office.HolderClanId, _dutyDischarge.PatronOf(office, office.HolderClanId));

        if (duty.Kind == DutyKind.AuditAccounts)
        {
            int shortfall = _dutyRules.ShortfallToMakeGood;

            return new[]
            {
                new DutyOption(DutyChoice.MakeGood, perquisites, 0, shortfall, favour, shortfall, _purse.GoldOf(heroId)),
                new DutyOption(
                    DutyChoice.NameTheClerk, perquisites, 0, 0, _dutyRules.FavourForClerkNamed, 0, 0, null,
                    folkHeroId, folkClanId, _dutyRules.RegardLost),
                pickings
            };
        }

        return new[]
        {
            new DutyOption(
                DutyChoice.RemitRents, perquisites, 0, 0, _dutyRules.FavourForRentsRemitted, 0, 0, null,
                folkHeroId, folkClanId, _dutyRules.RegardWon),
            new DutyOption(DutyChoice.Faithfully, perquisites, 0, 0, favour, 0, 0),
            pickings
        };
    }

    private bool HasPatron(Office office) =>
        office.HolderClanId is not null && _dutyDischarge.PatronOf(office, office.HolderClanId) is not null;

    private DutyOption Judgement(CourtCase courtCase, Office office, bool forFirst, int perquisites)
    {
        CaseStakes stakes = _judgeCaseUseCase.Stakes(courtCase, forFirst, office.HolderClanId, office.Id);

        return new DutyOption(
            forFirst ? DutyChoice.ForFirst : DutyChoice.ForSecond, perquisites, stakes.Douceur, 0, stakes.PatronFavour, 0, 0,
            stakes);
    }
}
