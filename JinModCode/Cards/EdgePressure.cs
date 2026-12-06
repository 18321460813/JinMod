using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 版边压制。1(0) 费能力，罕见。
/// 如果你在一回合内打出了大于等于 3 张攻击牌，在下个回合开始时获得 1 点能量。
///
/// 「大于等于 3 张攻击牌」用战斗历史统计，包含打出这张能力之前本回合已经打出的攻击牌。
/// 每回合可以触发一次（多张版边压制会叠加下回合的能量）。
/// </summary>
public class EdgePressure : JinModCard
{
    private const string EnergyKey = "Energy";

    public EdgePressure() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        // 能量必须用 EnergyVar：卡面 {Energy:energyIcons()} 只认 EnergyVar / 数值，
        // 用普通 DynamicVar 会抛 LocException，整段描述退回原文（会露出占位符）。
        [new DynamicVar("CardPlay", 3m), new EnergyVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<EdgePressurePower>(
            choiceContext, Owner.Creature, DynamicVars[EnergyKey].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 升级只降费（1 → 0），能量固定 1 点
        EnergyCost.UpgradeBy(-1);
    }
}
