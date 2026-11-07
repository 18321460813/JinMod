using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 酷寒：当一名敌人被冻结时，给予所有敌人 1(2) 层易伤。
/// 监听能力层数变化，只要被施加的是冻结（FreezePower），就对全体敌人挂易伤。
/// </summary>
public class BitterColdPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(1m)];

    public void SetLayers(decimal value)
    {
        var v = DynamicVars["VulnerablePower"];
        if (v != null) v.BaseValue = value;
    }

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        // 只关心「敌人被冻结」这一个事件
        if (power is not FreezePower) return;
        if (amount <= 0) return;
        if (power.Owner == Owner) return;            // 自己这边被冻结不算
        if (Owner.CombatState == null) return;

        var enemies = Owner.CombatState.Enemies.Where(e => !e.IsDead).ToList();
        if (enemies.Count == 0) return;

        Flash();
        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            enemies,
            DynamicVars["VulnerablePower"].BaseValue,
            Owner,
            null);
    }
}
