using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Seen;

/// <summary>Reads what the world can see of a house out of the registries, ids turned into names.</summary>
public sealed class HouseFactsReader
{
    private readonly Affinity _affinity;
    private readonly DignityRoll _dignityRoll;
    private readonly GoodLordship _goodLordship;
    private readonly ReputeBands _reputeBands;
    private readonly IOfficeRepository _officeRepository;
    private readonly OfficeCatalogue _officeCatalogue;
    private readonly ISovereigns _sovereigns;
    private readonly Names _names;

    public HouseFactsReader(
        Affinity affinity,
        DignityRoll dignityRoll,
        GoodLordship goodLordship,
        ReputeBands reputeBands,
        IOfficeRepository officeRepository,
        OfficeCatalogue officeCatalogue,
        ISovereigns sovereigns,
        Names names)
    {
        _affinity = affinity;
        _dignityRoll = dignityRoll;
        _goodLordship = goodLordship;
        _reputeBands = reputeBands;
        _officeRepository = officeRepository;
        _officeCatalogue = officeCatalogue;
        _sovereigns = sovereigns;
        _names = names;
    }

    public HouseFacts Read(string clanId, string? playerClanId)
    {
        string? lordClanId = _affinity.LordOf(clanId);

        // The greatest office first, as the fee measures it; a tie goes by name so the order never flickers.
        List<string> offices = _officeRepository.HeldBy(clanId)
            .Select(office => (Fee: _officeCatalogue.TermsOf(office.Kind).AnnualFee, Name: _names.Office(office)))
            .OrderByDescending(office => office.Fee)
            .ThenBy(office => office.Name, System.StringComparer.Ordinal)
            .Select(office => office.Name)
            .ToList();

        return new HouseFacts(
            _names.Patron(clanId),
            _dignityRoll.Of(clanId),
            _sovereigns.RulesARealm(clanId),
            lordClanId is null ? null : _names.Patron(lordClanId),
            _affinity.RetainersOf(clanId).Select(_names.Patron).ToList(),
            offices,
            _reputeBands.Of(_goodLordship.ScoreOf(clanId)),
            CircleOf(clanId, lordClanId, playerClanId));
    }

    private Circle CircleOf(string clanId, string? lordClanId, string? playerClanId)
    {
        if (playerClanId is null)
        {
            return Circle.None;
        }

        if (clanId == playerClanId)
        {
            return Circle.Yourself;
        }

        string? playersLordClanId = _affinity.LordOf(playerClanId);

        return playersLordClanId == clanId ? Circle.YourLord :
            lordClanId == playerClanId ? Circle.YourRetainer :
            playersLordClanId is not null && lordClanId == playersLordClanId ? Circle.OfYourAffinity :
            Circle.None;
    }
}
