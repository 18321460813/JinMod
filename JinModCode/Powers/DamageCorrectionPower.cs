using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 伤害修正的负面效果：每打出一张牌，失去 1 点力量。
/// 返还由 DamageCorrectionRestorePower（正面 buff）负责，二者成对出现。
/// </summary>
public class DamageCorrectionPower : JinModPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 只统计自己打出的牌
        if (cardPlay.Card.Owner != Owner.Player) return;

        Flash();

        // 本回合失去 1 点力量
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, -1m, Applier, null, silent: true);

        // 同时在「回合结束返还」的 buff 上叠 1 层
        await PowerCmd.Apply<DamageCorrectionRestorePower>(choiceContext, Owner, 1m, Applier, null, silent: true);
    }
}
