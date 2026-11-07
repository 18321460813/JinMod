using Godot;

namespace JinMod.JinModCode.Extensions;

// Mostly utilities to get asset paths.
//
// 注意：不能用 Path.Join。它在 Windows 上会拼出反斜杠（res://JinMod\images\...），
// 而 Godot 的 res:// 路径只认正斜杠，否则资源会被判定为不存在。
// 这里统一用正斜杠拼接。
public static class StringExtensions
{
    /// <summary>把若干路径段拼成 res:// 风格路径（始终使用正斜杠）。</summary>
    public static string ResJoin(params string[] parts)
    {
        return string.Join("/", new[] { MainFile.ResPath }.Concat(parts));
    }

    public static string ImagePath(this string path)
    {
        return ResJoin("images", path);
    }

    public static string CardImagePath(this string path)
    {
        string full = ResJoin("images", "card_portraits", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find card image path: " + full);
        return ResJoin("images", "card_portraits", "card.png");
    }

    public static string BigCardImagePath(this string path)
    {
        string full = ResJoin("images", "card_portraits", "big", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find big card image path: " + full);
        return ResJoin("images", "card_portraits", "big", "card.png");
    }

    public static string PowerImagePath(this string path)
    {
        string full = ResJoin("images", "powers", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find power image path: " + full);
        return ResJoin("images", "powers", "power.png");
    }

    public static string BigPowerImagePath(this string path)
    {
        string full = ResJoin("images", "powers", "big", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find big power image path: " + full);
        return ResJoin("images", "powers", "big", "power.png");
    }

    public static string RelicImagePath(this string path)
    {
        string full = ResJoin("images", "relics", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find relic image path: " + full);
        return ResJoin("images", "relics", "relic.png");
    }

    public static string BigRelicImagePath(this string path)
    {
        string full = ResJoin("images", "relics", "big", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find big relic image path: " + full);
        return ResJoin("images", "relics", "big", "relic.png");
    }

    public static string PotionImagePath(this string path)
    {
        string full = ResJoin("images", "potions", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find potion image path: " + full);
        return ResJoin("images", "potions", "potion.png");
    }

    public static string PotionOutlineImagePath(this string path)
    {
        string full = ResJoin("images", "potions", "outline", path);
        if (ResourceLoader.Exists(full)) return full;

        MainFile.Logger.Info("Could not find potion outline image path: " + full);
        return ResJoin("images", "potions", "outline", "potion.png");
    }

    public static string CharacterUiPath(this string path)
    {
        return ResJoin("images", "charui", path);
    }
}
