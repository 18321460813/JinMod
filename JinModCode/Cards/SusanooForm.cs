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
/// 每当你使用攻击牌时，触发超载和热气值效果且不消耗热气值。
/// 升级：去掉虚无。
///
/// 实现上没有逐张牌改逻辑，而是改了两个判定入口：
///   · OverloadMechanics.IsOverloaded → 形态期间返回 true（视觉也按超载处理）
///   · HeatMechanics.TrySpendHeat    → 形态期间攻击牌直接返回 true 且不扣热气
/// 所以以后新增的「超载：」「热气值N：」牌会自动吃到这个形态的加成。
/// </summary>
public class SusanooForm : JinModCard
{
    public SusanooForm() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [OverloadMechanics.CreateTip(), HeatMechanics.CreateTip()];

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
        RemoveKeyword(CardKeyword.Ethereal);
    }
}
