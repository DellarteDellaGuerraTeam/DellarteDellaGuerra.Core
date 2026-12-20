using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The thing a quarrel is over, as a sentence names it: "the mill at Stoneleigh", "the bounds of
/// their lands at Stoneleigh", "Hall manor at Stoneleigh" for a manor, "the bailiff's place at
/// Stoneleigh" for an office. Both the quarrel's own words and the talk of the shire use it.
/// </summary>
public sealed class QuarrelThingWords
{
    private readonly Names _names;
    private readonly OfficePlaceWords _officePlaceWords;
    private readonly IManorRepository _manorRepository;
    private readonly IOfficeRepository _officeRepository;

    public QuarrelThingWords(
        Names names, OfficePlaceWords officePlaceWords, IManorRepository manorRepository, IOfficeRepository officeRepository)
    {
        _names = names;
        _officePlaceWords = officePlaceWords;
        _manorRepository = manorRepository;
        _officeRepository = officeRepository;
    }

    /// <summary>What the holding yields its holder: an office's "fee", else a manor's "rents".</summary>
    public string IncomeOf(string? thingId) =>
        thingId is not null && _manorRepository.Find(thingId) is null && _officeRepository.Find(thingId) is not null ? "fee" : "rents";

    public string Of(string? thingId, string? placeId)
    {
        string place = placeId is null ? "" : " at " + _names.Settlement(placeId);
        Manor? manor = thingId is null ? null : _manorRepository.Find(thingId);
        Office? office = manor is not null || thingId is null ? null : _officeRepository.Find(thingId);

        if (manor is not null)
        {
            return manor.Name + " at " + _names.Settlement(manor.VillageId);
        }

        if (office is not null)
        {
            return _officePlaceWords.Of(office);
        }

        return thingId switch
        {
            "mill" => "the mill" + place,
            "wood" => "the wood" + place,
            "boundary" => "the bounds of their lands" + place,
            "wardship" => "a wardship" + place,
            "fishery" => "the fishery" + place,
            _ => "a matter of right" + place
        };
    }
}
