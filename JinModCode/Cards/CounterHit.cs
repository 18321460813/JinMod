using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 确反。2 费技能，稀有。
/// 获得 15(20) 点格挡。（当身：在下个回合，你所有的攻击伤害翻倍。）
///
/// 「下个回合伤害翻倍」的做法参考静默猎手的「暗影步」(ShadowStep)：
/// 先贴一层 <see cref="CounterReadyPower"/>，它在你的下个回合开始时
/// 换成 1 层 DoubleDamagePower（该能力持续到本回合结束）。
/// </summary>
public class CounterHit : JinModCard
{
    public CounterHit() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [StanceMechanics.CreateTip(), HoverTipFactory.FromPower<DoubleDamagePower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(15m, ValueProp.Move), new PowerVar<CounterReadyPower>(1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        // 当身成立：给下回合的「伤害翻倍」蓄力
        if (!StanceMechanics.IsActive(CombatState)) return;

        await PowerCmd.Apply<CounterReadyPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["CounterReadyPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 15 → 20
        DynamicVars.Block.UpgradeValueBy(5m);
    }
}
