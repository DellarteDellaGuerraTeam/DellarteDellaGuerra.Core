using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// Sets up the offices of every shire: a bailiff for each village, a steward for each town, a
/// constable for each castle, a sheriff and a justice for the shire, and a warden in a march. An
/// office that already exists keeps its holder, so the survey can run on every load. When its seat
/// is now drawn in another shire, as when a liberty is carved out, the office moves with the seat.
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
                Office? known = _officeRepository.Find(office.Id);

                if (known is null)
                {
                    _officeRepository.Save(office);
                    created++;
                }
                else if (known.ShireId != office.ShireId)
                {
                    _officeRepository.Save(known with { ShireId = office.ShireId });
                }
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
