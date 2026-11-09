using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 裂冰。0 费攻击，稀有。造成 4(7) 点伤害。
/// 你每给予冰寒，就将这张牌从弃牌堆放回手牌（由 ChillMechanics 统一触发）。
/// </summary>
public class ShatterIce : JinModCard
{
    public ShatterIce() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }

    /// <summary>
    /// 把「裂冰」放回手牌。由 ChillMechanics.GainChill 调用。
    ///
    /// 参照储君的「如此甚好」：不判断牌在哪，直接 CardPileCmd.Add(this, Hand)，
    /// 它会先把牌从当前牌堆移除再放进手牌。
    /// 所以抽牌堆 / 弃牌堆 / 消耗牌堆里的裂冰都会回到手牌（只要手上没满）。
    /// 已经在手牌里的不处理（避免重复触发）。
    /// </summary>
    public static async Task ReturnToHand(PlayerChoiceContext choiceContext, Player player)
    {
        foreach (PileType pileType in new[] { PileType.Draw, PileType.Discard, PileType.Exhaust })
        {
            var pile = pileType.GetPile(player);
            if (pile == null) continue;

            var matches = pile.Cards.OfType<ShatterIce>().ToList();
            if (matches.Count == 0) continue;

            MainFile.Logger.Info($"[JinMod] 裂冰触发：{pileType} 里找到 {matches.Count} 张");

            foreach (var card in matches)
            {
                var result = await CardPileCmd.Add(card, PileType.Hand);
                MainFile.Logger.Info(
                    $"[JinMod] 裂冰回手：success={result.success}, 当前手牌 {PileType.Hand.GetPile(player)?.Cards.Count}");
            }
        }
    }
}
