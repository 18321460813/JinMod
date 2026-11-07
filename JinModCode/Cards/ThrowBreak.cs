using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 拆投。2 费，获得 11(14) 点格挡。
/// 当身：存在敌人意图为攻击时，给予目标 2(3) 层虚弱。
/// </summary>
public class ThrowBreak : JinModCard
{
    public ThrowBreak() : base(2, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override bool GainsBlock => true;


    protected override IEnumerable<IHoverTip> ExtraHoverTips => [StanceMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(11m, ValueProp.Move),
        new PowerVar<WeakPower>(2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        if (!StanceMechanics.IsActive(CombatState)) return;

        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["WeakPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["WeakPower"].UpgradeValueBy(1m);
    }
}
