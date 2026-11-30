using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// What a lord owes his retainers over a stretch of the year, and whether he can show it. The
/// gold counted is that of the head of his house. A yearly fee is spread evenly over the days of
/// the year.
/// </summary>
public sealed class FeesDue
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly IHouseholds _households;
    private readonly IPurse _purse;

    public FeesDue(IIndentureRepository indentureRepository, IHouseholds households, IPurse purse)
    {
        _indentureRepository = indentureRepository;
        _households = households;
        _purse = purse;
    }

    /// <summary>One season of a yearly fee.</summary>
    public int ForASeason(int annualFee) => annualFee * FeudalYear.DaysInSeason / FeudalYear.Days;

    /// <summary>One week of all the fees the lord owes the houses he retains.</summary>
    public int ForAWeek(string lordClanId) =>
        _indentureRepository.GetByLord(lordClanId).Sum(indenture => indenture.AnnualFee)
        * FeudalYear.DaysInWeek / FeudalYear.Days;

    /// <summary>Whether the head of the lord's house holds at least the sum. A house with no head holds nothing.</summary>
    public bool CanShow(string lordClanId, int sum)
    {
        string? headId = _households.HeadOf(lordClanId);

        return headId is not null && _purse.GoldOf(headId) >= sum;
    }
}
