using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 「连段」位置机制的公共实现：记录每张手动打出的牌在**离手前**的手牌位置（0 起），
/// 并与本回合打出的上一张牌比较。
///
/// 规则（按「上一张牌」的字面口径）：
///   · 每张牌打出都会刷新「上一张牌」；
///   · 手动从手牌打出的牌有手牌位置（0 起），可以与上一张比较；
///   · 自动打出的牌（破灭 / 乱战 / 二择等）没有手牌位置 → 会把「上一张」置为无位置，
///     从而**打断连段**；
///   · 同一张牌的额外打出（回响类，PlayIndex &gt; 0）发生在同一次 OnPlayWrapper 调用里，
///     前缀只跑一次，所以既不打断、也不额外触发；
///   · 回合切换时自动重置（按 PlayerCombatState.TurnNumber 判断）；
///   · 状态挂在 PlayerCombatState 上（每场战斗新建），不会跨战斗残留。
///
/// 捕获时机：CardModel.OnPlayWrapper 前缀 —— 那时牌还在手牌里
/// （OnPlayWrapper 里先调用 CardPileCmd.AddDuringManualCardPlay 把牌挪走）。
/// </summary>
public static class ComboPositionMechanics
{
    private sealed class TurnState
    {
        public int Turn = -1;
        public int LastIndex = -1;
    }

    private sealed class Pending
    {
        public int Index = -1;
        public bool Matched;
        public bool Auto;
    }

    private static readonly ConditionalWeakTable<PlayerCombatState, TurnState> States = new();
    private static readonly ConditionalWeakTable<CardModel, Pending> Pendings = new();
    private static readonly ConditionalWeakTable<CardPlay, StrongBox<bool>> ComboFlags = new();

    /// <summary>由 OnPlayWrapper 前缀调用：牌还在手牌里时记下位置并完成比较。</summary>
    public static void OnPlayWrapperEnter(CardModel card, bool isAutoPlay)
    {
        try
        {
            Pending pending = Pendings.GetValue(card, _ => new Pending());
            pending.Auto = isAutoPlay;
            pending.Index = -1;
            pending.Matched = false;

            Player? player = card.Owner;
            PlayerCombatState? state = player?.PlayerCombatState;
            if (player == null || state == null) return;

            TurnState turnState = States.GetValue(state, _ => new TurnState());
            if (turnState.Turn != state.TurnNumber)
            {
                turnState.Turn = state.TurnNumber;
                turnState.LastIndex = -1;
            }

            // 自动打出的牌没有手牌位置 → 打断连段（「上一张牌」变成无位置）
            if (isAutoPlay)
            {
                turnState.LastIndex = -1;
                return;
            }

            int index = -1;
            if (card.Pile is { Type: PileType.Hand } pile)
            {
                for (int i = 0; i < pile.Cards.Count; i++)
                {
                    if (ReferenceEquals(pile.Cards[i], card))
                    {
                        index = i;
                        break;
                    }
                }
            }
            if (index < 0)
            {
                // 不在手牌里的手动出牌也算没有位置 → 打断
                turnState.LastIndex = -1;
                return;
            }

            pending.Index = index;
            pending.Matched = turnState.LastIndex == index;
            turnState.LastIndex = index;
        }
        catch
        {
            // 机制失败不应影响出牌
        }
    }

    /// <summary>由 Hook.BeforeCardPlayed 后置补丁调用：把本张牌（手动第一次打出）的结论挂到 CardPlay 上。</summary>
    public static void BindToCardPlay(CardPlay cardPlay)
    {
        try
        {
            if (cardPlay.IsAutoPlay || cardPlay.PlayIndex != 0) return;
            if (!Pendings.TryGetValue(cardPlay.Card, out Pending? pending)) return;
            if (pending.Auto || pending.Index < 0) return;

            ComboFlags.Remove(cardPlay);
            ComboFlags.Add(cardPlay, new StrongBox<bool>(pending.Matched));
        }
        catch
        {
        }
    }

    /// <summary>本次出牌是否构成连段（位置与本回合打出的上一张牌相同）。</summary>
    public static bool IsCombo(CardPlay cardPlay)
    {
        try
        {
            return ComboFlags.TryGetValue(cardPlay, out StrongBox<bool>? box) && box.Value;
        }
        catch
        {
            return false;
        }
    }
}
