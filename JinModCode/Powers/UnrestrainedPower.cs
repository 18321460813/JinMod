using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 自如的能力：当你打出手牌时，若其在手中的位置和本回合打出的上一张牌相同，抽 1 张牌。
/// 多层时每层各抽 1 张（Amount = 层数）。
///
/// 连段判定由 ComboPositionMechanics 计算（手动出牌且 PlayIndex == 0 才触发；
/// 自动打出的牌没有手牌位置，会打断连段）。
/// </summary>
public class UnrestrainedPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Player == null) return;
        if (cardPlay.Player != Owner.Player) return;
        if (!ComboPositionMechanics.IsCombo(cardPlay)) return;

        Flash();
        await CardPileCmd.Draw(choiceContext, Amount, Owner.Player);
    }
}
