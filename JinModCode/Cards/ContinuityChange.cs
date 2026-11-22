using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 连续变换。2(1) 费能力，先古。
/// 在战斗结束时，你可以从你的牌组中选一张牌变化。
///
/// 实现和原版「禁忌魔典」一致：打出一张能力，挂一个状态；
/// 状态在 AfterCombatEnd 里往战斗奖励里塞「变化一张牌」的选项。
/// </summary>
public class ContinuityChange : JinModCard
{
    public ContinuityChange() : base(2, CardType.Power, CardRarity.Ancient, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ContinuityChangePower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
