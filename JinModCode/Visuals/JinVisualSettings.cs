using System.Text.Json;
using Godot;

namespace JinMod.JinModCode.Visuals;

/// <summary>位置微调（画布像素）：X 正数向右，Y 正数向下。</summary>
public sealed class AnimOffset
{
    public float X { get; set; }
    public float Y { get; set; }
}

/// <summary>
/// 立绘的可调参数。优先读 mods\JinMod\visuals.json，读不到就用默认值并自动生成一份。
/// 修改后需要完全退出游戏再启动才生效。
/// </summary>
public sealed class JinVisualSettings
{
    public float SizeMultiplier { get; set; } = 1.15f;
    public float YOffset { get; set; } = 0f;

    /// <summary>true = 朝右（面向敌人）。</summary>
    public bool FlipHorizontal { get; set; } = false;

    public float IdleFps { get; set; } = 8f;
    public float GloveFps { get; set; } = 8f;
    public float GuardFps { get; set; } = 14f;
    public float HitFps { get; set; } = 14f;
    public float VictoryFps { get; set; } = 8f;
    public float OverloadFps { get; set; } = 12f;
    public float AttackFps { get; set; } = 16f;
    public float DeathFps { get; set; } = 10f;

    /// <summary>卡牌专属动作：冻牙冰刃。</summary>
    public float IceFangBladeFps { get; set; } = 20f;

    /// <summary>卡牌专属动作：冻牙冰刃（触发超载时的版本）。</summary>
    public float IceFangBladeOdFps { get; set; } = 20f;

    /// <summary>卡牌专属动作：虚空刃雪风（未触发当身的整段 8 帧）。</summary>
    public float VoidSnowstormFps { get; set; } = 16f;

    /// <summary>虚空刃雪风·当身：摆架势那 2 帧，播完停住等敌人出手。</summary>
    public float VoidSnowstormParryFps { get; set; } = 12f;

    /// <summary>虚空刃雪风·当身：冲刺 + 飞身斩 24 帧，播放期间单向冲到敌人身后（不换边、不翻面）。</summary>
    public float VoidSnowstormDashFps { get; set; } = 18f;

    /// <summary>虚空刃雪风·当身：在敌人身后原地收招 13 帧，收完直接瞬移回原位。</summary>
    public float VoidSnowstormEndFps { get; set; } = 20f;

    /// <summary>虚空刃雪风·当身：冲刺落点 = 最右侧敌人中心 + 这个偏移（像素，正数 = 停在更靠敌人身后的位置，负数 = 停在敌人正面一侧）。</summary>
    public float VoidSnowstormBehindOffset { get; set; } = 210f;

    /// <summary>
    /// 虚空刃雪风·当身：在哪一帧之后「瞬移」（冲刺动画里的 0 基帧号，13 = jn433_13 → jn433_14 之间）。
    /// 这一段位移的大头就压在这个瞬间。
    /// </summary>
    public float VoidSnowstormJumpFrame { get; set; } = 13f;

    /// <summary>虚空刃雪风·当身：瞬移这一步吃掉整段位移的百分之几（0~1，默认 0.83）。</summary>
    public float VoidSnowstormJumpShare { get; set; } = 0.83f;

    /// <summary>站立多久后播放一次整理手套（秒）。</summary>
    public float GloveInterval { get; set; } = 9f;

    /// <summary>摆动补偿：0 = 不补偿；1 = 完全抵消身体摆动。</summary>
    public float SwayBlend { get; set; } = 0f;

    /// <summary>整个动作的微调（覆盖该动作所有帧）。</summary>
    public Dictionary<string, AnimOffset> AnimOffsets { get; set; } = DefaultAnimOffsets();

    /// <summary>
    /// 每个动作的缩放倍率（1.0 = 默认）。用来单独放大/缩小某个动作，
    /// 不影响其它动作。缺省键 = 1.0。
    /// </summary>
    public Dictionary<string, float> AnimScales { get; set; } = DefaultAnimScales();

    /// <summary>
    /// 逐帧微调：每个动作对应一个数组，第 i 个元素是第 i 帧的偏移。
    /// 数组长度可以少于帧数（缺的按 0 处理）。
    /// </summary>
    public Dictionary<string, List<AnimOffset>> FrameOffsets { get; set; } = DefaultFrameOffsets();


    // ---------- 默认值（与当前 visuals.json 一致，缺少配置文件时兜底） ----------

    private static AnimOffset O(float x, float y) => new() { X = x, Y = y };

    private static List<AnimOffset> Zeros(int n)
    {
        var list = new List<AnimOffset>(n);
        for (int i = 0; i < n; i++) list.Add(O(0f, 0f));
        return list;
    }

    private static Dictionary<string, float> DefaultAnimScales() => new()
    {
        ["idle"] = 1f,
        ["glove"] = 1f,
        ["guard"] = 1f,
        ["crouch"] = 1f,
        ["hit"] = 1f,
        ["victory"] = 1f,
        ["overload"] = 1.1f,
        ["attack"] = 1f,
        ["ice_fang_blade"] = 1f,
        ["ice_fang_blade_od"] = 1f,
        ["void_snowstorm"] = 1f,
        ["void_snowstorm_parry"] = 1f,
        ["void_snowstorm_dash"] = 1f,
        ["void_snowstorm_end"] = 1f,
    };

    private static Dictionary<string, AnimOffset> DefaultAnimOffsets() => new()
    {
        ["idle"] = O(0f, 0f),
        ["glove"] = O(0f, 0f),
        ["guard"] = O(-10f, 0f),
        ["crouch"] = O(-80f, 4f),
        ["hit"] = O(-200f, 0f),
        ["victory"] = O(0f, 0f),
        ["overload"] = O(-100f, 0f),
        ["attack"] = O(0f, 0f),
        // 冻牙冰刃两个动作的「画布加高补偿」由 anims.json 的 y_offset 负责（见 LoadAnimMeta），
        // 这里不要再写 -320 / -416：两处都写会叠加成双倍位移，人物直接飘到画面外。
        // 这里只放美术上的微调（X/Y 都按 0 起步）。
        ["ice_fang_blade"] = O(0f, 0f),
        ["ice_fang_blade_od"] = O(0f, 0f),
        ["void_snowstorm"] = O(0f, 0f),
        ["void_snowstorm_parry"] = O(0f, 0f),
        ["void_snowstorm_dash"] = O(0f, 0f),
        ["void_snowstorm_end"] = O(0f, 0f),
    };

    private static Dictionary<string, List<AnimOffset>> DefaultFrameOffsets() => new()
    {
        ["idle"] = Zeros(10),
        ["glove"] = Zeros(10),
        ["guard"] = Zeros(6),
        ["crouch"] = new List<AnimOffset> { O(-15f, 5f), O(5f, 35f), O(0f, 40f), O(0f, 40f), O(0f, 40f), O(-10f, 45f) },
        ["hit"] = new List<AnimOffset> { O(200f, 0f), O(0f, 0f), O(0f, 0f), O(0f, 0f), O(0f, 0f), O(0f, 0f) },
        ["victory"] = Zeros(9),
        ["overload"] = Zeros(11),
        ["attack"] = Zeros(6),
        ["ice_fang_blade"] = Zeros(27),
        ["ice_fang_blade_od"] = Zeros(52),
        ["void_snowstorm"] = Zeros(8),
        ["void_snowstorm_parry"] = Zeros(3),
        ["void_snowstorm_dash"] = Zeros(24),
        ["void_snowstorm_end"] = Zeros(13),
    };

    /// <summary>取某个动作的缩放倍率（缺省 1.0）。</summary>
    public float ScaleFor(string anim)
        => AnimScales.TryGetValue(anim, out float s) && s > 0.01f ? s : 1f;

    public AnimOffset OffsetFor(string anim, int frame)
    {
        float x = 0f, y = 0f;

        if (AnimOffsets.TryGetValue(anim, out AnimOffset? a) && a != null)
        {
            x += a.X;
            y += a.Y;
        }

        if (FrameOffsets.TryGetValue(anim, out List<AnimOffset>? list)
            && list != null
            && frame >= 0
            && frame < list.Count
            && list[frame] != null)
        {
            x += list[frame].X;
            y += list[frame].Y;
        }

        return new AnimOffset { X = x, Y = y };
    }

    public static JinVisualSettings Load()
    {
        string dir = Path.GetDirectoryName(typeof(JinVisualSettings).Assembly.Location) ?? ".";
        string path = Path.Combine(dir, "visuals.json");

        try
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                JinVisualSettings? loaded = JsonSerializer.Deserialize<JinVisualSettings>(
                    json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (loaded != null)
                {
                    MainFile.Logger.Info($"[JinMod] 读取 visuals.json：大小x{loaded.SizeMultiplier} 摆动补偿{loaded.SwayBlend} 逐帧微调{loaded.FrameOffsets.Count}组");
                    return loaded;
                }
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 读取 visuals.json 失败（用默认值）：{e.Message}");
        }

        return new JinVisualSettings();
    }
}
