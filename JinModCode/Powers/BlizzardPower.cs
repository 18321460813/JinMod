using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Cards;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 吹雪造成的「本回合失力」。
///
/// 和战意的临时力量同源，只是 IsPositive = false（扣力量、回合结束还回去）。
/// 写法同中立牌「黑暗镣铐」的 DarkShacklesPower。
/// </summary>
public class BlizzardPower : TemporaryStrengthPower, ICustomModel
{
    public override AbstractModel OriginModel => ModelDb.Card<Blizzard>();

    protected override bool IsPositive => false;
}
