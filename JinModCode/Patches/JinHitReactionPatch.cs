using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 受击动作的触发条件：**真的因为攻击伤害掉了血**。
///
/// 依据游戏自带的伤害类型标记（ValueProp）：
///   Move       = 攻击伤害（敌人攻击 / 攻击牌）
///   Unblockable= 中毒、放血这类直接失去生命
///   Unpowered  = 遗物/药水/能力造成的伤害
///   SkipHurtAnim = 游戏明确要求不播放受击动画
/// 所以只认 Move，且排除 SkipHurtAnim。
/// </summary>
[HarmonyPatch(typeof(Creature), nameof(Creature.LoseHpInternal))]
public static class JinHitReactionPatch
{
    [HarmonyPostfix]
    public static void Postfix(Creature __instance, ValueProp props, DamageResult __result)
    {
        if (__result == null) return;
        if (__result.UnblockedDamage <= 0) return;
        if (__instance.Player?.Character is not Character.JinMod) return;
        if ((props & ValueProp.Move) == 0) return;
        if ((props & ValueProp.SkipHurtAnim) != 0) return;

        JinAnimatedBody.Active?.PlayHit();
    }
}
