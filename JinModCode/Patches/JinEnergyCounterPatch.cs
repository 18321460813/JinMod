using Godot;
using HarmonyLib;
using JinMod.JinModCode.Visuals;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 调整琴恩的能量球（左下角 3/3 那个）：
///
///   1. 重排图层顺序。BaseLib 拼出来的子节点顺序是
///      RotationLayers(L2,L3) → Layer1 → Layer4 → Layer5，
///      而 Godot 按子节点顺序绘制，所以原生从下到上是 L2, L3, L1, L4, L5 ——
///      L2/L3 会垫在最底层，被 L1 的实心底块整个挡住。
///      这里把 RotationLayers 移到最后一个子节点，得到
///      从下到上 = L1, L4, L5, L2, L3，数字标签本来就在最上面。
///
///   2. 按配置放大 Layer1 / Layer4（以中心为轴）。放大后纹理可能超出 128×128
///      的框，属于预期（Control 默认不裁剪）。
///
/// 参数在 mods\JinMod\visuals.json 的 EnergyCounter 段里。
/// </summary>
[HarmonyPatch(typeof(NEnergyCounter), nameof(NEnergyCounter.Create))]
public static class JinEnergyCounterPatch
{
    [HarmonyPostfix]
    public static void Postfix(Player player, NEnergyCounter? __result)
    {
        try
        {
            if (__result == null) return;
            if (player?.Character is not Character.JinMod) return;

            var cfg = JinVisualSettings.Load().EnergyCounter;
            if (cfg == null) return;

            Control? layers = __result.GetNodeOrNull<Control>("%Layers");
            if (layers == null) return;

            // 1) 让旋转层（L2/L3）画在最上面（数字标签之下）
            if (cfg.LayersOnTop)
            {
                Control? rotation = layers.GetNodeOrNull<Control>("RotationLayers");
                if (rotation != null)
                {
                    layers.MoveChild(rotation, layers.GetChildCount() - 1);
                }
            }

            // 2) 放大 L1 / L4（以自身中心为轴）
            ScaleLayer(layers, "Layer1", cfg.Layer1Scale);
            ScaleLayer(layers, "Layer4", cfg.Layer4Scale);

            // 3) 调旋转层（L2/L3）的不透明度：数值 = 乘在纹理上的 alpha，0.5 就是半透明
            Control? rot = layers.GetNodeOrNull<Control>("RotationLayers") ?? layers;
            SetAlpha(rot, "Layer2", cfg.Layer2Alpha);
            SetAlpha(rot, "Layer3", cfg.Layer3Alpha);

            MainFile.Logger.Info(
                $"[JinMod] 能量球：{(cfg.LayersOnTop ? "L2/L3 置顶" : "保持原序")}" +
                $" / L1 ×{cfg.Layer1Scale:0.00} / L4 ×{cfg.Layer4Scale:0.00}" +
                $" / L2 alpha ×{cfg.Layer2Alpha:0.00} / L3 alpha ×{cfg.Layer3Alpha:0.00}");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 能量球调整失败（已忽略）：{e.Message}");
        }
    }

    private static void ScaleLayer(Control layers, string name, float scale)
    {
        if (scale <= 0.01f || Mathf.IsEqualApprox(scale, 1f)) return;

        Control? node = layers.GetNodeOrNull<Control>(name);
        if (node == null) return;

        Vector2 size = node.Size;
        if (size.X <= 1f || size.Y <= 1f) size = new Vector2(128f, 128f);

        node.PivotOffset = size / 2f;
        node.Scale = new Vector2(scale, scale);
    }

    /// <summary>把某一层的 modulate.a 设成给定值（乘在原纹理 alpha 上）。</summary>
    private static void SetAlpha(Control parent, string name, float alpha)
    {
        if (alpha < 0f || Mathf.IsEqualApprox(alpha, 1f)) return;

        Control? node = parent.GetNodeOrNull<Control>(name);
        if (node == null) return;

        Color c = node.Modulate;
        node.Modulate = new Color(c.R, c.G, c.B, Mathf.Clamp(alpha, 0f, 1f));
    }
}
