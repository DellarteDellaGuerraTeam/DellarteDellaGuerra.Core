using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>Why a manor held outright brings its holder no rent.</summary>
public enum RentBar
{
    Ravaged,
    AtWarWithLord,
    NoLord
}

/// <summary>
/// Who draws a manor's rents, and whether they come in at all. A manor in livery or wardship pays
/// its guardian; a ravaged village pays nobody, and neither does a manor whose holder is at war
/// with the lord of the village.
/// </summary>
public sealed class EstateIncome : IEstateIncome
{
    private readonly IManorRepository _manorRepository;
    private readonly IVillageState _villageState;
    private readonly ISeats _seats;
    private readonly IHostilities _hostilities;

    public EstateIncome(
        IManorRepository manorRepository,
        IVillageState villageState,
        ISeats seats,
        IHostilities hostilities)
    {
        _manorRepository = manorRepository;
        _villageState = villageState;
        _seats = seats;
        _hostilities = hostilities;
    }

    /// <summary>The yearly rent of the manors the house holds outright, suspended or not.</summary>
    public int AnnualIncomeOf(string clanId) =>
        _manorRepository.HeldBy(clanId)
            .Where(manor => manor.Status == ManorStatus.Held)
            .Sum(manor => manor.AnnualRent);

    /// <summary>The house the rents go to today, or null when nobody collects them.</summary>
    public string? CollectorOf(Manor manor)
    {
        if (manor.IsChurchLand || _villageState.IsRavaged(manor.VillageId))
        {
            return null;
        }

        if (manor.Status != ManorStatus.Held)
        {
            return manor.GuardianClanId;
        }

        return IsAtOddsWithLord(manor) ? null : manor.HolderClanId;
    }

    /// <summary>
    /// Why a manor held outright brings its holder no rent today, or null when it does. A manor in
    /// the holder's own village is no charge on anyone, so nothing bars it.
    /// </summary>
    public RentBar? WhyNoRent(Manor manor)
    {
        if (_villageState.IsRavaged(manor.VillageId))
        {
            return RentBar.Ravaged;
        }

        if (IsAtOddsWithLord(manor))
        {
            return RentBar.AtWarWithLord;
        }

        return _seats.LordClanOf(manor.VillageId) is null ? RentBar.NoLord : null;
    }

    /// <summary>Whether the holder of a manor is at war with the lord of its village.</summary>
    public bool IsAtOddsWithLord(Manor manor)
    {
        string? lordClanId = _seats.LordClanOf(manor.VillageId);

        return manor.HolderClanId is not null
               && lordClanId is not null
               && manor.HolderClanId != lordClanId
               && _hostilities.AreHostile(manor.HolderClanId, lordClanId);
    }
}
