using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 自如。2(1) 费能力，稀有。
/// 当你打出手牌时，若其在手中的位置和本回合打出的上一张牌相同，抽 1 张牌。
/// 升级：费用 2 → 1。
///
/// 「连段」位置判定见 ComboPositionMechanics；自动打出的牌没有手牌位置，会打断连段。
/// </summary>
public class Unrestrained : JinModCard
{
    public Unrestrained() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<UnrestrainedPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 2 → 1
        EnergyCost.UpgradeBy(-1);
    }
}
