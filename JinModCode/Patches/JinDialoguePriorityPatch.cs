using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 让琴恩的角色专属对话优先于「全局首次访问」的通用对话。
///
/// 原版逻辑：Progress.Wins == 0 时，所有先古之民都只播 FirstVisitEverDialogue，
/// 角色专属对话要等通关过一次才会出现。
/// 这里改成：只要是我们角色，且存在对应 VisitIndex 的专属对话，就直接用它。
/// </summary>
[HarmonyPatch(typeof(AncientDialogueSet), nameof(AncientDialogueSet.GetValidDialogues))]
public static class JinDialoguePriorityPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        AncientDialogueSet __instance,
        ModelId characterId,
        int charVisits,
        ref IEnumerable<AncientDialogue> __result)
    {
        try
        {
            if (!characterId.Entry.Equals(JinAncientDialogueData.CharKey, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!__instance.CharacterDialogues.TryGetValue(JinAncientDialogueData.CharKey, out var list))
            {
                return;
            }

            // 优先：VisitIndex 正好等于「该角色到访次数」的那一组
            var exact = list.Where(d => d.VisitIndex == charVisits).ToList();
            if (exact.Count > 0)
            {
                __result = exact;
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 对话优先级处理失败：{e.Message}");
        }
    }
}
