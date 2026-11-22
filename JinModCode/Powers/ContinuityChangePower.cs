using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using JinMod.JinModCode.Rewards;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 连续变换的状态：战斗结束时，按层数各加一个「变化一张牌」的战斗奖励。
///
/// 和原版「禁忌魔典」（ForbiddenGrimoirePower）是同一套写法：
/// AfterCombatEnd 里让房间额外塞一个 Reward，玩家在结算界面自己点。
/// </summary>
public class ContinuityChangePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner.Player is not { } player) return Task.CompletedTask;

        for (int i = 0; i < Amount; i++)
        {
            room.AddExtraReward(player, new JinTransformCardReward(player));
        }

        return Task.CompletedTask;
    }
}
