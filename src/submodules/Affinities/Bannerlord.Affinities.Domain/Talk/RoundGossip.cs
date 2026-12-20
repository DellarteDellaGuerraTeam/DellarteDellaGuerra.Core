using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// Turns what the daily and weekly rounds did into the talk of the shire: houses that took a
/// lord's livery, changed it or left it, heads of houses dubbed, lords whose name sank so low that
/// their men left them, offices given and fallen vacant, manors bought, and words of a barony kept
/// or broken. A house that is no more and an office the map no longer has are not talked of.
/// </summary>
public sealed class RoundGossip
{
    private readonly IRumourMill _rumourMill;
    private readonly OfficePatrons _officePatrons;

    public RoundGossip(IRumourMill rumourMill, OfficePatrons officePatrons)
    {
        _rumourMill = rumourMill;
        _officePatrons = officePatrons;
    }

    public void OfReview(AffinityReview review, float day)
    {
        foreach (Indenture indenture in review.NameSunk.Concat(review.RealmParted).Concat(review.Outgrown).Concat(review.Hostile))
        {
            _rumourMill.Spread(RumourKind.LiveryLeft, day, indenture.RetainerClanId, indenture.LordClanId);
        }

        foreach (string lordClanId in review.NameSunk.Select(indenture => indenture.LordClanId).Distinct())
        {
            _rumourMill.Spread(RumourKind.NameSunk, day, lordClanId);
        }
    }

    /// <summary>A house that left one lord for another in the round is talked of once, as a change of livery.</summary>
    public void OfRetaining(RetainingRound round, float day)
    {
        foreach (Indenture sealedIndenture in round.Sealed)
        {
            Indenture? left = round.Left.FirstOrDefault(each => each.RetainerClanId == sealedIndenture.RetainerClanId);

            if (left is null)
            {
                _rumourMill.Spread(RumourKind.LiveryTaken, day, sealedIndenture.RetainerClanId, sealedIndenture.LordClanId);
            }
            else
            {
                _rumourMill.Spread(
                    RumourKind.LiveryChanged, day, sealedIndenture.RetainerClanId, sealedIndenture.LordClanId,
                    thingId: left.LordClanId);
            }
        }
    }

    public void OfDubbings(IReadOnlyList<Indenture> dubbed, float day)
    {
        foreach (Indenture indenture in dubbed)
        {
            _rumourMill.Spread(RumourKind.Dubbed, day, indenture.RetainerClanId, indenture.LordClanId);
        }
    }

    /// <summary>A vacant office is told with whose gift it is today; one in nobody's gift, or gone from the map, is not.</summary>
    public void OfVacancies(IReadOnlyList<Vacancy> vacancies, float day)
    {
        foreach (Vacancy vacancy in vacancies)
        {
            string? patronId = _officePatrons.PatronOf(vacancy.Office);

            if (vacancy.Reason == VacancyReason.Withdrawn || patronId is null)
            {
                continue;
            }

            _rumourMill.Spread(
                RumourKind.OfficeVacant, day, patronId, placeId: vacancy.Office.SeatId, thingId: vacancy.Office.Id);
        }
    }

    public void OfOfficesGiven(IReadOnlyList<Office> filled, float day)
    {
        foreach (Office office in filled.Where(each => each.HolderClanId is not null))
        {
            _rumourMill.Spread(
                RumourKind.OfficeGiven, day, office.HolderClanId!, office.GrantedByPatronId, office.SeatId, office.Id);
        }
    }

    public void OfManorsBought(IReadOnlyList<Manor> bought, float day)
    {
        foreach (Manor manor in bought.Where(each => each.HolderClanId is not null))
        {
            _rumourMill.Spread(RumourKind.ManorBought, day, manor.HolderClanId!, placeId: manor.VillageId, thingId: manor.Id);
        }
    }

    /// <summary>A word kept or broken is talked of; a void one, which nobody could help, is not.</summary>
    public void OfPromisesSettled(IReadOnlyList<Promise> settled, float day)
    {
        foreach (Promise promise in settled.Where(each => each.Status != PromiseStatus.Void && each.Status != PromiseStatus.Open))
        {
            RumourKind kind = promise.Status == PromiseStatus.Kept ? RumourKind.PromiseKept : RumourKind.PromiseBroken;
            _rumourMill.Spread(kind, day, promise.ClanId, promise.PatronClanId, thingId: promise.TitleId);
        }
    }
}
