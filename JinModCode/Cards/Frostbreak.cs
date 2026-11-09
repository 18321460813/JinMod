using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰天断华。0 费技能，罕见，消耗。
/// 热气值25：去除一名敌人所有格挡，给予 1(2) 层冰寒和 1(2) 层易伤。
///
/// 实现参照静默猎手的「暴露」（Expose）：
///   1. 播施法动作 + 命中特效，让这张牌有打击感
///   2. 走正常的 LoseBlock 流程清空格挡（会触发相关钩子）
///   3. 先移除目标的人工制品，避免后面的易伤被它挡掉
/// </summary>
public class Frostbreak : JinModCard
{
    private const int HeatCost = 25;

    public Frostbreak() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ChillMechanics.CreateTip(),
        FreezeMechanics.CreateTip(),
        HoverTipFactory.FromPower<VulnerablePower>(),
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ChillPower>(1m),
        new PowerVar<VulnerablePower>(1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 热气值不够就什么也不发生
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;

        // 施法动作 + 特效（和暴露一致）
        try
        {
            await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
            VfxCmd.PlayOnCreatureCenter(Owner.Creature, "vfx/vfx_flying_slash");
        }
        catch
        {
            // 特效缺失不应影响牌的效果
        }

        // 去除该敌人所有格挡（走正常流程，会触发格挡移除相关的钩子）
        if (cardPlay.Target.Block > 0)
        {
            await CreatureCmd.LoseBlock(choiceContext, cardPlay.Target, cardPlay.Target.Block, Owner.Creature);
        }

        // 先清掉人工制品，否则接下来的易伤会被它抵消（暴露就是这么处理的）
        if (cardPlay.Target.HasPower<ArtifactPower>())
        {
            await PowerCmd.Remove<ArtifactPower>(cardPlay.Target);
        }

        await ChillMechanics.GainChill(
            choiceContext,
            cardPlay.Target,
            (int)DynamicVars["ChillPower"].BaseValue,
            Owner.Creature,
            this);

        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["VulnerablePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ChillPower"].UpgradeValueBy(1m);
        DynamicVars["VulnerablePower"].UpgradeValueBy(1m);
    }
}
