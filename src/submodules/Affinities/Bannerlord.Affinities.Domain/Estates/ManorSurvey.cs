using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Domain.Estates;

/// <summary>
/// Lays out the manors of each village: a demesne manor for the lord, and one or two lesser manors
/// in the larger villages. A village already surveyed is left alone, so the survey can run on
/// every load and only picks up villages that are new.
/// </summary>
public sealed class ManorSurvey
{
    private readonly IManorRepository _manorRepository;
    private readonly ISeats _seats;
    private readonly EstateRules _estateRules;

    public ManorSurvey(IManorRepository manorRepository, ISeats seats, EstateRules estateRules)
    {
        _manorRepository = manorRepository;
        _seats = seats;
        _estateRules = estateRules;
    }

    /// <summary>Returns how many manors were created.</summary>
    public int Execute(IReadOnlyList<VillageFacts> villages)
    {
        int created = 0;

        foreach (VillageFacts village in villages)
        {
            if (_manorRepository.InVillage(village.VillageId).Count > 0)
            {
                continue;
            }

            foreach (Manor manor in LayOut(village))
            {
                _manorRepository.Save(manor);
                created++;
            }
        }

        return created;
    }

    private IEnumerable<Manor> LayOut(VillageFacts village)
    {
        string? lordClanId = village.IsChurchLand ? null : _seats.LordClanOf(village.VillageId);
        int demesneRent = Math.Max(1, village.Hearths) * _estateRules.AnnualRentPerHearth;
        int lesserRent = (int)(demesneRent * _estateRules.LesserManorRentShare);

        yield return new Manor(
            village.VillageId + ":demesne", village.Name + " Manor", village.VillageId,
            lordClanId, demesneRent, IsDemesne: true, IsChurchLand: village.IsChurchLand);

        if (village.Hearths >= _estateRules.SecondManorHearths)
        {
            yield return new Manor(
                village.VillageId + ":grange", village.Name + " Grange", village.VillageId,
                lordClanId, lesserRent, IsDemesne: false, IsChurchLand: village.IsChurchLand);
        }

        if (village.Hearths >= _estateRules.ThirdManorHearths)
        {
            yield return new Manor(
                village.VillageId + ":hall", village.Name + " Hall", village.VillageId,
                lordClanId, lesserRent, IsDemesne: false, IsChurchLand: village.IsChurchLand);
        }
    }
}
