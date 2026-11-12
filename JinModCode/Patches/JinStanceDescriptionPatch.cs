using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 玩家身上有 X 层「拔刀格挡」时，给所有**攻击牌**的卡面描述注入当身效果。
///
/// 三条规则（按卡面文本里「当身」被括号包裹的层级判断）：
///
///   ① 完全没有「当身」词条
///      → 在原描述末尾追加 ：。（当身：对随机敌人造成N点伤害X次）
///
///   ② 有「当身：」且它没被别的词条（热气值 / 超载）的括号包住（层级 = 1）
///      ②-a 这个词条本身就是拔刀格挡那种写法（当身：对随机敌人造成N点伤害Y次）
///           → 把次数改成 Y + X
///      ②-b 这个词条是卡牌自己的当身效果（当身：造成6点伤害）
///           → 在这个括号里、原来效果的后面补：。对随机敌人造成N点伤害X次
///
///   ③ 有「当身」但全都被别的词的括号包着（例如虚空刃雪风）
///      → 按 ① 的方式在末尾补一条独立词条
///
/// N 走和卡面完全一致的伤害预览（吃力量 / 虚弱 / 目标易伤，数字会自动变绿变红）。
/// 注意：CardModel.GetDescriptionForPile 有两个重载，必须显式写参数类型，
/// 否则 Harmony 会 Ambiguous match 并中断整个 PatchAll。
/// </summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.GetDescriptionForPile),
    new[] { typeof(PileType), typeof(Creature) })]
public static class JinStanceDescriptionPatch
{
    private const string StanceKey = "当身：";
    private const string BladeMarker = "对随机敌人造成";

    /// <summary>②-a 用：文本里已经存在的「当身：对随机敌人造成…N次）」。</summary>
    private static readonly Regex ExistingBladeClause = new(
        @"当身：对随机敌人造成.*?(\d+)次）", RegexOptions.Compiled);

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
            if (__instance.Type != CardType.Attack) return;

            var owner = __instance.Owner;
            if (owner?.Creature == null) return;

            int stacks = owner.Creature.GetPowerAmount<BladeDrawGuardPower>();
            if (stacks <= 0) return;

            // 拔刀格挡打出的那份伤害（默认 4），走和卡面一致的预览管线
            decimal baseDamage = 4m;
            var power = owner.Creature.GetPower<BladeDrawGuardPower>();
            var stanceVar = power?.DynamicVars["StanceDamage"];
            if (stanceVar != null) baseDamage = stanceVar.BaseValue;

            string damageText;
            try
            {
                var preview = new DamageVar(baseDamage, ValueProp.Move);
                preview.UpdateCardPreview(__instance, CardPreviewMode.Normal, target, true);
                damageText = preview.ToHighlightedString(inverse: false);
            }
            catch
            {
                damageText = ((int)baseDamage).ToString();
            }

            FindStanceClause(__result, out int clauseStart, out int clauseEnd, out int depth);

            if (clauseStart < 0)
            {
                // ① 完全没有当身词条
                __result = AppendBladeClause(__result, damageText, stacks);
                return;
            }

            if (depth > 1)
            {
                // ③ 当身被别的词条包着 → 在末尾补一条独立词条
                __result = AppendBladeClause(__result, damageText, stacks);
                return;
            }

            // ② 有独立的当身词条
            string clause = __result.Substring(clauseStart, clauseEnd - clauseStart);

            var m = ExistingBladeClause.Match(clause);
            if (m.Success)
            {
                // ②-a 已经是拔刀格挡词条 → 次数改成 y + x
                if (int.TryParse(m.Groups[1].Value, out int already))
                {
                    string replaced = clause[..m.Groups[1].Index]
                                      + (already + stacks)
                                      + clause[(m.Groups[1].Index + m.Groups[1].Length)..];
                    __result = __result[..clauseStart] + replaced + __result[clauseEnd..];
                }
                return;
            }

            // ②-b 卡牌自己的当身效果 → 在这个括号里补一段
            if (clauseEnd > clauseStart && __result[clauseEnd - 1] == '）')
            {
                int insertAt = clauseEnd - 1;
                string addition = $"。{BladeMarker}{damageText}点伤害{stacks}次";
                __result = __result[..insertAt] + addition + __result[insertAt..];
            }
            else
            {
                // 没带括号的当身（旧文本）：退化成末尾补词条，至少不丢效果
                __result = AppendBladeClause(__result, damageText, stacks);
            }
        }
        catch
        {
            // 描述渲染失败不应该影响游戏
        }
    }

    /// <summary>
    /// 在描述末尾补一条独立当身词条：（当身：对随机敌人造成N点伤害X次）
    /// 卡面文本本身都以「。」结尾，所以这里**不再补句号**，否则会变成「。。（当身…」。
    /// </summary>
    private static string AppendBladeClause(string text, string damageText, int stacks)
    {
        if (text.Contains("（" + StanceKey + BladeMarker)) return text;   // 已经补过

        string body = text.TrimEnd();
        return body + $"（{StanceKey}{BladeMarker}{damageText}点伤害{stacks}次）";
    }

    /// <summary>
    /// 找「当身：」出现的位置，并算出它所在的括号层级：
    ///   没找到        → start = -1
    ///   层级 1        → 独立词条（外层只套着一层括号）
    ///   层级 ≥ 2      → 被热气值 / 超载之类的词条包住了
    /// start/end 是「当身：」到它所在括号的收尾「）」之后一位的范围。
    /// </summary>
    private static void FindStanceClause(string text, out int start, out int end, out int depth)
    {
        start = -1;
        end = -1;
        depth = 0;

        int bestDepth = int.MaxValue;
        int bestStart = -1;
        int d = 0;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '（' || c == '(') { d++; continue; }
            if (c == '）' || c == ')') { if (d > 0) d--; continue; }

            if (i + StanceKey.Length <= text.Length
                && string.CompareOrdinal(text, i, StanceKey, 0, StanceKey.Length) == 0
                && d < bestDepth)
            {
                bestDepth = d;
                bestStart = i;
            }
        }

        if (bestStart < 0) return;

        start = bestStart;
        depth = bestDepth;

        // 从「当身：」往前找它所属括号的收尾
        int level = depth;
        for (int i = bestStart; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '（' || c == '(') level++;
            else if (c == '）' || c == ')')
            {
                level--;
                if (level < depth)
                {
                    end = i + 1;
                    return;
                }
            }
        }

        end = text.Length;
    }
}
