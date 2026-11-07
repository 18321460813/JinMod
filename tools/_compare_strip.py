import glob, os, sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from make_idle_frames import load, align, strip_mask, best_shift
import make_idle_frames as M

for ratio in (0.15, 0.30, 0.55):
    M.STRIP_RATIO = ratio
    idle = load("jn000"); glove = load("jn001")
    print(f"\n--- 底部 {ratio*100:.0f}% 条纹 ---")
    print("idle 位移 :", align(idle))
    print("glove 位移:", align(glove))