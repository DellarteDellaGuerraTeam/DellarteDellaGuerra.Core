using System.Linq;
using System.Reflection;
using DellarteDellaGuerra.Domain.Quests;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Issues;

namespace DellarteDellaGuerra.Infrastructure.Quests.Patches;

/// <summary>
/// Vanilla Lesser Noble Revolt calls <c>GetTroopTree(EliteBasicTroop, 6, 6).First()</c> on accept and on
/// every load of a save holding the quest. DADG's khuzait and battania elite tree stops at tier 5, so the
/// quest would throw. Only offer the quest to lords whose culture has both troop tiers it needs.
/// </summary>
public class OfferLesserNobleRevoltOnlyWithTierSixTroopsPatch : IPatch
{
    // Harmony calls the postfix statically, so the injected rule is kept where it can reach it.
    private static LesserNobleRevoltTroopRequirement? _lesserNobleRevoltTroopRequirement;

    public OfferLesserNobleRevoltOnlyWithTierSixTroopsPatch(
        LesserNobleRevoltTroopRequirement lesserNobleRevoltTroopRequirement)
    {
        _lesserNobleRevoltTroopRequirement = lesserNobleRevoltTroopRequirement;
    }

    public MethodInfo? TargetMethod =>
        AccessTools.Method(typeof(LesserNobleRevoltIssueBehavior), "ConditionsHold");

    public MethodInfo? PatchMethod =>
        AccessTools.Method(typeof(OfferLesserNobleRevoltOnlyWithTierSixTroopsPatch), nameof(Postfix));

    public PatchType PatchType => PatchType.Postfix;

    private static void Postfix(Hero issueGiver, ref bool __result)
    {
        if (!__result || _lesserNobleRevoltTroopRequirement is null)
        {
            return;
        }

        var eliteTroop = issueGiver.Culture?.EliteBasicTroop;
        var tiers = eliteTroop is null
            ? Enumerable.Empty<int>()
            : CharacterHelper.GetTroopTree(eliteTroop).Select(troop => troop.Tier);

        __result = _lesserNobleRevoltTroopRequirement.IsMetBy(tiers);
    }
}
