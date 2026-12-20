using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>
/// The rents that change hands. A manor held by anyone other than the lord of its village takes
/// its rent out of that lord's income, so manors move wealth around without creating any. A manor
/// the lord holds himself, church land, and a manor in livery or wardship move nothing. Neither
/// does a manor in a village with no lord: there is nobody to pay its rent. The rent goes to
/// whoever draws it today, which is the holder unless another house keeps it for a season.
/// </summary>
public sealed class EstateAccounts : IAccountSource
{
    private readonly IManorRepository _manorRepository;
    private readonly ISeats _seats;
    private readonly EstateIncome _estateIncome;
    private readonly DailyRate _dailyRate;

    public EstateAccounts(
        IManorRepository manorRepository,
        ISeats seats,
        EstateIncome estateIncome,
        DailyRate dailyRate)
    {
        _manorRepository = manorRepository;
        _seats = seats;
        _estateIncome = estateIncome;
        _dailyRate = dailyRate;
    }

    public IReadOnlyList<AccountLine> Draw()
    {
        var lines = new List<AccountLine>();

        foreach (Manor manor in _manorRepository.GetAll())
        {
            if (manor.IsDemesne || manor.Status != ManorStatus.Held || manor.HolderClanId is null)
            {
                continue;
            }

            string? lordClanId = _seats.LordClanOf(manor.VillageId);

            if (lordClanId is null || lordClanId == manor.HolderClanId)
            {
                continue;
            }

            string? collectorId = _estateIncome.CollectorOf(manor);

            if (collectorId is null)
            {
                continue;
            }

            int rent = _dailyRate.Of(manor.AnnualRent);
            lines.Add(new AccountLine(collectorId, AccountKind.ManorRents, rent));
            lines.Add(new AccountLine(lordClanId, AccountKind.ManorRentsPaid, -rent));
        }

        return lines;
    }
}
