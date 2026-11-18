using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Cards;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 冰墙的状态（参考故障机器人的「引雷针」）。
///
///   · 每打出 1 张冰墙，本能力层数 +1
///   · 每回合开始时：层数 &gt; 0 → 层数 -1，并添加 1 张「冰花」到手牌
///   · 层数减到 0 时能力自动消失
///
/// 所以「打两张冰墙」= 接下来两个回合各拿一张冰花。
/// </summary>
public class IceWallPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<IceBlossom>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        if (Amount <= 0) return;

        Flash();

        // 先给牌，再减层（减到 0 时能力会被移除，牌已经到手）
        await JinCards.AddToHand<IceBlossom>(choiceContext, player);
        await PowerCmd.ModifyAmount(choiceContext, this, -1m, Owner, null, silent: true);
    }
}
