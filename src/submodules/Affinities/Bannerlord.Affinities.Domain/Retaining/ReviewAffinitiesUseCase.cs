using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// The indentures a review ended: those of lords whose name sank too low, and those of lords who
/// are no longer of their retainer's realm.
/// </summary>
public record AffinityReview(IReadOnlyList<Indenture> NameSunk, IReadOnlyList<Indenture> RealmParted);

/// <summary>
/// Retainers judge their lords. A house of a realm leaves a lord who is not of that realm, whatever
/// his name and whatever he promised it; a house of no realm is left alone. A house whose lord has
/// lost his name for good lordship leaves his service too, unless his word of a barony stands.
/// Either way it gives back the offices he gave it, and nobody is judged. One house can be left
/// out, so that the player's own indenture is the player's to end.
/// </summary>
public sealed class ReviewAffinitiesUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly IRealms _realms;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;
    private readonly OfficeRegister _officeRegister;
    private readonly PromiseBond _promiseBond;

    public ReviewAffinitiesUseCase(
        IIndentureRepository indentureRepository,
        IRealms realms,
        GoodLordship goodLordship,
        RetainingRules retainingRules,
        OfficeRegister officeRegister,
        PromiseBond promiseBond)
    {
        _indentureRepository = indentureRepository;
        _realms = realms;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
        _officeRegister = officeRegister;
        _promiseBond = promiseBond;
    }

    /// <summary>Returns the indentures that ended, by the reason they ended for.</summary>
    public AffinityReview Execute(string? exemptRetainerClanId)
    {
        var nameSunk = new List<Indenture>();
        var realmParted = new List<Indenture>();

        foreach (Indenture indenture in _indentureRepository.GetAll())
        {
            if (indenture.RetainerClanId == exemptRetainerClanId)
            {
                continue;
            }

            if (IsOfAnotherRealm(indenture))
            {
                End(indenture, realmParted);
            }
            else if (HasLostHisName(indenture))
            {
                End(indenture, nameSunk);
            }
        }

        return new AffinityReview(nameSunk, realmParted);
    }

    private bool IsOfAnotherRealm(Indenture indenture)
    {
        string? retainerRealmId = _realms.RealmOf(indenture.RetainerClanId);

        return retainerRealmId is not null && _realms.RealmOf(indenture.LordClanId) != retainerRealmId;
    }

    private bool HasLostHisName(Indenture indenture) =>
        _goodLordship.ScoreOf(indenture.LordClanId) < _retainingRules.LeaveBelowGoodLordship
        && !_promiseBond.Holds(indenture.RetainerClanId);

    private void End(Indenture indenture, List<Indenture> ended)
    {
        _indentureRepository.Remove(indenture.RetainerClanId);
        _officeRegister.VacateGiftsOf(indenture.RetainerClanId, indenture.LordClanId);
        ended.Add(indenture);
    }
}
