using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Stages and reads musters from the console: calls a lord's affinity out, ends a muster, and
/// lists every muster with each called house, whether its parties ride, what they are doing now,
/// and why a party does not ride, so a test can see it all without a key.
/// </summary>
public sealed class MusterConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IMusterRoll _musterRoll;
    private readonly IMusterMemory _musterMemory;
    private readonly IFeuds _feuds;
    private readonly CallMusterUseCase _callMusterUseCase;
    private readonly EndMusterUseCase _endMusterUseCase;
    private readonly MusterRide _musterRide;
    private readonly MusterField _musterField;
    private readonly RideFactsReader _rideFactsReader;
    private readonly MusterAffairs _musterAffairs;
    private readonly MusterTidings _musterTidings;
    private readonly MusterWords _musterWords;
    private readonly KnownIds _knownIds;

    public MusterConsole(
        CampaignLookup campaignLookup,
        IMusterRoll musterRoll,
        IMusterMemory musterMemory,
        IFeuds feuds,
        CallMusterUseCase callMusterUseCase,
        EndMusterUseCase endMusterUseCase,
        MusterRide musterRide,
        MusterField musterField,
        RideFactsReader rideFactsReader,
        MusterAffairs musterAffairs,
        MusterTidings musterTidings,
        MusterWords musterWords,
        KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _musterRoll = musterRoll;
        _musterMemory = musterMemory;
        _feuds = feuds;
        _callMusterUseCase = callMusterUseCase;
        _endMusterUseCase = endMusterUseCase;
        _musterRide = musterRide;
        _musterField = musterField;
        _rideFactsReader = rideFactsReader;
        _musterAffairs = musterAffairs;
        _musterTidings = musterTidings;
        _musterWords = musterWords;
        _knownIds = knownIds;
    }

    public string Call(List<string> args)
    {
        float days = 0f;

        if (args.Count < 1 || (args.Count > 1 && (!float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out days) || days <= 0f)))
        {
            return "Usage: affinities.muster_call <lordClanId> [days]";
        }

        if (!_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]);
        }

        string lordClanId = args[0];
        string? playerClanId = _campaignLookup.PlayerClanId;
        float today = _campaignLookup.Today;
        float? length = args.Count > 1 ? days : null;

        if (lordClanId == playerClanId)
        {
            string? refusal = _musterAffairs.WhyNotCallAll(lordClanId, today);

            if (refusal is not null)
            {
                return refusal;
            }

            _callMusterUseCase.CallGeneral(lordClanId, today, length);
        }
        else if (_musterRoll.Find(lordClanId) is not null)
        {
            return lordClanId + " has called out the affinity already. End it first with affinities.muster_end " + lordClanId + ".";
        }
        else
        {
            MusterCall? called = _feuds.FeudsOf(lordClanId).Count > 0
                ? _callMusterUseCase.CallForFeud(lordClanId, playerClanId, today, length)
                : _callMusterUseCase.CallStaged(lordClanId, playerClanId, today, length);

            if (called is null)
            {
                return lordClanId + " retains no house to call out.";
            }

            _musterTidings.TellCalled(new[] { called });
        }

        MusterCall musterCall = _musterRoll.Find(lordClanId)!;
        _musterField.Rouse(musterCall.CalledClanIds);

        return "Called: " + Header(musterCall);
    }

    public string End(List<string> args)
    {
        if (args.Count < 1)
        {
            return "Usage: affinities.muster_end <lordClanId>";
        }

        if (!_knownIds.IsHouse(args[0]))
        {
            return _knownIds.NoHouse(args[0]);
        }

        MusterEnding? ending = _endMusterUseCase.End(args[0], _campaignLookup.Today);

        if (ending is null)
        {
            return args[0] + " has no muster running.";
        }

        _musterTidings.TellEndings(new[] { ending }, _campaignLookup.PlayerClanId);
        _musterField.Rouse(ending.Call.CalledClanIds);

        return "Ended: " + Header(ending.Call) + " | idle, judged: " + List(ending.IdleClanIds)
               + " | good lordship now " + ending.GoodLordship + (ending.SummonsLapsed ? " | your summons lapsed" : "");
    }

    public string Musters()
    {
        var text = new StringBuilder();
        IReadOnlyList<MusterCall> musterCalls = _musterRoll.All();

        foreach (MusterCall musterCall in musterCalls)
        {
            text.Append(Header(musterCall)).Append('\n');
            MobileParty? lordParty = _musterField.LordPartyOf(musterCall.LordClanId);
            text.Append("  lord's party: ").Append(lordParty is null ? "none" : lordParty.StringId + " " + _musterField.PresentTarget(lordParty)).Append('\n');

            foreach (string clanId in musterCall.CalledClanIds)
            {
                text.Append(House(musterCall, clanId));
            }
        }

        MusterShirk? shirk = _musterMemory.Shirk();

        return (musterCalls.Count == 0 ? "No muster is running.\n" : text.ToString())
               + (shirk is null ? "You have shirked no muster." : "You last shirked " + shirk.LordClanId + "'s muster on day " + shirk.Day.ToString("0.0", CultureInfo.InvariantCulture) + ".");
    }

    private string House(MusterCall musterCall, string clanId)
    {
        IReadOnlyList<MobileParty> parties = _musterField.LordPartiesOf(clanId);
        var text = new StringBuilder("  " + clanId + (musterCall.Rode(clanId) ? " (rode)" : "")
                                     + (musterCall.SawBattle(clanId) ? " (saw battle)" : "") + ": ");

        if (parties.Count == 0)
        {
            return text.Append("no party in the field\n").ToString();
        }

        text.Append('\n');

        foreach (MobileParty party in parties)
        {
            RideFacts facts = _rideFactsReader.Read(party, musterCall);
            RideVerdict verdict = _musterRide.Judge(facts);
            text.Append("    ").Append(party.StringId).Append(": ").Append(_musterWords.Verdict(verdict))
                .Append(facts.RouteDistance is { } distance ? " (" + distance.ToString("0", CultureInfo.InvariantCulture) + " away)" : "")
                .Append(verdict == RideVerdict.Rides ? " | weight " + _musterRide.Score(facts).ToString("0.0", CultureInfo.InvariantCulture) : "")
                .Append(" | now ").Append(_musterField.PresentTarget(party)).Append('\n');
        }

        return text.ToString();
    }

    private static string Header(MusterCall musterCall) =>
        musterCall.LordClanId + " | " + musterCall.Cause
        + (musterCall.EnemyClanId is null ? "" : " against " + musterCall.EnemyClanId + " (war " + musterCall.WarId + ")")
        + " | day " + musterCall.StartDay.ToString("0.0", CultureInfo.InvariantCulture)
        + " to " + musterCall.EndDay.ToString("0.0", CultureInfo.InvariantCulture)
        + " | called " + List(musterCall.CalledClanIds)
        + " | your summons " + musterCall.PlayerSummons
        + (musterCall.PlayerSummons == SummonsState.Awaited
            ? " by day " + musterCall.AnswerByDay.ToString("0.0", CultureInfo.InvariantCulture)
            : "");

    private static string List(IReadOnlyList<string> clanIds) => clanIds.Count == 0 ? "none" : string.Join(", ", clanIds);
}
