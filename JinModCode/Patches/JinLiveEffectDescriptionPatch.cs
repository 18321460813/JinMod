using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Cards;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 战斗中的卡面实时效果（参考原版「金斧」）：
/// 在原描述末尾追加一行当前实际数值，只在战斗中显示，百科大全（非战斗）里看不到。
///
///   · 活性状态 ：（获得N点活力）—— N = 2(3) × 本场战斗已打出的攻击牌数
///   · 连段     ：（获得N点能量）—— N = 手牌中带保留词条的牌数
///   · 冰翼月鸣 ：（造成X点伤害×N次）—— 仅指着敌人时显示（IsTargeting），
///                 N = 1 + 该敌人本场战斗累计被施加的冰寒层数
///
/// 显示口径和原版 {InCombat:...} 一致：战斗进行中且这张牌在战斗牌堆里
/// （手牌 / 抽牌堆 / 弃牌堆 / 消耗堆 / 出牌区），查看牌组时不显示。
/// 注意：只挂在公开重载 GetDescriptionForPile(PileType, Creature) 上，
/// 升级预览走的是私有重载，所以升级预览里不会出现这一行（和「当身」补丁一致）。
/// </summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.GetDescriptionForPile),
    new[] { typeof(PileType), typeof(Creature) })]
public static class JinLiveEffectDescriptionPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CardModel __instance,
        PileType pileType,
        Creature? target,
        ref string __result)
    {
        try
        {
            if (string.IsNullOrEmpty(__result)) return;
            if (!CombatManager.Instance.IsInProgress) return;

            // 和原版 InCombat 变量同一口径
            bool inCombatPile = __instance.Pile?.IsCombatPile ?? pileType.IsCombatPile();
            if (!inCombatPile) return;

            switch (__instance)
            {
                case ActiveState active:
                {
                    int attacks = active.CountAttacksPlayedThisCombat();
                    int per = (int)active.DynamicVars["Multiplier"].BaseValue;
                    __result = Append(__result, $"（获得{per * attacks}点活力）");
                    break;
                }

                case Combo combo:
                {
                    var hand = PileType.Hand.GetPile(combo.Owner);
                    int retain = hand?.Cards.Count(c => c.Keywords.Contains(CardKeyword.Retain)) ?? 0;
                    __result = Append(__result, $"（获得{retain}点能量）");
                    break;
                }

                case IceWingMoonCry icy when target != null:
                {
                    int hits = 1 + Math.Max(0, target.GetPowerAmount<ChillAppliedTotalPower>());
                    string damageText;
                    try
                    {
                        damageText = icy.DynamicVars.Damage.ToHighlightedString(inverse: false);
                    }
                    catch
                    {
                        damageText = ((int)icy.DynamicVars.Damage.BaseValue).ToString();
                    }

                    __result = Append(__result, $"（造成{damageText}点伤害×{hits}次）");
                    break;
                }
            }
        }
        catch
        {
            // 描述渲染失败不应该影响游戏
        }
    }

    private static string Append(string text, string suffix)
    {
        string body = text.TrimEnd();
        if (body.Contains(suffix, StringComparison.Ordinal)) return body;   // 防止重复追加
        return body + "\n" + suffix;
    }
}
