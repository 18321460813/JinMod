using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰墙。2 费技能，普通。
/// 获得 11(14) 点格挡。在下回合开始时，添加 1 张「冰花」到你的手牌（升级后是「冰花+」）。
/// 升级：格挡 11 → 14，且下回合给的是冰花+。
///
/// 延迟效果挂在能力上：每打出一张 +1 层，
/// 每回合开始时层数 -1 并给一张冰花（打两张就是连续两回合各一张）。
/// 普通版用 IceWallPower，升级版用 IceWallPlusPower（分别给冰花 / 冰花+）。
/// </summary>
public class IceWall : JinModCard
{
    public IceWall() : base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromCard<IceBlossom>(IsUpgraded)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(11m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        if (IsUpgraded)
        {
            await PowerCmd.Apply<IceWallPlusPower>(
                choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        }
        else
        {
            await PowerCmd.Apply<IceWallPower>(
                choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        // 11 → 14
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}
