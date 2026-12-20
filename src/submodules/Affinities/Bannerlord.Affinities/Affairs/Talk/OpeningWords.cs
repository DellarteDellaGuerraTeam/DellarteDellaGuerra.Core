using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The answer to "Is there a place going for a man like me?": one sentence for each opening the
/// lord knows of, saying who to see, or "None that I know." He speaks of his own gift and his own
/// livery in the first person and tells how much favour it wants when the player has too little.
/// When the man to see is the lord himself (his own manor, an office of his gift) he says so.
/// </summary>
public sealed class OpeningWords
{
    private readonly Names _names;
    private readonly OfficePlaceWords _officePlaceWords;
    private readonly IOfficeRepository _officeRepository;
    private readonly IManorRepository _manorRepository;

    public OpeningWords(
        Names names, OfficePlaceWords officePlaceWords, IOfficeRepository officeRepository, IManorRepository manorRepository)
    {
        _names = names;
        _officePlaceWords = officePlaceWords;
        _officeRepository = officeRepository;
        _manorRepository = manorRepository;
    }

    public string Answer(IReadOnlyList<Opening> openings, string speakerClanId, int favourWithHim) =>
        openings.Count == 0
            ? "None that I know."
            : string.Join(" ", openings.Select(opening => Sentence(opening, speakerClanId, favourWithHim)));

    private string Sentence(Opening opening, string speakerClanId, int favourWithHim) =>
        opening.Kind switch
        {
            OpeningKind.OfficeInHisGift => Capitalised(Office(opening)) + " is mine to give, and it stands empty. "
                                           + Asking(opening.Amount, favourWithHim, "ask me for it."),
            OpeningKind.Livery => "I would take you into my livery. " + Asking(opening.Amount, favourWithHim, "ask me."),
            OpeningKind.Company => "I would take you into my company, for wages.",
            OpeningKind.BaroniesToPromise => opening.PatronId == speakerClanId
                ? "I am at feud with " + _names.Patron(opening.ThingId)
                  + ", and have baronies to promise to the knights of my livery who serve me in it."
                : _names.Patron(opening.PatronId) + " is at feud with " + _names.Patron(opening.ThingId)
                  + ", and has baronies to promise to the knights of that livery who serve in it.",
            OpeningKind.OfficeOfTheShire when opening.PatronId == speakerClanId =>
                Capitalised(Office(opening)) + " stands empty, and it is mine to give; speak to me of it.",
            OpeningKind.OfficeOfTheShire => Capitalised(Office(opening)) + " stands empty; see "
                                            + _names.Patron(opening.PatronId) + ", whose gift it is.",
            _ => Manor(opening, speakerClanId)
        };

    private string Asking(int favourAsked, int favourWithHim, string ask) =>
        favourWithHim >= favourAsked
            ? "You have favour enough with me: " + ask
            : "Earn " + favourAsked + " of my favour and " + ask;

    private string Office(Opening opening)
    {
        Office? office = opening.ThingId is null ? null : _officeRepository.Find(opening.ThingId);

        return office is null ? "an office" : _officePlaceWords.Of(office);
    }

    private string Manor(Opening opening, string speakerClanId)
    {
        Manor? manor = opening.ThingId is null ? null : _manorRepository.Find(opening.ThingId);
        string named = manor is null ? "A manor" : manor.Name + " at " + _names.Settlement(manor.VillageId);
        string price = named + " is to be had for " + opening.Amount + " denars";

        return opening.PatronId is null ? price + "." :
            opening.PatronId == speakerClanId ? price + "; it is mine to sell, so speak to me of it." :
            price + "; see " + _names.Patron(opening.PatronId) + ", who holds it.";
    }

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);
}
