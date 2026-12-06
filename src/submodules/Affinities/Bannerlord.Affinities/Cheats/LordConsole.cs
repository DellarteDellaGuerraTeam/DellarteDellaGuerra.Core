using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Service;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Cheats;

/// <summary>Asks of a lord from the console what the player would ask of him face to face.</summary>
public sealed class LordConsole
{
    private const string Usage =
        "Usage: affinities.lord <enlist|discharge|attendance|indenture|dubbing|manor|promise|leave> [clanId]";

    private readonly CampaignLookup _campaignLookup;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly PromiseRequestAffairs _promiseRequestAffairs;
    private readonly KnownIds _knownIds;

    public LordConsole(
        CampaignLookup campaignLookup,
        ServiceAffairs serviceAffairs,
        PatronageAffairs patronageAffairs,
        PromiseRequestAffairs promiseRequestAffairs,
        KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _serviceAffairs = serviceAffairs;
        _patronageAffairs = patronageAffairs;
        _promiseRequestAffairs = promiseRequestAffairs;
        _knownIds = knownIds;
    }

    public string Ask(List<string> args)
    {
        if (args.Count < 1)
        {
            return Usage;
        }

        if (args[0] == "discharge")
        {
            return Report(_serviceAffairs.Discharge());
        }

        if (args[0] == "attendance")
        {
            return Attendance();
        }

        if (args[0] == "leave")
        {
            return Report(_patronageAffairs.LeaveLord());
        }

        if (args.Count < 2)
        {
            return Usage;
        }

        Clan? clan = _campaignLookup.Clan(args[1]);

        // An id that names no house is refused on its own: it is not a mistake of usage.
        if (clan?.Leader is null)
        {
            return _knownIds.NoHouse(args[1]);
        }

        return args[0] == "enlist" ? Report(_serviceAffairs.Enlist(clan.Leader))
            : args[0] == "indenture" ? Report(_patronageAffairs.SeekIndenture(clan.StringId))
            : args[0] == "dubbing" ? Report(_patronageAffairs.AskDubbing(clan.StringId))
            : args[0] == "manor" ? Report(_patronageAffairs.PetitionManor(clan.StringId))
            : args[0] == "promise" ? Report(_promiseRequestAffairs.AskPromise(clan.StringId))
            : Usage;
    }

    /// <summary>What the daily attendance test sees, so a test can tell why a day did or did not count.</summary>
    private string Attendance()
    {
        Enlistment? enlistment = _serviceAffairs.Current;

        if (enlistment is null)
        {
            return "You are in nobody's company.";
        }

        Hero? lord = _campaignLookup.Hero(enlistment.LordHeroId);
        MobileParty? lordParty = lord?.PartyBelongedTo;
        string distance = lordParty is null
            ? "-"
            : MobileParty.MainParty.Position.Distance(lordParty.Position).ToString("0.0");

        return "lord " + lord?.Name + " | party " + (lordParty?.Name.ToString() ?? "none")
               + " | in " + (lord?.CurrentSettlement?.Name.ToString() ?? "no settlement")
               + " | distance " + distance
               + " | keeps company " + _serviceAffairs.LordKeepsCompany
               + " | attending " + _serviceAffairs.IsWithLord
               + " | days served " + enlistment.DaysServed
               + " | last attended day " + enlistment.LastAttendedDay.ToString("0.00")
               + " | today " + _campaignLookup.Today.ToString("0.00");
    }

    /// <summary>The outcome as the console prints it. What it sets going follows, as it would after a tiding.</summary>
    private string Report(Outcome outcome)
    {
        outcome.FollowOn();

        return (outcome.Succeeded ? "OK: " : "REFUSED: ") + outcome.Message;
    }
}
