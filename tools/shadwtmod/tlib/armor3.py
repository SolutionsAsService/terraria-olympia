"""armor3: the Hoplite armour set (bronze Corinthian helm with a red horsehair crest, a muscle cuirass with a bronze belt, greaves under a red kilt).

Three things are drawn per piece: the inventory icon, and the equip sheet tModLoader lays over the player (head and legs 40 by 1120, body 360 by 224; see armor_layout.py).
Pieces are drawn with the same lit primitives and one light from the upper left as everything else in the mod; positions come from the measured layout, art is ours.
"""
import math
from .art import ramp, lit_ellipse, lit_poly, lit_line
from .psprite import Canvas, CLEAR, hexc
from .sprites2 import R, finish, W
from . import armor_layout as L
from .sprites3 import rimlit

BRONZE = lambda: R("bronze")
RED = lambda: R("blood")


def _dot(c, x, y, col):
    c.set(int(round(x)), int(round(y)), col)


# ---------------------------------------------------------------- the helm on the player's head (one 40 by 56 cell)
def _helm_cell():
    c = Canvas(40, 56)
    br, rd = BRONZE(), RED()
    # the crest: a red horsehair comb that runs front to back over the dome and falls behind
    lit_poly(c, [(11, 12), (15, 5), (22, 3), (28, 6), (30, 10), (26, 9), (20, 8), (14, 11), (8, 22), (7, 26), (10, 20)], rd)
    # the dome and the neck guard
    lit_ellipse(c, 19, 17, 11, 9.5, br)
    lit_poly(c, [(8, 18), (14, 20), (13, 26), (9, 25)], br)                                     # the back flare of the neck guard
    # cheek guard down the near side with the face opening (the nasal and eye slot) cut toward the front
    lit_poly(c, [(22, 19), (31, 19), (30, 25), (25, 26), (22, 24)], br)
    for x, y in ((24, 16), (25, 16), (26, 16), (27, 16), (24, 17), (25, 17), (26, 17), (27, 17), (25, 18), (26, 18), (26, 19), (27, 19)):
        c.set(x, y, CLEAR)                                                                      # the T-slot where the face shows
    c.line(22, 14, 30, 14, br[1]); _dot(c, 21, 13, br[4]); _dot(c, 19, 10, br[4])               # the brow ridge and a glint on the dome
    return c


def head_sheet():
    out = Canvas(40, 1120)
    cell = finish(_helm_cell(), 0.36)
    rimlit(cell, (255, 200, 140), 0.35)
    for f in range(20):
        out.paste(cell, 0, f * 56 + L.HEAD_DY[f])
    return out


# ---------------------------------------------------------------- the legs (a kilt, then greaves), fitted to the box the game expects for each frame
def _legs_cell(frame):
    c = Canvas(40, 56)
    br, rd = BRONZE(), RED()
    x0, y0, x1, y1 = L.LEGS_BBOX[frame]
    xm = (x0 + x1) / 2.0
    spread = (x1 - x0 - 13) / 2.0                                                              # how far the feet pull apart on this frame
    for side in (-1, 1):
        col = br if side > 0 else ramp("#8a5a28")
        top_in = xm - 0.5 * side * -1
        hip = xm + side * 3.2
        foot = xm + side * (3.6 + max(spread, 0) * 0.9)
        lit_poly(c, [(hip - 3.6, y0 + 3), (hip + 3.6, y0 + 3), (foot + 3.8, y1), (foot - 3.8, y1)], col)           # a leg, widening to the foot
        lit_poly(c, [(foot - 4.2, y1 - 3), (foot + 4.2, y1 - 3), (foot + 4.4, y1), (foot - 4.4, y1)], R("bronze") if side > 0 else ramp("#6a4418"))       # the greave's lower rim
        c.line(int(hip), int(y0 + 5), int(foot), int(y1 - 2), col[4])                          # a shin ridge
    lit_poly(c, [(x0, y0), (x1, y0), (x1 - 1, y0 + 4), (x0 + 1, y0 + 4)], rd)                  # the red kilt's hem across the thighs
    for x in range(int(x0) + 2, int(x1) - 1, 4):
        c.line(x, y0, x, y0 + 3, rd[1])
    return c


def legs_sheet():
    out = Canvas(40, 1120)
    for f in range(20):
        cell = finish(_legs_cell(f), 0.36)
        out.paste(cell, 0, f * 56)
    return out


# ---------------------------------------------------------------- the body sheet: torso cells and limb cells
def _torso_cell(bbox, wide):
    c = Canvas(40, 56)
    br, rd = BRONZE(), RED()
    x0, y0, x1, y1 = bbox
    lit_poly(c, [(x0 + 1, y0), (x1 - 1, y0), (x1, y0 + 3), (x1 - 2, y1 - 3), (x1 - 3, y1), (x0 + 3, y1), (x0 + 2, y1 - 3), (x0, y0 + 3)], br)      # the cuirass
    cx = (x0 + x1) / 2.0
    c.line(int(cx), y0 + 2, int(cx), y1 - 4, br[1])                                             # the centre seam
    lit_ellipse(c, cx - 3.5, y0 + 5, 3.4, 2.8, br, bias=0.1); lit_ellipse(c, cx + 3.5, y0 + 5, 3.4, 2.8, br, bias=-0.04)   # sculpted pectorals
    for k in range(2):
        c.line(int(cx - 5), y0 + 9 + k * 2, int(cx - 1), y0 + 9 + k * 2, br[1]); c.line(int(cx + 1), y0 + 9 + k * 2, int(cx + 5), y0 + 9 + k * 2, br[1])   # abdominal lines
    lit_poly(c, [(x0 + 3, y1 - 3), (x1 - 3, y1 - 3), (x1 - 3, y1), (x0 + 3, y1)], rd)           # the red belt
    c.rect(int(cx) - 1, y1 - 3, int(cx), y1, hexc("#f0d070"))                                   # a gold buckle
    lit_poly(c, [(x0, y0), (x0 + 4, y0), (x0 + 3, y0 + 2), (x0, y0 + 2)], br, bias=0.15)        # shoulder edge highlight
    return c


def _limb_cell(spec):
    c = Canvas(40, 56)
    br = BRONZE()
    a, b, r = spec["a"], spec["b"], spec["r"]
    lit_line(c, tuple(a), tuple(b), r, max(r - 0.4, 1.0), br)
    mx, my = (a[0] + b[0]) / 2.0, (a[1] + b[1]) / 2.0
    if spec["n"] > 110:
        lit_line(c, (mx - (b[0] - a[0]) * 0.07, my - (b[1] - a[1]) * 0.07), (mx + (b[0] - a[0]) * 0.07, my + (b[1] - a[1]) * 0.07), r + 0.3, r + 0.3, ramp("#a02830"))    # a red band
    return c


def body_sheet():
    out = Canvas(360, 224)
    for key, spec in L.BODY_CELLS.items():
        col, row = (int(v) for v in key.split(","))
        cell = _torso_cell(spec["bbox"], spec["bbox"][2] - spec["bbox"][0] > 18) if spec["kind"] == "torso" else _limb_cell(spec)
        finish(cell, 0.36)
        out.paste(cell, col * 40, row * 56)
    return out


# ---------------------------------------------------------------- the inventory icons
def icon_helm(w=30, h=30):
    c = Canvas(w, h)
    br, rd = BRONZE(), RED()
    lit_poly(c, [(6, 12), (9, 4), (16, 2), (23, 4), (25, 9), (20, 8), (14, 9), (8, 18), (6, 24), (4, 17)], rd)      # the crest
    lit_ellipse(c, 15, 15, 10, 9, br)
    lit_poly(c, [(5, 15), (11, 17), (10, 26), (5, 24)], br)
    lit_poly(c, [(16, 17), (25, 17), (24, 26), (19, 27), (16, 24)], br)
    for x, y in ((17, 14), (18, 14), (19, 14), (20, 14), (17, 15), (18, 15), (19, 15), (20, 15), (18, 16), (19, 16), (19, 17), (20, 17), (19, 18)):
        c.set(x, y, hexc("#14100c"))
    c.line(16, 12, 24, 12, br[1]); _dot(c, 13, 9, br[4])
    return finish(c)


def icon_cuirass(w=30, h=32):
    c = Canvas(w, h)
    br, rd = BRONZE(), RED()
    lit_poly(c, [(8, 3), (22, 3), (28, 8), (24, 12), (23, 24), (7, 24), (6, 12), (2, 8)], br)
    lit_poly(c, [(11, 3), (19, 3), (15, 9)], ramp("#1c1812"))                                   # the neck opening
    lit_ellipse(c, 11, 12, 4.6, 3.6, br, bias=0.1); lit_ellipse(c, 19, 12, 4.6, 3.6, br, bias=-0.04)
    for k in range(3):
        c.line(10, 16 + k * 2, 14, 16 + k * 2, br[1]); c.line(16, 16 + k * 2, 20, 16 + k * 2, br[1])
    lit_poly(c, [(7, 24), (23, 24), (23, 27), (7, 27)], rd)
    for x in range(8, 23, 3):
        lit_poly(c, [(x, 27), (x + 2, 27), (x + 2, 31), (x, 31)], rd if (x // 3) % 2 == 0 else ramp("#a02830"))      # pteruges strips
    c.rect(14, 24, 15, 27, hexc("#f0d070"))
    return finish(c)


def icon_greaves(w=28, h=30):
    c = Canvas(w, h)
    br, rd = BRONZE(), RED()
    for ox in (0, 12):
        lit_poly(c, [(4 + ox, 4), (12 + ox, 4), (13 + ox, 26), (10 + ox, 28), (4 + ox, 28), (3 + ox, 26)], br)
        lit_ellipse(c, 8 + ox, 7, 4.2, 3.2, br, bias=0.12)                                      # the knee cop
        c.line(8 + ox, 11, 8 + ox, 25, br[4])
        lit_poly(c, [(3 + ox, 25), (13 + ox, 25), (13 + ox, 28), (3 + ox, 28)], br, bias=-0.1)
    lit_poly(c, [(2, 2), (26, 2), (24, 6), (4, 6)], rd)                                          # the kilt hem above
    return finish(c)


def preview(items, equip_sheet, path):
    """One board: the three icons, the 20 head frames, the 20 leg frames and the body sheet, on a dark ground."""
    bg = (46, 44, 64, 255)
    def strip(sheet):
        out = Canvas(20 * 42, 60)
        out.rect(0, 0, out.w - 1, out.h - 1, bg)
        for f in range(20):
            for y in range(56):
                for x in range(40):
                    p = sheet.get(x, f * 56 + y)
                    if p[3]:
                        out.set(f * 42 + x + 1, y + 2, p)
        return out
    sheets = {it["slot"]: equip_sheet(it) for it in items}
    head, legs = strip(sheets["head"]), strip(sheets["legs"])
    body = Canvas(360, 224)
    body.rect(0, 0, 359, 223, bg)
    body.paste(sheets["body"], 0, 0)
    icons = Canvas(110, 40)
    icons.rect(0, 0, 109, 39, bg)
    icons.paste(icon_helm(), 4, 5); icons.paste(icon_cuirass(), 38, 4); icons.paste(icon_greaves(), 74, 5)
    out = Canvas(head.w, head.h + legs.h + body.h + icons.h + 8)
    out.rect(0, 0, out.w - 1, out.h - 1, bg)
    y = 0
    for c in (icons, head, legs, body):
        out.paste(c, 0, y)
        y += c.h + 2
    out.scaled(2).save(str(path))
