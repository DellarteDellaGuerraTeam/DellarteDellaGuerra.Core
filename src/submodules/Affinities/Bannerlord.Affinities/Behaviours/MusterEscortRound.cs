using System.Collections.Generic;
using System.Globalization;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Each hour, judges every lord party of every called house and carries out what the muster
/// decides for it (<see cref="MusterEscorts"/>): orders it to its lord, keeps it there, lets it go
/// when a reason keeps it away, orders it back when the reason is gone, and lets go a party no
/// longer called. Each setting out, breaking off, coming back and letting go is logged at
/// information level, so a playtest can follow the parties without a debugger.
/// </summary>
public sealed class MusterEscortRound
{
    private readonly IMusterRoll _musterRoll;
    private readonly MusterField _musterField;
    private readonly RideFactsReader _rideFactsReader;
    private readonly MusterRide _musterRide;
    private readonly MusterEscorts _musterEscorts;
    private readonly MusterEscortOrders _musterEscortOrders;
    private readonly NoteMusterRiderUseCase _noteMusterRiderUseCase;
    private readonly MusterWords _musterWords;
    private readonly ILogger<MusterEscortRound> _logger;

    public MusterEscortRound(
        IMusterRoll musterRoll,
        MusterField musterField,
        RideFactsReader rideFactsReader,
        MusterRide musterRide,
        MusterEscorts musterEscorts,
        MusterEscortOrders musterEscortOrders,
        NoteMusterRiderUseCase noteMusterRiderUseCase,
        MusterWords musterWords,
        ILogger<MusterEscortRound> logger)
    {
        _musterRoll = musterRoll;
        _musterField = musterField;
        _rideFactsReader = rideFactsReader;
        _musterRide = musterRide;
        _musterEscorts = musterEscorts;
        _musterEscortOrders = musterEscortOrders;
        _noteMusterRiderUseCase = noteMusterRiderUseCase;
        _musterWords = musterWords;
        _logger = logger;
    }

    public void Run()
    {
        var calledPartyIds = new HashSet<string>();

        foreach (MusterCall musterCall in _musterRoll.All())
        {
            foreach (string clanId in musterCall.CalledClanIds)
            {
                foreach (MobileParty party in _musterField.LordPartiesOf(clanId))
                {
                    calledPartyIds.Add(party.StringId);
                    Step(musterCall, clanId, party);
                }
            }
        }

        foreach (string partyId in _musterEscorts.ReleaseAllBut(calledPartyIds))
        {
            _musterEscortOrders.Release(partyId);
            _logger.LogInformation("Affinities muster: party {Party} is let go, its house no longer called out", partyId);
        }
    }

    private void Step(MusterCall musterCall, string clanId, MobileParty party)
    {
        RideFacts facts = _rideFactsReader.Read(party, musterCall, out MobileParty.NavigationType navigationType);
        RideVerdict verdict = _musterRide.Judge(facts, _musterEscorts.BrokenOffFor(party.StringId));
        EscortOrder order = _musterEscorts.Decide(party.StringId, verdict);
        MobileParty? lordParty = _musterField.LordPartyOf(musterCall.LordClanId);

        if ((order.Move is EscortMove.SetOut or EscortMove.ComeBack or EscortMove.Keep) && lordParty is not null)
        {
            _noteMusterRiderUseCase.Execute(musterCall.LordClanId, clanId);

            if (party.DefaultBehavior != AiBehavior.EscortParty || party.TargetParty != lordParty)
            {
                _musterEscortOrders.Escort(party, lordParty, navigationType);
            }
        }

        if (order.Move is EscortMove.BreakOff or EscortMove.Release)
        {
            _musterEscortOrders.Release(party.StringId);
        }

        Log(order, party, clanId, musterCall.LordClanId, facts);
    }

    private void Log(EscortOrder order, MobileParty party, string clanId, string lordClanId, RideFacts facts)
    {
        string away = facts.RouteDistance is { } distance
            ? distance.ToString("0", CultureInfo.InvariantCulture) + " map units " + (facts.ByRoad ? "of travel" : "in a straight line")
            : "no way known";

        if (order.Move == EscortMove.SetOut)
        {
            _logger.LogInformation("Affinities muster: {Party} of {Clan} sets out to ride with {Lord} ({Away})", party.StringId, clanId, lordClanId, away);
        }
        else if (order.Move == EscortMove.ComeBack)
        {
            _logger.LogInformation("Affinities muster: {Party} of {Clan} comes back to ride with {Lord} ({Away})", party.StringId, clanId, lordClanId, away);
        }
        else if (order.Move == EscortMove.BreakOff)
        {
            _logger.LogInformation("Affinities muster: {Party} of {Clan} breaks off from {Lord}: {Reason}", party.StringId, clanId, lordClanId, _musterWords.Verdict(order.Reason));
        }
        else if (order.Move == EscortMove.Release)
        {
            _logger.LogInformation("Affinities muster: {Party} of {Clan} is let go by {Lord}: {Reason}", party.StringId, clanId, lordClanId, _musterWords.Verdict(order.Reason));
        }
    }
}
