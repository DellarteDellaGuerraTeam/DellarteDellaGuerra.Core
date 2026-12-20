using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Seen;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// While a lord's muster runs, the lord parties of the houses he called ride to him and escort
/// him, also into a town, castle or village he is in. Nothing is ordered: the game's party AI asks
/// every behaviour each few hours what a party might do and how much it is worth, and this one
/// offers "escort your lord" at a weight above patrolling but below a realm's army or a party's
/// own need (half of it for a party short of food or men), so the AI still chooses, flees a
/// stronger enemy and fights as it would. When the muster ends the offer stops and the party goes
/// about its business at its next thought. The hook runs for every party, so it leaves at once
/// when no muster runs, and a fault never reaches the game.
/// </summary>
public sealed class MusterRideCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly IMusterRoll _musterRoll;
    private readonly Affinity _affinity;
    private readonly MusterField _musterField;
    private readonly RideFactsReader _rideFactsReader;
    private readonly MusterRide _musterRide;
    private readonly NoteMusterRiderUseCase _noteMusterRiderUseCase;
    private readonly QuietFault _quietFault;

    public MusterRideCampaignBehavior(
        Muster muster,
        IMusterRoll musterRoll,
        Affinity affinity,
        MusterField musterField,
        RideFactsReader rideFactsReader,
        MusterRide musterRide,
        NoteMusterRiderUseCase noteMusterRiderUseCase,
        QuietFault quietFault)
    {
        _muster = muster;
        _musterRoll = musterRoll;
        _affinity = affinity;
        _musterField = musterField;
        _rideFactsReader = rideFactsReader;
        _musterRide = musterRide;
        _noteMusterRiderUseCase = noteMusterRiderUseCase;
        _quietFault = quietFault;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, OnAiHourlyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnAiHourlyTick(MobileParty party, PartyThinkParams thinkParams)
    {
        if (_musterRoll.IsEmpty || !_muster.IsReady || party.IsMainParty || !party.IsLordParty)
        {
            return;
        }

        _quietFault.Run("muster ride", () => Weigh(party, thinkParams), false);
    }

    private bool Weigh(MobileParty party, PartyThinkParams thinkParams)
    {
        string? clanId = party.LeaderHero?.Clan?.StringId;
        string? lordClanId = clanId is null ? null : _affinity.LordOf(clanId);
        MusterCall? musterCall = lordClanId is null ? null : _musterRoll.Find(lordClanId);

        if (musterCall is null)
        {
            return false;
        }

        RideFacts facts = _rideFactsReader.Read(party, musterCall, out MobileParty.NavigationType navigationType);

        if (_musterRide.Judge(facts) != RideVerdict.Rides || navigationType == MobileParty.NavigationType.None)
        {
            return false;
        }

        // Written down, so that only a house that was free to come can be judged as called out for nothing.
        _noteMusterRiderUseCase.Execute(musterCall.LordClanId, clanId!);
        MobileParty lordParty = _musterField.LordPartyOf(musterCall.LordClanId)!;
        var escort = new AIBehaviorData(lordParty, AiBehavior.EscortParty, navigationType, false, false, false);
        thinkParams.AddBehaviorScore((escort, _musterRide.Score(facts)));

        return true;
    }
}
