import io

# 1) 配置：新增 AnimScales（每动作缩放，默认 1.0）
p = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
src = io.open(p, encoding="utf-8").read()
if "AnimScales" not in src:
    src = src.replace("    public Dictionary<string, AnimOffset> AnimOffsets { get; set; } = new();",
"""    public Dictionary<string, AnimOffset> AnimOffsets { get; set; } = new();

    /// <summary>
    /// 每个动作的缩放倍率（1.0 = 默认）。用来单独放大/缩小某个动作，
    /// 不影响其它动作。缺省键 = 1.0。
    /// </summary>
    public Dictionary<string, float> AnimScales { get; set; } = new();""")

    src = src.replace("    public AnimOffset OffsetFor(string anim, int frame)",
"""    /// <summary>取某个动作的缩放倍率（缺省 1.0）。</summary>
    public float ScaleFor(string anim)
        => AnimScales.TryGetValue(anim, out float s) && s > 0.01f ? s : 1f;

    public AnimOffset OffsetFor(string anim, int frame)""")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("AnimScales added")

# 2) 运行时：每帧应用动作缩放
p2 = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p2, encoding="utf-8").read()
if "_baseScale" not in src:
    src = src.replace("    private Vector2 _baseOffset;", "    private Vector2 _baseOffset;\n    private float _baseScale = 1f;")
    src = src.replace("        _sprite.Scale = new Vector2(scale, scale);",
                      "        _baseScale = scale;\n        _sprite.Scale = new Vector2(scale, scale);")
    src = src.replace("        float flip = _cfg.FlipHorizontal ? -1f : 1f;",
"""        // 动作缩放（默认 1.0，不影响现有动作）
        float animScale = _baseScale * _cfg.ScaleFor(anim);
        if (!Mathf.IsEqualApprox(_sprite.Scale.X, animScale))
        {
            _sprite.Scale = new Vector2(animScale, animScale);
        }

        float flip = _cfg.FlipHorizontal ? -1f : 1f;""")
    io.open(p2, "w", encoding="utf-8", newline="").write(src)
    print("runtime anim scale applied")