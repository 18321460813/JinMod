import io

# 1) 移除血量事件订阅（改成伤害事件驱动）
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace("        SubscribeEntityEvents();\n", "")
start = src.find("    private void SubscribeEntityEvents()")
end = src.find("    /// <summary>受击（由血量减少事件驱动）。</summary>")
if start > 0 and end > start:
    src = src[:start] + src[end:]
src = src.replace("/// <summary>受击（由血量减少事件驱动）。</summary>",
                  "/// <summary>受击（由「受到攻击伤害」驱动）。</summary>")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("subscription removed")

# 2) 新增受击触发补丁：只认「攻击伤害造成的掉血」
p2 = r"C:\dev\JinMod\JinModCode\Patches\JinHitReactionPatch.cs"
io.open(p2, "w", encoding="utf-8", newline="").write('''using HarmonyLib;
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
''')
print("hit patch created")