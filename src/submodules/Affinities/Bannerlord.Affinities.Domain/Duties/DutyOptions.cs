using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The ways a duty can be done, each with its price and its reward. Every way pays the office's
/// perquisites. A court is a judgement for one party or the other. The rolls are kept true, which
/// pleases the patron, or the officer takes his pickings, which does not. Food and men are handed
/// over from the party, as many as are asked. The walls are paid for from the officer's purse,
/// which pleases the patron, or their cost is reported to the lord, which does not. A duty in the
/// field is done by a fight won in the shire.
/// </summary>
public sealed class DutyOptions
{
    private readonly DutyPlans _dutyPlans;
    private readonly JudgeCaseUseCase _judgeCaseUseCase;
    private readonly IProvisions _provisions;
    private readonly IPurse _purse;
    private readonly DutyRules _dutyRules;

    public DutyOptions(
        DutyPlans dutyPlans,
        JudgeCaseUseCase judgeCaseUseCase,
        IProvisions provisions,
        IPurse purse,
        DutyRules dutyRules)
    {
        _dutyPlans = dutyPlans;
        _judgeCaseUseCase = judgeCaseUseCase;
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
            return new[] { Judgement(duty.Case, true, perquisites), Judgement(duty.Case, false, perquisites) };
        }

        if (_dutyPlans.IsOfTheRolls(duty.Kind))
        {
            return new[]
            {
                new DutyOption(DutyChoice.Faithfully, perquisites, 0, 0, favour, 0, 0),
                new DutyOption(DutyChoice.TakePickings, perquisites, _dutyRules.PickingsOf(office.Kind), 0, 0, 0, 0)
            };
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
            return new[]
            {
                new DutyOption(DutyChoice.Pay, perquisites, 0, duty.Amount, favour, duty.Amount, _purse.GoldOf(heroId)),
                new DutyOption(DutyChoice.Report, perquisites, 0, 0, 0, 0, 0)
            };
        }

        return new[] { new DutyOption(DutyChoice.Fight, perquisites, 0, 0, favour, 0, 0) };
    }

    private DutyOption Judgement(CourtCase courtCase, bool forFirst, int perquisites)
    {
        CaseStakes stakes = _judgeCaseUseCase.Stakes(courtCase, forFirst);

        return new DutyOption(
            forFirst ? DutyChoice.ForFirst : DutyChoice.ForSecond, perquisites, stakes.Douceur, 0, stakes.PatronFavour, 0, 0,
            stakes);
    }
}
