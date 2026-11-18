using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 重复冻结。X 费技能，稀有。
/// 给予 X（升级后 X+1）层冰寒。
///
/// X 的取值用 CardModel.ResolveEnergyXValue()（会吃到奇美拉之类的 X 修正）。
/// </summary>
public class RepeatedFreeze : JinModCard
{
    public RepeatedFreeze() : base(0, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        int layers = ResolveEnergyXValue() + (IsUpgraded ? 1 : 0);
        if (layers <= 0) return;

        await ChillMechanics.GainChill(choiceContext, cardPlay.Target, layers, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 升级效果就是「+1 层」，写在 OnPlay 里，这里不需要改数值
    }
}
