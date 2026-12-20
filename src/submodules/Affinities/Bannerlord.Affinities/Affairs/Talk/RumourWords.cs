using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// A rumour as one spoken sentence: "They say Beaumont has taken Willoughby's fee.", "The
/// bailiff's place at Kenilworth stands empty; it is Clarence's to give." A new kind of rumour
/// gets its words here, one line in <see cref="Sentence"/>.
/// </summary>
public sealed class RumourWords
{
    private readonly Names _names;
    private readonly OfficePlaceWords _officePlaceWords;
    private readonly IOfficeRepository _officeRepository;
    private readonly IManorRepository _manorRepository;
    private readonly IBaronies _baronies;
    private readonly QuarrelThingWords _quarrelThingWords;

    public RumourWords(
        Names names,
        OfficePlaceWords officePlaceWords,
        IOfficeRepository officeRepository,
        IManorRepository manorRepository,
        IBaronies baronies,
        QuarrelThingWords quarrelThingWords)
    {
        _names = names;
        _officePlaceWords = officePlaceWords;
        _officeRepository = officeRepository;
        _manorRepository = manorRepository;
        _baronies = baronies;
        _quarrelThingWords = quarrelThingWords;
    }

    public string Sentence(Rumour rumour)
    {
        string house = _names.Patron(rumour.HouseId);
        string other = _names.Patron(rumour.OtherHouseId);

        return rumour.Kind switch
        {
            RumourKind.LiveryTaken => "They say " + house + " has taken " + other + "'s fee.",
            RumourKind.LiveryChanged => "They say " + house + " has left " + _names.Patron(rumour.ThingId) + "'s livery for " + other + "'s.",
            RumourKind.LiveryLeft => "They say " + house + " has given back " + other + "'s livery.",
            RumourKind.CastOff => "They say " + other + " has cast off " + house + ".",
            RumourKind.Dubbed => rumour.OtherHouseId is null
                ? "They say the head of " + house + " has been dubbed knight."
                : "They say the head of " + house + " was dubbed knight at " + other + "'s hand.",
            RumourKind.OfficeGiven => "They say " + house + " has " + Office(rumour) + ", by " + other + "'s gift.",
            RumourKind.OfficeTakenBack => "They say " + other + " has taken " + Office(rumour) + " back from " + house + ".",
            RumourKind.OfficeVacant => Capitalised(Office(rumour)) + " stands empty; it is " + house + "'s to give.",
            RumourKind.ManorBought => "They say " + house + " has bought " + Manor(rumour) + ".",
            RumourKind.BaronyPromised => "They say " + other + " has promised " + house + " " + Barony(rumour) + " when the feud is won.",
            RumourKind.PromiseKept => "They say " + other + " has kept the word given: " + house + " holds " + Barony(rumour) + " now.",
            RumourKind.PromiseBroken => "They say " + other + " has broken faith with " + house + " over " + Barony(rumour) + ".",
            RumourKind.NameSunk => "They say " + house + " is an ill lord to those who wear the badge, and they are leaving.",
            RumourKind.TurnedOutForNeglect => "They say " + other + " has turned " + house + " out of " + Office(rumour) + " for neglect.",
            RumourKind.JudgementSold => "They say " + OfficerOf(rumour) + " packed the jury for " + other + ".",
            RumourKind.MusterCalled => rumour.OtherHouseId is null
                ? "They say " + house + " has called out the affinity."
                : "They say " + house + " has called out the affinity against " + other + ".",
            RumourKind.QuarrelBegun => "They say " + house + " and " + other + " are at law over " + Thing(rumour) + ".",
            RumourKind.QuarrelSettled => "They say " + house + " has had the better of " + other + " over " + Thing(rumour) + ".",
            RumourKind.QuarrelLoveDay => "They say " + house + " and " + other + " were made friends at a love-day over " + Thing(rumour) + ".",
            _ => "They say something of " + house + "."
        };
    }

    private string Office(Rumour rumour)
    {
        Office? office = rumour.ThingId is null ? null : _officeRepository.Find(rumour.ThingId);

        return office is null ? "an office" : _officePlaceWords.Of(office);
    }

    /// <summary>"the Sheriff of Warwickshire": the officer of the office the rumour names.</summary>
    private string OfficerOf(Rumour rumour)
    {
        Office? office = rumour.ThingId is null ? null : _officeRepository.Find(rumour.ThingId);

        return office is null ? "an officer" : "the " + _names.Office(office);
    }

    private string Manor(Rumour rumour)
    {
        Manor? manor = rumour.ThingId is null ? null : _manorRepository.Find(rumour.ThingId);

        return manor is null ? "a manor" : manor.Name + " at " + _names.Settlement(manor.VillageId);
    }

    private string Thing(Rumour rumour) => _quarrelThingWords.Of(rumour.ThingId, rumour.PlaceId);

    private string Barony(Rumour rumour) =>
        (rumour.ThingId is null ? null : _baronies.NameOf(rumour.ThingId)) ?? "a barony";

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);
}
