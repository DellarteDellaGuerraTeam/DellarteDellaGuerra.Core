using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// A quarrel between two other houses brought before the player as sheriff or justice of its
/// shire. It is a case at his court like any other: made by the court's own case maker from the two
/// houses, the thing and the place, and judged by the court's own judgement, which pays and costs
/// what any judgement does (a just one earns his patron's favour, a sold one a douceur and talk,
/// the man of his own lord counts). When a court of that office is due (the county court, the
/// sessions), the quarrel is the case it hears: judging it does that duty, as doing it at its seat
/// would, with its perquisites and the patron's favour, and the case drawn for it is dropped. When
/// no court is due, the judgement earns no duty done, though it brings everything else it would.
/// The winner of the judgement wins the quarrel. He may also give no judgement and let the lords'
/// weight settle it.
/// </summary>
public sealed class CourtQuarrelUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly IHouseholds _households;
    private readonly IDutyRepository _dutyRepository;
    private readonly DutyPlans _dutyPlans;
    private readonly CourtCases _courtCases;
    private readonly JudgeCaseUseCase _judgeCaseUseCase;
    private readonly DoDutyUseCase _doDutyUseCase;
    private readonly SettleByWeightUseCase _settleByWeightUseCase;
    private readonly QuarrelEnding _quarrelEnding;

    public CourtQuarrelUseCase(
        IOfficeRepository officeRepository,
        IHouseholds households,
        IDutyRepository dutyRepository,
        DutyPlans dutyPlans,
        CourtCases courtCases,
        JudgeCaseUseCase judgeCaseUseCase,
        DoDutyUseCase doDutyUseCase,
        SettleByWeightUseCase settleByWeightUseCase,
        QuarrelEnding quarrelEnding)
    {
        _officeRepository = officeRepository;
        _households = households;
        _dutyRepository = dutyRepository;
        _dutyPlans = dutyPlans;
        _courtCases = courtCases;
        _judgeCaseUseCase = judgeCaseUseCase;
        _doDutyUseCase = doDutyUseCase;
        _settleByWeightUseCase = settleByWeightUseCase;
        _quarrelEnding = quarrelEnding;
    }

    /// <summary>The office the player judges the quarrel by: the sheriff's place of its shire, else the justice's.</summary>
    public Office? BenchOf(Quarrel quarrel, string playerClanId) =>
        _officeRepository.InShire(quarrel.ShireId)
            .Where(office => office.HolderClanId == playerClanId && office.SeatId == quarrel.ShireId
                             && (office.Kind == OfficeKind.Sheriff || office.Kind == OfficeKind.JusticeOfThePeace))
            .OrderBy(office => office.Kind == OfficeKind.Sheriff ? 0 : 1)
            .FirstOrDefault();

    /// <summary>The quarrel as a case at the player's court.</summary>
    public CourtCase CaseOf(Quarrel quarrel, string playerClanId) =>
        _courtCases.Make(quarrel.FirstHouseId, quarrel.SecondHouseId, quarrel.ThingId, quarrel.PlaceId, quarrel.RightWithFirst, playerClanId);

    /// <summary>The court of the bench that is due now and that the quarrel would serve as, or null when none is.</summary>
    public Duty? CourtDueOf(Quarrel quarrel, string playerClanId)
    {
        Office? office = BenchOf(quarrel, playerClanId);
        Duty? duty = office is null ? null : _dutyRepository.Find(office.Id);

        return duty is not null && _dutyPlans.IsCourt(duty.Kind) ? duty : null;
    }

    public IReadOnlyList<ChoiceStakes> Stakes(Quarrel quarrel, string playerClanId)
    {
        Office? office = BenchOf(quarrel, playerClanId);
        QuarrelRefusal? refusal = office is null ? QuarrelRefusal.NotYourCourt : null;
        CourtCase courtCase = CaseOf(quarrel, playerClanId);
        bool asDuty = CourtDueOf(quarrel, playerClanId) is not null;

        return new[]
        {
            new ChoiceStakes(QuarrelChoice.ForFirst, 0, 0, null, refusal,
                _judgeCaseUseCase.Stakes(courtCase, true, playerClanId, office?.Id, asDuty)),
            new ChoiceStakes(QuarrelChoice.ForSecond, 0, 0, null, refusal,
                _judgeCaseUseCase.Stakes(courtCase, false, playerClanId, office?.Id, asDuty)),
            new ChoiceStakes(QuarrelChoice.LetTheLawRun, 0, 0, _settleByWeightUseCase.Scales(quarrel).FirstChance, null)
        };
    }

    public QuarrelOutcome Judge(Quarrel quarrel, bool forFirst, string playerClanId, float day)
    {
        Office? office = BenchOf(quarrel, playerClanId);
        string? heroId = _households.HeadOf(playerClanId);

        if (office is null || heroId is null)
        {
            return new QuarrelOutcome(null, Refusal: QuarrelRefusal.NotYourCourt);
        }

        Duty? court = CourtDueOf(quarrel, playerClanId);
        CourtCase courtCase = CaseOf(quarrel, playerClanId);
        CaseStakes stakes = court is null
            ? _judgeCaseUseCase.Execute(heroId, playerClanId, office, courtCase, forFirst, day, asDuty: false)
            : AsTheCourt(heroId, playerClanId, court, courtCase, forFirst, day);
        QuarrelEnd end = _quarrelEnding.Won(
            quarrel, QuarrelEndKind.Judged, forFirst, _settleByWeightUseCase.Scales(quarrel), playerClanId, day);

        return new QuarrelOutcome(end, CaseStakes: stakes, ServedAs: court?.Kind);
    }

    // The quarrel takes the place of the case drawn for the court, which is then done as at its seat.
    private CaseStakes AsTheCourt(string heroId, string playerClanId, Duty court, CourtCase courtCase, bool forFirst, float day)
    {
        _dutyRepository.Save(court with { Case = courtCase });
        DutyResult result = _doDutyUseCase.Execute(
            heroId, playerClanId, court.OfficeId, forFirst ? DutyChoice.ForFirst : DutyChoice.ForSecond, day);

        return result.Option!.Value.Stakes!.Value;
    }

    public QuarrelOutcome LetTheLawRun(Quarrel quarrel, string playerClanId, float day) =>
        _settleByWeightUseCase.Execute(quarrel, playerClanId, day);
}
