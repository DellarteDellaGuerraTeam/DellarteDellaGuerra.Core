using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// A quarrel between two other houses brought before the player as sheriff or justice of its
/// shire. It is a case at his court like any other: made by the court's own case maker from the two
/// houses, the thing and the place, and judged by the court's own judgement, which pays and costs
/// what any judgement does (a just one earns his patron's favour, a sold one a douceur and talk,
/// the man of his own lord counts). The winner of the judgement wins the quarrel. He may also give
/// no judgement and let the lords' weight settle it.
/// </summary>
public sealed class CourtQuarrelUseCase
{
    private readonly IOfficeRepository _officeRepository;
    private readonly IHouseholds _households;
    private readonly CourtCases _courtCases;
    private readonly JudgeCaseUseCase _judgeCaseUseCase;
    private readonly SettleByWeightUseCase _settleByWeightUseCase;
    private readonly QuarrelEnding _quarrelEnding;

    public CourtQuarrelUseCase(
        IOfficeRepository officeRepository,
        IHouseholds households,
        CourtCases courtCases,
        JudgeCaseUseCase judgeCaseUseCase,
        SettleByWeightUseCase settleByWeightUseCase,
        QuarrelEnding quarrelEnding)
    {
        _officeRepository = officeRepository;
        _households = households;
        _courtCases = courtCases;
        _judgeCaseUseCase = judgeCaseUseCase;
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

    public IReadOnlyList<ChoiceStakes> Stakes(Quarrel quarrel, string playerClanId)
    {
        QuarrelRefusal? refusal = BenchOf(quarrel, playerClanId) is null ? QuarrelRefusal.NotYourCourt : null;
        CourtCase courtCase = CaseOf(quarrel, playerClanId);

        return new[]
        {
            new ChoiceStakes(QuarrelChoice.ForFirst, 0, 0, null, refusal, _judgeCaseUseCase.Stakes(courtCase, true)),
            new ChoiceStakes(QuarrelChoice.ForSecond, 0, 0, null, refusal, _judgeCaseUseCase.Stakes(courtCase, false)),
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

        CaseStakes stakes = _judgeCaseUseCase.Execute(heroId, playerClanId, office, CaseOf(quarrel, playerClanId), forFirst, day);
        QuarrelEnd end = _quarrelEnding.Won(quarrel, QuarrelEndKind.Judged, forFirst, playerClanId, day);

        return new QuarrelOutcome(end, CaseStakes: stakes);
    }

    public QuarrelOutcome LetTheLawRun(Quarrel quarrel, string playerClanId, float day) =>
        _settleByWeightUseCase.Execute(quarrel, playerClanId, day);
}
