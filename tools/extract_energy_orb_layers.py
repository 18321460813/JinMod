# 从游戏的 SlayTheSpire2.pck 里抽出「能量球」的 5 张图层（原图 256×256，可选输出 128×128）。
#
# 背景：每个角色的能量球在原版里是一个场景（combat/energy_counters/<角色>_energy_counter），
# 场景引用 5 张 png 图层：
#   Layer1  静态（底座）
#   Layer2  自转（1 倍速）
#   Layer3  自转（2 倍速）
#   Layer4  静态（外框/高光）
#   Layer5  静态（最上层）
#
# 本脚本的做法：pck 的目录表读不动（游戏把目录放在了文件尾部且布局不同），
# 但纹理数据本身是 "GST2" 头 + 里面直接嵌 WebP，所以按内容扫描即可：
#   GST2 头： +0 magic, +8 u32 宽, +12 u32 高, +56 起是 WebP(RIFF)
#
# 用法：
#   python extract_energy_orb_layers.py dump                 # 把所有正方形纹理导到 ./ref_orbs 并拼总览
#   python extract_energy_orb_layers.py export defect 512 516 128 <输出目录>
#
# 已知索引（256×256 那批，先 dump 再按总览图确认）：
#   defect   512..516   （蓝）
#   ironclad 517..521   （红）
import io
import os
import struct
import sys

from PIL import Image, ImageDraw

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"


def scan_gst2():
    offs = []
    with open(PCK, "rb") as f:
        chunk_size = 64 << 20
        carry = b""
        base = 0
        while True:
            buf = f.read(chunk_size)
            if not buf:
                break
            chunk = carry + buf
            i = 0
            while True:
                i = chunk.find(b"GST2", i)
                if i < 0:
                    break
                offs.append(base + i - len(carry))
                i += 1
            base += len(buf)
            carry = chunk[-8:]
    return offs


def iter_square_textures():
    """产出 (序号, 宽, 高, PIL.Image)，只包含正方形且 64~512 的纹理。"""
    idx = 0
    with open(PCK, "rb") as f:
        for o in scan_gst2():
            f.seek(o)
            head = f.read(64)
            if len(head) < 64 or head[56:60] != b"RIFF":
                continue
            w, h = struct.unpack_from("<II", head, 8)
            if w != h or not (64 <= w <= 512):
                continue
            riff_len, = struct.unpack_from("<I", head, 60)
            f.seek(o + 56)
            blob = f.read(8 + riff_len)
            try:
                img = Image.open(io.BytesIO(blob)).convert("RGBA")
            except Exception:
                continue
            yield idx, w, h, img
            idx += 1


def dump(outdir):
    os.makedirs(outdir, exist_ok=True)
    items = list(iter_square_textures())
    print("正方形纹理:", len(items))
    cell, cols = 120, 10
    rows = (len(items) + cols - 1) // cols
    sheet = Image.new("RGBA", (cols * cell, rows * (cell + 16)), (30, 30, 36, 255))
    draw = ImageDraw.Draw(sheet)
    for i, (w, h, img) in enumerate((w, h, img) for _, w, h, img in items):
        img.save(os.path.join(outdir, f"cand{i:03d}_{w}x{h}.png"))
        thumb = img.resize((cell - 8, cell - 8), Image.LANCZOS)
        x, y = (i % cols) * cell, (i // cols) * (cell + 16)
        sheet.alpha_composite(thumb, (x + 4, y + 4))
        draw.text((x + 6, y + cell), f"{i} {w}", fill=(200, 220, 255, 255))
    sheet.save(os.path.join(outdir, "_sheet.png"))
    print("输出目录:", outdir)


def export(name, first, last, size, outdir):
    os.makedirs(outdir, exist_ok=True)
    want = list(range(first, last + 1))
    got = {}
    for i, w, h, img in iter_square_textures():
        if i in want:
            got[i] = img
        if len(got) == len(want):
            break
    layers = []
    for n, i in enumerate(want, start=1):
        img = got[i].resize((size, size), Image.LANCZOS)
        path = os.path.join(outdir, f"{name}_orb_layer_{n}.png")
        img.save(path)
        layers.append(img)
        print("saved", path)

    stack = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    for im in layers:
        stack = Image.alpha_composite(stack, im)
    stack.save(os.path.join(outdir, "_composite.png"))


if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "dump"
    if cmd == "dump":
        dump(os.path.join(os.getcwd(), "ref_orbs"))
    elif cmd == "export":
        export(sys.argv[2], int(sys.argv[3]), int(sys.argv[4]), int(sys.argv[5]), sys.argv[6])
    else:
        print(__doc__)
