using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 活性状态。1 费技能，稀有。
/// 获得 2(3) × 本场战斗中所打出攻击牌数 的活力。
///
/// 攻击牌数从战斗历史里数（同一套写法见「版边压制」的 EdgePressurePower），
/// 所以统计的是整场战斗、包括这张牌之前打出的所有攻击牌。
/// </summary>
public class ActiveState : JinModCard
{
    private const string MultiplierKey = "Multiplier";

    public ActiveState() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<VigorPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(MultiplierKey, 2m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int attacksPlayed = CountAttacksPlayedThisCombat();

        int vigor = (int)DynamicVars[MultiplierKey].BaseValue * attacksPlayed;
        if (vigor <= 0) return;

        await PowerCmd.Apply<VigorPower>(
            choiceContext, Owner.Creature, vigor, Owner.Creature, this);

        MainFile.Logger.Info(
            $"[JinMod] 活性状态：本场已打出 {attacksPlayed} 张攻击牌 → 获得 {vigor} 点活力");
    }

    /// <summary>本场战斗里该玩家打出的攻击牌数（卡面实时描述也用它）。</summary>
    public int CountAttacksPlayedThisCombat()
    {
        try
        {
            CombatHistory? history = CombatManager.Instance?.History;
            if (history == null) return 0;

            Player? player = Owner;
            return history.CardPlaysFinished.Count(
                e => e.CardPlay.Card.Owner == player
                     && e.CardPlay.Card.Type == CardType.Attack);
        }
        catch
        {
            return 0;
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars[MultiplierKey].UpgradeValueBy(1m);
    }
}
