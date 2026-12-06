using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 无限火力。1 费能力，稀有。
/// 每当你花费热气值时，获得 1 点能量。升级：获得**固有**（没升级就没有）。
///
/// 触发点挂在 HeatMechanics.TrySpendHeat（热气值消耗的唯一出口）上，
/// 所以所有「热气值N：」牌的消耗都能吃到；须佐形态期间「不消耗热气」的那部分不触发（因为没扣）。
/// 只「获得热气」不触发。
/// </summary>
public class InfiniteFirepower : JinModCard
{
    public InfiniteFirepower() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HeatMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<InfiniteFirepowerPower>(
            choiceContext, Owner.Creature, DynamicVars["Energy"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 升级：获得固有
        AddKeyword(CardKeyword.Innate);
    }
}
