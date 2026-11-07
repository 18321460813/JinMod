import io

P = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(P, encoding="utf-8").read()

# 1) 死亡回调加固
old = """    private void OnDied(Creature creature)
    {
        _dead = true;
        PlayOnce("death", restart: true);
        MainFile.Logger.Info("[JinMod] 死亡动作播放");
    }"""
new = """    private void OnDied(Creature creature)
    {
        // 死亡事件在游戏的死亡流程里触发，此时节点可能已销毁、也可能不在主线程。
        // 这里只置标记并延迟到主线程，绝不直接操作节点——
        // 一旦抛异常会打断游戏的死亡结算（表现为卡住、不结算）。
        _dead = true;
        try
        {
            Callable.From(TryStartDeath).CallDeferred();
        }
        catch
        {
        }
    }

    private void TryStartDeath()
    {
        try
        {
            if (!IsInstanceValid(this) || _sprite == null || !IsInstanceValid(_sprite)) return;
            SpriteFrames? frames = _sprite.SpriteFrames;
            if (frames == null || !frames.HasAnimation("death")) return;
            if (frames.GetFrameCount("death") == 0) return;

            _sprite.Play("death");
            _sprite.Frame = 0;
            _lastFrame = -1;
            UpdateOffset();
            MainFile.Logger.Info("[JinMod] 死亡动作播放");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 死亡动作播放失败（已忽略）：{e.Message}");
        }
    }"""
assert old in src, "OnDied 未匹配"
src = src.replace(old, new)

# 2) PlayOnce 全程保护
old2 = """        if (_sprite == null || !_sprite.SpriteFrames.HasAnimation(anim)) return;
        if (_sprite.SpriteFrames.GetFrameCount(anim) == 0) return;
        if (!restart && _sprite.Animation == anim) return;

        _sprite.Play(anim);
        _sprite.Frame = 0;
        _lastFrame = -1;
        UpdateOffset();"""
new2 = """        try
        {
            if (_sprite == null || !IsInstanceValid(_sprite)) return;
            SpriteFrames? frames = _sprite.SpriteFrames;
            if (frames == null || !frames.HasAnimation(anim)) return;
            if (frames.GetFrameCount(anim) == 0) return;
            if (!restart && _sprite.Animation == anim) return;

            _sprite.Play(anim);
            _sprite.Frame = 0;
            _lastFrame = -1;
            UpdateOffset();
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 播放动作 {anim} 失败（已忽略）：{e.Message}");
        }"""
assert old2 in src, "PlayOnce 未匹配"
src = src.replace(old2, new2)

# 3)_Process 开头插入死亡分支
anchor = """    public override void _Process(double delta)
    {
        if (_sprite == null) return;
"""
insert = """    public override void _Process(double delta)
    {
        if (_sprite == null || !IsInstanceValid(_sprite)) return;

        if (_dead)
        {
            try
            {
                SpriteFrames? frames = _sprite.SpriteFrames;
                if (frames != null && frames.HasAnimation("death"))
                {
                    if (_sprite.Animation != "death")
                    {
                        _sprite.Play("death");
                        _sprite.Frame = 0;
                    }
                    else if (!_sprite.IsPlaying())
                    {
                        _sprite.Frame = frames.GetFrameCount("death") - 1;
                        _sprite.Pause();
                    }
                }
                UpdateOffset();
            }
            catch
            {
            }
            return;
        }
"""
assert anchor in src, "_Process 未匹配"
src = src.replace(anchor, insert, 1)

io.open(P, "w", encoding="utf-8", newline="").write(src)
print("修复完成：")
print("  · 死亡回调改为延迟执行 + 异常保护")
print("  · PlayOnce 全程 try/catch")
print("  · _Process 加入死亡分支（之前没生效）")