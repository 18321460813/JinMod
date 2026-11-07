using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using JinMod.JinModCode.Cards;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 让「古老牙齿」把 超载绝刀 转化为 超级强的超载绝刀。
/// 原版是硬编码映射表，这里在取初始卡 / 取转化结果时插入我们自己的；
/// 同时把转化结果登记进 TranscendenceCards，避免「尘封魔典」也发这张牌。
/// </summary>
public static class ArchaicToothPatch
{
    private const string StarterId = "JINMOD-OVERLOAD_BLADE";

    [HarmonyPatch(typeof(ArchaicTooth), "GetTranscendenceStarterCard")]
    public static class GetStarter
    {
        [HarmonyPostfix]
        public static void Postfix(Player player, ref CardModel? __result)
        {
            if (__result != null) return;

            // 原版没匹配到 → 看玩家牌组里有没有我们的初始卡
            __result = player.Deck.Cards.FirstOrDefault(
                c => c.Id.Entry.Equals(StarterId, System.StringComparison.OrdinalIgnoreCase));
        }
    }

    [HarmonyPatch(typeof(ArchaicTooth), "GetTranscendenceTransformedCard")]
    public static class GetTransformed
    {
        [HarmonyPrefix]
        public static bool Prefix(CardModel starterCard, ref CardModel __result)
        {
            if (!starterCard.Id.Entry.Equals(StarterId, System.StringComparison.OrdinalIgnoreCase))
            {
                return true;   // 不是我们的卡，走原逻辑
            }

            // 必须像原版一样「新建一张牌」，不能直接返回规范模型
            // （返回规范模型会抛 CanonicalModelException，进而打断先古事件的选项生成）
            CardModel card = starterCard.Owner.RunState.CreateCard(
                ModelDb.Card<SuperOverloadBlade>(), starterCard.Owner);

            if (starterCard.IsUpgraded)
            {
                CardCmd.Upgrade(card);
            }

            __result = card;
            return false;
        }
    }

    [HarmonyPatch(typeof(ArchaicTooth), "get_TranscendenceCards")]
    public static class TranscendenceList
    {
        [HarmonyPostfix]
        public static void Postfix(ref System.Collections.Generic.List<CardModel> __result)
        {
            // 让「尘封魔典」把这张先古卡排除在外（它属于古老牙齿）
            CardModel mine = ModelDb.Card<SuperOverloadBlade>();
            if (__result.All(c => c.Id != mine.Id))
            {
                __result.Add(mine);
            }
        }
    }
}
