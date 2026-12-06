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
using Bannerlord.Affinities.Domain.Standing;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Sets the stage for a test from the console: gives the player a manor, or brings on an event
/// that would otherwise take a campaign to reach: the day's accounts, the end of a private war,
/// a succession.
/// </summary>
public sealed class FixtureConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly StandingLadder _standingLadder;
    private readonly IManorRepository _manorRepository;
    private readonly PromiseTidings _promiseTidings;
    private readonly CloseDayUseCase _closeDayUseCase;
    private readonly AccountBook _accountBook;
    private readonly SettlePromisesUseCase _settlePromisesUseCase;
    private readonly SuccessionUseCase _successionUseCase;
    private readonly KnownIds _knownIds;

    public FixtureConsole(
        CampaignLookup campaignLookup,
        StandingLadder standingLadder,
        IManorRepository manorRepository,
        PromiseTidings promiseTidings,
        CloseDayUseCase closeDayUseCase,
        AccountBook accountBook,
        SettlePromisesUseCase settlePromisesUseCase,
        SuccessionUseCase successionUseCase,
        KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _standingLadder = standingLadder;
        _manorRepository = manorRepository;
        _promiseTidings = promiseTidings;
        _closeDayUseCase = closeDayUseCase;
        _accountBook = accountBook;
        _settlePromisesUseCase = settlePromisesUseCase;
        _successionUseCase = successionUseCase;
        _knownIds = knownIds;
    }

    public string GrantManor(List<string> args)
    {
        Manor? manor = args.Count < 1 ? null : _manorRepository.Find(args[0]);

        if (manor is null)
        {
            return "Usage: affinities.grant_manor <manorId> [Held|InLivery|InWardship]  (see affinities.manors <villageId>)";
        }

        if (manor.IsDemesne || manor.IsChurchLand)
        {
            return manor.Name + " is " + (manor.IsDemesne ? "the lord's demesne" : "church land") + ": it cannot be granted.";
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
            HostileSinceDay = null
        });

        return manor.Name + " is yours (" + status + "), worth " + manor.AnnualRent + " a year.";
    }

    public string DrawAccounts()
    {
        _closeDayUseCase.DrawUp(_campaignLookup.Today);

        return "Accounts drawn up for " + _accountBook.Parties().Count + " parties.";
    }

    public string SettleWar(List<string> args)
    {
        if (args.Count < 2)
        {
            return "Usage: affinities.settle_war <warId> <winnerClanId> [winnerClanId...]";
        }

        List<string> winnerClanIds = args.Skip(1).ToList();
        string? unknownClanId = winnerClanIds.FirstOrDefault(clanId => !_knownIds.IsHouse(clanId));

        if (unknownClanId is not null)
        {
            return _knownIds.NoHouse(unknownClanId);
        }

        IReadOnlyList<Promise> settled = _settlePromisesUseCase.Execute(
            args[0], winnerClanIds, _campaignLookup.Today, _campaignLookup.PlayerClanId);

        _promiseTidings.Tell(settled, winnerClanIds);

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
