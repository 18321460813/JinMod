import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

clean_fn = '''
def clean(im, margin=20):
    from collections import deque
    w, h = im.size
    a = im.getchannel("A").load()
    seen = set()
    comps = []
    for y0 in range(h):
        for x0 in range(w):
            if (x0, y0) in seen or a[x0, y0] < 24:
                continue
            q = deque([(x0, y0)])
            seen.add((x0, y0))
            pts = []
            while q:
                x, y = q.popleft()
                pts.append((x, y))
                for nx, ny in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
                    if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and a[nx, ny] >= 24:
                        seen.add((nx, ny))
                        q.append((nx, ny))
            comps.append(pts)
    if not comps:
        return im
    comps.sort(key=len, reverse=True)
    main = comps[0]
    xs = [p[0] for p in main]
    ys = [p[1] for p in main]
    bx0, bx1 = min(xs) - margin, max(xs) + margin
    by0, by1 = min(ys) - margin, max(ys) + margin
    keep = [p for c in comps
            if bx0 <= sum(q[0] for q in c)/len(c) <= bx1
            and by0 <= sum(q[1] for q in c)/len(c) <= by1
            for p in c]
    mask = Image.new("L", im.size, 0)
    mp = mask.load()
    for x, y in keep:
        mp[x, y] = 255
    out = im.copy()
    out.putalpha(mask)
    return out


def trim(im):'''

if "def clean(" not in src:
    src = src.replace("def trim(im):", clean_fn)

old = "imgs = [trim(Image.open(p).convert(\"RGBA\")) for p in files]"
new = "imgs = [trim(clean(Image.open(p).convert(\"RGBA\"))) for p in files]"
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("clean restored")