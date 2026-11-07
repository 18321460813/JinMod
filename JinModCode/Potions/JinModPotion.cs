using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using JinMod.JinModCode.Character;
using JinMod.JinModCode.Extensions;

namespace JinMod.JinModCode.Potions;

[Pool(typeof(JinModPotionPool))]
public abstract class JinModPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}