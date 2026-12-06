using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 复读。0 费技能，罕见。升级后获得**保留**（未升级不保留）。
/// 打出此牌后，本回合将你打出的牌置于你的抽牌堆顶端。
///
/// 实现方式是叠层 buff（参考原版「融入暗影」那类计数器能力）：
///   每打出一次复读 → 状态栏「复读」+1 层；每层 = 1 回合；
///   自己回合结束时减 1 层，减到 0 自动消失。
/// 所以一回合内打两次复读 = 2 层 = 本回合 + 下回合都生效，
/// 而不是「后打的那几张没吃到效果」。
///
/// 注意：这张牌自己**也**受效果影响 —— 当 buff 已经存在时打出第二张复读，
/// 它会被放到抽牌堆顶（符合卡面「你打出的牌」的写法）。
/// 第一张因为 buff 还不存在，照常进弃牌堆。
/// </summary>
public class Reread : JinModCard
{
    public Reread() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<RereadPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        MainFile.Logger.Info("[JinMod] 复读：复读 buff +1 层");
    }

    protected override void OnUpgrade()
    {
        // 升级：获得保留（和原版一致，直接在 OnUpgrade 里加词条；
        // CanonicalKeywords 在 canonical 实例上求值，那时 IsUpgraded 恒 false，所以不能写在那里）
        AddKeyword(CardKeyword.Retain);
    }
}
