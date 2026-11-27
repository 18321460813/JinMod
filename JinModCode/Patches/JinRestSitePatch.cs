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
/// 原作在这里用 Spine 播角色坐姿（`res://animations/rest_site/&lt;char&gt;/restsite_&lt;char&gt;.skel`）。
/// 我们不改 Spine 资源，而是：
///   1. 把场景里的 SpineSprite 子节点全部隐藏
///   2. 在同一位置插入自己的 Sprite2D
///
/// 槽位规则（来自 NRestSiteRoom）：玩家序号 i 决定进哪个容器 `BgContainer/Character_1..4`，
/// **奇数槽位（2、4 号位）会调用 FlipX() 让人朝向火堆**。原版 FlipX 只翻转 Spine 子节点，
/// 我们的 Sprite2D 不在其中，所以这里自己镜像（负缩放 + 位置关于 x=0 取反）。
///
/// 另外 RestSite.Slots 支持逐槽位覆盖缩放/位移 —— 场景里 4 个槽位有远近差异。
/// </summary>
[HarmonyPatch(typeof(NRestSiteCharacter), nameof(NRestSiteCharacter._Ready))]
public static class JinRestSitePatch
{
    /// <summary>当前插入的立绘（调试指令 jinrest 用）。</summary>
    public static Sprite2D? Current { get; private set; }

    /// <summary>被隐藏的 Spine 节点的原始位置 / 缩放（jinrest 的相对基准）。</summary>
    public static Vector2 BasePosition { get; private set; }
    public static Vector2 BaseScale { get; private set; } = Vector2.One;

    /// <summary>当前槽位（1~4）。</summary>
    public static int CurrentSlot { get; private set; } = 1;

    /// <summary>当前槽位是否镜像（2、4 号位）。</summary>
    public static bool CurrentMirrored { get; private set; }

    /// <summary>当前幕（Act 的 Id.Entry，如 UNDERDOCKS）。读不到为 null。</summary>
    public static string? CurrentAct { get; private set; }

    private static RestSiteSettings? _cfg;
    private static Texture2D? _tex;
    private static Control? _container;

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
            BasePosition = anchor.Position;
            BaseScale = anchor.Scale;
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
            };

            __instance.AddChild(sprite);
            if (index >= 0) __instance.MoveChild(sprite, index);

            Current = sprite;
            _cfg = cfg;
            _tex = tex;
            _container = __instance.GetParent() as Control;

            CurrentAct = DetectAct(__instance);
            ApplySlot(DetectSlot(__instance));

            MainFile.Logger.Info(
                $"[JinMod] 休息点立绘已替换：{tex.GetWidth()}x{tex.GetHeight()} 幕 {CurrentAct ?? "?"} 槽位 {CurrentSlot}" +
                $"{(CurrentMirrored ? "（镜像）" : "")} 缩放 {sprite.Scale.X:0.00} 位置 {Fmt(sprite.Position)}");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 休息点替换失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>按槽位套用参数（jinrest slot 可用于预览其它槽位）。</summary>
    public static void ApplySlot(int slot)
    {
        if (Current == null || !GodotObject.IsInstanceValid(Current)) return;
        if (_cfg == null) return;

        CurrentSlot = Math.Clamp(slot, 1, 4);
        CurrentMirrored = CurrentSlot % 2 == 0;

        RestSiteSlotSettings? over = null;
        if (_cfg.Slots != null && _cfg.Slots.Count >= CurrentSlot)
        {
            RestSiteSlotSettings candidate = _cfg.Slots[CurrentSlot - 1];
            if (candidate.IsSet) over = candidate;
        }

        // 先取「按幕」的覆盖，再取「逐槽位」的覆盖；都没配就用全局值
        RestSiteActSettings? act = null;
        if (CurrentAct != null && _cfg.Acts != null && _cfg.Acts.TryGetValue(CurrentAct, out RestSiteActSettings? a)
            && a != null && a.IsSet)
        {
            act = a;
        }

        if (over == null && act?.Slots != null && act.Slots.Count >= CurrentSlot)
        {
            RestSiteSlotSettings slotOverride = act.Slots[CurrentSlot - 1];
            if (slotOverride.IsSet) over = slotOverride;
        }

        float scale = over?.Scale ?? act?.Scale ?? _cfg.Scale;
        float ox = over?.OffsetX ?? act?.OffsetX ?? _cfg.OffsetX;
        float oy = over?.OffsetY ?? act?.OffsetY ?? _cfg.OffsetY;

        // 负缩放 = 内容水平镜像（和原版 FlipX 等效）
        float sx = BaseScale.X * scale;
        if (CurrentMirrored) sx = -sx;

        Current.Scale = new Vector2(sx, BaseScale.Y * scale);

        // 只镜像「基准锚点」：原版 FlipX 是绕 x=0 翻的，锚点要跟着翻；
        // 配置里的偏移量仍按屏幕方向算（正 X = 向右），否则预览 2/4 号位会直接被推到屏幕外
        float x = (CurrentMirrored ? -BasePosition.X : BasePosition.X) + ox;
        Current.Position = new Vector2(x, BasePosition.Y + oy);

        // 脚底对齐：图片底部往上留 GroundPad 像素空白。
        // 注意 Offset.x 始终是 -w/2 —— 负缩放本身已经把内容翻过去了，
        // 再改成 +w/2 会让整张图额外平移一个身位（就是之前 slot 4 看不见的原因）。
        float w = _tex?.GetWidth() ?? 0f;
        float h = _tex?.GetHeight() ?? 0f;
        Current.Offset = new Vector2(-w / 2f, -h + _cfg.GroundPad);
    }

    /// <summary>读 4 个槽位容器的位置/缩放（jinrest info 用）。</summary>
    public static IEnumerable<string> DescribeContainers()
    {
        var list = new List<string>();
        Node? bg = _container?.GetParent();
        if (bg == null) return list;

        foreach (Node child in bg.GetChildren())
        {
            if (child is Control control && control.Name.ToString().StartsWith("Character_", StringComparison.Ordinal))
            {
                list.Add($"{control.Name}: 位置 {Fmt(control.Position)} 缩放 ({control.Scale.X:0.###}, {control.Scale.Y:0.###})");
            }
        }

        return list;
    }

    /// <summary>读当前幕的 Id（UNDERGROWTH / UNDERDOCKS / HIVE / GLORY）。</summary>
    private static string? DetectAct(NRestSiteCharacter character)
    {
        try
        {
            return character.Player?.RunState?.Act?.Id.Entry;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>从父容器名字（Character_N）推槽位号。</summary>
    private static int DetectSlot(Node node)
    {
        Node? parent = node.GetParent();
        string name = parent?.Name.ToString() ?? string.Empty;
        if (name.StartsWith("Character_", StringComparison.Ordinal)
            && int.TryParse(name.Substring("Character_".Length), out int n)
            && n >= 1 && n <= 4)
        {
            return n;
        }

        return 1;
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

    private static string Fmt(Vector2 v) => $"({v.X:0.#}, {v.Y:0.#})";
}
