using System;
using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 休息点（火堆）立绘替换。
///
/// 原作在这里用 Spine 播角色坐姿（`res://animations/rest_site/&lt;char&gt;/restsite_&lt;char&gt;.skel`，
/// 按幕切换 overgrowth_loop / hive_loop / glory_loop）。
/// 我们不改 Spine 资源，而是：
///   1. 把场景里的 SpineSprite 子节点全部隐藏
///   2. 在同一位置插入自己的 Sprite2D（目前是单帧占位图，以后可以换成 AnimatedSprite2D 播帧）
///
/// 位置/缩放默认沿用被隐藏的那个 SpineSprite 的 Position / Scale，再乘上
/// visuals.json → RestSite 的 Scale / OffsetX / OffsetY，方便微调。
/// 交互（点击、选中圈、思考气泡）都挂在 Hitbox / Control 上，不受影响。
/// </summary>
[HarmonyPatch(typeof(NRestSiteCharacter), nameof(NRestSiteCharacter._Ready))]
public static class JinRestSitePatch
{
    /// <summary>当前插入的立绘（调试指令 jinrest 用）。</summary>
    public static Sprite2D? Current { get; private set; }

    /// <summary>被隐藏的 Spine 节点的原始位置 / 缩放（jinrest 的相对基准）。</summary>
    public static Vector2 BasePosition { get; private set; }
    public static Vector2 BaseScale { get; private set; } = Vector2.One;

    [HarmonyPostfix]
    public static void Postfix(NRestSiteCharacter __instance)
    {
        try
        {
            if (__instance.Player?.Character is not Character.JinMod) return;

            RestSiteSettings cfg = JinVisualSettings.Load().RestSite;
            if (!cfg.Enabled) return;

            var spines = new List<Node2D>();
            CollectSpines(__instance, spines);
            if (spines.Count == 0)
            {
                MainFile.Logger.Warn("[JinMod] 休息点：没找到 SpineSprite，跳过替换");
                return;
            }

            Node2D anchor = spines[0];
            Vector2 pos = anchor.Position;
            Vector2 scale = anchor.Scale;
            int index = anchor.GetIndex();

            foreach (Node2D spine in spines)
            {
                spine.Visible = false;
            }

            Texture2D? tex = ResourceLoader.Load<Texture2D>(cfg.Image);
            if (tex == null)
            {
                MainFile.Logger.Warn($"[JinMod] 休息点：图片加载失败 {cfg.Image}");
                return;
            }

            var sprite = new Sprite2D
            {
                Name = "JinRestSiteSprite",
                Texture = tex,
                Centered = false,
                Position = pos + new Vector2(cfg.OffsetX, cfg.OffsetY),
                Scale = scale * cfg.Scale,
                // 脚底对齐：图片底部往上留 GroundPad 像素空白
                Offset = new Vector2(-tex.GetWidth() / 2f, -tex.GetHeight() + cfg.GroundPad),
            };

            __instance.AddChild(sprite);
            if (index >= 0) __instance.MoveChild(sprite, index);

            Current = sprite;
            BasePosition = pos;
            BaseScale = scale;
            MainFile.Logger.Info(
                $"[JinMod] 休息点立绘已替换：{tex.GetWidth()}x{tex.GetHeight()} 缩放 {scale.X * cfg.Scale:0.00}");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 休息点替换失败（已忽略）：{e.Message}");
        }
    }

    private static void CollectSpines(Node node, List<Node2D> found)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child.GetClass() == "SpineSprite" && child is Node2D n2)
            {
                found.Add(n2);
            }
            CollectSpines(child, found);
        }
    }
}
