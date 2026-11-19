using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 秩序。1 费能力，罕见。
/// 每回合你第一次获得负面效果时，抽 2(3) 张牌。
///
/// 「负面效果」指自己身上被施加减益能力（易伤/虚弱/脆弱/缓慢…），
/// 每回合只触发一次。
/// </summary>
public class Order : JinModCard
{
    public Order() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<OrderPower>(
            choiceContext, Owner.Creature, DynamicVars.Cards.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 2 → 3 张
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
