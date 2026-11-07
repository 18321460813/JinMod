import io

p = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
src = io.open(p, encoding="utf-8").read()

# 用当前 visuals.json 的值作为代码默认值（无配置文件时的兜底）
src = src.replace(
    "    public Dictionary<string, AnimOffset> AnimOffsets { get; set; } = new();",
    "    public Dictionary<string, AnimOffset> AnimOffsets { get; set; } = DefaultAnimOffsets();")
src = src.replace(
    "    public Dictionary<string, float> AnimScales { get; set; } = new();",
    "    public Dictionary<string, float> AnimScales { get; set; } = DefaultAnimScales();")
src = src.replace(
    "    public Dictionary<string, List<AnimOffset>> FrameOffsets { get; set; } = new();",
    "    public Dictionary<string, List<AnimOffset>> FrameOffsets { get; set; } = DefaultFrameOffsets();")

defaults = '''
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
        ["overload"] = 1f,
        ["attack"] = 1f,
    };

    private static Dictionary<string, AnimOffset> DefaultAnimOffsets() => new()
    {
        ["idle"] = O(0f, 0f),
        ["glove"] = O(0f, 0f),
        ["guard"] = O(-10f, 0f),
        ["crouch"] = O(-80f, 4f),
        ["hit"] = O(-200f, 0f),
        ["victory"] = O(0f, 0f),
        ["overload"] = O(0f, 0f),
        ["attack"] = O(0f, 0f),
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
    };

    /// <summary>取某个动作的缩放倍率（缺省 1.0）。</summary>'''

src = src.replace("    /// <summary>取某个动作的缩放倍率（缺省 1.0）。</summary>", defaults)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("defaults baked:", "DefaultFrameOffsets" in src)