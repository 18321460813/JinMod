using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 只有当「伤害真的被格挡吸收」时才播防御动作。
/// 回合开始时护盾清零走的是 LoseBlockInternal，不会经过这里，所以不会误触发。
/// </summary>
[HarmonyPatch(typeof(Creature), nameof(Creature.DamageBlockInternal))]
public static class JinBlockReactionPatch
{
    [HarmonyPostfix]
    public static void Postfix(Creature __instance, decimal __result)
    {
        if (__result <= 0m) return;
        if (__instance.Player?.Character is not Character.JinMod) return;

        JinAnimatedBody.Active?.PlayGuard();
    }
}
