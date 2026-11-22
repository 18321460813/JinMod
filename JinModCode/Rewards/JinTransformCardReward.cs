using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace JinMod.JinModCode.Rewards;

/// <summary>
/// 「连续变换」的战斗奖励：选一张牌变化。
///
/// 原版没有「变化」类的奖励（只有移除 / 升级），所以这里自己做一个：
///   · 描述用 mod 自己的键（cards 表，和卡牌文案同一张表）
///   · 点击后走原版的牌组变化选择界面（CardSelectCmd.FromDeckForTransformation），
///     确认后再用变化的 RNG（Player.PlayerRng.Transformations）逐张变掉
/// 结构照抄原版 CardRemovalReward / CardUpgradeReward。
///
/// **存读档（SL）要点**：原版只靠 SerializableReward.RewardType 重建奖励，
/// 我们这类自定义奖励会被还原成「升级一张牌」。所以序列化时在 PredeterminedModelId
/// 里打一个标记，读档时由 JinTransformRewardPatch 认出来重建成本类。
/// </summary>
public class JinTransformCardReward : Reward
{
    /// <summary>存档里的身份标记（ModelId 是 record，值相等即可比较）。</summary>
    public static readonly ModelId MarkerId = new("JINMOD", "TRANSFORM_REWARD");

    private static string RewardIcon => ImageHelper.GetImagePath("ui/reward_screen/reward_icon_card_upgrade.png");

    protected override RewardType RewardType => RewardType.UpgradeCard;

    public override int RewardsSetIndex => 8;

    protected override string IconPath => RewardIcon;

    public static IEnumerable<string> AssetPaths => [RewardIcon];

    public override bool IsPopulated => true;

    public override LocString Description => new("cards", "JINMOD-REWARD_CARD_TRANSFORM");

    public JinTransformCardReward(Player player) : base(player)
    {
    }

    public override void Populate()
    {
    }

    /// <summary>打上标记，读档时能认出这是我们自己的奖励。</summary>
    public override SerializableReward ToSerializable()
    {
        SerializableReward save = base.ToSerializable();
        save.PredeterminedModelId = MarkerId;
        return save;
    }

    protected override async Task<bool> OnSelect()
    {
        if (Player == null) return false;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1)
        {
            Cancelable = true,
        };

        var selected = (await CardSelectCmd.FromDeckForTransformation(Player, prefs)).ToList();
        if (selected.Count == 0) return false;

        Rng rng = Player.PlayerRng.Transformations;
        foreach (var card in selected)
        {
            await CardCmd.TransformToRandom(card, rng);
        }

        MainFile.Logger.Info($"[JinMod] 连续变换：变化了 {selected.Count} 张牌");
        return true;
    }

    public override void MarkContentAsSeen()
    {
    }
}
