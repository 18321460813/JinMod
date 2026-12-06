using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 厄运扳机。0 费攻击，稀有。造成 25(30) 点伤害，然后把一张随机诅咒加入你的弃牌堆。
///
/// 诅咒池与原版「纽奥的骨头」一致：
///   CurseCardPool.GetUnlockedCards(...) + CanBeGeneratedByModifiers，再 orderby Id 保证确定性。
/// 随机数用 CombatCardSelection（和侵蚀同一路），多人模式/读档都能复现。
/// </summary>
public class MisfortuneTrigger : JinModCard
{
    public MisfortuneTrigger() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(25m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        await AddRandomCurseToDiscard();
    }

    /// <summary>把一张随机诅咒放进弃牌堆（没有可用诅咒时静默跳过）。</summary>
    private async Task AddRandomCurseToDiscard()
    {
        try
        {
            if (CombatState == null || Owner?.RunState == null) return;

            List<CardModel> curses = (
                from c in ModelDb.CardPool<CurseCardPool>()
                    .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
                where c.CanBeGeneratedByModifiers
                orderby c.Id
                select c).ToList();

            if (curses.Count == 0)
            {
                MainFile.Logger.Warn("[JinMod] 厄运扳机：没有可生成的诅咒，跳过");
                return;
            }

            CardModel? pick = Owner.RunState.Rng.CombatCardSelection.NextItem(curses);
            if (pick == null) return;

            // 照着原版「超频」的写法：CreateCard → AddGeneratedCardToCombat → PreviewCardPileAdd
            // 直接 CardPileCmd.Add 不会走「生成卡」的流程，弃牌堆计数与提示都不会刷新。
            CardModel card = CombatState.CreateCard(pick, Owner);
            CardCmd.PreviewCardPileAdd(
                await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, Owner));
            await Cmd.Wait(0.4f);

            MainFile.Logger.Info($"[JinMod] 厄运扳机：诅咒 {pick.Id.Entry} 已进弃牌堆");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 厄运扳机加诅咒失败（已忽略）：{e.Message}");
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5m);
    }
}
