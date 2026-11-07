import io
# 注释同步
p = r"C:\dev\JinMod\JinModCode\Cards\SuperOverloadBlade.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace("/// 0 费，固有 + 消耗。进入超载状态 3(4) 回合，抽 3(4) 张牌。",
                  "/// 0 费，固有 + 保留 + 消耗。进入超载状态 3(4) 回合，抽 3(4) 张牌。")
io.open(p, "w", encoding="utf-8", newline="").write(src)

# 文档同步
for path, old, new in [
    (r"C:\dev\JinMod\docs\如月琴恩-设计导图.md",
     "- 超级强的超载绝刀（先古）0c：固有，消耗。",
     "- 超级强的超载绝刀（先古）0c：固有，保留，消耗。"),
    (r"C:\dev\JinMod\docs\如月琴恩-设计导图.mm",
     '超级强的超载绝刀（先古）0c：固有，消耗。',
     '超级强的超载绝刀（先古）0c：固有，保留，消耗。'),
]:
    try:
        t = io.open(path, encoding="utf-8").read()
        if old in t:
            io.open(path, "w", encoding="utf-8", newline="").write(t.replace(old, new))
            print("已更新", path.split(chr(92))[-1])
    except FileNotFoundError:
        pass
print("完成")