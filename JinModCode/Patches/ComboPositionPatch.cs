using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Patches;

/// <summary>在牌离开手牌之前记录它的手牌位置（连段位置机制，见 ComboPositionMechanics）。</summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
public static class ComboPositionCapturePatch
{
    [HarmonyPrefix]
    public static void Prefix(CardModel __instance, bool isAutoPlay)
    {
        ComboPositionMechanics.OnPlayWrapperEnter(__instance, isAutoPlay);
    }
}

/// <summary>牌真正开始结算时，把「是否连段」结论绑定到这次 CardPlay 上。</summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCardPlayed))]
public static class ComboPositionBindPatch
{
    [HarmonyPostfix]
    public static void Postfix(CardPlay cardPlay)
    {
        ComboPositionMechanics.BindToCardPlay(cardPlay);
    }
}
