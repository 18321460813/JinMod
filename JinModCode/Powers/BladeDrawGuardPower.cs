using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 拔刀格挡赋予的能力：你的攻击牌获得「当身：对随机敌人造成 N 点伤害」。
///
/// 当身是全局条件（存在敌人意图为攻击），所以这里在每次出牌后检查：
/// 打出的是一张攻击牌、且当身条件成立 → 对随机敌人造成伤害。
/// </summary>
public class BladeDrawGuardPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar("StanceDamage", 4m, ValueProp.Move)];

    /// <summary>由施加它的卡牌写入（升级后是 6）。</summary>
    public void SetDamage(decimal value)
    {
        var v = DynamicVars["StanceDamage"];
        if (v != null) v.BaseValue = value;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 自己那张牌不重复触发
        if (cardPlay.Card == null) return;
        if (cardPlay.Card.Type != CardType.Attack) return;
        if (!StanceMechanics.IsActive(Owner.CombatState)) return;

        if (Owner.CombatState == null) return;

        decimal damage = DynamicVars["StanceDamage"].BaseValue;

        Flash();
        await DamageCmd.Attack(damage)
            .FromCard(cardPlay.Card, cardPlay)
            .TargetingRandomOpponents(Owner.CombatState)
            .Unpowered()          // 不吃力量等增幅（类似群蛇形态）
            .Execute(choiceContext);
    }
}
