using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// v0.114 兼容：<c>Creature.LoseHpInternal</c> 的签名从
/// <c>(decimal amount, ValueProp props, bool dryRun)</c> 变成了 <c>(decimal amount, bool dryRun)</c>，
/// 不再带伤害类型标记，所以改成两步：
///
///   1. <see cref="JinHitPropsStashPatch"/>：在真正结算的那次
///      <c>DamageBlockInternal(amount, props, dryRun: false)</c> 上记下 props
///   2. <see cref="JinHitReactionPatch"/>：<c>LoseHpInternal</c> 真的扣了血（hpLost &gt; 0）时，
///      取出刚才记的 props，只认 Move（攻击伤害）且不认 SkipHurtAnim，然后播受击动作
///
/// 中毒这类直接 <c>LoseHpInternal</c> 的伤害不会经过 DamageBlockInternal，取不到 props 就跳过；
/// 预演（dryRun）也全部排除，不会误播。
/// </summary>
public static class JinHitPropsStash
{
    private static readonly Dictionary<Creature, ValueProp> Last = new();

    public static void Store(Creature creature, ValueProp props) => Last[creature] = props;

    public static bool TryTake(Creature creature, out ValueProp props)
        => Last.Remove(creature, out props);
}

/// <summary>记录这次真实结算用的伤害类型（只在非 dryRun 时记）。</summary>
[HarmonyPatch(typeof(Creature), nameof(Creature.DamageBlockInternal))]
public static class JinHitPropsStashPatch
{
    [HarmonyPrefix]
    public static void Prefix(Creature __instance, ValueProp props, bool dryRun)
    {
        if (dryRun) return;
        JinHitPropsStash.Store(__instance, props);
    }
}

/// <summary>
/// 受击动作的触发条件：**真的因为攻击伤害掉了血**。
///
///   Move         = 攻击伤害（敌人攻击 / 攻击牌）
///   SkipHurtAnim = 游戏明确要求不播放受击动画
/// </summary>
[HarmonyPatch(typeof(Creature), nameof(Creature.LoseHpInternal))]
public static class JinHitReactionPatch
{
    [HarmonyPostfix]
    public static void Postfix(Creature __instance, bool dryRun, HpLossResult __result)
    {
        if (dryRun) return;
        if (__result.hpLost <= 0) return;
        if (__instance.Player?.Character is not Character.JinMod) return;

        // 取不到就说明不是常规伤害结算（中毒/放血等），不播受击
        if (!JinHitPropsStash.TryTake(__instance, out ValueProp props)) return;

        if ((props & ValueProp.Move) == 0) return;
        if ((props & ValueProp.SkipHurtAnim) != 0) return;

        JinAnimatedBody.Active?.PlayHit();
    }
}
