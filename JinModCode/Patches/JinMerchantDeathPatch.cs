using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 商店里放弃/死亡时的死亡立绘。
///
/// 游戏结束画面在商店房间用的是 `NMerchantCharacter.PlayAnimation("die")` ——
/// 那是 Spine 立绘（琴恩没有 Spine，会露出默认的铁甲战士）。
/// 这里在播 "die" 时把 Spine 藏起来，换成我们的立绘并直接播死亡动作 + 死亡语音。
/// </summary>
[HarmonyPatch(typeof(NMerchantCharacter), nameof(NMerchantCharacter.PlayAnimation))]
public static class JinMerchantDeathPatch
{
    private const string BodyName = "JinDeathBody";

    [HarmonyPostfix]
    public static void Postfix(NMerchantCharacter __instance, string anim)
    {
        try
        {
            if (!string.Equals(anim, "die", StringComparison.OrdinalIgnoreCase)) return;
            if (!JinRunInfo.IsJinRun()) return;
            if (__instance.GetNodeOrNull<Node2D>(BodyName) != null) return;

            // 藏掉 Spine（含可能的多个 SpineSprite 子节点）
            for (int i = 0; i < __instance.GetChildCount(); i++)
            {
                Node child = __instance.GetChild(i);
                if (child is Node2D node2d && node2d.GetClass() == "SpineSprite")
                {
                    node2d.Visible = false;
                }
            }

            var body = new JinAnimatedBody
            {
                Name = BodyName,
                TargetHeight = 320f,
            };
            __instance.AddChild(body);
            body.PlayDeath();

            MainFile.Logger.Info("[JinMod] 商店死亡立绘：已替换为琴恩");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 商店死亡立绘替换失败（已忽略）：{e.Message}");
        }
    }
}
