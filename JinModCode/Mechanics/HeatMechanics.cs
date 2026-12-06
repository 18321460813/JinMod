using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 热气值的唯一入口。上限 100，超出部分直接丢弃；不跨战斗保留。
/// </summary>
public static class HeatMechanics
{
    public const int MaxHeat = 100;

    public static int GetHeat(Creature creature) => creature.GetPowerAmount<HeatPower>();

    /// <summary>增加热气值（自动截断到上限）。</summary>
    public static async Task GainHeat(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int amount,
        CardModel? source = null)
    {
        if (amount <= 0) return;

        int delta = Math.Min(amount, MaxHeat - GetHeat(owner));
        if (delta <= 0) return;

        await PowerCmd.Apply<HeatPower>(choiceContext, owner, delta, owner, source);
    }

    /// <summary>
    /// 热气值条件：热气值 ≥ cost 时强制消耗 cost 点并返回 true；
    /// 不足时返回 false（牌照样能打，只是不触发后续效果）。
    ///
    /// 须佐形态期间，使用**攻击牌**时无视热气量直接返回 true，且不扣热气。
    /// </summary>
    public static async Task<bool> TrySpendHeat(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int cost,
        CardModel? source = null)
    {
        if (cost <= 0) return true;

        var heat = owner.GetPower<HeatPower>();
        if (heat == null || heat.Amount < cost) return false;

        await PowerCmd.ModifyAmount(choiceContext, heat, -cost, owner, source, silent: true);

        // 「无限火力」：每当你花费热气值时，获得能量
        var firepower = owner.GetPower<InfiniteFirepowerPower>();
        if (firepower != null)
        {
            await firepower.OnHeatSpent(choiceContext);
        }

        return true;
    }

    /// <summary>
    /// 卡牌悬浮时显示的「热气值」关键词说明（对应 localization/<lang>/static_hover_tips.json）。
    /// </summary>
    public static IHoverTip CreateTip()
    {
        return new HoverTip(
            new LocString("static_hover_tips", "JINMOD_HEAT.title"),
            new LocString("static_hover_tips", "JINMOD_HEAT.description"));
    }
}
