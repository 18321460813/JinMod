using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Saves.Runs;
using JinMod.JinModCode.Rewards;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 让「连续变换」的奖励能扛过存读档（SL）。
///
/// 原版 <see cref="Reward.FromSerializable"/> 只按 RewardType 重建奖励，
/// 我们的自定义奖励（借用的 UpgradeCard 类型）读档后会变成「升级一张牌」。
/// 这里在读档重建之后检查存档里的标记，认出来就换回我们自己的奖励。
/// </summary>
[HarmonyPatch(typeof(Reward), nameof(Reward.FromSerializable))]
public static class JinTransformRewardPatch
{
    [HarmonyPostfix]
    public static void Postfix(SerializableReward save, Player player, ref Reward? __result)
    {
        try
        {
            if (save?.PredeterminedModelId == null) return;
            if (!save.PredeterminedModelId.Equals(JinTransformCardReward.MarkerId)) return;

            __result = new JinTransformCardReward(player);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 连续变换奖励恢复失败（已忽略）：{e.Message}");
        }
    }
}
