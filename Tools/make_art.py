"""Pixel art for Overworld. Writes PNGs into the Unity project's Assets/Overworld/Art and preview sheets.

Usage: python3 make_art.py <project root> <preview dir>
"""
import math
import os
import random
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = sys.argv[1]
PREVIEW = sys.argv[2]
ART = os.path.join(ROOT, "Assets", "Overworld", "Art")
FACINGS = ["Down", "Up", "Left", "Right"]
FRAMES = ["walk0", "walk1", "attack"]


def C(h, a=255):
    h = h.lstrip("#")
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)


def mix(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(4))


def dark(c, t=0.3):
    return mix(c, (0, 0, 0, c[3]), t)


def light(c, t=0.3):
    return mix(c, (255, 255, 255, c[3]), t)


OUTLINE = C("1c1426")


class Can:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        self.px = self.img.load()

    def p(self, x, y, c):
        if c is None:
            return
        x, y = int(x), int(y)
        if 0 <= x < self.w and 0 <= y < self.h:
            if c[3] < 255 and self.px[x, y][3] > 0:
                base = self.px[x, y]
                t = c[3] / 255
                self.px[x, y] = (int(base[0] + (c[0] - base[0]) * t), int(base[1] + (c[1] - base[1]) * t),
                                 int(base[2] + (c[2] - base[2]) * t), max(base[3], c[3]))
            else:
                self.px[x, y] = c

    def get(self, x, y):
        if 0 <= x < self.w and 0 <= y < self.h:
            return self.px[x, y]
        return (0, 0, 0, 0)

    def rect(self, x0, y0, x1, y1, c):
        for y in range(int(y0), int(y1) + 1):
            for x in range(int(x0), int(x1) + 1):
                self.p(x, y, c)

    def line(self, x0, y0, x1, y1, c):
        n = int(max(abs(x1 - x0), abs(y1 - y0))) + 1
        for i in range(n):
            t = i / max(1, n - 1)
            self.p(round(x0 + (x1 - x0) * t), round(y0 + (y1 - y0) * t), c)

    def circle(self, cx, cy, r, c, fill=True):
        for y in range(self.h):
            for x in range(self.w):
                d = math.hypot(x - cx, y - cy)
                if (fill and d <= r) or (not fill and r - 0.75 <= d <= r + 0.25):
                    self.p(x, y, c)

    def ellipse(self, cx, cy, rx, ry, c):
        for y in range(self.h):
            for x in range(self.w):
                if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 <= 1:
                    self.p(x, y, c)

    def outline(self, color=OUTLINE, skip_alpha_below=200):
        src = self.img.copy().load()
        for y in range(self.h):
            for x in range(self.w):
                if src[x, y][3] > 20:
                    continue
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < self.w and 0 <= ny < self.h and src[nx, ny][3] >= skip_alpha_below:
                        self.px[x, y] = color
                        break

    def mirrored(self):
        c = Can(self.w, self.h)
        c.img = self.img.transpose(Image.FLIP_LEFT_RIGHT)
        c.px = c.img.load()
        return c

    def save(self, path):
        os.makedirs(os.path.dirname(path), exist_ok=True)
        self.img.save(path)


def shadow(c, cx=7.5, y=22.5, rx=4.5, ry=1.3):
    c.ellipse(cx, y, rx, ry, (0, 0, 0, 70))


# ======================================================================== humanoids

def humanoid(spec, facing, frame):
    """16x24 character. spec: dict of colours and features."""
    if facing == "Right":
        s = dict(spec)
        img = humanoid(s, "Left", frame).mirrored()
        return img
    c = Can(16, 24)
    g = spec.get
    skin = g("skin", C("f2c29b"))
    hair = g("hair", C("4a2f27"))
    top = g("top", C("3f7fd1"))
    bottom = g("bottom", dark(top, 0.35))
    boots = g("boots", C("4a3328"))
    acc = set(g("acc", []))
    big = g("big", False)
    robe = g("robe", False)
    hunch = 1 if g("hunch", False) else 0
    eye = g("eye", C("1b1b2a"))
    glow = g("glow", None)
    hx0, hx1 = 4, 11
    hy0 = 3 + hunch
    tx0, tx1 = (3, 12) if big else (4, 11)
    walk = frame if frame < 2 else -1
    bob = 1 if frame == 1 else 0

    shadow(c, rx=5.5 if big else 4.5)

    # legs and feet
    if facing in ("Down", "Up"):
        lf = 21 if walk != 1 else 20
        rf = 21 if walk != 0 else 20
        if robe:
            c.rect(5, 20, 6, lf, boots); c.rect(9, 20, 10, rf, boots)
        else:
            c.rect(5, 18, 6, lf - 1, bottom); c.rect(9, 18, 10, rf - 1, bottom)
            c.rect(5, lf, 6, lf, boots); c.rect(9, rf, 10, rf, boots)
    else:  # Left profile
        if walk == 0:
            front, back = (4, 5), (9, 10)
        elif walk == 1:
            front, back = (6, 7), (7, 8)
        else:
            front, back = (5, 6), (8, 9)
        for (a, b), sh in ((back, 0.25), (front, 0)):
            if robe:
                c.rect(a, 20, b, 21, dark(boots, sh))
            else:
                c.rect(a, 18, b, 20, dark(bottom, sh)); c.rect(a, 21, b, 21, dark(boots, sh))
                c.p(a - 1, 21, dark(boots, sh))

    # torso
    ty0 = 11 + hunch
    ty1 = 20 if robe else 17
    c.rect(tx0, ty0, tx1, ty1, top)
    c.rect(tx1, ty0, tx1, ty1, dark(top, 0.25))
    c.rect(tx0, ty0, tx0, ty1, light(top, 0.15))
    if robe:
        c.rect(tx0, ty1, tx1, ty1, dark(top, 0.3))
        c.rect(7, ty0 + 1, 8, ty1 - 1, dark(top, 0.12))
    if g("belt"):
        c.rect(tx0, 16, tx1, 16, g("belt"))
        c.p(7, 16, light(g("belt"), 0.5))
    if "apron" in acc and facing == "Down":
        c.rect(5, 12, 10, 19, C("8a7457")); c.rect(5, 12, 10, 12, C("6d5a43"))
    if "core" in acc and facing == "Down":
        c.rect(7, 13, 8, 14, g("glow", C("7ef9ff")))
    if "plates" in acc:
        for yy in (12, 15):
            c.rect(tx0, yy, tx1, yy, light(top, 0.25))

    # cape / backpack behind (Up and side views)
    if "cape" in acc:
        cc = g("cape", C("7a2d3a"))
        if facing == "Up":
            c.rect(3, 11, 12, 20, cc); c.rect(12, 11, 12, 20, dark(cc, 0.3)); c.rect(3, 20, 12, 20, dark(cc, 0.3))
        elif facing == "Down":
            c.rect(3, 11, 3, 19, dark(cc, 0.2)); c.rect(12, 11, 12, 19, dark(cc, 0.35))
        else:
            c.rect(10, 11, 12, 19, cc); c.rect(12, 11, 12, 19, dark(cc, 0.3))
    if "backpack" in acc:
        bp = C("8a5a2b")
        if facing == "Up":
            c.rect(5, 11, 10, 16, bp); c.rect(5, 11, 10, 11, light(bp, 0.3))
        elif facing == "Left":
            c.rect(10, 11, 12, 16, bp)
        else:
            c.p(5, 12, dark(bp)); c.p(10, 12, dark(bp))

    # arms
    def arm(x, y0, y1, hand=True):
        c.rect(x, y0, x, y1, dark(top, 0.2))
        if hand:
            c.p(x, y1 + 1, skin)

    if facing in ("Down", "Up"):
        la = 16 + (1 if walk == 0 else 0)
        ra = 16 + (1 if walk == 1 else 0)
        ax0, ax1 = (tx0 - 1, tx1 + 1)
        if frame == 2 and facing == "Down":
            arm(ax0, 12, la)
            c.rect(ax1, 12, ax1, 18, dark(top, 0.2)); c.p(ax1, 19, skin)
        else:
            arm(ax0, 12, la); arm(ax1, 12, ra)
    else:
        if frame == 2:
            c.rect(2, 13, 6, 14, dark(top, 0.2)); c.p(1, 13, skin); c.p(1, 14, skin)
        else:
            sx = 6 + (-1 if walk == 0 else (1 if walk == 1 else 0))
            c.rect(sx, 12, sx + 1, 15, dark(top, 0.2)); c.p(sx, 16, skin); c.p(sx + 1, 16, skin)

    # head
    hy0 += 0
    c.rect(hx0, hy0, hx1, hy0 + 7, skin)
    c.rect(hx1, hy0 + 1, hx1, hy0 + 7, dark(skin, 0.15))
    style = g("hair_style", "short")
    hood = g("hood", None)
    if facing == "Up":
        if hood:
            c.rect(3, hy0 - 1, 12, hy0 + 8, hood); c.rect(12, hy0, 12, hy0 + 8, dark(hood, 0.3))
        elif style != "bald":
            c.rect(hx0, hy0, hx1, hy0 + 7, hair); c.rect(hx1, hy0, hx1, hy0 + 7, dark(hair, 0.2))
            if style == "long":
                c.rect(hx0, hy0 + 7, hx1, hy0 + 9, hair)
            if style == "bun":
                c.rect(6, hy0 - 2, 9, hy0 - 1, hair)
    elif facing == "Down":
        if hood:
            c.rect(3, hy0 - 1, 12, hy0 + 1, hood); c.rect(3, hy0 + 2, 4, hy0 + 8, hood); c.rect(11, hy0 + 2, 12, hy0 + 8, dark(hood, 0.2))
            c.rect(4, hy0 + 8, 11, hy0 + 8, dark(hood, 0.1))
        elif style != "bald":
            c.rect(hx0, hy0, hx1, hy0 + 2, hair)
            c.p(hx0, hy0 + 3, hair); c.p(hx1, hy0 + 3, hair)
            c.p(6, hy0 + 3, hair); c.p(9, hy0 + 3, hair)
            if style == "long":
                c.rect(hx0 - 1, hy0 + 1, hx0, hy0 + 9, hair); c.rect(hx1, hy0 + 1, hx1 + 1, hy0 + 9, dark(hair, 0.15))
            if style == "bun":
                c.rect(6, hy0 - 2, 9, hy0 - 1, hair)
            if style == "spiky":
                for xx in (4, 6, 8, 10):
                    c.p(xx, hy0 - 1, hair)
        ec = glow or eye
        c.p(6, hy0 + 4, ec); c.p(9, hy0 + 4, ec)
        if not glow:
            c.p(6, hy0 + 3, light(skin, 0.3)) if style == "bald" else None
        c.p(7, hy0 + 6, dark(skin, 0.2)); c.p(8, hy0 + 6, dark(skin, 0.2))
    else:  # Left
        c.p(hx0 - 1, hy0 + 5, skin)  # nose
        if hood:
            c.rect(5, hy0 - 1, 12, hy0 + 1, hood); c.rect(8, hy0 + 2, 12, hy0 + 8, hood); c.rect(12, hy0, 12, hy0 + 8, dark(hood, 0.3))
        elif style != "bald":
            c.rect(hx0, hy0, hx1, hy0 + 1, hair); c.rect(8, hy0 + 2, hx1, hy0 + 5, hair)
            c.rect(hx1, hy0, hx1, hy0 + 5, dark(hair, 0.2))
            if style == "long":
                c.rect(9, hy0 + 6, hx1 + 1, hy0 + 10, hair)
            if style == "bun":
                c.rect(10, hy0 - 2, 12, hy0, hair)
            if style == "spiky":
                for xx in (5, 7, 9, 11):
                    c.p(xx, hy0 - 1, hair)
        c.p(5, hy0 + 4, glow or eye)
        c.p(5, hy0 + 6, dark(skin, 0.2))

    # head accessories
    if "circlet" in acc and facing != "Up":
        gold = C("e8c35a")
        if facing == "Down":
            c.rect(hx0, hy0 + 2, hx1, hy0 + 2, gold); c.p(7, hy0 + 2, C("7ef9ff")); c.p(8, hy0 + 2, C("7ef9ff"))
        else:
            c.rect(hx0, hy0 + 2, hx1, hy0 + 2, gold); c.p(hx0, hy0 + 2, C("7ef9ff"))
    if "bandana" in acc:
        bd = g("bandana", C("b23a3a"))
        c.rect(hx0, hy0, hx1, hy0 + 1, bd)
        if facing == "Left":
            c.p(12, hy0 + 2, bd); c.p(13, hy0 + 3, bd)
        if facing == "Down":
            c.rect(5, hy0 + 5, 10, hy0 + 7, dark(bd, 0.1))  # face scarf
    if "mask" in acc:
        mk = g("mask", C("e8e2d0"))
        slit = glow or C("1b1b2a")
        if facing == "Down":
            c.rect(5, hy0 + 2, 10, hy0 + 7, mk); c.rect(5, hy0 + 4, 6, hy0 + 4, slit); c.rect(9, hy0 + 4, 10, hy0 + 4, slit)
            c.p(7, hy0 + 6, dark(mk, 0.3)); c.p(8, hy0 + 6, dark(mk, 0.3))
        elif facing == "Left":
            c.rect(3, hy0 + 2, 7, hy0 + 7, mk); c.rect(4, hy0 + 4, 5, hy0 + 4, slit)
    if "helmet" in acc:
        hm = g("helmet", C("9aa3ad"))
        c.rect(hx0 - (0 if facing == "Left" else 0), hy0 - 1, hx1, hy0 + 2, hm)
        c.rect(hx0, hy0 - 1, hx1, hy0 - 1, light(hm, 0.3))
        if facing == "Down":
            c.rect(7, hy0 + 3, 8, hy0 + 5, hm)
        if facing == "Up":
            c.rect(hx0, hy0 + 3, hx1, hy0 + 6, dark(hm, 0.15))
    if "visor" in acc and facing != "Up":
        vg = glow or C("ff6b4a")
        if facing == "Down":
            c.rect(5, hy0 + 4, 10, hy0 + 4, vg)
        else:
            c.rect(3, hy0 + 4, 6, hy0 + 4, vg)
    if "hat_wide" in acc:
        ht = g("hat", C("6b4a2a"))
        if facing == "Left":
            c.rect(1, hy0 + 1, 13, hy0 + 1, ht); c.rect(5, hy0 - 2, 11, hy0, ht)
        else:
            c.rect(2, hy0 + 1, 13, hy0 + 1, ht); c.rect(5, hy0 - 2, 10, hy0, ht)
            c.rect(5, hy0, 10, hy0, dark(ht, 0.3))
    if "horns" in acc:
        hn = g("horn", C("d9cbb0"))
        if facing == "Left":
            c.p(9, hy0 - 1, hn); c.p(9, hy0 - 2, hn); c.p(8, hy0 - 3, hn)
        else:
            c.p(4, hy0 - 1, hn); c.p(3, hy0 - 2, hn); c.p(3, hy0 - 3, hn)
            c.p(11, hy0 - 1, hn); c.p(12, hy0 - 2, hn); c.p(12, hy0 - 3, hn)
    if "spines" in acc:
        for xx in (5, 7, 9):
            c.p(xx if facing != "Left" else xx + 1, hy0 - 1, g("spine", C("b48cff")))
            c.p(xx if facing != "Left" else xx + 1, hy0 - 2, g("spine", C("b48cff")))
    if "goggles" in acc and facing != "Up":
        br = C("b08a3a"); ln = C("7ee8d8")
        if facing == "Down":
            c.rect(hx0, hy0 + 3, hx1, hy0 + 3, br); c.rect(5, hy0 + 3, 6, hy0 + 4, ln); c.rect(9, hy0 + 3, 10, hy0 + 4, ln)
        else:
            c.rect(hx0, hy0 + 3, 8, hy0 + 3, br); c.rect(4, hy0 + 3, 5, hy0 + 4, ln)
    if "beard" in acc and facing != "Up":
        bd = g("beard_color", hair)
        if facing == "Down":
            c.rect(5, hy0 + 6, 10, hy0 + 8, bd); c.rect(6, hy0 + 9, 9, hy0 + 9, bd)
        else:
            c.rect(3, hy0 + 6, 7, hy0 + 8, bd)
    if "crown" in acc:
        gd = C("e8c35a")
        c.rect(5, hy0 - 1, 10, hy0 - 1, gd)
        for xx in (5, 7, 8, 10):
            c.p(xx, hy0 - 2, gd)
        if facing == "Down":
            c.p(7, hy0 - 1, C("e04a6a"))
    if "skull" in acc and facing != "Up":
        # lich face: dark eye holes
        if facing == "Down":
            c.rect(5, hy0 + 3, 6, hy0 + 4, C("1b1b2a")); c.rect(9, hy0 + 3, 10, hy0 + 4, C("1b1b2a"))
            c.p(6, hy0 + 4, glow or C("9bff8a")); c.p(9, hy0 + 4, glow or C("9bff8a"))
            for xx in (6, 7, 8, 9):
                c.p(xx, hy0 + 6, C("1b1b2a") if xx % 2 else skin)
        else:
            c.rect(4, hy0 + 3, 5, hy0 + 4, C("1b1b2a")); c.p(5, hy0 + 4, glow or C("9bff8a"))

    # axolotl companion
    if "axolotl" in acc:
        pk, gl = C("ff9ec4"), C("ff5f9e")
        if facing == "Down":
            c.rect(11, 9, 13, 10, pk); c.p(14, 10, pk); c.p(11, 8, gl); c.p(13, 8, gl); c.p(12, 9, C("1b1b2a"))
        elif facing == "Left":
            c.rect(9, 9, 11, 10, pk); c.p(12, 10, pk); c.p(9, 8, gl); c.p(11, 8, gl); c.p(9, 9, C("1b1b2a"))
        else:
            c.rect(2, 9, 4, 10, pk); c.p(1, 10, pk); c.p(2, 8, gl); c.p(4, 8, gl)

    # weapon
    wpn = g("weapon")
    metal, wood = C("c9d1da"), C("7a4b25")
    if wpn and facing != "Up":
        if facing == "Down":
            hx, hy = (13 if big else 12), (19 if frame == 2 else 17)
            if wpn == "dagger":
                c.rect(hx, hy + 1, hx, hy + 3, metal); c.p(hx, hy, C("6b4a2a"))
            elif wpn == "club":
                c.rect(hx, hy - 4, hx, hy, wood); c.rect(hx - 1, hy - 7, hx + 1, hy - 4, dark(wood, 0.1))
            elif wpn == "spear":
                c.rect(13, 1, 13, 21, wood); c.rect(13, 0, 13, 1, metal); c.p(12, 2, metal); c.p(14, 2, metal)
            elif wpn == "hammer":
                c.rect(hx, hy - 4, hx, hy, wood); c.rect(hx - 1, hy - 6, hx + 1, hy - 4, C("6c7a89"))
            elif wpn == "staff":
                c.rect(13, 4, 13, 21, wood); c.rect(12, 2, 14, 3, g("glow") or C("7ef9ff"))
        else:  # Left
            if frame == 2:
                if wpn == "dagger":
                    c.rect(0, 13, 1, 13, metal)
                elif wpn in ("club", "hammer"):
                    c.rect(0, 11, 1, 15, wood if wpn == "club" else C("6c7a89"))
                elif wpn == "spear":
                    c.rect(0, 13, 6, 13, wood); c.p(0, 12, metal); c.p(0, 14, metal)
                elif wpn == "staff":
                    c.rect(0, 12, 6, 12, wood); c.rect(0, 11, 1, 11, g("glow") or C("7ef9ff"))
            else:
                if wpn == "spear":
                    c.rect(4, 2, 4, 21, wood); c.rect(4, 0, 4, 1, metal)
                elif wpn == "staff":
                    c.rect(4, 4, 4, 21, wood); c.rect(3, 2, 5, 3, g("glow") or C("7ef9ff"))
                elif wpn in ("club", "hammer"):
                    c.rect(6, 13, 6, 17, wood)
                elif wpn == "dagger":
                    c.rect(6, 17, 6, 18, metal)

    c.outline()

    # attack burst (psionic) drawn after outline so it glows
    if frame == 2 and g("burst", True) and not wpn:
        bc = g("burst_color", C("9ee7ff"))
        if facing == "Down":
            for (x, y) in ((6, 22), (9, 22), (7, 23), (8, 23), (5, 21), (10, 21)):
                c.p(x, y, bc)
        elif facing == "Up":
            for (x, y) in ((6, 1), (9, 1), (7, 0), (8, 0), (5, 2), (10, 2)):
                c.p(x, y, bc)
        else:
            for (x, y) in ((0, 12), (0, 15), (1, 13), (1, 14), (0, 13), (0, 14)):
                c.p(x, y, bc)
    if bob and g("float"):
        pass
    return c


# ======================================================================== creatures

def boar(facing, frame):
    if facing == "Right":
        return boar("Left", frame).mirrored()
    c = Can(16, 24)
    fur, furd, snout, tusk = C("7a5634"), C("5a3d24"), C("c98a6a"), C("f2ead8")
    shadow(c, rx=6)
    if facing == "Left":
        legs = [(4, 20 if frame == 0 else 21), (6, 21 if frame == 0 else 20), (10, 20 if frame == 1 else 21), (12, 21 if frame == 1 else 20)]
        for x, y in legs:
            c.rect(x, 18, x, y, furd)
        c.ellipse(8.5, 15.5, 5.5, 3.6, fur)
        c.rect(5, 12, 13, 12, furd)  # bristle ridge
        for x in range(5, 13, 2):
            c.p(x, 11, furd)
        hx = 1 if frame == 2 else 2
        c.rect(hx, 13, hx + 4, 17, fur); c.rect(hx - 1, 15, hx, 17, snout); c.p(hx + 1, 14, C("1b1b2a"))
        c.p(hx, 18, tusk); c.p(hx - 1, 17, tusk)
        c.p(hx + 3, 12, furd)  # ear
        c.p(14, 14, furd)  # tail
    elif facing == "Down":
        for x, y in ((4, 21 if frame == 0 else 20), (11, 21 if frame == 1 else 20)):
            c.rect(x, 19, x, y, furd)
        c.ellipse(7.5, 16, 5, 3.6, fur)
        c.rect(4, 12 if frame != 2 else 13, 11, 17 if frame != 2 else 18, fur)
        oy = 1 if frame == 2 else 0
        c.rect(6, 16 + oy, 9, 18 + oy, snout); c.p(6, 17 + oy, dark(snout)); c.p(9, 17 + oy, dark(snout))
        c.p(5, 14 + oy, C("1b1b2a")); c.p(10, 14 + oy, C("1b1b2a"))
        c.p(5, 18 + oy, tusk); c.p(10, 18 + oy, tusk); c.p(5, 19 + oy, tusk); c.p(10, 19 + oy, tusk)
        c.p(4, 11 + oy, furd); c.p(11, 11 + oy, furd)
    else:  # Up
        for x, y in ((4, 21 if frame == 0 else 20), (11, 21 if frame == 1 else 20)):
            c.rect(x, 19, x, y, furd)
        c.ellipse(7.5, 15, 5, 4, fur)
        c.rect(7, 11, 8, 18, furd)
        c.p(7, 20, furd); c.p(8, 21, furd)
    c.outline()
    return c


def wisp(facing, frame):
    c = Can(16, 24)
    shadow(c, rx=3, ry=1)
    bob = -1 if frame == 1 else 0
    core, rim = C("e6fdff"), C("7ef9ff")
    cy = 11 + bob
    c.circle(7.5, cy, 4.6, C("7ef9ff", 70))
    c.circle(7.5, cy, 3.4, rim)
    c.circle(7.0, cy - 0.5, 2.0, core)
    for i, (x, y) in enumerate(((6, cy + 5), (8, cy + 6), (7, cy + 8), (9, cy + 8))):
        c.p(x, y, C("7ef9ff", 160 - i * 30))
    if facing == "Down":
        c.p(6, cy, C("2a1f4f")); c.p(9, cy, C("2a1f4f"))
    elif facing == "Left":
        c.p(5, cy, C("2a1f4f"))
    elif facing == "Right":
        c.p(10, cy, C("2a1f4f"))
    if frame == 2:
        c.circle(7.5, cy, 6.5, C("ffffff", 120), fill=False)
    return c


def save_set(name, fn):
    out = {}
    for f in FACINGS:
        for i, fr in enumerate(FRAMES):
            img = fn(f, i)
            img.save(os.path.join(ART, "Characters", name, f"{name}_{f}_{fr}.png"))
            out[(f, fr)] = img.img
    return out


# ======================================================================== tiles

def rng(seed):
    return random.Random(seed)


def tile_grass(seed, base=C("5fae3b"), d=C("4a9230"), l=C("86cc58")):
    c = Can(16, 16)
    c.rect(0, 0, 15, 15, base)
    r = rng(seed)
    for _ in range(14):
        x, y = r.randrange(16), r.randrange(16)
        c.p(x, y, d); c.p(x, (y + 1) % 16, d)
        c.p(x, (y - 1) % 16, l)
    for _ in range(6):
        c.p(r.randrange(16), r.randrange(16), l)
    return c


def tile_dirt(seed, base=C("c8915a"), d=C("a87444"), l=C("ddb07a")):
    c = Can(16, 16)
    c.rect(0, 0, 15, 15, base)
    r = rng(seed)
    for _ in range(10):
        x, y = r.randrange(15), r.randrange(15)
        c.p(x, y, d); c.p(x + 1, y, d); c.p(x, y - 1 if y else y, l)
    for _ in range(8):
        c.p(r.randrange(16), r.randrange(16), l)
    return c


def tile_wall(top, edge, front, mortar, accent=None):
    c = Can(16, 16)
    c.rect(0, 0, 15, 7, top)
    c.rect(0, 0, 15, 0, edge)
    c.rect(0, 7, 15, 7, dark(top, 0.25))
    r = rng(5)
    for _ in range(6):
        c.p(r.randrange(16), r.randrange(1, 7), light(top, 0.15))
        c.p(r.randrange(16), r.randrange(1, 7), dark(top, 0.1))
    c.rect(0, 8, 15, 15, front)
    for y in (11, 15):
        c.rect(0, y, 15, y, mortar)
    for x in (3, 11):
        c.rect(x, 8, x, 10, mortar)
    for x in (7, 15):
        c.rect(x, 12, x, 14, mortar)
    for y0 in (8, 12):
        c.rect(0, y0, 15, y0, light(front, 0.12))
    if accent:
        c.p(5, 13, accent); c.p(12, 9, accent); c.p(1, 9, accent)
    return c


def tile_water():
    c = Can(16, 16)
    c.rect(0, 0, 15, 15, C("3f9fd6"))
    for y in range(16):
        for x in range(16):
            if (x + y * 3) % 11 == 0:
                c.p(x, y, C("2f86bd"))
    for x in range(16):
        c.p(x, 4 + (1 if x % 6 < 3 else 0), C("9ce3f7"))
        c.p(x, 11 + (1 if (x + 3) % 6 < 3 else 0), C("7fd2f0"))
    return c


def tile_trunk():
    c = Can(16, 16)
    bark, bd, bl = C("8f563b"), C("663931"), C("a96c4a")
    c.ellipse(7.5, 14.5, 6, 1.5, (0, 0, 0, 70))
    c.rect(5, 2, 10, 14, bark)
    c.rect(5, 2, 5, 14, bl); c.rect(10, 2, 10, 14, bd)
    for y in (5, 9, 12):
        c.p(7, y, bd); c.p(8, y + 1, bd)
    c.rect(3, 13, 12, 14, bark); c.p(3, 14, bd); c.p(12, 14, bd)
    c.outline(dark(bd, 0.5))
    return c


def tile_canopy():
    """Leaf mass that joins up with neighbouring canopy tiles; only the outer edges are ragged."""
    c = Can(16, 16)
    leaf, ll, ld = C("37946e"), C("5fc08a"), C("26704f")
    r = rng(3)
    c.rect(0, 0, 15, 15, leaf)
    for _ in range(12):
        x, y = r.randrange(15), r.randrange(15)
        col = ll if y < 8 else ld
        c.p(x, y, col); c.p(x + 1, y, col); c.p(x, y + 1, dark(leaf, 0.1))
    for _ in range(14):
        c.p(r.randrange(16), r.randrange(8, 16), ld)
    for _ in range(8):
        c.p(r.randrange(16), r.randrange(0, 8), ll)
    # ragged corners so a lone tile still reads as foliage
    for (x, y) in ((0, 0), (1, 0), (0, 1), (15, 0), (14, 0), (15, 1), (0, 15), (15, 15)):
        c.px[x, y] = (0, 0, 0, 0)
    return c


def tile_flowers():
    c = Can(16, 16)
    r = rng(11)
    cols = [C("f6757a"), C("ffffff"), C("fee761"), C("c48aff")]
    for i in range(5):
        x, y = r.randrange(2, 14), r.randrange(2, 14)
        col = cols[i % 4]
        c.p(x, y - 1, col); c.p(x - 1, y, col); c.p(x + 1, y, col); c.p(x, y + 1, col); c.p(x, y, C("fee761"))
        c.p(x, y + 2, C("3c8a2e"))
    return c


def tile_stone_floor():
    c = Can(16, 16)
    base, m, l = C("b8ad9a"), C("8f8574"), C("d0c6b3")
    c.rect(0, 0, 15, 15, base)
    for y in (0, 8):
        c.rect(0, y, 15, y, m)
    c.rect(7, 0, 7, 7, m); c.rect(3, 8, 3, 15, m); c.rect(12, 8, 12, 15, m)
    for (x, y) in ((2, 2), (10, 3), (6, 11), (14, 12)):
        c.p(x, y, l)
    return c


def tile_wood_floor():
    c = Can(16, 16)
    base, m, l = C("a8703f"), C("7d4f2a"), C("c48a52")
    c.rect(0, 0, 15, 15, base)
    for y in (3, 7, 11, 15):
        c.rect(0, y, 15, y, m)
    for (x, y0) in ((5, 0), (12, 4), (2, 8), (9, 12)):
        c.rect(x, y0, x, y0 + 2, m)
    for (x, y) in ((1, 1), (8, 5), (13, 9), (4, 13)):
        c.p(x, y, l)
    return c


def tile_sand():
    return tile_dirt(21, C("e6cf8f"), C("cdb170"), C("f4e2ad"))


def tile_astral_ground(seed, base):
    c = Can(16, 16)
    c.rect(0, 0, 15, 15, base)
    r = rng(seed)
    for _ in range(5):
        c.p(r.randrange(16), r.randrange(16), C("6a5acd"))
    for _ in range(2):
        x, y = r.randrange(1, 15), r.randrange(1, 15)
        c.p(x, y, C("7ef9ff")); c.p(x - 1, y, C("7ef9ff", 90)); c.p(x + 1, y, C("7ef9ff", 90))
    return c


def tile_astral_path():
    c = Can(16, 16)
    c.rect(0, 0, 15, 15, C("4b3a8c"))
    r = rng(6)
    for _ in range(8):
        c.p(r.randrange(16), r.randrange(16), C("6553b0"))
    # rune line
    for x in range(2, 14):
        if x % 3:
            c.p(x, 8, C("8f7cf0"))
    c.p(7, 7, C("7ef9ff")); c.p(7, 9, C("7ef9ff"))
    return c


def tile_void():
    c = Can(16, 16)
    c.rect(0, 0, 15, 15, C("0e0a1f"))
    r = rng(7)
    for y in range(16):
        for x in range(16):
            v = math.sin(x * 0.7 + y * 0.4) + math.cos(y * 0.6)
            if v > 1.3:
                c.p(x, y, C("2c2060"))
    for _ in range(4):
        c.p(r.randrange(16), r.randrange(16), C("e6fdff"))
    return c


def obj_bush():
    c = Can(16, 16)
    c.ellipse(7.5, 14.5, 6, 1.4, (0, 0, 0, 70))
    for (cx, cy, rr) in ((5, 10, 4), (10, 10, 4), (7.5, 7, 4)):
        c.circle(cx, cy, rr, C("3f9a52"))
    c.circle(5.5, 6.5, 1.5, C("6cc27a")); c.p(11, 9, C("e04a6a")); c.p(6, 11, C("e04a6a"))
    c.outline(C("1d4a2a"))
    return c


def obj_rock():
    c = Can(16, 16)
    c.ellipse(7.5, 14.5, 6, 1.4, (0, 0, 0, 70))
    c.ellipse(7.5, 10.5, 5.5, 4, C("8a8a96"))
    c.ellipse(6, 9, 3, 2, C("a8a8b4"))
    c.p(10, 12, C("6a6a76")); c.p(4, 12, C("6a6a76"))
    c.outline(C("3a3a44"))
    return c


def obj_fence():
    c = Can(16, 16)
    w, wd = C("a0703c"), C("6e4a24")
    for x in (2, 13):
        c.rect(x, 4, x + 1, 15, w); c.rect(x + 1, 4, x + 1, 15, wd)
    for y in (7, 11):
        c.rect(0, y, 15, y + 1, w); c.rect(0, y + 1, 15, y + 1, wd)
    c.outline(dark(wd, 0.4))
    return c


# ======================================================================== props

def prop_crate():
    c = Can(16, 16)
    wood, wd, wl, metal = C("b77a41"), C("7a4b25"), C("d79a5a"), C("8a8f99")
    c.ellipse(7.5, 15, 7, 1.2, (0, 0, 0, 70))
    c.rect(1, 3, 14, 15, wood)
    c.rect(1, 3, 14, 5, wl)  # lid seen from above
    c.rect(1, 6, 14, 6, wd)
    for y in (9, 12):
        c.rect(2, y, 13, y, wd)
    for i in range(8):
        c.p(3 + i, 14 - i, wd)
    for (x, y) in ((1, 3), (14, 3), (1, 15), (14, 15)):
        c.p(x, y, metal)
    c.outline(C("3a2414"))
    return c


def prop_cart():
    c = Can(32, 24)
    wood, wd, wl, hay, hayd, wheel = C("8a5a2b"), C("5a3a1a"), C("a8743c"), C("e8c35a"), C("c4a040"), C("3a3a44")
    c.ellipse(15.5, 22.5, 14, 1.4, (0, 0, 0, 70))
    c.ellipse(15.5, 8, 12, 4, hay)
    for x in range(5, 27, 3):
        c.p(x, 6, hayd); c.p(x + 1, 9, light(hay, 0.3))
    c.rect(3, 9, 28, 17, wood)
    c.rect(3, 9, 28, 10, wl)
    for x in range(6, 28, 5):
        c.rect(x, 11, x, 17, wd)
    c.rect(3, 17, 28, 17, wd)
    for cx in (8, 23):
        c.circle(cx, 19, 3.4, wheel)
        c.circle(cx, 19, 1, C("9aa3ad"))
    c.rect(28, 13, 31, 13, wd)  # handle
    c.outline(C("2a1a0c"))
    return c


def prop_barricade(kind):
    c = Can(16, 16)
    c.ellipse(7.5, 15, 7, 1.2, (0, 0, 0, 70))
    if kind == "wood":
        w, wd = C("a0703c"), C("6e4a24")
        for x in (1, 6, 11):
            c.rect(x, 2, x + 3, 15, w); c.rect(x + 3, 2, x + 3, 15, wd); c.rect(x, 2, x + 3, 2, light(w, 0.3))
        c.line(0, 5, 15, 12, wd); c.line(0, 12, 15, 5, wd)
    elif kind == "stone":
        s, sd = C("9a9aa8"), C("5e5e6c")
        for (x0, y0, x1, y1) in ((0, 10, 7, 15), (8, 10, 15, 15), (3, 4, 12, 9)):
            c.rect(x0, y0, x1, y1, s); c.rect(x0, y0, x1, y0, light(s, 0.3)); c.rect(x1, y0, x1, y1, sd)
    elif kind == "metal":
        m, md = C("7a8898"), C("3e4a58")
        c.rect(1, 2, 14, 15, m); c.rect(1, 2, 14, 3, light(m, 0.35))
        c.rect(14, 2, 14, 15, md); c.rect(1, 9, 14, 9, md)
        for (x, y) in ((3, 5), (12, 5), (3, 12), (12, 12)):
            c.p(x, y, light(m, 0.6))
    else:  # psycrystal
        for (x0, h, col) in ((2, 9, C("9f7cff")), (6, 13, C("c5a8ff")), (10, 10, C("8f6ae8"))):
            for y in range(16 - h, 16):
                wdt = max(0, int((y - (16 - h)) * 0.5))
                c.rect(x0 + 2 - min(2, wdt), y, x0 + 2 + min(2, wdt), y, col)
            c.p(x0 + 2, 16 - h + 1, C("e6fdff"))
        c.outline(C("3c2780"))
        return c
    c.outline(C("22222a"))
    return c


def prop_rift(frame=0):
    c = Can(16, 24)
    for y in range(24):
        for x in range(16):
            dx, dy = (x - 7.5) / 6.5, (y - 11.5) / 11
            d = dx * dx + dy * dy
            if d > 1:
                continue
            a = math.atan2(dy, dx)
            sw = math.sin(a * 3 + d * 8 + frame)
            if d > 0.78:
                col = C("7ef9ff")
            elif sw > 0.4:
                col = C("b48cff")
            elif sw > -0.3:
                col = C("6a3fd0")
            else:
                col = C("2a1460")
            c.p(x, y, col)
    for (x, y) in ((7, 11), (9, 7), (5, 15)):
        c.p(x, y, C("ffffff"))
    return c


def prop_shrine():
    c = Can(16, 24)
    c.ellipse(7.5, 22.5, 6, 1.3, (0, 0, 0, 70))
    s, sd = C("b8ad9a"), C("8f8574")
    c.rect(3, 18, 12, 22, s); c.rect(3, 18, 12, 18, light(s, 0.3)); c.rect(12, 18, 12, 22, sd)
    c.rect(5, 15, 10, 17, sd)
    for y in range(3, 14):
        half = max(0, 3 - abs(y - 8) // 2)
        c.rect(7 - half, y, 8 + half, y, C("8fd4ff") if y % 3 else C("dff6ff"))
    c.outline(C("2a2a3a"))
    c.circle(7.5, 8, 6.5, C("8fd4ff", 60), fill=False)
    return c


def prop_lootbag():
    c = Can(12, 10)
    c.ellipse(5.5, 9, 5, 1, (0, 0, 0, 70))
    c.ellipse(5.5, 6, 4.2, 3.4, C("8a6a3a"))
    c.rect(4, 1, 7, 2, C("6a4a2a")); c.rect(3, 2, 8, 2, C("b08a3a"))
    c.p(4, 5, C("a8884e")); c.p(6, 6, C("fee761")); c.p(7, 6, C("fee761"))
    c.outline(C("2a1a0c"))
    return c


def prop_chest(open_=False):
    c = Can(16, 16)
    wood, wd, gold = C("9a5a2c"), C("6a3a1a"), C("e8c35a")
    c.ellipse(7.5, 15, 7, 1.2, (0, 0, 0, 70))
    c.rect(1, 7, 14, 15, wood); c.rect(14, 7, 14, 15, wd)
    c.rect(1, 7, 14, 7, gold); c.rect(1, 15, 14, 15, wd)
    for x in (1, 14):
        c.rect(x, 7, x, 15, gold)
    if open_:
        c.rect(1, 2, 14, 6, dark(wood, 0.2)); c.rect(2, 5, 13, 6, C("2a1a0c"))
        c.p(5, 6, gold); c.p(9, 6, gold); c.p(11, 6, C("b48cff"))
    else:
        c.rect(1, 3, 14, 6, wood); c.rect(1, 3, 14, 3, light(wood, 0.3)); c.rect(1, 6, 14, 6, gold)
        c.rect(7, 6, 8, 9, gold); c.p(7, 8, C("2a1a0c"))
    c.outline(C("2a1a0c"))
    return c


def prop_anvil():
    c = Can(16, 16)
    m, md, ml = C("5a6270"), C("3a404a"), C("8a94a4")
    c.ellipse(7.5, 15, 6.5, 1.2, (0, 0, 0, 70))
    c.rect(5, 11, 10, 15, md)
    c.rect(1, 6, 14, 9, m); c.rect(1, 6, 14, 6, ml); c.rect(0, 7, 1, 8, m)
    c.rect(6, 10, 9, 10, md)
    c.p(12, 5, C("ff9a3a")); c.p(13, 4, C("ffd27a"))
    c.outline(C("1a1c22"))
    return c


def clock_face(size, h, m, s, label=None):
    """Big inspect-clock art. Hands have different widths: hour thick, minute medium, second thin."""
    sc = 4
    big = Image.new("RGBA", (size * sc, size * sc), (0, 0, 0, 0))
    d = ImageDraw.Draw(big)
    r = size * sc / 2
    d.ellipse([4, 4, size * sc - 4, size * sc - 4], fill=C("e8dcc0"), outline=C("4a3328"), width=sc * 3)
    for i in range(12):
        a = math.radians(i * 30 - 90)
        r0, r1 = r * 0.78, r * 0.9
        d.line([r + r0 * math.cos(a), r + r0 * math.sin(a), r + r1 * math.cos(a), r + r1 * math.sin(a)],
               fill=C("4a3328"), width=sc * (2 if i % 3 == 0 else 1))

    def hand(angle_deg, length, width, col):
        a = math.radians(angle_deg - 90)
        d.line([r, r, r + length * math.cos(a), r + length * math.sin(a)], fill=col, width=width)

    hand(h * 30 + m * 0.5, r * 0.45, sc * 4, C("1c1426"))
    hand(m * 6, r * 0.68, sc * 2 + 2, C("6a6a82"))
    hand(s * 6, r * 0.8, sc, C("b22a3a"))
    d.ellipse([r - sc * 2, r - sc * 2, r + sc * 2, r + sc * 2], fill=C("1c1426"))
    return big.resize((size, size), Image.NEAREST)


def clock_face_all_on_six(size):
    """Stage 4: hour, minute and second hands all pointing at 6, told apart by width and length."""
    sc = 4
    big = Image.new("RGBA", (size * sc, size * sc), (0, 0, 0, 0))
    d = ImageDraw.Draw(big)
    r = size * sc / 2
    d.ellipse([4, 4, size * sc - 4, size * sc - 4], fill=C("c9b48e"), outline=C("3a1a1a"), width=sc * 3)
    for i in range(12):
        a = math.radians(i * 30 - 90)
        r0, r1 = r * 0.78, r * 0.9
        d.line([r + r0 * math.cos(a), r + r0 * math.sin(a), r + r1 * math.cos(a), r + r1 * math.sin(a)],
               fill=C("3a1a1a"), width=sc * (2 if i % 3 == 0 else 1))
    d.line([r, r, r, r + r * 0.82], fill=C("b22a3a"), width=sc)              # second: thinnest, longest
    d.line([r, r, r, r + r * 0.66], fill=C("6a6a82"), width=sc * 2 + 2)     # minute: medium, grey
    d.line([r, r, r, r + r * 0.44], fill=C("1c1426"), width=sc * 4)         # hour: thickest, shortest
    d.ellipse([r - sc * 2, r - sc * 2, r + sc * 2, r + sc * 2], fill=C("1c1426"))
    return big.resize((size, size), Image.NEAREST)


def prop_clocktower(h, m):
    c = Can(32, 48)
    s, sd, sl, roof, rd = C("b8ad9a"), C("8f8574"), C("d0c6b3"), C("7a2d3a"), C("561e28")
    c.ellipse(15.5, 46.5, 12, 1.4, (0, 0, 0, 70))
    c.rect(6, 14, 25, 46, s); c.rect(25, 14, 25, 46, sd); c.rect(6, 14, 6, 46, sl)
    for y in range(18, 46, 5):
        c.rect(6, y, 25, y, sd)
    for y in range(0, 14):
        half = int((y + 1) * 1.0)
        c.rect(15 - half, y, 16 + half, y, roof if y < 13 else rd)
    c.rect(12, 38, 19, 46, C("5a3a1a")); c.rect(15, 38, 16, 46, C("3a2414"))
    # small tower face, drawn pixel by pixel so it stays readable at 1x
    c.circle(15.5, 23.5, 6, C("4a3328")); c.circle(15.5, 23.5, 5, C("efe4c8"))
    for i in range(12):
        a = math.radians(i * 30 - 90)
        if i % 3 == 0:
            c.p(15.5 + 4.2 * math.cos(a), 23.5 + 4.2 * math.sin(a), C("4a3328"))
    ah = math.radians((h % 12) * 30 + m * 0.5 - 90); am = math.radians(m * 6 - 90)
    c.line(15.5, 23.5, 15.5 + 2.4 * math.cos(ah), 23.5 + 2.4 * math.sin(ah), C("1c1426"))
    c.line(15.5, 23.5, 15.5 + 3.8 * math.cos(am), 23.5 + 3.8 * math.sin(am), C("3a3a4a"))
    c.p(15, 23, C("1c1426"))
    c.outline(C("2a2224"))
    return c


# ======================================================================== icons (16x16)

def icon(fn):
    c = Can(16, 16)
    fn(c)
    c.outline()
    return c


def ic_coin(c):
    c.circle(7.5, 7.5, 6, C("e8b83a")); c.circle(7.5, 7.5, 4.2, C("f6d36a"))
    c.rect(7, 4, 8, 11, C("c4902a")); c.p(5, 5, C("fff3c0"))


def ic_prism(c):
    pts = [(7.5, 1), (13, 7), (7.5, 14), (2, 7)]
    cols = [C("ff8ad8"), C("8ad8ff"), C("b48cff"), C("8affc4")]
    for y in range(16):
        for x in range(16):
            # diamond test
            if abs(x - 7.5) / 5.5 + abs(y - 7.5) / 6.5 <= 1:
                q = (0 if x < 7.5 else 1) + (0 if y < 7.5 else 2)
                c.p(x, y, cols[q])
    c.line(7, 1, 7, 14, C("ffffff", 160)); c.p(5, 4, C("ffffff"))


def ic_potion(col):
    def f(c):
        c.rect(6, 1, 9, 2, C("8a5a2b"))
        c.rect(6, 3, 9, 5, C("cfe8f0", 200))
        c.circle(7.5, 10, 4.8, C("cfe8f0", 200))
        c.circle(7.5, 10.5, 3.8, col)
        c.p(5, 8, C("ffffff")); c.p(6, 7, C("ffffff"))
    return f


def ic_parts(c):
    c.rect(2, 9, 12, 13, C("9a6a40")); c.rect(2, 9, 12, 9, C("b88a5a"))
    c.line(3, 3, 12, 8, C("f2ead8")); c.p(2, 2, C("f2ead8")); c.p(3, 2, C("f2ead8")); c.p(12, 9, C("f2ead8")); c.p(13, 8, C("f2ead8"))


def ic_shard(c):
    for y in range(1, 15):
        w = max(0, 3 - abs(y - 6) // 3)
        c.rect(7 - w, y, 8 + w // 2, y, C("8fd4ff"))
    c.line(7, 2, 7, 13, C("e6fdff"))
    c.circle(7.5, 7.5, 7, C("8fd4ff", 60), fill=False)


def ic_greatsword(c):
    c.line(3, 13, 12, 2, C("c9d1da")); c.line(4, 13, 13, 2, C("9aa3ad"))
    c.line(2, 10, 6, 14, C("e8c35a")); c.p(2, 14, C("6b4a2a")); c.p(1, 15, C("6b4a2a"))


def ic_rapier(c):
    c.line(3, 13, 13, 1, C("dfe6ee"))
    c.circle(4, 12, 2, C("e8c35a"), fill=False); c.p(2, 14, C("6b4a2a"))


def ic_ember(c):
    c.circle(7.5, 9, 4.5, C("ff7a2a")); c.circle(7.5, 9.5, 2.6, C("ffd27a"))
    c.p(7, 3, C("ff7a2a")); c.p(8, 2, C("ffb04a")); c.p(6, 4, C("ff7a2a")); c.p(9, 4, C("ff9a3a"))


def ic_ring(c):
    c.circle(7.5, 9, 4.5, C("e8c35a"), fill=False); c.circle(7.5, 9, 3.5, C("c4902a"), fill=False)
    c.rect(6, 2, 9, 4, C("e04a6a")); c.p(7, 2, C("ff9ab0"))


def ic_necklace(c):
    for i in range(12):
        a = math.radians(200 + i * 12)
        c.p(7.5 + 6 * math.cos(a), 4 + 6 * math.sin(a) * -1 + 2, C("e8c35a"))
    c.rect(6, 10, 9, 13, C("7ef9ff")); c.p(7, 10, C("e6fdff"))


def ic_circlet(c):
    c.ellipse(7.5, 9, 6.5, 2.5, C("e8c35a")); c.ellipse(7.5, 9, 5, 1.4, (0, 0, 0, 0))
    for x in range(2, 14):
        if c.get(x, 9)[3] == 0:
            pass
    c.rect(6, 5, 9, 7, C("7ef9ff")); c.p(7, 5, C("e6fdff"))


def ic_boots(c):
    b = C("6b4a2a")
    c.rect(3, 3, 6, 12, b); c.rect(3, 11, 8, 13, b); c.rect(9, 4, 12, 12, dark(b, 0.15)); c.rect(9, 11, 14, 13, dark(b, 0.15))
    c.rect(3, 3, 6, 3, C("e8c35a")); c.rect(9, 4, 12, 4, C("e8c35a"))


def ic_cloak(c):
    cl = C("3f6ad1")
    for y in range(2, 15):
        w = 2 + (y - 2) // 2
        c.rect(7 - w, y, 8 + w, y, cl)
    c.rect(6, 2, 9, 3, C("e8c35a")); c.line(7, 4, 7, 14, dark(cl, 0.25))


def ic_belt(c):
    c.rect(1, 6, 14, 9, C("6b4a2a")); c.rect(6, 5, 9, 10, C("e8c35a")); c.rect(7, 7, 8, 8, C("6b4a2a"))


def arrows(c, inward, col):
    for a in range(0, 360, 90):
        r = math.radians(a)
        dx, dy = math.cos(r), math.sin(r)
        for t in range(2, 7):
            c.p(7.5 + dx * t, 7.5 + dy * t, col)
        tip = 7 if not inward else 2
        tx, ty = 7.5 + dx * tip, 7.5 + dy * tip
        px, py = -dy, dx
        back = -1 if not inward else 1
        c.p(tx + dx * back + px, ty + dy * back + py, col); c.p(tx + dx * back - px, ty + dy * back - py, col)


def ic_push(c):
    c.circle(7.5, 7.5, 2, C("e6fdff")); arrows(c, False, C("8fd4ff"))


def ic_pull(c):
    c.circle(7.5, 7.5, 2, C("e6fdff")); arrows(c, True, C("6aa8ff"))


def ic_crush(c):
    c.rect(4, 2, 11, 7, C("8fd4ff")); c.rect(4, 2, 11, 2, C("e6fdff"))
    c.rect(1, 12, 14, 14, C("8a8a96"))
    for x, y in ((5, 11), (6, 10), (9, 11), (10, 10), (7, 9)):
        c.p(x, y, C("e6fdff"))


def ic_spike(c):
    c.circle(5, 8, 3.5, C("ff9ec4")); c.p(4, 7, C("ffd0e4"))
    c.line(7, 8, 14, 3, C("d9b3ff")); c.line(7, 9, 14, 4, C("b48cff")); c.p(14, 2, C("ffffff"))


def ic_sleep(c):
    c.circle(6, 8, 5, C("e8c35a")); c.circle(8, 6.5, 4.2, (0, 0, 0, 0))
    for (x0, y0, s) in ((9, 2, 3), (12, 7, 2)):
        c.rect(x0, y0, x0 + s, y0, C("d9b3ff")); c.line(x0 + s, y0, x0, y0 + s, C("d9b3ff")); c.rect(x0, y0 + s, x0 + s, y0 + s, C("d9b3ff"))


def ic_stagger(c):
    for i in range(40):
        a = i * 0.45
        r = 0.5 + i * 0.16
        c.p(7.5 + r * math.cos(a), 7.5 + r * math.sin(a), C("d9b3ff"))
    c.p(7, 7, C("ffffff"))


def ic_charm(c):
    pink = C("ff6fae")
    c.circle(5, 6, 3, pink); c.circle(10, 6, 3, pink)
    for y in range(6, 14):
        w = 7 - (y - 6)
        c.rect(7.5 - w, y, 7.5 + w, y, pink)
    c.p(4, 5, C("ffd0e4"))


def ic_aegis(c):
    c.circle(7.5, 7.5, 6.5, C("8affc4", 110)); c.circle(7.5, 7.5, 6.5, C("8affc4"), fill=False)
    c.rect(5, 4, 10, 9, C("e6fdff")); c.rect(6, 10, 9, 11, C("e6fdff")); c.p(7, 12, C("e6fdff"))


def ic_teleport(c):
    c.ellipse(4.5, 11, 3.5, 2, C("b48cff", 150)); c.ellipse(11, 4.5, 3, 2, C("7ef9ff"))
    c.line(5, 10, 10, 5, C("e6fdff")); c.p(9, 4, C("e6fdff")); c.p(11, 6, C("e6fdff"))


def ic_havoc(c):
    for cx, cy, col in ((5, 5, C("ff6fae")), (11, 6, C("ff4a4a")), (7, 11, C("b48cff"))):
        for i in range(18):
            a = i * 0.7
            r = 0.4 + i * 0.13
            c.p(cx + r * math.cos(a), cy + r * math.sin(a), col)


def ic_mindread(c):
    c.ellipse(7.5, 8, 7, 4, C("e6fdff")); c.circle(7.5, 8, 2.6, C("b48cff")); c.circle(7.5, 8, 1.2, C("1c1426"))
    c.p(6, 7, C("ffffff")); c.rect(3, 2, 4, 3, C("d9b3ff")); c.rect(11, 2, 12, 3, C("d9b3ff"))


def ic_tk(c):
    skin = C("f2c29b")
    c.rect(3, 9, 11, 14, skin); c.rect(3, 7, 4, 9, skin); c.rect(6, 6, 7, 9, skin); c.rect(9, 7, 10, 9, skin)
    c.circle(8, 3, 2.4, C("8a8a96")); c.circle(8, 3, 3.6, C("8fd4ff", 90), fill=False)


def ic_project(c):
    c.rect(11, 1, 14, 14, C("8a8a96")); c.line(11, 4, 13, 7, C("3a3a44")); c.line(12, 9, 14, 12, C("3a3a44"))
    for i, x in enumerate(range(1, 10)):
        c.p(x, 7 + (1 if i % 2 else 0), C("ffd27a"))
    c.circle(9, 7.5, 2, C("fff3c0"))


def ic_compel(c):
    c.ellipse(7.5, 8, 6.5, 3.5, C("ffd0e4")); c.circle(7.5, 8, 2.4, C("e04a6a")); c.circle(7.5, 8, 1, C("1c1426"))
    for x in range(1, 15, 3):
        c.p(x, 14, C("c9d1da")); c.p(x + 1, 13, C("c9d1da"))


# ======================================================================== characters

def spec(**k):
    return k


CHAR_SPECS = {
    # Draft protagonist (the doc's protagonist section isn't written yet): a monastery psion.
    "Player": spec(skin=C("f2c29b"), hair=C("3a2a3a"), top=C("3f6ad1"), bottom=C("2a3f7a"), boots=C("4a3328"),
                   belt=C("e8c35a"), acc=["circlet", "cape"], cape=C("7ef9ff"), burst_color=C("9ee7ff")),
    "Enemy": spec(skin=C("e8e8e8"), hair=C("8a8a8a"), top=C("d0d0d0"), bottom=C("a8a8a8"), boots=C("8a8a8a")),
    "Npc": spec(skin=C("e8b98a"), hair=C("6b4a2a"), top=C("c9a85a"), bottom=C("7a5a3a"), belt=C("6b4a2a")),
    "BanditCutthroat": spec(skin=C("e0a878"), hair=C("2a1a14"), top=C("6a5a3a"), bottom=C("4a3a2a"), boots=C("3a2a1a"),
                   belt=C("2a1a14"), acc=["bandana"], bandana=C("b23a3a"), weapon="dagger"),
    "BanditBrute": spec(skin=C("c98e62"), hair=C("2a1a14"), top=C("7a3a2a"), bottom=C("4a2a1a"), boots=C("3a2a1a"),
                        belt=C("2a1a14"), big=True, hair_style="bald", acc=["beard"], beard_color=C("4a2a1a"), weapon="club"),
    "UlumSeeker": spec(skin=C("d8d0c0"), top=C("1f4a4a"), bottom=C("163636"), boots=C("102828"), robe=True,
                       hood=C("163636"), acc=["mask"], mask=C("e8e2d0"), glow=C("7ef9ff"), weapon="staff"),
    "UlumThrall": spec(skin=C("a8b8a0"), top=C("4a5a3a"), bottom=C("3a4a2a"), boots=C("2a3420"), robe=True,
                       hood=C("3a4a2a"), glow=C("9bff8a"), hunch=True, burst_color=C("9bff8a")),
    "ClockworkSentinel": spec(skin=C("8a94a4"), top=C("7a8898"), bottom=C("5a6270"), boots=C("3a404a"), big=True,
                              hair_style="bald", acc=["helmet", "visor", "core", "plates"], helmet=C("9aa3ad"),
                              glow=C("ff9a3a"), burst_color=C("ffb04a")),
    "AstralStalker": spec(skin=C("6a4ab0"), top=C("3c2780"), bottom=C("2a1a5a"), boots=C("1c1040"), hair_style="bald",
                          acc=["spines", "cape"], cape=C("2a1460"), glow=C("7ef9ff"), burst_color=C("b48cff")),
    "Traveler": spec(skin=C("e8b98a"), hair=C("8a5a2b"), top=C("4a7a4a"), bottom=C("6b4a2a"), belt=C("6b4a2a"),
                     acc=["hat_wide", "backpack"], hat=C("8a6a3a")),
    "Maren": spec(skin=C("f2c8a8"), top=C("e8e2d0"), bottom=C("c8c0a8"), boots=C("6b4a2a"), robe=True,
                  hood=C("4a5a8a"), belt=C("4a5a8a")),
    "Warden": spec(skin=C("d8a070"), hair=C("3a2a1a"), top=C("4a5a7a"), bottom=C("3a4458"), boots=C("2a2a3a"),
                   belt=C("e8c35a"), acc=["helmet", "plates"], helmet=C("9aa3ad"), weapon="spear"),
    "Smith": spec(skin=C("c98e62"), hair=C("8a8a8a"), top=C("6a4a3a"), bottom=C("4a3428"), boots=C("2a1a14"),
                  hair_style="bald", acc=["apron", "beard"], beard_color=C("9a9a9a"), big=True, weapon="hammer"),
    # Drafts for characters the doc only names (designer to change):
    "Niles": spec(skin=C("f2d0b0"), hair=C("c8c8d8"), top=C("3a6a5a"), bottom=C("2a3a3a"), boots=C("2a1a14"),
                  belt=C("b08a3a"), hair_style="spiky", acc=["goggles", "axolotl", "cape"], cape=C("2a4a40")),
    "Lilith": spec(skin=C("f2d8d0"), hair=C("1c1426"), top=C("8a1a2a"), bottom=C("6a1020"), boots=C("2a0a10"),
                   robe=True, hair_style="long", acc=["horns"], horn=C("e8d8c8"), glow=C("ff4a6a"),
                   burst_color=C("ff4a6a")),
    "Andramalech": spec(skin=C("b04040"), hair=C("1c1426"), top=C("4a2a50"), bottom=C("2e1a34"), boots=C("1c1020"),
                        big=True, hair_style="long", acc=["horns", "cape"], horn=C("d9cbb0"), cape=C("4a0a14"),
                        glow=C("ffb04a"), burst_color=C("ff6a2a")),
    "Villager": spec(skin=C("f0c49a"), hair=C("8a5a2b"), top=C("8a6aa8"), bottom=C("5a4a3a"), belt=C("5a3a1a"),
                     hair_style="bun"),
    "ReplacedVillager": spec(skin=C("e8c8b0"), hair=C("8a5a2b"), top=C("8a6aa8"), bottom=C("5a4a3a"), belt=C("5a3a1a"),
                             hair_style="bun", glow=C("ff3a3a"), burst_color=C("ff3a3a")),
    "Stablehand": spec(skin=C("e0b088"), hair=C("c8a050"), top=C("a8703f"), bottom=C("5a4a3a"), boots=C("3a2a1a"),
                       belt=C("5a3a1a"), hair_style="spiky"),
    "VampireCouncilorA": spec(skin=C("e8e0ee"), hair=C("2a1a2a"), top=C("3a0a1a"), bottom=C("1c0a10"), boots=C("100810"),
                              hair_style="long", acc=["cape"], cape=C("1c0a10"), glow=C("ff2a4a")),
    "VampireCouncilorB": spec(skin=C("e8e0ee"), hair=C("d8d0e0"), top=C("2a1a3a"), bottom=C("1c1028"), boots=C("100810"),
                              hair_style="short", acc=["cape"], cape=C("4a0a1a"), glow=C("ff2a4a")),
    "LazyLich": spec(skin=C("e8e2d0"), top=C("4a2a6a"), bottom=C("3a2050"), boots=C("2a1a3a"), robe=True,
                     hair_style="bald", acc=["skull", "crown"], glow=C("9bff8a"), weapon="staff"),
}

GROUPS = [
    ("Player and basics", ["Player", "Enemy", "Npc"]),
    ("Enemies", ["BanditCutthroat", "BanditBrute", "UlumSeeker", "UlumThrall", "ClockworkSentinel", "AstralStalker", "AstralWisp", "WildBoar", "Traveler"]),
    ("Demo characters", ["Maren", "Warden", "Smith"]),
    ("Draft characters (for the designer to change)", ["Niles", "Lilith", "Andramalech", "Villager", "ReplacedVillager",
                                                      "Stablehand", "VampireCouncilorA", "VampireCouncilorB", "LazyLich"]),
]

LABELS = {
    "Player": "Protagonist (draft)", "Enemy": "Generic enemy (tintable)", "Npc": "Generic villager",
    "BanditCutthroat": "Bandit Cutthroat", "BanditBrute": "Bandit Brute", "UlumSeeker": "Ulum Seeker", "UlumThrall": "Ulum Thrall",
    "ClockworkSentinel": "Clockwork Sentinel", "AstralStalker": "Astral Stalker", "AstralWisp": "Astral Wisp",
    "WildBoar": "Wild Boar", "Traveler": "Traveling Merchant", "Maren": "Sister Maren", "Warden": "Road Warden",
    "Smith": "Monastery Smith", "Niles": "Niles Alverne (Prof. Pleurodeles)", "Lilith": "Lilith (draft)",
    "Andramalech": "Andramalech (draft)", "Villager": "Villager", "ReplacedVillager": "Replaced villager",
    "Stablehand": "Stablehand", "VampireCouncilorA": "Vampire councilor A", "VampireCouncilorB": "Vampire councilor B",
    "LazyLich": "The Lazy Lich (draft)",
}


# ======================================================================== preview helpers

def font(size):
    try:
        return ImageFont.load_default(size=size)
    except TypeError:
        return ImageFont.load_default()


BG = (24, 20, 36, 255)
FG = (230, 224, 255, 255)
SUB = (170, 160, 210, 255)


def sheet(title, rows, scale, cell_w, cell_h, label_w=300, cols_header=None):
    """rows: list of (label, [PIL images])"""
    pad = 12
    ncols = max(len(r[1]) for r in rows)
    head = 56 + (28 if cols_header else 0)
    W = label_w + ncols * (cell_w * scale + pad) + pad
    H = head + len(rows) * (cell_h * scale + pad) + pad
    out = Image.new("RGBA", (W, H), BG)
    d = ImageDraw.Draw(out)
    d.text((pad, 14), title, fill=FG, font=font(26))
    y = head
    if cols_header:
        for i, t in enumerate(cols_header):
            d.text((label_w + i * (cell_w * scale + pad) + 4, 58), t, fill=SUB, font=font(15))
    for label, imgs in rows:
        d.text((pad, y + cell_h * scale // 2 - 10), label, fill=FG, font=font(18))
        for i, im in enumerate(imgs):
            x = label_w + i * (cell_w * scale + pad)
            d.rectangle([x - 1, y - 1, x + cell_w * scale, y + cell_h * scale], fill=(40, 34, 58, 255))
            big = im.resize((im.width * scale, im.height * scale), Image.NEAREST)
            ox = x + (cell_w * scale - big.width) // 2
            oy = y + (cell_h * scale - big.height)
            out.alpha_composite(big, (ox, oy))
        y += cell_h * scale + pad
    return out


# ======================================================================== main

def main():
    char_imgs = {}
    for name, sp in CHAR_SPECS.items():
        char_imgs[name] = save_set(name, lambda f, i, sp=sp: humanoid(sp, f, i))
    char_imgs["AstralWisp"] = save_set("AstralWisp", wisp)
    char_imgs["WildBoar"] = save_set("WildBoar", boar)

    tiles = {
        "Kingdom/grass": tile_grass(1), "Kingdom/grass2": tile_grass(2, C("67b542"), C("4f9a34"), C("9ad86a")),
        "Kingdom/path": tile_dirt(3), "Kingdom/wall": tile_wall(C("c8ccd4"), C("eef0f4"), C("7d7f8a"), C("5c5e68"), C("5a8a4a")),
        "Kingdom/water": tile_water(), "Kingdom/trunk": tile_trunk(), "Kingdom/canopy": tile_canopy(),
        "Kingdom/flowers": tile_flowers(), "Kingdom/stone_floor": tile_stone_floor(), "Kingdom/wood_floor": tile_wood_floor(),
        "Kingdom/sand": tile_sand(), "Kingdom/bush": obj_bush(), "Kingdom/rock": obj_rock(), "Kingdom/fence": obj_fence(),
        "Astral/ground": tile_astral_ground(4, C("2a1f4f")), "Astral/ground2": tile_astral_ground(5, C("33275f")),
        "Astral/path": tile_astral_path(), "Astral/wall": tile_wall(C("9f8cff"), C("d6ccff"), C("5a3fb0"), C("3c2780"), C("7ef9ff")),
        "Astral/void": tile_void(),
    }
    for k, t in tiles.items():
        t.save(os.path.join(ART, "Tiles", k + ".png"))

    props = {
        "crate": prop_crate(), "cart": prop_cart(), "barricade_wood": prop_barricade("wood"),
        "barricade_stone": prop_barricade("stone"), "barricade_metal": prop_barricade("metal"),
        "barricade_psycrystal": prop_barricade("psycrystal"), "rift": prop_rift(), "checkpoint": prop_shrine(),
        "lootbag": prop_lootbag(), "chest": prop_chest(False), "chest_open": prop_chest(True), "anvil": prop_anvil(),
        "clocktower": prop_clocktower(1, 11),
    }
    for k, p in props.items():
        p.save(os.path.join(ART, "Props", k + ".png"))

    # Inspect-clock faces. Stage 3 = 3:33 and stage 4 = all hands on 6 are the designer's;
    # stage 1 (1:11) and stage 2 (2:22) are draft suggestions.
    faces = {"clock_stage1": clock_face(64, 1, 11, 11), "clock_stage2": clock_face(64, 2, 22, 22),
             "clock_stage3": clock_face(64, 3, 33, 33), "clock_stage4": clock_face_all_on_six(64)}
    os.makedirs(os.path.join(ART, "UI"), exist_ok=True)
    for k, im in faces.items():
        im.save(os.path.join(ART, "UI", k + ".png"))
    # touch buttons
    circ = Can(64, 64); circ.circle(31.5, 31.5, 31, C("ffffff"))
    ring = Can(64, 64); ring.circle(31.5, 31.5, 29.5, C("ffffff", 64)); ring.circle(31.5, 31.5, 30, C("ffffff"), fill=False)
    ring.circle(31.5, 31.5, 29, C("ffffff"), fill=False)
    circ.save(os.path.join(ART, "UI", "circle.png")); ring.save(os.path.join(ART, "UI", "ring.png"))

    fx_proj = Can(8, 8); fx_proj.circle(3.5, 3.5, 3.6, C("b48cff")); fx_proj.circle(3.5, 3.5, 1.8, C("ffffff"))
    fx_proj.save(os.path.join(ART, "Fx", "projectile.png"))
    mote = Can(2, 2); mote.rect(0, 0, 1, 1, C("ffffff")); mote.save(os.path.join(ART, "Fx", "mote.png"))

    icons = {
        "coin": ic_coin, "dissonant_prism": ic_prism, "potion_health": ic_potion(C("e0384a")),
        "potion_fury": ic_potion(C("ff8a2a")), "potion_shadow": ic_potion(C("6a4ab0")), "animal_parts": ic_parts,
        "relic_shard": ic_shard, "focus_greatsword": ic_greatsword, "focus_rapier": ic_rapier, "focus_ember": ic_ember,
        "ring": ic_ring, "necklace": ic_necklace, "circlet": ic_circlet, "boots": ic_boots, "cloak": ic_cloak, "belt": ic_belt,
        "power_push": ic_push, "power_pull": ic_pull, "power_crush": ic_crush, "power_mind_spike": ic_spike,
        "power_sleep": ic_sleep, "power_stagger": ic_stagger, "power_charm": ic_charm, "power_aegis": ic_aegis,
        "power_teleport": ic_teleport, "power_mass_havoc": ic_havoc, "explorer_mind_reading": ic_mindread,
        "explorer_telekinesis": ic_tk, "explorer_project": ic_project, "explorer_compel": ic_compel,
    }
    icon_imgs = {}
    for k, fn in icons.items():
        im = icon(fn)
        im.save(os.path.join(ART, "Icons", k + ".png"))
        icon_imgs[k] = im.img

    # ---------------- previews
    os.makedirs(PREVIEW, exist_ok=True)
    header = [f"{f[0]}{n}" for f in FACINGS for n in (" walk", " walk", " atk")]
    for idx, (title, names) in enumerate(GROUPS):
        rows = []
        for n in names:
            imgs = [char_imgs[n][(f, fr)] for f in FACINGS for fr in FRAMES]
            rows.append((LABELS.get(n, n), imgs))
        sheet(f"Overworld art: {title}", rows, 4, 16, 24, label_w=330, cols_header=header) \
            .save(os.path.join(PREVIEW, f"{idx + 1}_characters_{title.split(' ')[0].lower()}.png"))

    tile_rows = [("Kingdom", [tiles[k].img for k in tiles if k.startswith("Kingdom")]),
                 ("Astral Plane", [tiles[k].img for k in tiles if k.startswith("Astral")])]
    sheet("Overworld art: tiles (16x16)", tile_rows, 5, 16, 16, label_w=200).save(os.path.join(PREVIEW, "5_tiles.png"))

    prop_rows = [("Props", [props[k].img for k in ("crate", "barricade_wood", "barricade_stone", "barricade_metal", "barricade_psycrystal", "lootbag", "chest", "chest_open", "anvil")]),
                 ("Big props", [props[k].img for k in ("cart", "rift", "checkpoint", "clocktower")])]
    sheet("Overworld art: props", prop_rows, 4, 32, 48, label_w=160).save(os.path.join(PREVIEW, "6_props.png"))

    names = list(icon_imgs)
    icon_rows = [("Items", [icon_imgs[k] for k in names[:16]]), ("Powers", [icon_imgs[k] for k in names[16:]])]
    sheet("Overworld art: icons (16x16)", icon_rows, 5, 16, 16, label_w=140).save(os.path.join(PREVIEW, "7_icons.png"))

    clock_rows = [("Inspect clock", [faces[k] for k in ("clock_stage1", "clock_stage2", "clock_stage3", "clock_stage4")])]
    s = sheet("Village clock: stages 1-4 (1:11 and 2:22 are drafts)", clock_rows, 4, 64, 64, label_w=200)
    s.save(os.path.join(PREVIEW, "8_clock.png"))

    mock_scene(char_imgs, tiles, props)


def mock_scene(char_imgs, tiles, props):
    """A 320x180 mock-up of the courtyard and the astral side, scaled 3x, to show the look in game."""
    def T(k):
        return tiles[k].img

    def scene(real):
        img = Image.new("RGBA", (320, 180), (0, 0, 0, 255))
        g1, g2 = ("Kingdom/grass", "Kingdom/grass2") if real else ("Astral/ground", "Astral/ground2")
        path = "Kingdom/path" if real else "Astral/path"
        wall = "Kingdom/wall" if real else "Astral/wall"
        for ty in range(12):
            for tx in range(20):
                img.alpha_composite(T(g2 if (tx * 7 + ty * 13) % 5 == 0 else g1), (tx * 16, ty * 16))
        for tx in range(20):
            img.alpha_composite(T(path), (tx * 16, 6 * 16)); img.alpha_composite(T(path), (tx * 16, 7 * 16))
        for ty in range(12):
            img.alpha_composite(T(path), (9 * 16, ty * 16)); img.alpha_composite(T(path), (10 * 16, ty * 16))
        for tx in range(20):
            img.alpha_composite(T(wall), (tx * 16, 0))
        if real:
            for (x, y) in ((40, 40), (200, 50), (90, 140), (260, 130)):
                img.alpha_composite(T("Kingdom/flowers"), (x, y))
        objs = []
        if real:
            for (tx, ty) in ((3, 3), (15, 3), (17, 9)):
                objs.append((ty * 16 + 16, T("Kingdom/trunk"), (tx * 16, ty * 16)))
                objs.append((999, T("Kingdom/canopy"), (tx * 16 - 16, ty * 16 - 16)))
                objs.append((999, T("Kingdom/canopy"), (tx * 16, ty * 16 - 16)))
                objs.append((999, T("Kingdom/canopy"), (tx * 16 + 16, ty * 16 - 16)))
                objs.append((999, T("Kingdom/canopy"), (tx * 16, ty * 16 - 30)))
            objs += [(120, props["crate"].img, (60, 104)), (120, props["crate"].img, (76, 104)),
                     (110, props["chest"].img, (250, 94)), (140, props["checkpoint"].img, (120, 116)),
                     (64, props["rift"].img, (290, 40))]
            people = [("Player", "Right", "walk0", (136, 92)), ("Maren", "Down", "walk0", (190, 76)),
                      ("BanditCutthroat", "Left", "attack", (230, 110)), ("Smith", "Down", "walk0", (40, 66)),
                      ("Niles", "Down", "walk0", (100, 60))]
            objs.append((96, props["anvil"].img, (58, 80)))
        else:
            objs += [(80, props["rift"].img, (290, 56)), (140, props["barricade_psycrystal"].img, (60, 124))]
            people = [("Player", "Left", "attack", (170, 92)), ("AstralWisp", "Right", "walk1", (120, 80)),
                      ("AstralStalker", "Right", "walk0", (90, 120)), ("AstralWisp", "Down", "walk0", (240, 120))]
        for n, f, fr, (x, y) in people:
            im = char_imgs[n][(f, fr)]
            objs.append((y + 24, im, (x, y)))
        for _, im, pos in sorted(objs, key=lambda o: o[0]):
            img.alpha_composite(im, pos)
        if not real:
            tint = Image.new("RGBA", img.size, (120, 90, 255, 40))
            img.alpha_composite(tint)
            mot = Image.new("RGBA", img.size, (0, 0, 0, 0))
            md = ImageDraw.Draw(mot)
            r = random.Random(4)
            for _ in range(30):
                x, y = r.randrange(320), r.randrange(180)
                md.rectangle([x, y, x + 1, y + 1], fill=(126, 249, 255, 180))
            img.alpha_composite(mot)
        return img

    a, b = scene(True), scene(False)
    out = Image.new("RGBA", (960, 540 * 2 + 70), BG)
    d = ImageDraw.Draw(out)
    d.text((12, 10), "Mock-ups at game resolution (320x180, shown 3x): kingdom, then Astral Plane", fill=FG, font=font(24))
    out.alpha_composite(a.resize((960, 540), Image.NEAREST), (0, 50))
    out.alpha_composite(b.resize((960, 540), Image.NEAREST), (0, 50 + 540 + 20))
    out.save(os.path.join(PREVIEW, "0_mockup_scenes.png"))


if __name__ == "__main__":
    main()
