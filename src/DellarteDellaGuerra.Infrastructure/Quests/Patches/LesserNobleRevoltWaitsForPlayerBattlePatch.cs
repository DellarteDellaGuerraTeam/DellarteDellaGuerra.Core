using System.Reflection;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.MapEvents;

namespace DellarteDellaGuerra.Infrastructure.Quests.Patches;

/// <summary>
/// Vanilla Lesser Noble Revolt arms a flag when the player attacks the lesser noble's party, then reads it in
/// its MapEventEnded listener without checking which battle ended. The first AI battle anywhere on the map
/// that ends before the player's fight clears the flag, so the player's victory is ignored and the quest never
/// completes. Only let the listener see the end of the player's own battle.
/// </summary>
public class LesserNobleRevoltWaitsForPlayerBattlePatch : IPatch
{
    public MethodInfo? TargetMethod =>
        AccessTools.Method(typeof(LesserNobleRevoltIssueBehavior.LesserNobleRevoltIssueQuest), "OnMapEventEnd");

    public MethodInfo? PatchMethod =>
        AccessTools.Method(typeof(LesserNobleRevoltWaitsForPlayerBattlePatch), nameof(Prefix));

    public PatchType PatchType => PatchType.Prefix;

    private static bool Prefix(MapEvent obj) => obj.IsPlayerMapEvent;
}
