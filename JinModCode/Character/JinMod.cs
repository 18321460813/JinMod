using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using JinMod.JinModCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

namespace JinMod.JinModCode.Character;

public class JinMod : PlaceholderCharacterModel
{
    public const string CharacterId = "JinMod";
    
    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 75;
    
    public override IEnumerable<CardModel> StartingDeck => [
        // 打击 ×4
        ModelDb.Card<Cards.StrikeJin>(),
        ModelDb.Card<Cards.StrikeJin>(),
        ModelDb.Card<Cards.StrikeJin>(),
        ModelDb.Card<Cards.StrikeJin>(),
        // 防御 ×4
        ModelDb.Card<Cards.DefendJin>(),
        ModelDb.Card<Cards.DefendJin>(),
        ModelDb.Card<Cards.DefendJin>(),
        ModelDb.Card<Cards.DefendJin>(),
        // 雾枪 ×1（热气值 25 → 冰寒）
        ModelDb.Card<Cards.MistSpear>(),
        // 超载绝刀 ×1（进入超载）
        ModelDb.Card<Cards.OverloadBlade>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<Relics.IkarugaHero>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<JinModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<JinModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<JinModPotionPool>();

    /// <summary>
    /// 战斗左下角的能量球。
    ///
    /// 原版每个角色都用一整个场景（`{角色}_energy_counter.tscn`），不换场景就只能沿用铁甲战士的。
    /// BaseLib 提供了一条不用碰 Godot 编辑器的路：给 5 张 128×128 的 PNG 图层，
    /// 它自己拼出一个 NEnergyCounter（数字标签、粒子、能量归零变暗、图层自转都会自动处理）。
    ///
    ///   Layer1 静态最底层 ｜ Layer2 自转（1 倍速）｜ Layer3 自转（2 倍速）
    ///   Layer4 静态覆盖层 ｜ Layer5 静态顶层
    ///
    /// 只有 5 张图都在 `images/charui/` 下时才启用；缺任何一张就返回 null，
    /// 继续用铁甲战士的球（保证不会白屏/报错）。画好图重新 build 就自动生效。
    /// </summary>
    public override CustomEnergyCounter? CustomEnergyCounter =>
        Enumerable.Range(1, 5).All(i => ResourceLoader.Exists($"energy_layer{i}.png".CharacterUiPath()))
            ? new CustomEnergyCounter(
                EnergyLayerPath,
                new Color("16233F"),   // 数字「3/3」的描边色
                new Color("9BD8FF"))   // 能量粒子（爆闪）颜色
            : null;

    private static string EnergyLayerPath(int layer) => $"energy_layer{layer}.png".CharacterUiPath();
    
    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets. 
        These are just some of the simplest assets, given some placeholders to differentiate your character with. 
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();

    /// <summary>
    /// 头像的「描边层」：远古对话气泡 / HUD 头像下面垫的那张。
    /// 不提供的话会落回原版默认图，看起来像有个灰影压在琴恩头像下面。
    /// 素材是「纯白剪影」（RGB 全 255，alpha 沿用头像）。
    /// </summary>
    public override string CustomIconOutlineTexturePath =>
        "character_icon_char_name_outline.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}