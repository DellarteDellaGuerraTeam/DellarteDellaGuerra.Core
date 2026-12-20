using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Seen;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// While a lord's muster runs, the lord parties of the houses he called are ordered to escort him,
/// as the game orders the parties it commands, and held to it until a reason keeps them away or
/// the muster ends. A score offered to the game's party think was not enough: the think takes the
/// single highest score of all its behaviours every six hours, and the realm's war and a party's
/// visits to towns are routinely weighed far above any modest escort score. So each hour
/// <see cref="MusterEscortRound"/> judges and orders the called parties, and at each of a held
/// party's thoughts the think is told to change nothing. The party keeps its own initiative: it
/// still runs from a stronger enemy and falls on one near its lord. The hooks run for every party
/// and hour, so they leave at once when no muster runs, and a fault never reaches the game.
/// </summary>
public sealed class MusterRideCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly IMusterRoll _musterRoll;
    private readonly MusterEscorts _musterEscorts;
    private readonly MusterEscortOrders _musterEscortOrders;
    private readonly MusterEscortRound _musterEscortRound;
    private readonly MusterRules _musterRules;
    private readonly QuietFault _quietFault;

    public MusterRideCampaignBehavior(
        Muster muster,
        IMusterRoll musterRoll,
        MusterEscorts musterEscorts,
        MusterEscortOrders musterEscortOrders,
        MusterEscortRound musterEscortRound,
        MusterRules musterRules,
        QuietFault quietFault)
    {
        _muster = muster;
        _musterRoll = musterRoll;
        _musterEscorts = musterEscorts;
        _musterEscortOrders = musterEscortOrders;
        _musterEscortRound = musterEscortRound;
        _musterRules = musterRules;
        _quietFault = quietFault;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, _ => _musterEscorts.Forget());
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
        CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, OnAiHourlyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnHourlyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        _quietFault.Run("muster escort round", () =>
        {
            _musterEscortRound.Run();

            return true;
        }, false);
    }

    private void OnAiHourlyTick(MobileParty party, PartyThinkParams thinkParams)
    {
        if (_musterRoll.IsEmpty || party.IsMainParty || !_musterEscorts.Holds(party.StringId))
        {
            return;
        }

        _quietFault.Run("muster hold", () =>
        {
            _musterEscortOrders.HoldThink(party, thinkParams, _musterRules.EscortScore);

            return true;
        }, false);
    }
}
