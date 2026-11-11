using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 虚空刃雪风。3(2) 费，稀有攻击，消耗。
///
/// 热气值50：消耗 50 点热气值，获得 1 层无实体。
/// 热气值50 + 当身：额外对所有敌人造成 15 点伤害。
/// 热气值50 + 当身 + 超载：额外对所有敌人造成 1 点伤害 4 次。
///
/// 热气值不足时整张牌不产生任何效果，也不播任何动作（这是设计上「热值门槛」的含义）。
/// 热气足够但场上没有攻击意图（没触发当身）时，只播 8 帧的普通版出招，不结算伤害。
/// </summary>
public class VoidSnowstorm : JinModCard
{
    private const int HeatCost = 50;
    private const decimal BigDamage = 15m;
    private const decimal SmallDamage = 1m;
    private const int SmallHits = 4;

    public VoidSnowstorm() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // 用变量而不是写死数字，卡面才会随力量/易伤变色（和普通伤害一样）
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar("BigDamage", BigDamage, ValueProp.Move),
        new DamageVar("SmallDamage", SmallDamage, ValueProp.Move),
        new DynamicVar("SmallHits", SmallHits),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 出牌瞬间就判定好要不要起手，并且立刻摆架势。
        // 不能等热气 / 无实体结算完再动，否则出完牌到起手之间会有一段空档。
        bool stance = StanceMechanics.IsActive(CombatState);
        bool enoughHeat = HeatMechanics.GetHeat(Owner.Creature) >= HeatCost;
        Task? windup = null;
        if (stance && enoughHeat)
        {
            try
            {
                JinAnimatedBody.Active?.CaptureHome();
                JinAnimatedBody.Active?.PlayVoidSnowstormParry();
                // 架势和怪物出手同帧开始：这里就放，不等热气/无实体结算
                windup = JinCinematics.BeginMonsterWindup(CombatState);
            }
            catch { }
        }

        // 热气值不足：效果不结算，也不播任何动作（连普通版 8 帧都不播）
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this))
        {
            MainFile.Logger.Info("[JinMod] 虚空刃雪风：热气值不足，不播动画、不结算效果");
            return;
        }

        // 无实体
        await PowerCmd.Apply<IntangiblePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        // 热气足够、但场上没有攻击意图（没触发当身）：只播 8 帧的雪风动作，不追加伤害
        if (!stance)
        {
            MainFile.Logger.Info("[JinMod] 虚空刃雪风：未触发当身，播普通版动作");
            PlayPlainVoidSnowstorm();
            return;
        }

        // 「穿过怪物」那一刻才结算伤害：把整段伤害包成回调交给演出，
        // 琴恩跑到怪物身上时同时掉血，而不是等整套动作播完再打。
        async Task Strike()
        {
            // 这一瞬间的通用轻攻击要让位，别把飞身斩顶掉
            try { JinAnimatedBody.Active?.SuppressGenericAttack(1.2f); } catch { }

            await DamageCmd.Attack(DynamicVars["BigDamage"].BaseValue)
                .FromCard(this, cardPlay)
                .TargetingAllOpponents(CombatState!)
                .Execute(choiceContext);

            if (!OverloadMechanics.IsOverloaded(Owner.Creature)) return;

            int hits = (int)DynamicVars["SmallHits"].BaseValue;
            for (int i = 0; i < hits; i++)
            {
                await DamageCmd.Attack(DynamicVars["SmallDamage"].BaseValue)
                    .FromCard(this, cardPlay)
                    .TargetingAllOpponents(CombatState!)
                    .Execute(choiceContext);
            }
        }

        // 触发当身：架势 → 怪物出手（同时开始）→ 冲到最右敌人右侧的瞬间结算伤害 → 收招 → 瞬移回原位
        await JinCinematics.PlayVoidSnowstormStanceAsync(Owner.Creature, CombatState, Strike,
            parryAlreadyPlaying: true, windup: windup);
    }

    /// <summary>普通版出招（8 帧，没有位移也没伤害）。播不出来也只记日志，绝不影响结算。</summary>
    private static void PlayPlainVoidSnowstorm()
    {
        try
        {
            JinAnimatedBody.Active?.PlayVoidSnowstorm();
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 普通版动作播放失败：{e.Message}");
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
