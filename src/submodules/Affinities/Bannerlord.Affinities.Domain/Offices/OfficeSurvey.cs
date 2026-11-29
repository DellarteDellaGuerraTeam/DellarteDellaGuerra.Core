using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// Sets up the offices of every shire: a bailiff for each village, a steward for each town, a
/// constable for each castle, a sheriff and a justice for the shire, and a warden in a march. An
/// office that already exists is left alone, so the survey can run on every load.
/// </summary>
public sealed class OfficeSurvey
{
    private readonly IOfficeRepository _officeRepository;

    public OfficeSurvey(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }

    /// <summary>Returns how many offices were created.</summary>
    public int Execute(IReadOnlyList<Shire> shires)
    {
        int created = 0;

        foreach (Shire shire in shires)
        {
            foreach (Office office in OfficesOf(shire))
            {
                if (_officeRepository.Find(office.Id) is not null)
                {
                    continue;
                }

                _officeRepository.Save(office);
                created++;
            }
        }

        return created;
    }

    private static IEnumerable<Office> OfficesOf(Shire shire)
    {
        foreach (ShireSeat seat in shire.Seats)
        {
            OfficeKind kind =
                seat.Kind == SeatKind.Town ? OfficeKind.Steward :
                seat.Kind == SeatKind.Castle ? OfficeKind.Constable :
                OfficeKind.Bailiff;

            yield return new Office(seat.SettlementId + ":" + kind, kind, seat.SettlementId, shire.Id);
        }

        yield return new Office(shire.Id + ":" + OfficeKind.Sheriff, OfficeKind.Sheriff, shire.Id, shire.Id);
        yield return new Office(
            shire.Id + ":" + OfficeKind.JusticeOfThePeace, OfficeKind.JusticeOfThePeace, shire.Id, shire.Id);

        if (shire.IsMarch)
        {
            yield return new Office(
                shire.Id + ":" + OfficeKind.WardenOfTheMarches, OfficeKind.WardenOfTheMarches, shire.Id, shire.Id);
        }
    }
}
