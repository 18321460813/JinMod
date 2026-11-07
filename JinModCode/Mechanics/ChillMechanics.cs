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

        var applied = await PowerCmd.Apply<ChillPower>(choiceContext, target, layers, applier, source);

        // 被人工制品等抵消 → 不算「给予过冰寒」
        if (applied == null) return;

        // 累计施加量（冰翼月鸣用来算额外伤害次数）
        await PowerCmd.Apply<ChillAppliedTotalPower>(choiceContext, target, layers, applier, source, silent: true);

        if (applier is not { IsPlayer: true }) return;

        // 本回合标记
        await PowerCmd.Apply<ChillGivenThisTurnPower>(choiceContext, applier, 1m, applier, source, silent: true);

        // 裂冰：每给予一次冰寒，就从弃牌堆回到手牌
        if (applier.Player != null)
        {
            await ShatterIce.ReturnFromDiscard(choiceContext, applier.Player);
        }
    }

    /// <summary>当前该敌人的冰寒阈值（初始 2，每次转化后 +1）。</summary>
    public static int GetThreshold(Creature target)
        => 2 + target.GetPowerAmount<ChillStagePower>();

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