using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// The indentures a review ended: those of lords whose name sank too low, those of lords who are
/// no longer of their retainer's realm, those of retainers who now stand above their lord, those
/// in which the lord's house or the retainer's is no more, and those of houses now at war.
/// </summary>
public record AffinityReview(
    IReadOnlyList<Indenture> NameSunk,
    IReadOnlyList<Indenture> RealmParted,
    IReadOnlyList<Indenture> Outgrown,
    IReadOnlyList<Indenture> HouseGone,
    IReadOnlyList<Indenture> Hostile);

/// <summary>
/// Retainers judge their lords. An indenture ends when either house is no more, or when the two
/// houses are at war, be it a war of their realms or a private one, sworn to a realm or not. A
/// house sworn to a realm leaves a lord who is not of that realm, and a house that has come to
/// stand above its lord in degree leaves him, whatever his name and whatever he promised it; a house of no
/// realm is not asked about the realm, nor is one that only serves a realm for pay, as a soldier
/// in a lord's company does; and a house of its lord's own degree stays. A house whose lord
/// has lost his name for good lordship leaves his service too, unless his word of a barony
/// stands. Whatever the reason, it gives back the offices he gave it, and nobody is judged. One
/// house can be left out of the judgement of its lord's name, the player's: whether a lord's name
/// is good enough for him is the player's to say. The other reasons end his indenture as they
/// end any other.
/// </summary>
public sealed class ReviewAffinitiesUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly IRealms _realms;
    private readonly IHostilities _hostilities;
    private readonly IExtantHouses _extantHouses;
    private readonly DignityRoll _dignityRoll;
    private readonly GoodLordship _goodLordship;
    private readonly RetainingRules _retainingRules;
    private readonly OfficeRegister _officeRegister;
    private readonly PromiseBond _promiseBond;

    public ReviewAffinitiesUseCase(
        IIndentureRepository indentureRepository,
        IRealms realms,
        IHostilities hostilities,
        IExtantHouses extantHouses,
        DignityRoll dignityRoll,
        GoodLordship goodLordship,
        RetainingRules retainingRules,
        OfficeRegister officeRegister,
        PromiseBond promiseBond)
    {
        _indentureRepository = indentureRepository;
        _realms = realms;
        _hostilities = hostilities;
        _extantHouses = extantHouses;
        _dignityRoll = dignityRoll;
        _goodLordship = goodLordship;
        _retainingRules = retainingRules;
        _officeRegister = officeRegister;
        _promiseBond = promiseBond;
    }

    /// <summary>
    /// Returns the indentures that ended, by the reason they ended for. The house that judges its
    /// own lord's name is never among those that left for a name sunk.
    /// </summary>
    public AffinityReview Execute(string? ownJudgeClanId)
    {
        var nameSunk = new List<Indenture>();
        var realmParted = new List<Indenture>();
        var outgrown = new List<Indenture>();
        var houseGone = new List<Indenture>();
        var hostile = new List<Indenture>();

        foreach (Indenture indenture in _indentureRepository.GetAll())
        {
            if (IsWithAHouseThatIsGone(indenture))
            {
                End(indenture, houseGone);
            }
            else if (_hostilities.AreHostile(indenture.RetainerClanId, indenture.LordClanId))
            {
                End(indenture, hostile);
            }
            else if (IsOfAnotherRealm(indenture))
            {
                End(indenture, realmParted);
            }
            else if (StandsAboveHisLord(indenture))
            {
                End(indenture, outgrown);
            }
            else if (indenture.RetainerClanId != ownJudgeClanId && HasLostHisName(indenture))
            {
                End(indenture, nameSunk);
            }
        }

        return new AffinityReview(nameSunk, realmParted, outgrown, houseGone, hostile);
    }

    private bool IsWithAHouseThatIsGone(Indenture indenture) =>
        !_extantHouses.Stands(indenture.RetainerClanId) || !_extantHouses.Stands(indenture.LordClanId);

    private bool IsOfAnotherRealm(Indenture indenture)
    {
        string? retainerRealmId = _realms.SwornRealmOf(indenture.RetainerClanId);

        return retainerRealmId is not null && _realms.RealmOf(indenture.LordClanId) != retainerRealmId;
    }

    private bool StandsAboveHisLord(Indenture indenture) =>
        _dignityRoll.Of(indenture.RetainerClanId) > _dignityRoll.Of(indenture.LordClanId);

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
