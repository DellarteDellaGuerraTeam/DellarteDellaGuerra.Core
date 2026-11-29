using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>
/// The daily look over every manor. The demesne follows whoever lords over the village. Any other
/// manor whose holder stays at war with that lord for too long is forfeit to him.
/// </summary>
public sealed class ReviewManorsUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly ISeats _seats;
    private readonly EstateIncome _estateIncome;
    private readonly EstateRules _estateRules;

    public ReviewManorsUseCase(
        IManorRepository manorRepository,
        ISeats seats,
        EstateIncome estateIncome,
        EstateRules estateRules)
    {
        _manorRepository = manorRepository;
        _seats = seats;
        _estateIncome = estateIncome;
        _estateRules = estateRules;
    }

    /// <summary>Returns the manors that were forfeited today, as they stood before the forfeiture.</summary>
    public IReadOnlyList<Manor> Execute(float day)
    {
        var forfeited = new List<Manor>();

        foreach (Manor manor in _manorRepository.GetAll())
        {
            if (manor.IsChurchLand)
            {
                continue;
            }

            if (manor.IsDemesne)
            {
                FollowTheLord(manor);
                continue;
            }

            // A manor in livery or wardship is in the lord's hands already, so it cannot be forfeit to him.
            if (manor.Status == ManorStatus.Held && Forfeit(manor, day))
            {
                forfeited.Add(manor);
            }
        }

        return forfeited;
    }

    private void FollowTheLord(Manor manor)
    {
        string? lordClanId = _seats.LordClanOf(manor.VillageId);

        if (manor.HolderClanId != lordClanId)
        {
            _manorRepository.Save(manor with { HolderClanId = lordClanId });
        }
    }

    private bool Forfeit(Manor manor, float day)
    {
        if (!_estateIncome.IsAtOddsWithLord(manor))
        {
            if (manor.HostileSinceDay is not null)
            {
                _manorRepository.Save(manor with { HostileSinceDay = null });
            }

            return false;
        }

        if (manor.HostileSinceDay is null)
        {
            _manorRepository.Save(manor with { HostileSinceDay = day });
            return false;
        }

        if (day - manor.HostileSinceDay < _estateRules.ForfeitAfterHostileDays)
        {
            return false;
        }

        _manorRepository.Save(manor with
        {
            HolderClanId = _seats.LordClanOf(manor.VillageId),
            Status = ManorStatus.Held,
            GuardianClanId = null,
            HostileSinceDay = null
        });

        return true;
    }
}
