using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using JinMod.JinModCode.Character;
using JinMod.JinModCode.Extensions;
using JinMod.JinModCode.Mechanics;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 卡牌基类。
///
/// 金光规则（所有琴恩的卡通用）：
///   1. 卡面描述里含「当身」（包括「热气值50+当身」这种复合写法）
///      且当身条件成立（有敌人意图攻击）→ 冒金光
///   2. 卡面描述里含「超载」（包括「热气值50+当身+超载」）
///      且当前处于超载状态 → 冒金光
///   3. 费用不足 / 不可打出时 → 不冒光
/// </summary>
[Pool(typeof(JinModCardPool))]
public abstract class JinModCard(
    int cost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    bool showInCardLibrary = true) :
    CustomCardModel(cost, type, rarity, target, showInCardLibrary)
{
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            try
            {
                if (!IsMutable) return false;
                if (Owner == null || CombatState == null) return false;

                // 费用不足 / 被封印 / 无法打出 → 不冒光
                if (!CanPlay()) return false;

                string raw = Description.GetRawText() ?? string.Empty;

                if (raw.Contains("当身") && StanceMechanics.IsActive(CombatState))
                {
                    return true;
                }

                if (raw.Contains("超载") && OverloadMechanics.IsOverloaded(Owner.Creature))
                {
                    return true;
                }
            }
            catch
            {
                // 金光判断失败不影响游戏
            }

            return false;
        }
    }
}
