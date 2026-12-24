using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// Jin斩波。1 费攻击，稀有，保留。
/// 对所有敌人造成 5(7) 点伤害。所有敌人在本回合失去 5(7) 点力量。
///
/// 参考原版「星灭」（DyingStar）：全体伤害 + 给每个敌人挂「本回合失力」。
/// 失力沿用游戏自带的临时力量机制（同「吹雪」的 BlizzardPower），回合结束自动恢复。
/// </summary>
public class JinSlashWave : JinModCard
{
    public JinSlashWave() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5m, ValueProp.Move),
        new DynamicVar("StrengthLoss", 5m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null) return;

        // 1. 全体伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .Execute(choiceContext);

        // 2. 所有敌人本回合失去力量
        foreach (var enemy in CombatState.Enemies.Where(e => !e.IsDead).ToList())
        {
            await PowerCmd.Apply<JinSlashWavePower>(
                choiceContext,
                enemy,
                DynamicVars["StrengthLoss"].BaseValue,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);              // 5 → 7
        DynamicVars["StrengthLoss"].UpgradeValueBy(2m);     // 5 → 7
    }
}
