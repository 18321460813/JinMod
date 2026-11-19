using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 「下回合开始时获得 N 点能量」的隐藏状态。
/// 由版边压制等牌挂上，到玩家下个回合开始时兑现并自己消失。
/// </summary>
public class NextTurnEnergyPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        if (Amount <= 0) return;

        Flash();
        await PlayerCmd.GainEnergy(Amount, Owner.Player);
        await PowerCmd.Remove(this);
    }
}
