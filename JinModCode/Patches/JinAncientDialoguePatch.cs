using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 把琴恩的对话注入每个先古之民 / 建筑师的对话表。
///
/// 原版的对话表在 DefineDialogues() 里写死了 5 个原版角色，
/// 这里在 DialogueSet 生成之后，往 CharacterDialogues 里插入我们自己的条目，
/// 再按本地化键把台词填进去（键形如 DARV.talk.JINMOD-JIN_MOD.0-0.ancient）。
/// </summary>
[HarmonyPatch(typeof(AncientEventModel), "get_DialogueSet")]
public static class JinAncientDialoguePatch
{
    [HarmonyPostfix]
    public static void Postfix(AncientEventModel __instance, AncientDialogueSet __result)
    {
        JinDialogueInjector.Inject(__instance.Id.Entry, __result);
    }
}

/// <summary>建筑师不是 AncientEventModel，单独补一次。</summary>
[HarmonyPatch(typeof(TheArchitect), "get_DialogueSet")]
public static class JinArchitectDialoguePatch
{
    [HarmonyPostfix]
    public static void Postfix(TheArchitect __instance, AncientDialogueSet __result)
    {
        JinDialogueInjector.Inject(__instance.Id.Entry, __result);
    }
}

internal static class JinDialogueInjector
{
    public static void Inject(string ancientEntry, AncientDialogueSet? set)
    {
        try
        {
            if (set?.CharacterDialogues == null) return;
            if (!JinAncientDialogueData.Dialogues.TryGetValue(ancientEntry, out var list)) return;
            if (list == null || list.Count == 0) return;
            if (set.CharacterDialogues.ContainsKey(JinAncientDialogueData.CharKey)) return;

            for (int i = 0; i < list.Count; i++)
            {
                list[i].PopulateLines(ancientEntry, JinAncientDialogueData.CharKey, i);
            }

            set.CharacterDialogues[JinAncientDialogueData.CharKey] = list;
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 注入 {ancientEntry} 对话失败：{e.Message}");
        }
    }
}
