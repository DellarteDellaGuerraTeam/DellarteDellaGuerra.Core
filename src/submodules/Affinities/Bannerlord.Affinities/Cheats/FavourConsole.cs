using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Sets from the console what a house or a see thinks of a man: the player's favour with a
/// patron, a lord's name for good lordship, a deed done for a patron, a battle won at a lord's
/// side. Each refuses an id that names nothing, so that nothing is written where nobody will
/// read it.
/// </summary>
public sealed class FavourConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IFavourLedger _favourLedger;
    private readonly FavourBook _favourBook;
    private readonly IGoodLordshipLedger _goodLordshipLedger;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly PatronOffers _patronOffers;
    private readonly KnownIds _knownIds;

    public FavourConsole(
        CampaignLookup campaignLookup,
        IFavourLedger favourLedger,
        FavourBook favourBook,
        IGoodLordshipLedger goodLordshipLedger,
        RecordDeedUseCase recordDeedUseCase,
        PatronOffers patronOffers,
        KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _favourLedger = favourLedger;
        _favourBook = favourBook;
        _goodLordshipLedger = goodLordshipLedger;
        _recordDeedUseCase = recordDeedUseCase;
        _patronOffers = patronOffers;
        _knownIds = knownIds;
    }

    public string SetFavour(List<string> args)
    {
        if (args.Count < 2 || !int.TryParse(args[1], out int favour))
        {
            return "Usage: affinities.set_favour <clanId|seeId> <0-100>";
        }

        if (!_knownIds.IsHouseOrSee(args[0]))
        {
            return _knownIds.NoHouseOrSee(args[0]);
        }

        _favourBook.Move(
            _campaignLookup.PlayerHeroId!, args[0], Math.Max(0, Math.Min(100, favour)), FavourCause.Console,
            _campaignLookup.Today);

        return "Favour with " + args[0] + " is now " + _favourLedger.FavourWith(_campaignLookup.PlayerHeroId!, args[0]) + ".";
    }

    public string SetGoodLordship(List<string> args)
    {
        if (args.Count < 2 || !int.TryParse(args[1], out int score))
        {
            return "Usage: affinities.set_good_lordship <clanId> <0-100>";
        }

        if (!_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]);
        }

        _goodLordshipLedger.Set(args[0], Math.Max(0, Math.Min(100, score)));

        return "Good lordship of " + args[0] + " is now " + _goodLordshipLedger.Find(args[0]) + ".";
    }

    public string Deed(List<string> args)
    {
        if (args.Count < 2 || !Enum.TryParse(args[0], true, out DeedKind kind))
        {
            return "Usage: affinities.deed <" + string.Join("|", Enum.GetNames(typeof(DeedKind))) + "> <clanId|seeId>";
        }

        if (!_knownIds.IsHouseOrSee(args[1]))
        {
            return _knownIds.NoHouseOrSee(args[1]);
        }

        int favour = _recordDeedUseCase.Execute(_campaignLookup.PlayerHeroId!, args[1], kind, _campaignLookup.Today);

        return kind + " recorded. Favour with " + args[1] + " is now " + favour + ".";
    }

    /// <summary>Plays out a battle won at a lord's side: the deed, and the offer he may make after it.</summary>
    public string Victory(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.victory <lordClanId>";
        }

        if (!_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]);
        }

        int favour = _recordDeedUseCase.Execute(
            _campaignLookup.PlayerHeroId!, args[0], DeedKind.BattleWon, _campaignLookup.Today);
        bool offered = _patronOffers.AfterVictoryWith(args[0]);

        return "Battle won beside " + args[0] + ". Favour " + favour + ". " + (offered ? "He makes you an offer." : "He makes no offer.");
    }
}
