using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 炼狱冰夜。3(2) 费技能，稀有，保留，消耗。
/// 热气值100：给予所有敌人 1 层冻结；将所有生命值不大于其最大生命值 1/3 的敌人的生命值变为 0。
/// 升级：费用 3 → 2。
///
/// 两段都在热气值 100 的门槛内（热气不足时连冻结也不给），顺序是「先集体冻结、再斩杀」。
/// </summary>
public class PurgatoryNight : JinModCard
{
    private const int HeatCost = 100;

    public PurgatoryNight() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [FreezeMechanics.CreateTip(), HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;
        if (CombatState == null) return;

        // 效果不在出牌瞬间结算，而是等演出演到收尾快结束的时候（回调里触发）
        async Task Effect()
        {
            // 先给所有敌人 1 层冻结
            foreach (var enemy in CombatState.Enemies.ToList())
            {
                if (enemy.IsDead) continue;

                await PowerCmd.Apply<FreezePower>(
                    choiceContext,
                    enemy,
                    1m,
                    Owner.Creature,
                    this);
            }

            // 再斩杀：生命值不大于其最大生命值的 1/3
            int executed = 0;
            foreach (var enemy in CombatState.Enemies.ToList())
            {
                if (enemy.IsDead) continue;
                if (enemy.CurrentHp * 3 > enemy.MaxHp) continue;

                await CreatureCmd.Kill(enemy);
                executed++;
            }

            // 只要有敌人被斩杀（哪怕只杀了一部分）就震屏：
            // 和原版塔罗牌「审判」走同一套（NBigSlashImpactVfx → NGame.ScreenShake），
            // 但幅度加倍：Strong(40) → TooMuch(80)
            if (executed > 0)
            {
                try
                {
                    NGame.Instance?.ScreenShake(ShakeStrength.TooMuch, ShakeDuration.Short);
                }
                catch (Exception e)
                {
                    MainFile.Logger.Warn($"[JinMod] 炼狱冰夜震屏失败（已忽略）：{e.Message}");
                }
            }
        }

        await JinCinematics.PlayPurgatoryNightAsync(Owner.Creature, CombatState, Effect);
    }

    protected override void OnUpgrade()
    {
        // 3 → 2
        EnergyCost.UpgradeBy(-1);
    }
}
