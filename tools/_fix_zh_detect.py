import io
p = r"C:\dev\JinMod\tools\extract_all_ancient_dialogues.py"
src = io.open(p, encoding="utf-8").read()

old = '''TRAD = set("達諾歐爾庫築茲衛聖聽與為個來後點們這時會說話寶劍難麼開啟裝讓給還過從對將無產傷術體發樣種應該")'''
new = '''TRAD = set("達諾歐爾庫築茲衛聖聽與為個來後點們這時會說話寶劍難麼開啟裝讓給還過從對將無產傷術體發樣種應該"
           "鐵戰士獵手機亡靈契約師儲君建築師弗涅奧佩普洛巴斯坦克特卡塔拉瓦庫惡魔毀滅們牠祂")

SIMP = set("达诺欧尔库兹卫圣听与为个来后点们这时会说话宝剑难么开启装让给还过从对将无产伤术体发样种应该"
           "铁战士猎手机亡灵契约师储君建筑师弗涅奥佩普洛巴斯坦克特卡塔拉瓦库恶魔毁灭它们")'''
assert old in src
src = src.replace(old, new)

old2 = '''def is_zh_simplified(s: str) -> bool:
    cjk = len(CJK.findall(s))
    if cjk < 200:
        return False
    trad = sum(1 for c in s if c in TRAD)
    return trad / max(1, cjk) < 0.15'''
new2 = '''def is_zh_simplified(s: str) -> bool:
    cjk = len(CJK.findall(s))
    if cjk < 200:
        return False
    trad = sum(1 for c in s if c in TRAD)
    simp = sum(1 for c in s if c in SIMP)
    return simp > 5 and simp > trad * 2'''
assert old2 in src
src = src.replace(old2, new2)

io.open(p, "w", encoding="utf-8", newline="").write(src)
print("判据已改为简繁专用字对比")