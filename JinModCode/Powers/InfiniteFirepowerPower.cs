using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 无限火力的状态：每当你花费热气值时，获得 Amount 点能量。
///
/// 触发点在 <c>HeatMechanics.TrySpendHeat</c>（热气值消耗的唯一出口），
/// 由它主动调用 <see cref="OnHeatSpent"/>，所以：
///   · 所有「热气值N：」牌的消耗都会触发
///   · 只「获得热气」不触发
///   · 须佐形态「不消耗热气」那段不触发（压根没扣）
/// </summary>
public class InfiniteFirepowerPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>热气值被消耗后调用一次。</summary>
    public async Task OnHeatSpent(PlayerChoiceContext choiceContext)
    {
        if (Owner.Player is not { } player) return;

        Flash();
        await PlayerCmd.GainEnergy(Amount, player);
    }
}
