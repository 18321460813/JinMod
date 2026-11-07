import io

# 1) 配置：AttackFps
p = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
src = io.open(p, encoding="utf-8").read()
if "AttackFps" not in src:
    src = src.replace("    public float OverloadFps { get; set; } = 12f;",
                      "    public float OverloadFps { get; set; } = 12f;\n    public float AttackFps { get; set; } = 16f;")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("AttackFps added")

# 2) 动画列表 + 速度 + PlayAttack（带防抖）
p2 = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p2, encoding="utf-8").read()
src = src.replace('"victory", "overload"];', '"victory", "overload", "attack"];')
src = src.replace('                "overload" => _cfg.OverloadFps,',
                  '                "overload" => _cfg.OverloadFps,\n                "attack" => _cfg.AttackFps,')
if "PlayAttack" not in src:
    src = src.replace("    /// <summary>超载动作（打出超载绝刀时触发）。</summary>",
'''    private double _lastAttackAt = -999;

    /// <summary>轻攻击动作（攻击牌造成伤害时触发，带 0.15s 防抖）。</summary>
    public void PlayAttack()
    {
        double now = Time.GetTicksMsec() / 1000.0;
        if (now - _lastAttackAt < 0.15) return;
        _lastAttackAt = now;
        PlayOnce("attack", restart: true);
    }

    /// <summary>超载动作（打出超载绝刀时触发）。</summary>''')
io.open(p2, "w", encoding="utf-8", newline="").write(src)
print("PlayAttack added:", "PlayAttack" in src)

# 3) 控制台
p3 = r"C:\dev\JinMod\JinModCode\Console\JinAnimConsoleCmd.cs"
src = io.open(p3, encoding="utf-8").read()
src = src.replace('"victory", "overload"];', '"victory", "overload", "attack"];')
io.open(p3, "w", encoding="utf-8", newline="").write(src)

# 4) 补丁：攻击牌造成伤害 -> 攻击动作
p4 = r"C:\dev\JinMod\JinModCode\Patches\JinAttackAnimPatch.cs"
io.open(p4, "w", encoding="utf-8", newline="").write('''using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 轻攻击动作：当「我们的牌」造成伤害时播放。
/// 挂在 CreatureCmd.Damage 的实现重载上（其余重载都转发到它）。
/// </summary>
[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Damage),
    new[] { typeof(PlayerChoiceContext), typeof(IEnumerable<Creature>), typeof(decimal),
            typeof(ValueProp), typeof(Creature), typeof(CardModel), typeof(CardPlay) })]
public static class JinAttackAnimPatch
{
    [HarmonyPostfix]
    public static void Postfix(CardModel? cardSource)
    {
        if (cardSource == null) return;
        if (cardSource.Owner?.Character is not Character.JinMod) return;

        JinAnimatedBody.Active?.PlayAttack();
    }
}
''')
print("attack patch created")