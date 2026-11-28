using System;
using System.Collections.Concurrent;
using System.Reflection;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.SaveSystem;

namespace DellarteDellaGuerra.Integration.Saving;

/// <summary>
/// ButterLib's object data store is saved even with its Save System off, and holds ConcurrentDictionary
/// fields vanilla does not treat as containers, so every save fails. Turning that subsystem on also fixes it,
/// but this is the only part of it the save needs. Vanilla reads and writes dictionaries through IDictionary.
/// </summary>
public class SaveConcurrentDictionaryPatch : IPatch
{
    public MethodInfo? TargetMethod => AccessTools.Method("TaleWorlds.SaveSystem.TypeExtensions:IsContainer",
        new[] { typeof(Type), typeof(ContainerType).MakeByRefType() });

    public MethodInfo? PatchMethod => AccessTools.Method(typeof(SaveConcurrentDictionaryPatch), nameof(Prefix));

    public PatchType PatchType => PatchType.Prefix;

    private static bool Prefix(Type type, ref ContainerType containerType, ref bool __result)
    {
        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ConcurrentDictionary<,>)) return true;
        containerType = ContainerType.Dictionary;
        __result = true;
        return false;
    }
}
