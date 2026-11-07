import io
p = r"C:\dev\JinMod\tools\make_victory_frames.py"
src = io.open(p, encoding="utf-8").read()

helper = '''
def clean(im, margin=25):
    """只保留与主体相邻的连通块，去掉离体碎片。"""
    from collections import deque
    w, h = im.size
    a = im.getchannel("A").load()
    seen = set()
    comps = []
    for y in range(h):
        for x in range(w):
            if (x, y) in seen or a[x, y] < 24:
                continue
            q = deque([(x, y)])
            seen.add((x, y))
            pts = []
            while q:
                cx, cy = q.popleft()
                pts.append((cx, cy))
                for nx, ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                    if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and a[nx, ny] >= 24:
                        seen.add((nx, ny))
                        q.append((nx, ny))
            comps.append(pts)
    if not comps:
        return im
    comps.sort(key=len, reverse=True)
    main = comps[0]
    xs = [q[0] for q in main]
    ys = [q[1] for q in main]
    bx0, bx1 = min(xs) - margin, max(xs) + margin
    by0, by1 = min(ys) - margin, max(ys) + margin
    keep = [q for c in comps
            if bx0 <= sum(t[0] for t in c)/len(c) <= bx1
            and by0 <= sum(t[1] for t in c)/len(c) <= by1
            for q in c]
    mask = Image.new("L", im.size, 0)
    mp = mask.load()
    for x, y in keep:
        mp[x, y] = 255
    out = im.copy()
    out.putalpha(mask)
    return out


def trim(im):'''
src = src.replace("def trim(im):", helper, 1)
src = src.replace("        im = trim(Image.open(p).convert(\"RGBA\"))",
                  "        im = trim(clean(Image.open(p).convert(\"RGBA\")))")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("clean added to victory generator")