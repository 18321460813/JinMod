using System.Text;
using Godot;

namespace JinMod.JinModCode.Visuals;

/// <summary>
/// 语音（WAV）加载与解析。
///
/// 不走 Godot 的音频 import 流程（那要求构建时跑一次资源导入，跨环境容易出问题），
/// 而是直接读 pck 里的原始字节、自己解析 RIFF/WAVE 头，构造 AudioStreamWav。
///
/// 只支持 PCM（16bit / 8bit，单/双声道）—— BBCF 拆出来的语音都是 16bit 单声道 44.1kHz。
/// 解析结果按路径缓存，同一句反复播不会重复解析。
/// </summary>
public static class JinVoice
{
    private static readonly Dictionary<string, AudioStreamWav?> Cache = new();

    public static AudioStreamWav? Load(string resPath)
    {
        if (Cache.TryGetValue(resPath, out AudioStreamWav? cached))
        {
            return cached;
        }

        AudioStreamWav? stream = null;
        try
        {
            byte[]? bytes = Godot.FileAccess.GetFileAsBytes(resPath);
            if (bytes == null || bytes.Length == 0)
            {
                MainFile.Logger.Warn($"[JinMod] 语音读取失败（文件不存在？）：{resPath}");
            }
            else
            {
                stream = Parse(bytes);
                if (stream == null)
                {
                    MainFile.Logger.Warn($"[JinMod] 语音解析失败（不是 PCM WAV？）：{resPath}");
                }
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 语音加载异常 {resPath}：{e.Message}");
        }

        Cache[resPath] = stream;
        return stream;
    }

    private static AudioStreamWav? Parse(byte[] b)
    {
        if (b.Length < 12) return null;
        if (Encoding.ASCII.GetString(b, 0, 4) != "RIFF") return null;
        if (Encoding.ASCII.GetString(b, 8, 4) != "WAVE") return null;

        int channels = 1;
        int rate = 44100;
        int bits = 16;
        byte[]? pcm = null;

        int pos = 12;
        while (pos + 8 <= b.Length)
        {
            string id = Encoding.ASCII.GetString(b, pos, 4);
            int size = BitConverter.ToInt32(b, pos + 4);
            int dataStart = pos + 8;
            if (size < 0 || dataStart + size > b.Length) break;

            if (id == "fmt ")
            {
                channels = BitConverter.ToInt16(b, dataStart + 2);
                rate = BitConverter.ToInt32(b, dataStart + 4);
                bits = BitConverter.ToInt16(b, dataStart + 14);
            }
            else if (id == "data")
            {
                pcm = new byte[size];
                Array.Copy(b, dataStart, pcm, 0, size);
            }

            pos = dataStart + size + (size % 2);
        }

        if (pcm == null || pcm.Length == 0) return null;

        return new AudioStreamWav
        {
            Data = pcm,
            Format = bits == 8 ? AudioStreamWav.FormatEnum.Format8Bits : AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = rate,
            Stereo = channels >= 2,
        };
    }
}
