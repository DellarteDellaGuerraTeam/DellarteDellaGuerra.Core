using System.Reflection;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using SandBox.BoardGames.MissionLogics;
using SandBox.Issues;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Infrastructure.Quests.Patches;

/// <summary>
/// Vanilla Inn and Out reads <see cref="MissionBoardGameLogic"/> in its game host dialog condition without a
/// null check. The logic is only added when the tavern scene has a <c>boardgame_holder</c> entity, so talking
/// to the game host in a tavern without a board game set throws a NullReferenceException. Without a board game
/// the game host cannot play, so the quest dialog is simply not offered there.
/// </summary>
public class InnAndOutGameHostNeedsBoardGamePatch : IPatch
{
    public MethodInfo? TargetMethod =>
        AccessTools.Method(typeof(RuralNotableInnAndOutIssueBehavior.RuralNotableInnAndOutIssueQuest),
            "TavernHostDialogCondition");

    public MethodInfo? PatchMethod =>
        AccessTools.Method(typeof(InnAndOutGameHostNeedsBoardGamePatch), nameof(Prefix));

    public PatchType PatchType => PatchType.Prefix;

    private static bool Prefix(ref bool __result)
    {
        if (Mission.Current?.GetMissionBehavior<MissionBoardGameLogic>() != null)
        {
            return true;
        }

        __result = false;
        return false;
    }
}
