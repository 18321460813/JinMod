import io

# ---- 1) 给 JinAnimatedBody 增加对外方法，并移除轮询触发 ----
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()

# 移除轮询触发调用
src = src.replace("        DetectCombatReaction();\n\n", "")

# 替换 DetectCombatReaction 为事件订阅 + 对外方法
start = src.find("    private static bool IsEnemyTurn()")
end = src.find("    private void PlayOnce(string anim, bool restart = false)")
assert start > 0 and end > start

replacement = '''    private void SubscribeEntityEvents()
    {
        if (Entity == null) return;
        Entity.CurrentHpChanged += OnHpChanged;
        MainFile.Logger.Info("[JinMod] 已订阅血量事件");
    }

    private void OnHpChanged(int oldHp, int newHp)
    {
        if (newHp < oldHp) PlayHit();
    }

    /// <summary>受击（由血量减少事件驱动）。</summary>
    public void PlayHit() => PlayOnce("hit", restart: true);

    /// <summary>防御成功（由「伤害被格挡吸收」驱动，随机站姿/蹲姿）。</summary>
    public void PlayGuard()
    {
        string pick = Guards[Random.Shared.Next(Guards.Length)];
        PlayOnce(pick, restart: true);
    }

'''
src = src[:start] + replacement + src[end:]

# 在 Ready 末尾订阅事件
src = src.replace('        MainFile.Logger.Info($"[JinMod] 立绘就绪：{size.X}x{size.Y} 缩放 {scale:0.00}");',
                  '        MainFile.Logger.Info($"[JinMod] 立绘就绪：{size.X}x{size.Y} 缩放 {scale:0.00}");\n        SubscribeEntityEvents();')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("body: event-driven reactions")

# ---- 2) 新增补丁：伤害被格挡吸收 -> 防御动作 ----
p2 = r"C:\dev\JinMod\JinModCode\Patches\JinBlockReactionPatch.cs"
io.open(p2, "w", encoding="utf-8", newline="").write('''using HarmonyLib;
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
''')
print("block reaction patch created")