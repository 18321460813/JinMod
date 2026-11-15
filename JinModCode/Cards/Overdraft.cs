using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 透支。1 费技能，普通。
/// 获得 12(16) 点格挡，然后获得 2 层脆弱。
///
/// 顺序很重要：先拿格挡再上脆弱，本回合这份格挡不打折（脆弱只影响之后获得的格挡）。
/// 「脆弱」= 游戏自带的 FrailPower（获得格挡 ×0.75），层数固定 2，不随升级变化。
/// </summary>
public class Overdraft : JinModCard
{
    public Overdraft() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromPower<FrailPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(12m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        await PowerCmd.Apply<FrailPower>(
            choiceContext,
            Owner.Creature,
            2m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 12 → 16
        DynamicVars.Block.UpgradeValueBy(4m);
    }
}
