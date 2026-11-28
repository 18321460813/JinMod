using System;
using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Nodes;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Visuals;

/// <summary>
/// 剑气特效（冻牙冰刃试水版）。
///
/// 15 帧逐帧 PNG（images/vfx/slash_wave/slash_wave_00..14.png），
/// 从琴恩身体中心出现，**匀速**朝琴恩朝向飞出，第 ReachEdgeFrame 帧到达屏幕边缘，之后继续飞出屏幕。
///
/// 设计成「随时能整体关掉」：visuals.cfg 里 SlashWave.Enabled = false 就完全不生成。
/// </summary>
public partial class JinSlashWaveVfx : Node2D
{
    private const int FrameCount = 15;
    private const float JinTargetHeight = 278f;   // 琴恩在战斗里的显示身高
    private const float WaveContentHeight = 291f; // 切好的帧里气刃的最大内容高度

    private AnimatedSprite2D? _sprite;
    private float _dir = 1f;
    private float _speed;
    private float _elapsed;

    /// <summary>生成一道剑气。返回实例（自动在播完后自毁）。</summary>
    public static JinSlashWaveVfx? Spawn(JinAnimatedBody body, Node parent, SlashWaveSettings cfg)
    {
        try
        {
            if (!cfg.Enabled) return null;

            Texture2D[] textures = LoadFrames();
            if (textures.Length == 0)
            {
                MainFile.Logger.Warn("[JinMod] 剑气：没有找到帧图（images/vfx/slash_wave/）");
                return null;
            }

            var vfx = new JinSlashWaveVfx
            {
                Name = "JinSlashWave",
                // 画在所有生物之上（同一 canvas 里按 z 排序，不受父子节点顺序影响）
                ZIndex = cfg.ZIndex,
            };
            vfx.Setup(body, textures, cfg);
            parent.AddChild(vfx);
            vfx.GlobalPosition = body.BodyCenterGlobal + new Vector2(cfg.OffsetX, cfg.OffsetY);

            MainFile.Logger.Info(
                $"[JinMod] 剑气：{textures.Length} 帧 / {cfg.Fps:0.#}fps / 朝向 {(vfx._dir < 0 ? "左" : "右")}" +
                $" / 速度 {vfx._speed:0} px/s / 缩放 {vfx.Scale.X:0.###}");
            return vfx;
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 剑气生成失败（已忽略）：{e.Message}");
            return null;
        }
    }

    private void Setup(JinAnimatedBody body, Texture2D[] textures, SlashWaveSettings cfg)
    {
        float fps = Mathf.Max(1f, cfg.Fps);

        var frames = new SpriteFrames();
        frames.SetAnimationSpeed("default", fps);
        for (int i = 0; i < textures.Length; i++)
        {
            frames.AddFrame("default", textures[i]);
        }

        // 素材默认是「朝左」画的（帧 00→03 内容向左侧扩张）。
        // 所以：琴恩朝右 → 要翻转；朝左 → 保持原样。
        bool desiredRight = !body.FacingLeft;
        bool artRight = !cfg.ArtFacesLeft;

        _sprite = new AnimatedSprite2D
        {
            Name = "Wave",
            SpriteFrames = frames,
            Animation = "default",
            Centered = true,
            FlipH = desiredRight != artRight,
        };
        AddChild(_sprite);
        _sprite.Play("default");

        // 高度对齐琴恩：帧高 295（内容 269），按内容高对齐再乘微调
        float scale = JinTargetHeight / WaveContentHeight * cfg.HeightScale * cfg.ExtraScale;
        _sprite.Scale = new Vector2(scale, scale);

        // 飞行方向：和琴恩朝向一致
        _dir = desiredRight ? 1f : -1f;

        // 速度：朝左朝右必须一样快。
        // 原来用「到朝向那一侧屏幕边缘的距离」算，琴恩站在左侧时朝左只有 300px、
        // 朝右有 1600px，速度差 5 倍 —— 所以改成用「一屏宽」当参考距离。
        float timeToEdge = Mathf.Max(0.05f, cfg.ReachEdgeFrame / fps);
        Vector2 view = GetViewport()?.GetVisibleRect().Size ?? new Vector2(1920f, 1080f);
        float reference = Mathf.Max(1200f, view.X);
        _speed = cfg.Speed > 1f ? cfg.Speed : reference / timeToEdge;
    }

    /// <summary>从琴恩当前位置到对应方向屏幕边缘的距离（像素）。</summary>
    private float DistanceToEdge(JinAnimatedBody body)
    {
        try
        {
            Vector2 view = GetViewport()?.GetVisibleRect().Size ?? new Vector2(1920f, 1080f);
            float centerX = GlobalPosition.X;

            return _dir > 0
                ? Mathf.Max(200f, view.X - centerX)
                : Mathf.Max(200f, centerX);
        }
        catch
        {
            return 1200f;
        }
    }

    private static Texture2D[] LoadFrames()
    {
        var list = new List<Texture2D>();
        for (int i = 0; i < FrameCount; i++)
        {
            string path = $"res://JinMod/images/vfx/slash_wave/slash_wave_{i:00}.png";
            Texture2D? tex = ResourceLoader.Load<Texture2D>(path);
            if (tex == null) continue;
            list.Add(tex);
        }
        return list.ToArray();
    }

    public override void _Process(double delta)
    {
        if (_sprite == null || !IsInstanceValid(_sprite))
        {
            QueueFree();
            return;
        }

        _elapsed += (float)delta;

        // 匀速直线飞行
        Position += new Vector2(_dir * _speed * (float)delta, 0f);

        // 播完就自毁（帧数播完 或 超时兜底）
        int frameCount = _sprite.SpriteFrames?.GetFrameCount("default") ?? 0;
        float speed = (float)(_sprite.SpriteFrames?.GetAnimationSpeed("default") ?? 20.0);
        float total = frameCount / Mathf.Max(1f, speed);
        if (_elapsed > total + 0.2f)
        {
            QueueFree();
        }
    }
}
