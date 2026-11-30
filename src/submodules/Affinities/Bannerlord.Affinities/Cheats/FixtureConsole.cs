using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Sets the stage for a test from the console: puts the player on a rung, gives him favour or a
/// manor, records a deed, or brings on an event that would otherwise take a campaign to reach.
/// </summary>
public sealed class FixtureConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly StandingLadder _standingLadder;
    private readonly IFavourLedger _favourLedger;
    private readonly IGoodLordshipLedger _goodLordshipLedger;
    private readonly IManorRepository _manorRepository;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly PatronOffers _patronOffers;
    private readonly PromiseTidings _promiseTidings;
    private readonly CloseDayUseCase _closeDayUseCase;
    private readonly AccountBook _accountBook;
    private readonly SettlePromisesUseCase _settlePromisesUseCase;
    private readonly SuccessionUseCase _successionUseCase;

    public FixtureConsole(
        CampaignLookup campaignLookup,
        StandingLadder standingLadder,
        IFavourLedger favourLedger,
        IGoodLordshipLedger goodLordshipLedger,
        IManorRepository manorRepository,
        RecordDeedUseCase recordDeedUseCase,
        PatronOffers patronOffers,
        PromiseTidings promiseTidings,
        CloseDayUseCase closeDayUseCase,
        AccountBook accountBook,
        SettlePromisesUseCase settlePromisesUseCase,
        SuccessionUseCase successionUseCase)
    {
        _campaignLookup = campaignLookup;
        _standingLadder = standingLadder;
        _favourLedger = favourLedger;
        _goodLordshipLedger = goodLordshipLedger;
        _manorRepository = manorRepository;
        _recordDeedUseCase = recordDeedUseCase;
        _patronOffers = patronOffers;
        _promiseTidings = promiseTidings;
        _closeDayUseCase = closeDayUseCase;
        _accountBook = accountBook;
        _settlePromisesUseCase = settlePromisesUseCase;
        _successionUseCase = successionUseCase;
    }

    public string SetRank(List<string> args)
    {
        if (args.Count < 1 || !Enum.TryParse(args[0], true, out Dignity rank))
        {
            return "Usage: affinities.set_rank <" + string.Join("|", Enum.GetNames(typeof(Dignity))) + ">";
        }

        _standingLadder.Place(_campaignLookup.PlayerHeroId!, rank, _campaignLookup.Today);

        return "You are now " + _standingLadder.RankOf(_campaignLookup.PlayerHeroId!) + ".";
    }

    public string SetFavour(List<string> args)
    {
        if (args.Count < 2 || !int.TryParse(args[1], out int favour))
        {
            return "Usage: affinities.set_favour <clanId|seeId> <0-100>";
        }

        _favourLedger.Set(_campaignLookup.PlayerHeroId!, args[0], Math.Max(0, Math.Min(100, favour)));

        return "Favour with " + args[0] + " is now " + _favourLedger.FavourWith(_campaignLookup.PlayerHeroId!, args[0]) + ".";
    }

    public string SetGoodLordship(List<string> args)
    {
        if (args.Count < 2 || !int.TryParse(args[1], out int score))
        {
            return "Usage: affinities.set_good_lordship <clanId> <0-100>";
        }

        _goodLordshipLedger.Set(args[0], Math.Max(0, Math.Min(100, score)));

        return "Good lordship of " + args[0] + " is now " + _goodLordshipLedger.Find(args[0]) + ".";
    }

    public string GrantManor(List<string> args)
    {
        Manor? manor = args.Count < 1 ? null : _manorRepository.Find(args[0]);

        if (manor is null)
        {
            return "Usage: affinities.grant_manor <manorId> [Held|InLivery|InWardship]  (see affinities.manors <villageId>)";
        }

        ManorStatus status = ManorStatus.Held;

        if (args.Count > 1 && !Enum.TryParse(args[1], true, out status))
        {
            return "Unknown status '" + args[1] + "'.";
        }

        _manorRepository.Save(manor with
        {
            HolderClanId = _campaignLookup.PlayerClanId,
            Status = status,
            IsDemesne = false,
            HostileSinceDay = null
        });

        return manor.Name + " is yours (" + status + "), worth " + manor.AnnualRent + " a year.";
    }

    public string Deed(List<string> args)
    {
        if (args.Count < 2 || !Enum.TryParse(args[0], true, out DeedKind kind))
        {
            return "Usage: affinities.deed <" + string.Join("|", Enum.GetNames(typeof(DeedKind))) + "> <clanId|seeId>";
        }

        int favour = _recordDeedUseCase.Execute(_campaignLookup.PlayerHeroId!, args[1], kind, _campaignLookup.Today);

        return kind + " recorded. Favour with " + args[1] + " is now " + favour + ".";
    }

    /// <summary>Plays out a battle won at a lord's side: the deed, and the offer he may make after it.</summary>
    public string Victory(List<string> args)
    {
        if (args.Count < 1 || _campaignLookup.Clan(args[0]) is null)
        {
            return "Usage: affinities.victory <lordClanId>";
        }

        int favour = _recordDeedUseCase.Execute(
            _campaignLookup.PlayerHeroId!, args[0], DeedKind.BattleWon, _campaignLookup.Today);
        bool offered = _patronOffers.AfterVictoryWith(args[0]);

        return "Battle won beside " + args[0] + ". Favour " + favour + ". " + (offered ? "He makes you an offer." : "He makes no offer.");
    }

    public string DrawAccounts()
    {
        _closeDayUseCase.DrawUp();

        return "Accounts drawn up for " + _accountBook.Parties().Count + " parties.";
    }

    public string SettleWar(List<string> args)
    {
        if (args.Count < 2)
        {
            return "Usage: affinities.settle_war <warId> <winnerClanId> [winnerClanId...]";
        }

        IReadOnlyList<Promise> settled = _settlePromisesUseCase.Execute(
            args[0], args.Skip(1).ToList(), _campaignLookup.Today, _campaignLookup.PlayerClanId);

        _promiseTidings.Tell(settled);

        return settled.Count + " promises settled: "
               + string.Join(", ", settled.Select(promise => promise.TitleId + " " + promise.Status));
    }

    /// <summary>Puts the player through his own succession, as an heir of the given age.</summary>
    public string Succession(List<string> args)
    {
        float age = Hero.MainHero.Age;

        if (args.Count > 0 && !float.TryParse(args[0], out age))
        {
            return "Usage: affinities.succession [heirAge]";
        }

        // The fixture has no dead man, so one is made up who stood where the player stands now.
        _standingLadder.Place(
            "the_deceased", _standingLadder.RankOf(_campaignLookup.PlayerHeroId!), _campaignLookup.Today);

        SuccessionOutcome outcome = _successionUseCase.Execute(
            "the_deceased", _campaignLookup.PlayerClanId!, _campaignLookup.PlayerHeroId, age, _campaignLookup.Today);

        return "Heir is " + outcome.HeirRank + ". In livery " + outcome.InLivery + ", in wardship " + outcome.InWardship
               + ", escheated " + outcome.Escheated + ", offices lost " + outcome.OfficesLost + ".";
    }
}
