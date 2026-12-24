using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Cards;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 冰墙（升级版）的状态：和 IceWallPower 一样每回合开始层数 -1，
/// 但给的是「冰花+」而不是「冰花」。
///
/// 普通冰墙与升级冰墙可以混合打出，所以拆成两个能力分别记层数。
/// </summary>
public class IceWallPlusPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<IceBlossom>(true)];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        if (Amount <= 0) return;

        Flash();

        // 先给牌，再减层（减到 0 时能力会被移除，牌已经到手）
        await JinCards.AddToHand<IceBlossom>(choiceContext, player, upgraded: true);
        await PowerCmd.ModifyAmount(choiceContext, this, -1m, Owner, null, silent: true);
    }
}
