using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 拔刀格挡。1 费能力，罕见。
/// 令所有攻击牌获得「当身：额外对随机敌人造成 4 点伤害 1 次」。
/// 打出多张时次数叠加（4 点伤害 X 次），而不是把伤害叠成 4X。
/// 升级：获得「固有」。
/// </summary>
public class BladeDrawGuard : JinModCard
{
    public BladeDrawGuard() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [StanceMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var power = await PowerCmd.Apply<BladeDrawGuardPower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);

        power?.SetDamage(DynamicVars.Damage.BaseValue);
    }

    protected override void OnUpgrade()
    {
        // 升级：获得固有（伤害固定 4，费用固定 1）
        AddKeyword(CardKeyword.Innate);
    }
}
