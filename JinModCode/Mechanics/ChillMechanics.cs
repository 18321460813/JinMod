using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Cards;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 冰寒机制的入口。转化规则写在 ChillPower.AfterPowerAmountChanged 里。
///
/// 这里额外处理两件「给予冰寒时的全局联动」：
/// 1. 给玩家挂上「本回合给予过冰寒」的隐藏标记（突晶击等牌用）
/// 2. 把弃牌堆里的「裂冰」放回手牌
/// </summary>
public static class ChillMechanics
{
    public static async Task GainChill(
        PlayerChoiceContext choiceContext,
        Creature target,
        int layers,
        Creature? applier = null,
        CardModel? source = null)
    {
        if (layers <= 0) return;

        // PowerCmd.Apply 在「被人工制品抵消」时仍会返回非 null，
        // 所以不能只看返回值，要比较施加前后的实际状态。
        // 冰寒会在达到阈值时转化为冻结并清零，所以除了冰寒层数，
        // 还要看转化阶段（ChillStagePower）有没有增加。
        int beforeChill = target.GetPowerAmount<ChillPower>();
        int beforeStage = target.GetPowerAmount<ChillStagePower>();

        var applied = await PowerCmd.Apply<ChillPower>(choiceContext, target, layers, applier, source);

        // 完全无法接收能力（免疫 / 战斗结束）
        if (applied == null) return;

        int afterChill = target.GetPowerAmount<ChillPower>();
        int afterStage = target.GetPowerAmount<ChillStagePower>();

        // 冰寒层数增加了（正常施加），或转化阶段提高了（这次施加触发了冻结）
        bool reallyApplied = afterChill > beforeChill || afterStage > beforeStage;

        // 被人工制品等抵消 → 什么都不算，后续副作用全部跳过
        if (!reallyApplied)
        {
            MainFile.Logger.Info(
                $"[JinMod] 冰寒被抵消（{target.Name}），不触发裂冰/计数/本回合标记");
            return;
        }

        // 累计施加量（冰翼月鸣用来算额外伤害次数）
        await PowerCmd.Apply<ChillAppliedTotalPower>(choiceContext, target, layers, applier, source, silent: true);

        if (applier is not { IsPlayer: true }) return;

        // 本回合标记
        await PowerCmd.Apply<ChillGivenThisTurnPower>(choiceContext, applier, 1m, applier, source, silent: true);

        // 裂冰：每给予一次冰寒，就从任意牌堆（抽牌/弃牌/消耗）回到手牌
        if (applier.Player != null)
        {
            await ShatterIce.ReturnToHand(choiceContext, applier.Player);
        }
    }

    /// <summary>
    /// 联机人数（单人 = 1）。多人时冻结阈值整体放大，避免多人叠加冰寒过强。
    /// </summary>
    public static int PlayerCount(Creature target)
    {
        try
        {
            return Math.Max(1, target.CombatState?.Players.Count ?? 1);
        }
        catch
        {
            return 1;
        }
    }

    /// <summary>基础阈值 = 2 × 人数（单人 2，4 人 8）。</summary>
    public static int BaseThreshold(Creature target) => 2 * PlayerCount(target);

    /// <summary>每次冻结后阈值增量 = 人数（单人 +1，4 人 +4）。</summary>
    public static int StepPerFreeze(Creature target) => PlayerCount(target);

    /// <summary>
    /// 当前该敌人的冰寒阈值。
    /// 单人：2 → 3 → 4 …；4 人：8 → 12 → 16 …
    /// </summary>
    public static int GetThreshold(Creature target)
        => BaseThreshold(target) + StepPerFreeze(target) * target.GetPowerAmount<ChillStagePower>();

    /// <summary>
    /// 把「阈值」同步进冰寒能力的卡面变量。
    ///
    /// 冰寒的悬浮说明读的是 ChillPower 的 Threshold 变量，而阈值实际存在隐藏的
    /// ChillStagePower 上。任何改动阶段层数的行为（转化 +1、快速取消归零、
    /// 控制台指令）都必须调一次这里，否则状态栏会继续显示旧阈值。
    /// </summary>
    public static void SyncThreshold(Creature target)
    {
        var chill = target.GetPower<ChillPower>();
        var thresholdVar = chill?.DynamicVars["Threshold"];
        if (thresholdVar != null)
        {
            thresholdVar.BaseValue = GetThreshold(target);
        }
    }

    /// <summary>
    /// 卡牌悬浮时显示的「冰寒」关键词说明（对应 localization/<lang>/static_hover_tips.json）。
    /// </summary>
    public static IHoverTip CreateTip()
    {
        return new HoverTip(
            new LocString("static_hover_tips", "JINMOD_CHILL.title"),
            new LocString("static_hover_tips", "JINMOD_CHILL.description"));
    }
}