using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 拔刀格挡赋予的能力：你的攻击牌获得「当身：额外对随机敌人造成 4 点伤害 1 次」。
///
/// 当身是全局条件（存在敌人意图为攻击），所以这里在每次出牌后检查：
/// 打出的是一张攻击牌、且当身条件成立 → 对随机敌人造成伤害。
///
/// 层数 = 额外次数：打出 X 张拔刀格挡，就变成「4 点伤害 X 次」（逐次结算），
/// 而不是「4X 点伤害 1 次」。
/// 伤害类型为 Move（正常攻击伤害），因此吃力量、易伤等增幅。
/// </summary>
public class BladeDrawGuardPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar("StanceDamage", 4m, ValueProp.Move)];

    /// <summary>由施加它的卡牌写入（固定 4）。</summary>
    public void SetDamage(decimal value)
    {
        var v = DynamicVars["StanceDamage"];
        if (v != null) v.BaseValue = value;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == null) return;
        if (cardPlay.Card.Type != CardType.Attack) return;
        if (!StanceMechanics.IsActive(Owner.CombatState)) return;
        if (Owner.CombatState == null) return;

        decimal damage = DynamicVars["StanceDamage"].BaseValue;
        int hits = Math.Max(1, Amount);

        Flash();

        // 逐次结算：每次 4 点，共 X 次（而不是一次 4X 点）
        for (int i = 0; i < hits; i++)
        {
            await DamageCmd.Attack(damage)
                .FromCard(cardPlay.Card, cardPlay)
                .TargetingRandomOpponents(Owner.CombatState)
                .Execute(choiceContext);
        }
    }
}
