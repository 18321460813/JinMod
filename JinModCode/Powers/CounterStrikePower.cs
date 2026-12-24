using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Cards;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 打康带来的「本回合临时力量」。
/// 写法同铁甲战士的 SetupStrikePower / 本模组的 BattleSpiritPower：
/// 继承 TemporaryStrengthPower，回合结束把这份力量扣回去；
/// 标题/描述由基类从来源卡自动取。
/// </summary>
public class CounterStrikePower : TemporaryStrengthPower, ICustomModel
{
    public override AbstractModel OriginModel => ModelDb.Card<CounterStrike>();
}
