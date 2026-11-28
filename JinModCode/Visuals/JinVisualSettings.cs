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
/// 能量球（左下角 3/3）的调整。
/// </summary>
public sealed class EnergyCounterSettings
{
    /// <summary>true = 把旋转层（L2/L3）画到最上面（数字之下）。false = 保持 BaseLib 原始顺序。</summary>
    public bool LayersOnTop { get; set; } = true;

    /// <summary>Layer1（底座）放大倍率，1.0 = 原尺寸。</summary>
    public float Layer1Scale { get; set; } = 1.2f;

    /// <summary>Layer4（外框）放大倍率。</summary>
    public float Layer4Scale { get; set; } = 1.2f;

    /// <summary>Layer2（大火焰）不透明度倍率：1.0 = 原图，0.5 = 半透明。</summary>
    public float Layer2Alpha { get; set; } = 0.5f;

    /// <summary>Layer3（小火焰）不透明度倍率。</summary>
    public float Layer3Alpha { get; set; } = 0.5f;
}

/// <summary>
/// 超载残影：把过去的几帧留在画面上淡出。
/// 只有超载状态期间才会产生（OnlyDuringOverload 可关掉这个限制）。
/// </summary>
public sealed class OverloadTrailSettings
{
    /// <summary>总开关。</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>同时最多几个残影（对象池大小）= 最多能看到几帧。建议 3~6。</summary>
    public int GhostCount { get; set; } = 3;

    /// <summary>残影刚生成时的不透明度（0~1）——这是「最新那一帧」，越老越透明。</summary>
    public float SpawnAlpha { get; set; } = 0.62f;

    /// <summary>
    /// 每老一帧，透明度乘一次这个系数（0~1）。0.6 = 每层只剩上一层的 60%，
    /// 阶梯感明显；越大越接近，越小越断档。
    /// </summary>
    public float AlphaStep { get; set; } = 0.6f;

    /// <summary>动画停止换帧后，残影在这个秒数内一起淡掉（避免一直挂在画面上）。</summary>
    public float Lifetime { get; set; } = 0.35f;

    /// <summary>两次生成之间的最小间隔（秒），防止 instant 加速模式瞬间刷爆。</summary>
    public float MinInterval { get; set; } = 0.03f;

    /// <summary>残影染色，十六进制。只想看纯半透明就用 FFFFFF。</summary>
    public string Tint { get; set; } = "AFCBFF";

    /// <summary>true = 加法混合（发光拖影）；false = 普通半透明。</summary>
    public bool Additive { get; set; } = false;

    /// <summary>
    /// false = 残影画在主图之下（默认，也是正确的层级语义：主图是「最新那一帧」，永远在最上层，
    /// 残影按 老→新 依次压在它下面）。
    /// true = 把残影盖到主图上面（会让主图也被残影染色，只在需要「叠上去看」时用）。
    /// </summary>
    public bool DrawOnTop { get; set; } = false;

    /// <summary>true = 只在超载状态期间有残影。</summary>
    public bool OnlyDuringOverload { get; set; } = true;

    /// <summary>只对这些动作生效。空数组 = 全部动作（默认）。</summary>
    public List<string> Anims { get; set; } = [];
}

/// <summary>
/// 须佐形态的「白面残影」。
///
/// 触发时：琴恩本体播「overload」动作，同时在同一位置叠一个白面的半透明精灵，
/// 播白面那套动作（susanoo 帧）。残影本身就是一整个 AnimatedSprite2D：
///   · 不留自己的上一帧残影（不进残影池）
///   · 图层在琴恩之上
///   · 朝向每帧跟琴恩同步
/// </summary>
public sealed class SusanooGhostSettings
{
    /// <summary>总开关。</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>不透明度（0~1）。0.5 = 半透明。</summary>
    public float Alpha { get; set; } = 0.5f;

    /// <summary>在「生成帧里已经放大过的比例」之上再乘一个倍率，1.0 = 保持生成时的大小。</summary>
    public float Scale { get; set; } = 1.3f;

    /// <summary>白面残影的帧率。琴恩超载 11 帧 @12fps ≈ 0.92 秒，白面 24 帧 → 26 大约同时结束。</summary>
    public float Fps { get; set; } = 26f;

    /// <summary>播放速度倍率（1.0 = 正常速度，0.6 = 放慢到 60%）。</summary>
    public float Speed { get; set; } = 0.7f;

    /// <summary>true = 画在琴恩上面（默认）。</summary>
    public bool DrawOnTop { get; set; } = true;

    /// <summary>残影整体位移微调（画布像素，正 X 向右、正 Y 向下）。</summary>
    public float OffsetX { get; set; } = 0f;
    public float OffsetY { get; set; } = 0f;
}

/// <summary>
/// 动画纹章特效：播到指定动作时，角色纹章在背后浮现、停留、淡出放大。
///
/// 时间轴（秒）：FadeIn 淡入到 Alpha → Hold 保持 → FadeOut 淡出到 0 同时放大到 ScaleEnd 倍
/// 图层：立绘节点最底层（背景之上、所有残影之下）
/// </summary>
public sealed class CrestSettings
{
    /// <summary>总开关。</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>琴恩纹章图片。</summary>
    public string JinImage { get; set; } = "res://JinMod/images/charui/crest/crest_jin.png";

    /// <summary>白面纹章图片（须佐形态入场用）。</summary>
    public string HakumenImage { get; set; } = "res://JinMod/images/charui/crest/crest_hakumen.png";

    /// <summary>淡入时长（秒）。</summary>
    public float FadeIn { get; set; } = 0.3f;

    /// <summary>峰值不透明度（0~1）。</summary>
    public float Alpha { get; set; } = 0.8f;

    /// <summary>保持时长（秒）。</summary>
    public float Hold { get; set; } = 0.5f;

    /// <summary>淡出 + 放大时长（秒）。</summary>
    public float FadeOut { get; set; } = 0.3f;

    /// <summary>结束时的放大倍率。</summary>
    public float ScaleEnd { get; set; } = 1.5f;

    /// <summary>整体大小倍率（在立绘基准缩放之上乘）。</summary>
    public float Scale { get; set; } = 2.5f;

    /// <summary>位置微调（画布像素，正 X 向右、正 Y 向下）。</summary>
    public float OffsetX { get; set; } = -35f;
    public float OffsetY { get; set; } = -50f;

    /// <summary>会触发琴恩纹章的动作名。</summary>
    public List<string> Anims { get; set; } =
    [
        // 只放「一条演出里的第一个动作」：雪风=举盾/架势，冻牙冰刃=起手，避免同一次出牌放好几遍
        "overload",
        "ice_fang_blade",
        "ice_fang_blade_od",
        "ice_wing",
        "void_snowstorm_parry",
        "void_od_stance",
    ];
}

/// <summary>
/// 休息点（火堆）立绘替换。
///
/// 原作这里是 Spine 坐姿动画；我们隐藏 SpineSprite，换成自己的图片。
/// Scale 是「相对被隐藏那个 Spine 节点缩放」的倍率：1.0 ≈ 原大小。
/// GroundPad 是图片底部到脚底的空白像素（占位图下方留了 64px）。
/// </summary>
/// <summary>
/// 休息点立绘的「单槽位」覆盖参数。多人模式最多 4 个槽位（Character_1~4），
/// 每个槽位在场景里的位置/缩放不同（近大远小），所以允许逐槽位微调。
/// Scale 留 0 表示沿用 RestSite.Scale；OffsetX/OffsetY 为相对该槽位的额外平移。
/// </summary>
public sealed class RestSiteSlotSettings
{
    /// <summary>缩放倍率；0 = 沿用全局 RestSite.Scale。</summary>
    public float Scale { get; set; } = 0f;

    public float OffsetX { get; set; } = 0f;
    public float OffsetY { get; set; } = 0f;

    /// <summary>是否使用这一槽位的覆盖值（Scale&gt;0 即视为启用）。</summary>
    public bool IsSet => Scale > 0f;
}

/// <summary>
/// 休息点立绘的「按幕」覆盖参数。
/// 游戏里换幕会换背景（Act.CreateRestSiteBackground），凳子的位置跟着变，
/// 所以静态立绘需要按幕配不同的缩放/位移（键 = Act 的 Id.Entry，如 UNDERDOCKS）。
/// </summary>
/// <summary>
/// 剑气（冻牙冰刃的斩击特效）设置。
///
/// 15 帧逐帧 PNG（images/vfx/slash_wave/slash_wave_00..14.png）。
/// 试水功能：Enabled=false 即可整体关掉，回到原来的纯演出。
/// </summary>
public sealed class SlashWaveSettings
{
    /// <summary>总开关（关掉后完全不生成剑气）。</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>1.0 = 剑气高度与琴恩身高一致（约 278px）；0.8 就是八成高。</summary>
    public float HeightScale { get; set; } = 2f;

    /// <summary>画布 Z 层级：越大越靠上。默认 100 = 盖在所有生物之上。</summary>
    public int ZIndex { get; set; } = 100;

    /// <summary>播放帧率；15 帧 @20fps ≈ 0.75 秒。</summary>
    public float Fps { get; set; } = 20f;

    /// <summary>素材默认朝向是否为「朝左」（本套素材是朝左画的，所以默认 true）。</summary>
    public bool ArtFacesLeft { get; set; } = true;

    /// <summary>第几帧到达屏幕边缘（0 基）。默认第 10 帧。用于自动算速度。</summary>
    public int ReachEdgeFrame { get; set; } = 10;

    /// <summary>
    /// 固定速度（像素/秒）。&gt;0 时直接用它，不再按「第几帧到屏幕边缘」自动算。
    /// 自动算时用「一屏宽 / 到边缘的帧数」当参考距离，所以朝左朝右速度一致。
    /// </summary>
    public float Speed { get; set; } = 0f;

    /// <summary>触发帧（0 基）：冻牙冰刃 / OD 版播到这一帧时冒出剑气。默认第 12 帧。</summary>
    public int TriggerFrame { get; set; } = 12;

    /// <summary>起点相对琴恩身体中心的额外偏移（画布像素，正 X 向右）。</summary>
    public float OffsetX { get; set; } = 0f;
    public float OffsetY { get; set; } = 0f;

    /// <summary>额外的整体缩放微调（在 HeightScale 之上再乘）。</summary>
    public float ExtraScale { get; set; } = 1f;
}

public sealed class RestSiteActSettings
{
    public float Scale { get; set; } = 0f;
    public float OffsetX { get; set; } = 0f;
    public float OffsetY { get; set; } = 0f;

    /// <summary>该幕下的逐槽位覆盖（下标 0 = 1 号位 … 3 = 4 号位）。</summary>
    public List<RestSiteSlotSettings> Slots { get; set; } = new();

    public bool IsSet => Scale > 0f;
}

public sealed class RestSiteSettings
{
    public bool Enabled { get; set; } = true;

    /// <summary>立绘图片路径（res:// 或绝对路径都行）。</summary>
    public string Image { get; set; } = "res://JinMod/images/charui/rest_site/rest_00.png";

    /// <summary>相对原 Spine 节点缩放的倍率。1.0 = 原大小。</summary>
    public float Scale { get; set; } = 0.7f;

    /// <summary>整体位移（画布像素，正 X 向右、正 Y 向下）。</summary>
    public float OffsetX { get; set; } = 1525f;
    public float OffsetY { get; set; } = 360f;

    /// <summary>图片底部到「脚底」的空白像素，用来让坐姿落在同一地面线上。</summary>
    public float GroundPad { get; set; } = 64f;

    /// <summary>逐槽位覆盖（下标 0 = 1 号位 … 3 = 4 号位）。空 = 全部用上面的全局值。</summary>
    public List<RestSiteSlotSettings> Slots { get; set; } = new();

    /// <summary>按幕覆盖（键 = Act 的 Id.Entry，大写；例如 "UNDERDOCKS"）。没配的幕用上面的全局值。</summary>
    public Dictionary<string, RestSiteActSettings> Acts { get; set; } = new();
}

/// <summary>
/// 语音配置。
///
/// Lines：动作名 → wav 的 res:// 路径，播到该动作时播放对应语音。
/// 例：{ "ice_fang_blade": [ "res://JinMod/voice/ice_fang_blade_a.wav" ] }
/// 普通版和超载版是不同动作名（ice_fang_blade / ice_fang_blade_od），要各配一条。
/// 文件名一律用 ASCII；中文台词见 docs/语音中英对照.md。
/// </summary>
public sealed class VoiceSettings
{
    public bool Enabled { get; set; } = true;

    /// <summary>音量（0~1 线性）。默认 0.8 = 原始音量打八折，所有语音统一用这个基准。</summary>
    public float Volume { get; set; } = 0.8f;

    /// <summary>
    /// 动作名 → wav 路径数组。数组是**顺序播放**的：
    /// 前一条播完（AudioStreamPlayer.Finished）再播下一条。
    /// 例："ice_fang_blade_od": [ "a.wav", "b.wav" ] = 先 A 后 B。
    /// </summary>
    public Dictionary<string, string[]> Lines { get; set; } = new();

    /// <summary>
    /// 「随机播其中一条」的动作名列表。
    /// 列在这里的动作，Lines 里那组 wav 会被当成**候选池随机抽一条**播放（不按顺序、不连播）。
    /// 例："RandomOneOf": [ "ice_wing" ] → 冰翼月鸣在两条台词里随机一条。
    /// </summary>
    public List<string> RandomOneOf { get; set; } = new();

    /// <summary>
    /// 「延迟起播」：动作名 → 秒。到点后才开始播 Lines 里的语音（例：Boss 开场先站 0.5 秒再开口）。
    /// </summary>
    public Dictionary<string, float> StartDelay { get; set; } = new();

    /// <summary>
    /// 同一条目里多句语音之间的间隔（动作名 → 秒）。上一句播完后等这么久再播下一句。
    /// 例：Boss 开场两句之间停 0.5 秒。
    /// </summary>
    public Dictionary<string, float> GapBetweenLines { get; set; } = new();

    /// <summary>
    /// 「轮流播」的动作名列表：Lines 里那组 wav 按顺序循环（第 1 次播第 1 条，第 2 次第 2 条…）。
    /// 每条之间的计数是**每场战斗从 0 开始**（立绘节点每场重建）。
    /// 例："CycleOneOf": [ "ice_wing" ] → 冰翼月鸣开场必定第 1 条，之后两条轮流。
    /// </summary>
    public List<string> CycleOneOf { get; set; } = new();

    /// <summary>
    /// 「叠加语音」：和主语音**同时**播的第二路，用在须佐形态这种「琴恩 + 白面一起开口」的场合。
    /// 键随意（代码里按名字触发，例如 "susanoo"）；值是一组候选，**随机选一组**播放。
    /// 每组可以有自己的 CutShortAt（第一条播到该比例就切下一条）。
    /// </summary>
    public Dictionary<string, List<VoiceGroup>> Overlay { get; set; } = new();

    /// <summary>
    /// 提前打断的播放比例（0~1），按动作名配。
    /// 配了之后：除了最后一条，每条语音播到这个比例就被打断、立刻接下一句。
    /// 例："ice_fang_blade_od": 0.5 → 第一条播到 50% 就切到第二条。
    /// 不配 = 每条都完整播完。
    /// </summary>
    public Dictionary<string, float> CutShortAt { get; set; } = new();
}

/// <summary>
/// 叠加语音里的一组候选（按顺序播放，可配提前打断比例）。
/// </summary>
public sealed class VoiceGroup
{
    /// <summary>按顺序播放的 wav 路径。</summary>
    public string[] Paths { get; set; } = [];

    /// <summary>非最后一条播到这个比例就打断（0 = 不打断，全部完整播）。</summary>
    public float CutShortAt { get; set; }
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

    // ---------- 虚空刃雪风·超载（五闪） ----------

    /// <summary>超载版：架势 3 帧的帧率（播完停住等敌人出手）。</summary>
    public float VoidOdStanceFps { get; set; } = 12f;

    /// <summary>超载版：一闪拔刀 14 帧的帧率。</summary>
    public float VoidOdDraw1Fps { get; set; } = 20f;

    /// <summary>超载版：一闪 / 二~五闪 4 帧的帧率（穿身那一下）。</summary>
    public float VoidOdFlashFps { get; set; } = 24f;

    /// <summary>超载版：二~五闪拔刀 4 帧的帧率。</summary>
    public float VoidOdDraw2Fps { get; set; } = 20f;

    /// <summary>超载版：收刀 15 帧（含 jn414_10 的 10 帧定格）的帧率。</summary>
    public float VoidOdEndFps { get; set; } = 14f;

    /// <summary>超载版：每次穿身后落点 = 敌人中心 ± 这个距离（像素）。越大 = 闪得越远。</summary>
    public float VoidOdPassOffset { get; set; } = 278f;

    /// <summary>超载版：那一记 15 点伤害落在收刀的第几帧（0 基，从这一帧开始的那一刻结算；15 帧里 11 = jn414_11）。</summary>
    public float VoidOdBigHitFrame { get; set; } = 11f;

    // ---------- 冰翼月鸣 ----------

    /// <summary>冰翼月鸣：整段 23 帧的帧率。</summary>
    public float IceWingFps { get; set; } = 22f;

    // ---------- 炼狱冰夜 ----------

    /// <summary>炼狱冰夜：起手段 jn450 00~21（22 帧）的帧率。</summary>
    public float PurgatoryNightFps { get; set; } = 20f;

    /// <summary>炼狱冰夜：收尾段 jn450 21~37（17 帧）的帧率。定格抖动之后这段放慢演（越小人越慢）。</summary>
    public float PurgatoryNightEndFps { get; set; } = 10f;

    /// <summary>BOSS 战开场：统一帧率（等待 / 拔剑1 / 拔剑2 / 冰剑两段都用它）。</summary>
    public float IntroFps { get; set; } = 12f;

    /// <summary>BOSS 战开场：冰剑整体下移量（素材像素），让琴恩双脚落在冰圈内部。</summary>
    public float IntroIceOffsetY { get; set; } = 60f;

    /// <summary>BOSS 战开场：站定多少秒之后冰剑开始生成。</summary>
    public float IntroIceDelay { get; set; } = 3f;

    /// <summary>BOSS 战开场：站定多少秒之后开始拔剑1。</summary>
    public float IntroDrawDelay { get; set; } = 5.75f;

    /// <summary>炼狱冰夜：吊在剑上随机抖动的时长（秒），默认 1.5 秒。</summary>
    public float PurgatoryNightHoldSeconds { get; set; } = 1.5f;

    /// <summary>炼狱冰夜：抖动每隔多久换一帧（秒）。越小抖得越急。</summary>
    public float PurgatoryNightFlickerInterval { get; set; } = 0.15f;

    /// <summary>超载版：五闪落地后是否把模型反向（收刀背对）。左右两侧都按同一个开关处理，保证两边完全镜像。</summary>
    public bool VoidOdEndFlip { get; set; } = true;

    /// <summary>超载版：二~五闪（拔刀 + 穿身）的播放倍速，1 = 原速；一闪和收刀不受影响。</summary>
    public float VoidOdFastScale { get; set; } = 2f;

    /// <summary>站立多久后播放一次整理手套（秒）。</summary>
    public float GloveInterval { get; set; } = 9f;

    /// <summary>摆动补偿：0 = 不补偿；1 = 完全抵消身体摆动。</summary>
    public float SwayBlend { get; set; } = 0f;

    /// <summary>超载残影（过去的帧留在画面上淡出）。</summary>
    public OverloadTrailSettings OverloadTrail { get; set; } = new();

    /// <summary>须佐形态：叠加在琴恩身上的白面残影。</summary>
    public SusanooGhostSettings SusanooGhost { get; set; } = new();

    /// <summary>休息点（火堆）立绘替换。</summary>
    public RestSiteSettings RestSite { get; set; } = new();

    /// <summary>语音：动作名 → wav 路径。</summary>
    public VoiceSettings Voice { get; set; } = new();

    /// <summary>动画纹章特效。</summary>
    public CrestSettings Crest { get; set; } = new();

    /// <summary>剑气特效（冻牙冰刃试水）。</summary>
    public SlashWaveSettings SlashWave { get; set; } = new();


    /// <summary>「超载」动作的播放速度倍率（1.0 = 正常，0.6 = 放慢到 60%）。</summary>
    public float OverloadSpeed { get; set; } = 0.7f;

    /// <summary>能量球（左下角 3/3）的层级顺序与缩放。</summary>
    public EnergyCounterSettings EnergyCounter { get; set; } = new();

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
        ["void_od_stance"] = 1f,
        ["void_od_draw1"] = 1f,
        ["void_od_flash"] = 1f,
        ["void_od_draw2"] = 1f,
        ["void_od_end"] = 1f,
        ["ice_wing"] = 1f,
        ["purgatory_night"] = 1f,
        ["purgatory_night_end"] = 1f,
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
        ["void_od_stance"] = O(0f, 0f),
        ["void_od_draw1"] = O(0f, 0f),
        ["void_od_flash"] = O(0f, 0f),
        ["void_od_draw2"] = O(0f, 0f),
        ["void_od_end"] = O(0f, 0f),
        ["ice_wing"] = O(0f, 0f),
        ["purgatory_night"] = O(0f, 0f),
        ["purgatory_night_end"] = O(0f, 0f),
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
        ["void_od_stance"] = Zeros(3),
        ["void_od_draw1"] = Zeros(14),
        ["void_od_flash"] = Zeros(4),
        ["void_od_draw2"] = Zeros(4),
        ["void_od_end"] = Zeros(15),
        ["ice_wing"] = Zeros(23),
        ["purgatory_night"] = Zeros(22),
        ["purgatory_night_end"] = Zeros(17),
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

    /// <summary>
    /// 去掉 JSON 里的 // 行注释（方便在 visuals.json 里随手写备注）。
    /// 只在「不在字符串内」时处理，所以 "res://..." 这类路径不会被截断。
    /// </summary>
    private static string StripLineComments(string text)
    {
        var sb = new System.Text.StringBuilder(text.Length);
        bool inString = false;
        bool escaped = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (inString)
            {
                sb.Append(c);
                if (escaped) { escaped = false; }
                else if (c == '\\') { escaped = true; }
                else if (c == '"') { inString = false; }
                continue;
            }

            if (c == '"') { inString = true; sb.Append(c); continue; }

            if (c == '/' && i + 1 < text.Length && text[i + 1] == '/')
            {
                // 跳到行尾（保留换行，行号仍然对得上）
                while (i < text.Length && text[i] != '\n') i++;
                if (i < text.Length) sb.Append(text[i]);
                continue;
            }

            sb.Append(c);
        }

        return sb.ToString();
    }

    public static JinVisualSettings Load()
    {
        string dir = Path.GetDirectoryName(typeof(JinVisualSettings).Assembly.Location) ?? ".";

        // 用 .cfg 而不是 .json：游戏会把 mod 目录下**任何** .json 当成 mod 清单去解析
        // （连子目录都会扫），visuals.json 会报 "Caught ... mod manifest json"。
        string path = Path.Combine(dir, "config", "visuals.cfg");
        if (!File.Exists(path))
        {
            // 兼容老部署：config/visuals.json 或根目录的 visuals.json
            string legacyJson = Path.Combine(dir, "config", "visuals.json");
            if (!File.Exists(legacyJson)) legacyJson = Path.Combine(dir, "visuals.json");
            if (File.Exists(legacyJson)) path = legacyJson;
        }

        try
        {
            if (File.Exists(path))
            {
                // 支持 // 行注释（"res://..." 这种字符串里的 // 不受影响）
                string json = StripLineComments(File.ReadAllText(path));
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
