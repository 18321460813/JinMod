#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成「卡牌专属动作」帧。

源帧都在 JinMod-素材-v0.1.0\\anim\\<动作名>\\ 里（BBCF 原始帧，含特效），
输出到 JinMod\\JinMod\\images\\charui\\anim\\<anim>_XX.png。

在 ANIMS 里加一条就能做下一个动作：
  anim       输出用的帧前缀（= 代码里的动作名）
  extra_top  头顶额外留白（这个动作最高的那帧减去 738 就是下限）
  fps        只写进 anims.json 备查，真正播放帧率在 visuals.json
  sources    [(源目录, 源前缀, 取前几张), ...]，按顺序接起来

对齐规则：脚掌中心对齐画布中心、底边对齐地面线（768-30+extra_top）、最后整帧水平镜像。

**底边不是无限往下认**。剑尖扎进地面、冰刃拖到脚下时，内容底边会远远低于脚底；
如果直接拿「内容最底边」贴地面，就会把整个人顶到空中
（超载版第 33~37、39 帧原本就是这么飘起来的，脚离地 124px）。
现在竖直对齐取 min(内容底边, 脚底 + FOOT_TOL)：
  - 脚是实心的一坨，foot_row() 从下往上找第一条「够宽的横条」，细长的剑身/冰刃会被跳过；
  - 只允许内容底边比脚底低 FOOT_TOL（源图像素）以内，超出的部分不参与对齐。
正常情况下（脚踩地、内容底边≈鞋底轮廓）这条规则和以前完全一样，输出逐字节不变；
只有「剑插进地里」那几帧才会改成按脚底对齐，脚落回地面，剑尖留在画布底部。
画布会自动加高，把伸到地面线以下的剑尖装进去，不会被切掉。

配套注意：画布加高后 visual.json 里 AnimOffsets.<anim>.Y 不要再写一遍 -extra_top，
anims.json 的 y_offset 已经负责竖直对齐，两个都写会变成双倍位移。
"""
import glob
import json
import math
import os
import re
import statistics

from PIL import Image, ImageEnhance

PKG = r"D:\JinMod\JinMod-素材-v0.1.0\anim"
OUT = r"D:\JinMod\JinMod\JinMod\images\charui\anim"
PAD = 30

# 地面线以下再留这么多像素，别让剑尖贴着画布边缘
BOTTOM_MARGIN = 20
# 成品画布上「算作脚/膝」的最小横条宽度（像素）；剑身/冰刃只有 11~13 宽
FOOT_MINW = 14
# 内容底边最多允许比脚底低这么多（源图像素）；超出的部分不参与竖直对齐。
# 实测正常帧只低 1~2 像素（鞋底那道深色轮廓），所以取 2：
# 正常帧的取整结果和旧版完全一致，只有「剑扎进地里」那几帧（低 79~80）会改按脚底对齐。
FOOT_TOL = 2

SRC_IF = os.path.join(PKG, "冻牙冰刃")      # jn430 1~27 帧
SRC_OD = os.path.join(PKG, "冻牙冰刃OD")    # jn330 超载版
SRC_VS = os.path.join(PKG, "虚空刃雪风")     # jn432 1~8 帧，未触发当身
SRC_VS_S = os.path.join(PKG, "虚空刃雪风当身")  # jn433 1~37 帧，触发当身

# 虚空刃雪风·超载（三段）：五闪穿身的素材，拔刀/闪/收刀分开切
SRC_VS_OD = os.path.join(PKG, "虚空刃雪风过载")
OD_STANCE = os.path.join(SRC_VS_OD, "1_架势")      # jn432 00~02
OD_DRAW1 = os.path.join(SRC_VS_OD, "2_一闪拔刀")    # jn433 00~13
OD_FLASH = os.path.join(SRC_VS_OD, "3_一闪")        # 1~4.png（二闪同素材）
OD_DRAW2 = os.path.join(SRC_VS_OD, "4_二闪拔刀")    # jn433 02~05
OD_END = os.path.join(SRC_VS_OD, "6_五闪收刀")      # jn414 09~14

# 冰翼月鸣：jn431 00~22（23 张）拆成 起手 / 循环斩 / 收尾
SRC_IW = os.path.join(PKG, "冰翼月鸣")

# 炼狱冰夜：jn450 00~37。
#   purgatory_night      00~21  起手 → 压刀蓄势
#   purgatory_night_end  21~37  收尾（01 卡在 29 帧定格那一段后面）
# 源目录里还有 jn450_29add01~04：那是第 29 帧的**同一姿势的其它画法**（披风飘向不同），
# 不是叠加图层。一起塞进序列会变成同一个姿势连播 5 帧的抽搐，所以排除掉。
SRC_PN = os.path.join(PKG, "炼狱冰夜")
PN_TOP = 224          # 最高的 jn450_26 是 584px，×1.5736 ≈ 919，需要 211 起步

# BOSS 战开场：jn600 00~18 拆三段，冰剑 vrjnef600 00~08 拆两段
#   等待   jn600_00~03  循环
#   拔剑1  jn600_04~10  抬手
#   拔剑2  jn600_11~18  抽剑挥出
#   冰剑生成 vrjnef600_00~04（停在最后一帧）/ 冰剑碎裂 vrjnef600_05~08
SRC_INTRO = os.path.join(PKG, "开场动作")
SRC_IN_WAIT = os.path.join(SRC_INTRO, "等待")
SRC_IN_D1 = os.path.join(SRC_INTRO, "拔剑1")
SRC_IN_D2 = os.path.join(SRC_INTRO, "拔剑2")
SRC_ICE = os.path.join(PKG, "冰剑")
SRC_ICE_FORM = os.path.join(SRC_ICE, "冰剑生成")
SRC_ICE_BREAK = os.path.join(SRC_ICE, "冰剑碎裂")

# 开场这段人物只站着（375px 高），单独用一张矮画布，脚下仍是 30px 预留
IN_CANVAS_H = 768
# 冰剑在画面里的位置与大小：
#   位置 —— 柱体从 x=896 移到 820，向琴恩靠近 76px（人物脚底位置不变）。
#   高度 —— 从 0.854 增到 0.94，放大约 10%，成型后约 580px 高。
#   横向 —— 用「晶体柱体」当轴；完整保留两侧冰屑，人物在其上层绘制。
ICE_X = 820
ICE_SCALE = 0.94

# 虚空刃雪风的当身版拆成三段，三段必须用同一个 extra_top，地面线才会对齐：
#   parry  jn432 00~02  摆好当身架势后停住，等敌人出手（取普通版前 3 帧）
#   dash   jn433 00~23  压低冲刺 + 横向飞身斩（前 2 帧原本是架势，现在并进冲刺）
#   end    jn433 24~36  收招
VS_TOP = 128

ANIMS = [
    {
        "anim": "ice_fang_blade",
        "extra_top": 320,
        "fps": 20.0,
        "sources": [(SRC_IF, "jn430", 27)],
    },
    {
        # 超载版 = 普通版前 25 帧 + 超载专用 27 帧
        "anim": "ice_fang_blade_od",
        "extra_top": 416,
        "fps": 20.0,
        "sources": [(SRC_IF, "jn430", 25), (SRC_OD, "jn330", 27)],
    },
    {
        # 未触发当身：整段 8 帧，高度没超基准画布，不用加高
        "anim": "void_snowstorm",
        "extra_top": 0,
        "fps": 16.0,
        "sources": [(SRC_VS, "jn432", 0, 8)],
    },
    {
        "anim": "void_snowstorm_parry",
        "extra_top": VS_TOP,
        "fps": 12.0,
        "sources": [(SRC_VS, "jn432", 0, 3)],
    },
    {
        "anim": "void_snowstorm_dash",
        "extra_top": VS_TOP,
        "fps": 18.0,
        "sources": [(SRC_VS_S, "jn433", 0, 24)],
    },
    {
        "anim": "void_snowstorm_end",
        "extra_top": VS_TOP,
        "fps": 20.0,
        "sources": [(SRC_VS_S, "jn433", 24, 13)],
    },
    # ---------- 虚空刃雪风·超载（五闪）三段 ----------
    {
        # 架势：jn432 00~02，播完停住等敌人出手
        "anim": "void_od_stance",
        "extra_top": VS_TOP,
        "fps": 12.0,
        "sources": [(OD_STANCE, "jn432", 3)],
    },
    {
        # 一闪拔刀：jn433 00~13（14 帧）
        "anim": "void_od_draw1",
        "extra_top": VS_TOP,
        "fps": 20.0,
        "sources": [(OD_DRAW1, "jn433", 14)],
    },
    {
        # 一闪 / 二~五闪：素材是 1.png~4.png，用 @num 按数字排序取
        "anim": "void_od_flash",
        "extra_top": VS_TOP,
        "fps": 24.0,
        "sources": [(OD_FLASH, "@num", 4)],
    },
    {
        # 二~五闪拔刀：jn433 02~05（4 帧）
        "anim": "void_od_draw2",
        "extra_top": VS_TOP,
        "fps": 20.0,
        "sources": [(OD_DRAW2, "jn433", 4)],
    },
    {
        # 收刀：jn414 09~14，其中 jn414_10 是定格帧，重复 9 次做出明显停顿
        # （09 + 10×10 + 11~14 = 15 帧；jn414_11 落在第 11 张，15 点伤害就卡在这一帧开头）
        "anim": "void_od_end",
        "extra_top": VS_TOP,
        "fps": 14.0,
        "sources": [(OD_END, "jn414", 6)],
        "repeat": {1: 9},
    },
    # ---------- 冰翼月鸣（jn431 00~22 整段一次播完） ----------
    {
        # 23 张一次播完：起手、连斩、收刀都在同一条动画里，
        # 卡面的 N 段伤害只是在这一条里按时间点结算，不再重播同一段。
        "anim": "ice_wing",
        "extra_top": VS_TOP,
        "fps": 22.0,
        "sources": [(SRC_IW, "jn431", 23)],
    },
    # ---------- 炼狱冰夜（两段，中间由代码随机抖动 19/20/21 约 3 秒） ----------
    {
        "anim": "purgatory_night",
        "extra_top": PN_TOP,
        "fps": 20.0,
        "sources": [(SRC_PN, "jn450", 0, 22)],
        "exclude": "add",
        # 15~21 帧是「剑插在地上、人吊在剑上」的悬空姿势，必须按剑尖对齐
        "align": "bottom",
        # 横向锚点：源帧里最右侧那段鞋底（整帧镜像后 = 游戏里靠近屏幕左边的那只脚，踩地不动）
        "xanchor": "sole_edge",
        # 逐帧横向修正（画布像素）：需要手工微调某帧时在这里加 {帧号: 像素}
        "xoffset": {12: 25, 13: 40},
        # 支点脚外沿对齐到待机那只脚的 504（-161 = 504 - 665）
        "xshift": 161,
    },
    {
        "anim": "purgatory_night_end",
        "extra_top": PN_TOP,
        "fps": 20.0,
        # 21~37 全部收进来（含 29 的四个 add 变体：那是同一姿势下披风的不同画法，
        # 连播看起来就是「撑着剑站住、披风飘动」），21 + 4 = 25 张
        "sources": [(SRC_PN, "jn450", 21, 21)],
        # 29add04（片内第 12 张）之后定格 1 秒：10fps 下等于再重复 9 次
        "repeat": {12: 9},
        "align": "bottom",
        "xanchor": "sole_edge",
        # 同上，收尾段
        "xoffset": {3: 38},
        # 支点脚外沿对齐到待机那只脚的 504
        "xshift": 161,
    },
    # ---- BOSS 战开场：人物三段 ----
    {
        "anim": "intro_wait",
        "extra_top": 0,
        "canvas_h": IN_CANVAS_H,
        "fps": 20.0,
        "sources": [(SRC_IN_WAIT, "jn600", 0, 4)],
        "loop": True,
        "xanchor": "sole_edge",
        "xshift": 161,
    },
    {
        "anim": "intro_draw1",
        "extra_top": 0,
        "canvas_h": IN_CANVAS_H,
        "fps": 20.0,
        "sources": [(SRC_IN_D1, "jn600", 0, 7)],
        # 拔剑1 的源帧左边直接贴边（内容被裁到 x=0），鞋底不在画面里，
        # 所以横向不重新找锚点，整段沿用「和等待同一套偏移」的固定值。
        "xanchor": "sole_edge",
        "xshift": 161,
    },
    {
        "anim": "intro_draw2",
        "extra_top": 0,
        "canvas_h": IN_CANVAS_H,
        "fps": 20.0,
        "sources": [(SRC_IN_D2, "jn600", 0, 8)],
        "xanchor": "sole_edge",
        "xshift": 161,
    },
    # ---- BOSS 战开场：冰剑两段（独立精灵，位置写死在画布上，和人物共用同一套坐标）----
    {
        "anim": "ice_sword_form",
        "extra_top": 0,
        "canvas_h": IN_CANVAS_H,
        "fps": 20.0,
        "sources": [(SRC_ICE_FORM, "vrjnef600", 0, 5)],
        "place": "fixed",
        "anchor": "column",
        "place_x": ICE_X,
        "scale_mul": ICE_SCALE,
    },
    {
        "anim": "ice_sword_break",
        "extra_top": 0,
        "canvas_h": IN_CANVAS_H,
        "fps": 20.0,
        "sources": [(SRC_ICE_BREAK, "vrjnef600", 0, 4)],
        "place": "fixed",
        "anchor": "column",
        "place_x": ICE_X,
        "scale_mul": ICE_SCALE,
    },
]


def foot_row(im, minw):
    """从内容底边往上，第一条「横向连续 >= minw 个不透明像素」的行（y）。

    脚/膝是实心的一坨，宽度够；剑身、冰刃把脚底以下的区域拉长，但很细，会被跳过。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    a = im.getchannel("A").load()
    for y in range(bb[3] - 1, bb[1] - 1, -1):
        run = 0
        for x in range(im.width):
            if a[x, y] > 128:
                run += 1
                if run >= minw:
                    return y
            else:
                run = 0
    return None


def hair_center(im):
    """金黄色头发区域的横向中点。

    用作横向锚点：脚会在「这一帧只有一只脚落地」时把中点带偏半个站距，
    头是唯一带颜色的稳定地标，整段里身体就是绕着它动的。
    """
    px = im.load()
    xs = []
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a > 128 and r > 170 and 120 < g < 235 and b < 120 and r - b > 70:
                xs.append(x)
    if not xs:
        return None
    return (min(xs) + max(xs)) / 2


def bottom_band_x(im, rows=45, amin=128):
    """底部 rows 行内所有不透明像素的外沿中点 = 站姿中心。

    比「最低一行」稳：最低一行常常只是某只鞋底的抗锯齿尖角（6~12px 宽），
    一帧认到左脚、一帧认到右脚，人物就会横跳半个站距。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    a = im.getchannel("A").load()
    xs = [x for y in range(max(bb[1], bb[3] - rows), bb[3])
          for x in range(im.width) if a[x, y] > amin]
    if not xs:
        return None
    return (min(xs) + max(xs)) / 2


def sole_color_center(im, rows=45):
    """灰鞋底的中点 = 双脚落点中心。

    只认「高亮 + 低饱和」的灰，正好是鞋底那两块；比任何「内容外沿」都稳，
    因为剑尖/披风/头发都不是这个颜色。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    px = im.load()
    xs = []
    for y in range(max(bb[1], bb[3] - rows), bb[3]):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a > 128 and r > 150 and g > 150 and b > 150 and max(r, g, b) - min(r, g, b) < 40:
                xs.append(x)
    if not xs:
        return None
    return (min(xs) + max(xs)) / 2


def sole_cluster_center(im, side="right", rows=45, gap=4, min_w=4):
    """鞋底像素按列切成两段后，取指定那一侧那段的中点。

    源帧是朝左的（成品最后整帧镜像），所以「游戏里靠近屏幕左边的脚」
    对应源帧里最右边那段鞋底。这只脚基本是踩在地上不动的，正好当锚点。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    px = im.load()
    cols = set()
    for y in range(max(bb[1], bb[3] - rows), bb[3]):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a > 128 and r > 150 and g > 150 and b > 150 and max(r, g, b) - min(r, g, b) < 40:
                cols.add(x)
    if not cols:
        return None

    runs = []
    for x in sorted(cols):
        if runs and x - runs[-1][1] <= gap:
            runs[-1][1] = x
        else:
            runs.append([x, x])
    runs = [r for r in runs if r[1] - r[0] + 1 >= min_w]
    if not runs:
        return None

    run = runs[-1] if side == "right" else runs[0]
    return (run[0] + run[1]) / 2


def sole_edge_x(im, rows=45, outer="right"):
    """鞋底像素的最外沿 x。

    琴恩是**绕着右脚转圈**的，所以支点那只脚的外沿在整段里不动。
    取「外沿」而不是「某一段的中点」：两脚并拢时鞋底会并成一段，
    中点会跟着站距漂，外沿不会——它始终是同一只脚的同一条边。
    源帧朝左，外沿取右侧（整帧镜像后就是游戏画面左侧那只 = 他的右脚）。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    px = im.load()
    xs = []
    for y in range(max(bb[1], bb[3] - rows), bb[3]):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a > 128 and r > 150 and g > 150 and b > 150 and max(r, g, b) - min(r, g, b) < 40:
                xs.append(x)
    if not xs:
        return None
    return max(xs) if outer == "right" else min(xs)


def column_projection(im, rows=110, amin=100):
    """底部 rows 行的横向投影：每一列有多少个不透明像素。

    用一维投影做帧间配准，比直接比像素快得多，也够描述腿/靴子的水平位置。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    a = im.getchannel("A").load()
    top = max(bb[1], bb[3] - rows)
    proj = [0] * im.width
    for y in range(top, bb[3]):
        for x in range(im.width):
            if a[x, y] > amin:
                proj[x] += 1
    return proj


def best_shift(prev, cur, half=80):
    """cur 相对 prev 横向移动了多少像素（正数 = cur 的内容更靠右）。"""
    best_score, best = -1, 0
    n = len(prev)
    for s in range(-half, half + 1):
        lo = max(0, -s)
        hi = min(n, len(cur) - s)
        score = 0
        for x in range(lo, hi):
            score += prev[x] * cur[x + s]
        if score > best_score:
            best_score, best = score, s
    return best


def track_anchors(images, first_x, half=80, rows=110):
    """从上一帧的底部投影推出下一帧的锚点：锚点 = 首帧锚点 + 逐帧位移累加。

    这样跟踪的是「角色相对上一帧移动了多少」，而不是每帧重新找一个参照物，
    所以不会出现「这帧认右脚、下帧认左脚」的横跳。
    """
    xs = [first_x]
    prev = column_projection(images[0], rows)
    for i in range(1, len(images)):
        cur = column_projection(images[i], rows)
        if prev is None or cur is None:
            xs.append(xs[-1])
            prev = cur
            continue
        s = best_shift(prev, cur, half)
        xs.append(xs[-1] + s)
        prev = cur
    return xs


def stance_anchor(im, rows=45, amin=128, min_gap=5, min_w=14):
    """底部 rows 行里找「两只脚」，返回 (两脚外沿中点, 是否可靠)。

    按列投影切段：鞋底是又宽又实的两坨，剑身/披风尖又细又窄，用 min_w 滤掉。
    只切出 1 段（另一只脚抬起来了 / 被挡住）时认为不可靠，由调用方沿用上一帧的锚点，
    否则就会出现「这一帧认到右脚、下一帧认到左脚」→ 人物横跳半个站距。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None, False
    a = im.getchannel("A").load()

    cols = set()
    for y in range(max(bb[1], bb[3] - rows), bb[3]):
        for x in range(im.width):
            if a[x, y] > amin:
                cols.add(x)
    if not cols:
        return None, False

    runs = []
    for x in sorted(cols):
        if runs and x - runs[-1][1] <= min_gap:
            runs[-1][1] = x
        else:
            runs.append([x, x])
    runs = [r for r in runs if r[1] - r[0] + 1 >= min_w]
    if not runs:
        return None, False

    left, right = runs[0][0], runs[-1][1]
    return (left + right) / 2, len(runs) >= 2


def sole(im, minw, tol, align="foot", xanchor="foot", fixed_x=None):
    """(横向锚点 x, 竖直对齐用的底边 y)。

    x 按 xanchor 选：
      "foot" 内容底部 40 行里最低那一行的中点（旧规则，多数动作够用）；
      "head" 金黄色头发的横向中点 —— 脚会在「这一帧只有一只脚落地」时
             把中点带偏半个站距（表现就是「这只脚对到上一帧另一只脚上」），
             头没这个问题。
    y 按 align 选：
      "foot"   min(内容底边, 脚底 + tol)：鞋底轮廓照旧算，伸到脚下的剑尖/冰刃不算；
      "bottom" 直接用内容底边 —— 适用于「剑插在地上、人吊在剑上」这种悬空动作，
               这时候脚底对齐会把人硬摁到地面，反而错。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    a = im.getchannel("A").load()
    fy = foot_row(im, minw)
    if align == "bottom" or fy is None:
        bottom = bb[3]
    else:
        bottom = min(bb[3], fy + tol)

    if fixed_x is not None:
        return fixed_x, bottom

    if xanchor == "head":
        hx = hair_center(im)
        if hx is not None:
            return hx, bottom

    if xanchor == "mid":
        band = bottom_band_x(im)
        if band is not None:
            return band, bottom

    if xanchor == "sole":
        sc = sole_color_center(im)
        if sc is not None:
            return sc, bottom

    if xanchor == "sole_right":
        sc = sole_cluster_center(im, "right")
        if sc is not None:
            return sc, bottom

    if xanchor == "sole_edge":
        sc = sole_edge_x(im, outer="right")
        if sc is not None:
            return sc, bottom

    for y in range(bb[3] - 1, max(bb[1], bb[3] - 40), -1):
        xs = [x for x in range(im.width) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2, bottom
    return None


def collect(sources, exclude=None):
    files = []
    for spec in sources:
        # (目录, 前缀, 取几张) 或 (目录, 前缀, 从第几帧开始, 取几张)
        if len(spec) == 4:
            src, prefix, start, count = spec
        else:
            src, prefix, count = spec
            start = 0
        # 跳过 jn330_15z 这类同帧的附加图层（只有特效、没有角色）
        if prefix == "@num":
            # 源帧名就是 1.png / 2.png …，按数字排序
            found = []
            for p in glob.glob(os.path.join(src, "*.png")):
                m = re.fullmatch(r"(\d+)", os.path.basename(p)[:-4])
                if m:
                    found.append((int(m.group(1)), p))
            found = [p for _, p in sorted(found)]
        else:
            found = [p for p in sorted(glob.glob(os.path.join(src, f"{prefix}_*.png")))
                     if not os.path.basename(p)[:-4].endswith("z")]
        # 排除同姿势的其它画法（例如 jn450_29add01）
        if exclude:
            found = [p for p in found if exclude not in os.path.basename(p)]
        files.extend(found[start:start + count])
    return files


def column_peak_x(im, top_cols=12):
    """「晶体柱体」的横坐标：纵向像素最多的那几列的中位数。

    冰剑生成时冰碴会往外散，用内容包围盒居中会跟着冰块横移；
    但剑身那根柱子在每帧里都是最高的结构，用它当基准，剑才是原地长出来的。
    """
    px = im.load()
    w, h = im.size
    cols = [0] * w
    for x in range(w):
        n = 0
        for y in range(h):
            if px[x, y][3] > 128:
                n += 1
        cols[x] = n
    if not any(cols):
        return None
    order = sorted(range(w), key=lambda x: -cols[x])[:top_cols]
    return sum(order) / len(order)


def build_fixed(meta, spec):
    """固定摆位：不做脚底识别，直接把内容的「底边中点」钉到画布上某个坐标。

    用于冰剑这种独立物件：它和人物共用同一张画布尺寸与地面线，
    运行时只要和人物用同一套定位代码摆上去，两者的相对位置就天然是对的。
    """
    anim = spec["anim"]
    canvas_w = meta["canvas"][0]
    canvas_h = int(spec["canvas_h"])
    scale = meta["scale"] * float(spec.get("scale_mul", 1.0))
    ground = canvas_h - PAD
    # 素材最后会整帧镜像，所以这里先把目标位置换算成镜像前的坐标
    pre_x = canvas_w - float(spec["place_x"])

    files = collect(spec["sources"], spec.get("exclude"))
    if not files:
        print(f"  [{anim}] 找不到源帧，跳过")
        return 0

    for old in glob.glob(os.path.join(OUT, f"{anim}_*.png")):
        if re.fullmatch(rf"{re.escape(anim)}_\d+\.png", os.path.basename(old)):
            os.remove(old)

    highest = None
    lo = hi = None
    # 冰剑素材本身偏冷偏暗，放大后容易「发灰」；这里按需提亮/加对比（只改 RGB，不动 alpha）
    bright = float(spec.get("brightness", 1.0) or 1.0)
    contrast = float(spec.get("contrast", 1.0) or 1.0)
    for i, p in enumerate(files):
        img = Image.open(p).convert("RGBA")
        if bright != 1.0 or contrast != 1.0:
            alpha = img.getchannel("A")
            rgb = ImageEnhance.Brightness(img.convert("RGB")).enhance(bright)
            rgb = ImageEnhance.Contrast(rgb).enhance(contrast)
            img = rgb.convert("RGBA")
            img.putalpha(alpha)
        bb = img.getchannel("A").getbbox()
        if not bb:
            continue
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        scaled = img.resize((sw, sh), Image.LANCZOS)
        if spec.get("anchor") == "column":
            # 用晶体柱体当横轴：冰块散开不会把剑带跑
            col = column_peak_x(img)
            cx = (col if col is not None else (bb[0] + bb[2]) / 2.0) * scale
        else:
            cx = (bb[0] + bb[2]) / 2.0 * scale
        x = int(round(pre_x - cx))
        y = int(round(ground - bb[3] * scale))
        # 按缩放后的 alpha 检查全部内容（包括分散的冰屑），避免合成时静默裁掉。
        bounds = scaled.getchannel("A").getbbox()
        if bounds and not (0 <= x + bounds[0] and x + bounds[2] <= canvas_w
                           and 0 <= y + bounds[1] and y + bounds[3] <= canvas_h):
            raise ValueError(f"{anim} 第 {i} 帧超出画布，不能裁切冰剑素材：{bounds}, {(x, y)}")
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        canvas.alpha_composite(scaled, (x, y))
        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"{anim}_{i:02d}.png"))

        nb = canvas.getchannel("A").getbbox()
        if nb:
            if highest is None or nb[1] < highest:
                highest = nb[1]
            left = nb[0] - canvas_w / 2.0
            right = nb[2] - canvas_w / 2.0
            lo = left if lo is None else min(lo, left)
            hi = right if hi is None else max(hi, right)

    meta.setdefault("anims", {})[anim] = {
        "frames": len(files), "loop": False, "fps": spec["fps"],
        "canvas": [canvas_w, canvas_h], "y_offset": 0, "ground": ground,
        "bbox": [round(lo, 1) if lo is not None else 0, round(hi, 1) if hi is not None else 0],
        "sources": [("{} / {} 从第 {} 帧起 {}".format(os.path.basename(s[0]), s[1],
                                                   s[2] if len(s) == 4 else 0,
                                                   s[3] if len(s) == 4 else s[2])) for s in spec["sources"]],
    }
    print(f"  [{anim}] {len(files)} 帧，画布 {canvas_w}x{canvas_h}（固定位 x={spec['place_x']}，缩放 x{spec.get('scale_mul', 1.0)}）")
    return len(files)


def build(meta, spec):
    if spec.get("place") == "fixed":
        return build_fixed(meta, spec)

    anim = spec["anim"]
    extra = spec["extra_top"]
    scale = meta["scale"] * float(spec.get("scale_mul", 1.0))
    canvas_w = meta["canvas"][0]
    # 对称加宽画布（画布像素）：解决「某些帧的刀光/披风超出画布被切掉」的问题。
    # 左右各加 pad_x，target_x 同步右移 pad_x，所以角色站位不变。
    pad_x = int(spec.get("pad_x", 0) or 0)
    canvas_w += pad_x * 2
    fixed_h = spec.get("canvas_h")
    if fixed_h:
        # 独立矮画布（开场那段人物只站着，不需要 992 那么高）
        base_h = int(fixed_h)
        ground = base_h - PAD
        extra = 0
    else:
        base_h = meta["canvas"][1] + extra
        ground = meta["canvas"][1] - PAD + extra
    target_x = canvas_w / 2

    files = collect(spec["sources"], spec.get("exclude"))
    if not files:
        print(f"  [{anim}] 找不到源帧，跳过")
        return 0

    # 定格：把某一帧重复 N 次（例如收刀的 jn414_10 停顿）
    repeat = spec.get("repeat") or {}
    if repeat:
        expanded = []
        for i, p in enumerate(files):
            expanded.append(p)
            if i in repeat:
                expanded.extend([p] * int(repeat[i]))
        files = expanded

    minw_src = max(8, int(round(FOOT_MINW / scale)))
    align = spec.get("align", "foot")
    xanchor = spec.get("xanchor", "foot")
    xoff = spec.get("xoffset") or {}
    # 整段统一平移（画布像素）：横向锚点保证帧间不跳，但它对齐的是「支点脚外沿到画布正中」；
    # 这个 mod 的正常站位其实偏向画面左侧（待机鞋底范围 504~685），所以整段还要再挪回来。
    xshift = float(spec.get("xshift", 0) or 0)
    tol_src = FOOT_TOL
    tol_out = int(round(FOOT_TOL * scale))

    # 第一遍：量「对齐底边以下还剩多少内容」（剑尖/冰刃），决定画布要加多高
    overhang = 0.0
    for p in files:
        img = Image.open(p).convert("RGBA")
        bb = img.getchannel("A").getbbox()
        s = sole(img, minw_src, tol_src, align, xanchor)
        if bb and s is not None and bb[3] > s[1]:
            overhang = max(overhang, (bb[3] - s[1]) * scale)
    canvas_h = int(math.ceil(max(base_h, ground + overhang + BOTTOM_MARGIN)))

    for old in glob.glob(os.path.join(OUT, f"{anim}_*.png")):
        # 只删「<anim>_数字.png」，别误伤 ice_fang_blade_od_XX 这种同前缀的其它动作
        if re.fullmatch(rf"{re.escape(anim)}_\d+\.png", os.path.basename(old)):
            os.remove(old)

    # 横向锚点先整体算一遍，再限制相邻帧的横向位移：
    # 某些帧的「脚」会被剑尖/披风顶掉，导致锚点突变 → 人物横跳。
    # 这里把每帧相对上一帧的横向位移限制在 xmaxstep 源像素以内，跳动就被摊平了。
    anchor_x = {}
    if xanchor in ("mid", "head", "sole", "sole_right", "sole_edge"):
        if xanchor == "track":
            # 帧间配准：首帧用底部中点定位，之后按逐帧位移累加
            imgs = [Image.open(p).convert("RGBA") for p in files]
            first = sole(imgs[0], minw_src, tol_src, align, "mid")
            first_x = first[0] if first is not None else target_x / scale
            tracked = track_anchors(imgs, first_x)
            for i, x in enumerate(tracked):
                anchor_x[i] = x
        else:
            maxstep = float(spec.get("xmaxstep", 0) or 0)
            prev = None
            raw = {}
            for i, p in enumerate(files):
                img = Image.open(p).convert("RGBA")
                s = sole(img, minw_src, tol_src, align, xanchor)
                if s is None:
                    anchor_x[i] = prev
                    continue
                x = s[0]
                raw[i] = x
                if maxstep > 0 and prev is not None:
                    x = max(prev - maxstep, min(prev + maxstep, x))
                anchor_x[i] = x
                prev = x

    # 中位数滤波：把个别帧「认错脚」的锚点替换成邻域中位数，整段位移不受影响
    window = int(spec.get("xmedian", 0) or 0)
    if window >= 3 and anchor_x:
        half = window // 2
        keys = sorted(anchor_x)
        smoothed = {}
        for k in keys:
            near = [anchor_x[j] for j in range(k - half, k + half + 1)
                    if j in anchor_x and anchor_x[j] is not None]
            smoothed[k] = statistics.median(near) if near else anchor_x[k]
        anchor_x = smoothed

    highest = None
    lo = None
    hi = None
    last_stance = None
    for i, p in enumerate(files):
        img = Image.open(p).convert("RGBA")
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        scaled = img.resize((sw, sh), Image.LANCZOS)

        # 横向锚点：用预计算（带位移限幅）的值
        fixed_x = anchor_x.get(i)
        s = sole(img, minw_src, tol_src, align, xanchor, fixed_x)
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        if s is None:
            x = (canvas_w - sw) // 2
            y = ground - sh
        else:
            x = int(round(target_x - s[0] * scale))
            # 逐帧横向修正（画布像素）：把「某个参照物认错」的那几帧手工掰回来
            x += int(round(float(xoff.get(i, 0)))) + int(round(xshift))
            y = int(round(ground - s[1] * scale))
        canvas.alpha_composite(scaled, (x, y))

        # 残差修正：stance 模式下横向已经是刻意固定的，不要再动 x
        cur = sole(canvas, FOOT_MINW, tol_out, align,
                   "foot" if xanchor == "stance" else xanchor)
        if cur is not None:
            # 横向锚点是预计算并限幅过的，残差修正只补 y，别再动 x（否则又把跳动带回来）
            dx = 0 if fixed_x is not None else int(round(target_x - cur[0]))
            dy = int(round(ground - cur[1]))
            if dx or dy:
                moved = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
                moved.alpha_composite(canvas, (dx, dy))
                canvas = moved

        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"{anim}_{i:02d}.png"))

        bb = canvas.getchannel("A").getbbox()
        if bb and (highest is None or bb[1] < highest):
            highest = bb[1]
        if bb:
            # 相对画布中心的左右延伸（镜像之后量的），给游戏里算「贴边框」用
            left = bb[0] - canvas_w / 2.0
            right = bb[2] - canvas_w / 2.0
            lo = left if lo is None else min(lo, left)
            hi = right if hi is None else max(hi, right)

    meta.setdefault("anims", {})[anim] = {
        "frames": len(files), "loop": False, "fps": spec["fps"],
        "canvas": [canvas_w, canvas_h], "y_offset": -extra,
        "ground": ground,
        "bbox": [round(lo, 1) if lo is not None else 0, round(hi, 1) if hi is not None else 0],
        "sources": [("{} / {} 从第 {} 帧起 {}".format(os.path.basename(s[0]), s[1],
                                                   s[2] if len(s) == 4 else 0,
                                                   s[3] if len(s) == 4 else s[2])) for s in spec["sources"]],
    }
    print(f"  [{anim}] {len(files)} 帧，画布 {canvas_w}x{canvas_h}"
          f"（地面线 y={ground}，脚下预留 {canvas_h - ground}px，最长剑尖超出 {overhang:.0f}px），"
          f"上沿最小 {highest}，Y 应写 {-extra}")
    return len(files)


def main() -> int:
    with open(os.path.join(OUT, "anims.json"), encoding="utf-8") as fh:
        meta = json.load(fh)

    for spec in ANIMS:
        build(meta, spec)

    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=1)
    print("anims.json 已更新")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
