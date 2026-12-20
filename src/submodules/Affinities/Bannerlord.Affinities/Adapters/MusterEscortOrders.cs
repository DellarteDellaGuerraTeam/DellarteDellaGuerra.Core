using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Gives a called party its orders as the game gives them to the parties it commands. To escort
/// is the game's own action (<c>SetPartyAiAction.GetActionForEscortingParty</c>, the very call the
/// party think makes when it picks an escort), which does nothing when the party already escorts
/// that lord. New decisions are not held (<c>SetDoNotMakeNewDecisions</c>): that would also stop
/// the party running from a stronger enemy or falling on one near its lord. Instead, while the
/// muster holds the party, its think is told to change nothing (<see cref="HoldThink"/>). To let
/// a party go, it is stopped and asked to think again at its next hour, so the game finds it new
/// business at once.
/// </summary>
public sealed class MusterEscortOrders
{
    public void Escort(MobileParty party, MobileParty lordParty, MobileParty.NavigationType navigationType)
    {
        SetPartyAiAction.GetActionForEscortingParty(party, lordParty, navigationType, false, false);
    }

    /// <summary>
    /// Keeps the party think from moving a held party: it may change nothing, and the escort is
    /// weighed above anything else, so the think does not raise a realm's army either.
    /// </summary>
    public void HoldThink(MobileParty party, PartyThinkParams thinkParams, float escortScore)
    {
        thinkParams.DoNotChangeBehavior = true;

        if (party.TargetParty is { } lordParty && party.DefaultBehavior == AiBehavior.EscortParty)
        {
            var escort = new AIBehaviorData(lordParty, AiBehavior.EscortParty, party.DesiredAiNavigationType, false, false, false);
            thinkParams.AddBehaviorScore((escort, escortScore));
        }
    }

    public void Release(string partyId)
    {
        MobileParty? party = MobileParty.AllLordParties.FirstOrDefault(candidate => candidate.StringId == partyId);

        if (party is null || !party.IsActive || party.DefaultBehavior != AiBehavior.EscortParty)
        {
            return;
        }

        party.SetMoveModeHold();
        party.Ai.RethinkAtNextHourlyTick = true;
    }

    /// <summary>What the party is about now: its own behaviour and target, and its short-term one when that differs.</summary>
    public string Doing(MobileParty party) =>
        party.DefaultBehavior + " " + TargetName(party.TargetParty, party)
        + (party.ShortTermBehavior != party.DefaultBehavior && party.ShortTermBehavior != AiBehavior.None
            ? ", for now " + party.ShortTermBehavior + " " + (party.ShortTermTargetParty?.Name.ToString() ?? party.ShortTermTargetSettlement?.Name.ToString() ?? "-")
            : "");

    private static string TargetName(MobileParty? targetParty, MobileParty party) =>
        targetParty?.Name.ToString() ?? party.TargetSettlement?.Name.ToString() ?? "-";
}
