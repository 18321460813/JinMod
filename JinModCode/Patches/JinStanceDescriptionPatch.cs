using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 当玩家身上有 X 层「拔刀格挡」时，给所有攻击牌的卡面描述追加：
///   当身：额外对随机敌人造成N点伤害X次。
///
/// N 会像普通伤害数字一样随力量/虚弱/易伤实时变化
/// （用 DamageVar.UpdateCardPreview 走和卡面完全相同的结算管线）。
///
/// 如果这张牌本身已经有「当身：」描述，就只追加后面的效果部分，
/// 变成「当身：…… 额外对随机敌人造成N点伤害X次。」
///
/// 注意：CardModel 有两个 GetDescriptionForPile 重载，必须显式指定参数类型，
/// 否则 Harmony 会报 Ambiguous match 并中断整个 PatchAll（连带其它补丁失效）。
/// </summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.GetDescriptionForPile),
    new[] { typeof(PileType), typeof(Creature) })]
public static class JinStanceDescriptionPatch
{
    private const string Marker = "额外对随机敌人造成";

    [HarmonyPostfix]
    public static void Postfix(
        CardModel __instance,
        PileType pileType,
        Creature? target,
        ref string __result)
    {
        try
        {
            if (__result == null || __result.Length == 0) return;
            if (__instance.Type != CardType.Attack) return;
            if (__result.Contains(Marker)) return;      // 已经追加过，避免重复

            var owner = __instance.Owner;
            if (owner?.Creature == null) return;

            int stacks = owner.Creature.GetPowerAmount<BladeDrawGuardPower>();
            if (stacks <= 0) return;

            decimal baseDamage = 4m;
            var power = owner.Creature.GetPower<BladeDrawGuardPower>();
            var stanceVar = power?.DynamicVars["StanceDamage"];
            if (stanceVar != null) baseDamage = stanceVar.BaseValue;

            // 走和正常卡面一致的伤害预览管线：吃力量、虚弱、目标易伤等
            // ToHighlightedString 会像 {Damage:diff()} 一样自动给数字上色（变高绿色、变低红色）
            string shownDamageText;
            try
            {
                var preview = new DamageVar(baseDamage, ValueProp.Move);
                preview.UpdateCardPreview(__instance, CardPreviewMode.Normal, target, true);
                shownDamageText = preview.ToHighlightedString(inverse: false);
            }
            catch
            {
                shownDamageText = ((int)baseDamage).ToString();
            }

            // 这张牌是否「自身就有当身效果」
            // 注意：不能靠描述里有没有「当身」两个字判断
            //（虚空刃雪风的「热气值50+当身」只是触发条件，不算独立当身词条）
            // 真正有当身效果的攻击牌需要显式登记在这里
            bool alreadyHasStance = HasOwnStanceEffect(__instance);

            string prefix = alreadyHasStance ? "" : "当身：";
            __result = __result.TrimEnd() +
                       $"\n{prefix}{Marker}{shownDamageText}点伤害{stacks}次。";
        }
        catch
        {
            // 描述渲染失败不应该影响游戏
        }
    }

    /// <summary>
    /// 卡牌自身是否已经有独立的「当身：」效果。
    /// 只有真正写了「当身 → 效果」的牌才算；
    /// 像虚空刃雪风那样把当身当触发条件的，不算。
    /// 目前攻击牌里没有这类牌，需要时把卡牌 ID 加进来即可。
    /// </summary>
    private static readonly HashSet<string> CardsWithOwnStance = new(StringComparer.OrdinalIgnoreCase)
    {
        // 例："JINMOD-THROW_BREAK"
    };

    private static bool HasOwnStanceEffect(CardModel card)
    {
        return CardsWithOwnStance.Contains(card.Id.Entry);
    }
}
