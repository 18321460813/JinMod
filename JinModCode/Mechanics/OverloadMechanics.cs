using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 超载状态的入口与查询。
/// </summary>
public static class OverloadMechanics
{
    /// <summary>
    /// 当前是否处于超载状态（卡牌的「超载：」效果用它判断）。
    /// 须佐形态期间也返回 true：形态把「超载：」段落改成无条件触发，
    /// 视觉上（蓝色残影、虚空刃雪风的过载版演出）同样按超载处理。
    /// </summary>
    public static bool IsOverloaded(Creature creature)
        => creature.HasPower<OverloadPower>() || creature.HasPower<SusanooFormPower>();

    /// <summary>
    /// 进入超载：已有超载时只叠加回合数，不重复给力量；
    /// 首次进入时获得 +2 力量（结束时由 OverloadPower 归还）。
    /// </summary>
    public static async Task Enter(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int turns,
        CardModel? source = null)
    {
        if (turns <= 0) return;

        bool already = owner.HasPower<OverloadPower>();

        await PowerCmd.Apply<OverloadPower>(choiceContext, owner, turns, owner, source);

        if (!already)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, owner, 2m, owner, source);
        }
    }

    /// <summary>
    /// 主动结束超载：归还进入时获得的 2 点力量，然后清空超载回合数。
    /// </summary>
    public static async Task End(
        PlayerChoiceContext choiceContext,
        Creature owner,
        CardModel? source = null)
    {
        var overload = owner.GetPower<OverloadPower>();
        if (overload == null) return;

        var strength = owner.GetPower<StrengthPower>();
        if (strength != null)
        {
            await PowerCmd.ModifyAmount(choiceContext, strength, -2m, owner, source, silent: true);
        }

        await PowerCmd.ModifyAmount(choiceContext, overload, -overload.Amount, owner, source, silent: true);
    }

    /// <summary>
    /// 卡牌悬浮时显示的「超载」关键词说明（对应 localization/<lang>/static_hover_tips.json）。
    /// </summary>
    public static IHoverTip CreateTip()
    {
        return new HoverTip(
            new LocString("static_hover_tips", "JINMOD_OVERLOAD.title"),
            new LocString("static_hover_tips", "JINMOD_OVERLOAD.description"));
    }
}