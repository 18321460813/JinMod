using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰斩闪。1 费攻击，罕见。
///
/// 未升级：造成 12 点伤害。（超载：给予1层冰寒）。
/// 升级后：<b>改名为「冰斩击」</b>（不是「冰斩闪+」），造成 15 点伤害。
///          （超载：给予1层冰寒）（热气值25：给予1层冰寒）。
///
/// 升级既能改数值 / 追加一段效果，也能直接换卡名：
/// CardModel.Title 是 virtual，且「+」号就是它自己拼的，覆盖掉就是干净的新名字。
/// 升级后标题仍会被 UI 染成绿色，所以不用「+」也看得出是升级版。
/// </summary>
public class IceSlashFlash : JinModCard
{
    private const int HeatCost = 25;

    public IceSlashFlash() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip(), OverloadMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12m, ValueProp.Move)];

    /// <summary>升级后显示「冰斩击」而不是「冰斩闪+」。</summary>
    public override string Title => IsUpgraded
        ? new LocString("cards", $"{Id.Entry}.upgradedTitle").GetFormattedText()
        : base.Title;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        // 超载：给予 1 层冰寒
        if (OverloadMechanics.IsOverloaded(Owner.Creature))
        {
            await ChillMechanics.GainChill(choiceContext, cardPlay.Target, 1, Owner.Creature, this);
        }

        // 升级后追加的一段：热气值25 → 再给 1 层冰寒（热气不足就只少这一段）
        if (IsUpgraded
            && await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this))
        {
            await ChillMechanics.GainChill(choiceContext, cardPlay.Target, 1, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        // 12 → 15
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
