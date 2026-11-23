using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using JinMod.JinModCode.Relics;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 让「欧罗巴斯之触」把斑鸠英雄升级成秩序之力。
/// 原版是硬编码的映射表，这里在取升级结果时插入我们自己的。
/// </summary>
[HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.GetUpgradedStarterRelic))]
public static class OrobasUpgradePatch
{
    [HarmonyPrefix]
    public static bool Prefix(RelicModel starterRelic, ref RelicModel __result)
    {
        if (!starterRelic.Id.Entry.Equals("JINMOD-IKARUGA_HERO", StringComparison.OrdinalIgnoreCase))
        {
            return true;   // 不是我们的初始遗物，走原逻辑
        }

        __result = ModelDb.Relic<OrderPower>().ToMutable();
        return false;
    }
}
