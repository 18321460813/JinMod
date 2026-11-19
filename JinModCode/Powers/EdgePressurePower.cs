using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 版边压制的状态（参考原版「暗淡蓝点」PaleBlueDotPower 的写法）。
///
///   · 每回合自己打出第 3 张攻击牌时触发一次
///   · 触发后给一个隐藏的「下回合能量」状态，到下个回合开始结算能量
///   · 每回合可以触发一次（回合开始重置）
///
/// 攻击牌计数用战斗历史（CardPlaysFinished + HappenedThisTurn），
/// 所以打出这张能力**之前**本回合已经打过的攻击牌也算进去。
/// </summary>
public class EdgePressurePower : JinModPower
{
    private const string ThresholdKey = "CardPlay";
    private const int ThresholdValue = 3;

    private bool _activatedThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>状态栏显示「还差几张攻击牌」。</summary>
    public override int DisplayAmount => Math.Max(0, ThresholdValue - AttacksPlayedThisTurn);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(ThresholdKey, ThresholdValue)];

    private int AttacksPlayedThisTurn
    {
        get
        {
            if (Owner.CombatState == null || Owner.Player == null) return 0;

            return CombatManager.Instance.History.CardPlaysFinished.Count(
                e => e.HappenedThisTurn(Owner.CombatState)
                     && e.CardPlay.Player == Owner.Player
                     && e.CardPlay.Card.Type == CardType.Attack);
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player) return;
        if (_activatedThisTurn) return;

        InvokeDisplayAmountChanged();
        if (AttacksPlayedThisTurn < ThresholdValue) return;

        _activatedThisTurn = true;
        Flash();
        await PowerCmd.Apply<NextTurnEnergyPower>(choiceContext, Owner, Amount, Owner, null);
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            _activatedThisTurn = false;
            InvokeDisplayAmountChanged();
        }

        return Task.CompletedTask;
    }
}
