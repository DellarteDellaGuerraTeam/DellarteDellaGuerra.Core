using System.Collections.Generic;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The Standing page's lines on the player's manor rents and the distraint of knighthood they may
/// bring. A man liable to knighthood may take it, or pay the fine at once rather than wait for the
/// king's officers; a man who has paid the fine is told until when it keeps them away.
/// </summary>
public sealed class DistraintRows
{
    private readonly DistraintUseCase _distraintUseCase;
    private readonly IStandingRepository _standingRepository;
    private readonly DistraintSummons _distraintSummons;
    private readonly LadderAffairs _ladderAffairs;
    private readonly StandingRules _standingRules;
    private readonly ICalendar _calendar;

    public DistraintRows(
        DistraintUseCase distraintUseCase,
        IStandingRepository standingRepository,
        DistraintSummons distraintSummons,
        LadderAffairs ladderAffairs,
        StandingRules standingRules,
        ICalendar calendar)
    {
        _distraintUseCase = distraintUseCase;
        _standingRepository = standingRepository;
        _distraintSummons = distraintSummons;
        _ladderAffairs = ladderAffairs;
        _standingRules = standingRules;
        _calendar = calendar;
    }

    /// <summary>The rows for the hero's house, its rents already worded as the page shows them.</summary>
    public IReadOnlyList<LedgerRow> Rows(string heroId, string clanId, Dignity rank, string income, float today)
    {
        if (_distraintUseCase.IsDue(heroId, clanId, today))
        {
            return Liable(income, today);
        }

        string detail = rank >= Dignity.Knight
            ? "What all your manors are worth in a year, which counts toward distraint. Rent from manors in other lords' villages comes to you in the daily accounts; your demesne pays no rent, its yield comes with the village's taxes."
            : "An esquire worth " + _standingRules.DistraintAnnualIncome + " a year is distrained to knighthood."
              + FineNote(heroId, today);

        return new[] { new LedgerRow("Manor rents", detail, income) };
    }

    private IReadOnlyList<LedgerRow> Liable(string income, float today) =>
        new[]
        {
            new LedgerRow(
                "Manor rents",
                "Your manors make you liable to knighthood. Fees: " + _standingRules.KnightingFee + " denars. "
                + _distraintSummons.WhenTheyReturn(today),
                income,
                "Take knighthood",
                _ladderAffairs.TakeKnighthood),
            new LedgerRow(
                "Distraint fine",
                "Or pay the fine now, and the king's officers leave you in peace for a year.",
                _standingRules.DistraintFine + " denars",
                "Pay the fine (" + _standingRules.DistraintFine + ")",
                _ladderAffairs.PayDistraintFine)
        };

    /// <summary>Until when a fine paid keeps the officers away, or nothing when no fine stands.</summary>
    private string FineNote(string heroId, float today)
    {
        float? finedUntilDay = _standingRepository.Find(heroId)?.DistraintFinedUntilDay;

        return finedUntilDay is not null && today < finedUntilDay
            ? " Your fine keeps the king's officers away until " + _calendar.Date(finedUntilDay.Value) + "."
            : "";
    }
}
