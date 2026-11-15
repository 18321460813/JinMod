using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Cards;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 战意带来的「本回合临时力量」。
///
/// 直接继承游戏的 TemporaryStrengthPower：它会给等量的 StrengthPower，
/// 并在回合结束把这份力量扣回去；标题/描述也由基类从来源卡自动取，
/// 所以这里只需要指回来源模型即可（写法同铁甲战士的 SetupStrikePower）。
///
/// 注意要显式实现 BaseLib 的 ICustomModel，否则能力 ID 不会加 JINMOD- 前缀，
/// 可能和别的 mod 撞名（编译器会用 STS003 提醒）。
/// </summary>
public class BattleSpiritPower : TemporaryStrengthPower, ICustomModel
{
    public override AbstractModel OriginModel => ModelDb.Card<BattleSpirit>();
}
