import io, re
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()

if "AvailableAnimations" not in src:
    add = '''
    /// <summary>调试：立即播放某个动作。</summary>
    public void PlayDebug(string anim) => PlayOnce(anim, restart: true);

    /// <summary>当前可用的动作名。</summary>
    public IEnumerable<string> AvailableAnimations
        => _sprite?.SpriteFrames?.GetAnimationNames() ?? Array.Empty<string>();

'''
    idx = src.rstrip().rfind("}")
    src = src[:idx] + add + src[idx:]

if "static JinAnimatedBody? Active" not in src:
    print("Active 字段缺失")
print("PlayDebug" in src, "AvailableAnimations" in src)
io.open(p, "w", encoding="utf-8", newline="").write(src)