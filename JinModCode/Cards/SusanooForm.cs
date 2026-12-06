using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 须佐形态。3 费能力，稀有。虚无。
/// 在你的回合开始时，将 1 张「须佐单元」加入你的手牌。
/// 在你的回合结束时，如果本回合没有敌人死亡，失去 1 点生命。
/// 升级：去掉虚无。
/// </summary>
public class SusanooForm : JinModCard
{
    public SusanooForm() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    // 悬浮时把「须佐单元」这张牌本身弹出来（和原版「无尽刀刃」悬浮弹小刀一样）
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<SusanooUnit>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SusanooFormPower>(1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 入场演出：琴恩播超载动作 + 同一位置的白面残影
        try { JinAnimatedBody.Active?.PlaySusanooForm(); } catch { }

        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);

        await PowerCmd.Apply<SusanooFormPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SusanooFormPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 升级：去掉虚无
        RemoveKeyword(CardKeyword.Ethereal);
    }
}
