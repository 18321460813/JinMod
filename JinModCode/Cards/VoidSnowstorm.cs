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
/// 三种模式（热气值 50 是门槛，当身/超载逐级叠加）：
///   热气值50              → 消耗 50 点热气值，获得 1 层无实体
///   热气值50 + 当身        → 再对所有敌人造成 15 点伤害（单向冲刺一闪）
///   热气值50 + 当身 + 超载  → 五闪演出：五段各 1 点（每次穿身结算），
///                            收刀停顿里再补一记 15 点
///
/// 热气值不足时整张牌不产生任何效果，也不播任何动作（这是设计上「热值门槛」的含义）。
/// 热气足够但场上没有攻击意图（没触发当身）时，只播 8 帧的普通版出招，不结算伤害。
/// </summary>
public class VoidSnowstorm : JinModCard
{
    private const int HeatCost = 50;
    private const decimal BigDamage = 15m;
    private const decimal SmallDamage = 1m;
    private const int SmallHits = 5;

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
        bool overloaded = OverloadMechanics.IsOverloaded(Owner.Creature);
        Task? windup = null;
        if (stance && enoughHeat)
        {
            try
            {
                JinAnimatedBody.Active?.CaptureHome();
                // 超载：架势换成五闪那套（jn432 00~02 同一个起手），其余用普通当身架势
                if (overloaded) JinAnimatedBody.Active?.PlayVoidOdStance();
                else JinAnimatedBody.Active?.PlayVoidSnowstormParry();
                // 架势和怪物出手同帧开始：这里就放，不等热气/无实体结算
                windup = JinCinematics.BeginMonsterWindup(CombatState);
            }
            catch { }
        }

        // 热气值不足：效果不结算，也不播任何动作（连普通版 8 帧都不播）
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this))
        {
            MainFile.Logger.Info("[JinMod] 虚空刃雪风：热气值不足，不播动画、不结算效果");
            // 起手是在判定热气之前摆的（避免出牌到起手之间空档），这里要收回来
            try { JinAnimatedBody.Active?.PlayIdle(); } catch { }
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
        }

        // 超载：五闪演出。每一闪穿身时结算 1 点，收刀定格里结算 15 点。
        if (overloaded)
        {
            async Task PassHit(int index)
            {
                try { JinAnimatedBody.Active?.SuppressGenericAttack(0.6f); } catch { }

                await DamageCmd.Attack(DynamicVars["SmallDamage"].BaseValue)
                    .FromCard(this, cardPlay)
                    .TargetingAllOpponents(CombatState!)
                    .Execute(choiceContext);
            }

            async Task BigHit()
            {
                try { JinAnimatedBody.Active?.SuppressGenericAttack(0.9f); } catch { }

                await DamageCmd.Attack(DynamicVars["BigDamage"].BaseValue)
                    .FromCard(this, cardPlay)
                    .TargetingAllOpponents(CombatState!)
                    .Execute(choiceContext);
            }

            await JinCinematics.PlayVoidSnowstormOdAsync(Owner.Creature, CombatState, PassHit, BigHit,
                parryAlreadyPlaying: true, windup: windup);
            return;
        }

        // 触发当身（未超载）：架势 → 怪物出手 → 冲到敌人身后的瞬间结算 15 点 → 收招 → 瞬移回原位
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
