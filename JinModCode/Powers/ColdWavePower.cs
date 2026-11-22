using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 寒潮的状态：每当你给予冰寒时，对所有敌人造成 Amount 点伤害。
///
/// 监听方式和酷寒（BitterColdPower）、无限火力（InfiniteFirepowerPower）一致：
/// 盯住 ChillPower 的层数增加。被人工制品抵消时层数不会增加，所以自然不触发。
/// </summary>
public class ColdWavePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6m, ValueProp.Move)];

    /// <summary>由施加它的卡牌写入（6 或 8）。</summary>
    public void SetDamage(decimal value)
    {
        var v = DynamicVars["Damage"];
        if (v != null) v.BaseValue = value;
    }

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is not ChillPower) return;
        if (amount <= 0) return;
        if (power.Owner == Owner) return;          // 自己身上加冰寒不算
        if (power.Owner.IsDead) return;
        if (applier != Owner) return;              // 只算「你」给予的
        if (Owner.CombatState == null) return;

        Flash();

        decimal damage = DynamicVars["Damage"].BaseValue;
        if (damage <= 0) return;

        // 参考原版「群蛇形态」：用 Unpowered 伤害，不吃力量/易伤等任何加成
        foreach (Creature enemy in Owner.CombatState.HittableEnemies.ToList())
        {
            if (enemy.IsDead) continue;
            await CreatureCmd.Damage(choiceContext, enemy, damage, ValueProp.Unpowered, Owner);
        }
    }
}
