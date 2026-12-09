"""Procedural UI sprite generator for Alien Last Stand. Re-runnable: python make_ui_sprites.py
Draws at 4x, downsamples LANCZOS. Writes PNGs + ui_sprites_manifest.json + preview sheets/mockup."""
import json, math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops

S = 4
ROOT = "D:/game/AlienLastStand/Assets/UI/Sprites"
TOOLS = "D:/game/tools/ui"
FONTS = "D:/game/AlienLastStand/Assets/UI/Fonts"
SHOT = "D:/game/AlienLastStand/Library/Shots/screenshot-20261203-171110.png"


def hx(s, a=255):
    s = s.lstrip("#")
    return (int(s[0:2], 16), int(s[2:4], 16), int(s[4:6], 16), a)


CYAN, ORANGE = hx("3FF6FF"), hx("FF7A1A")
PANEL, PLINE = hx("0E1418", 200), hx("1E2A30")
TXT, DIM = hx("E8F4F6"), hx("8FA6AD")
HP_G, HP_R = hx("36F28A"), hx("FF3B3B")
TOXIC, PURPLE = hx("7CFF3A"), hx("4B2A6B")
RARITY = {"Common": hx("9FB3B8"), "Rare": hx("3FA9FF"), "Epic": hx("C04BFF"), "Legendary": hx("FFB21A")}
WHITE, DK = (255, 255, 255, 255), hx("0A1014")


def A(c, a):
    return (c[0], c[1], c[2], a)


def cham(x0, y0, x1, y1, c):
    """chamfered rect points; c = number or (tl,tr,br,bl)"""
    if not isinstance(c, (tuple, list)):
        c = (c,) * 4
    tl, tr, br, bl = c
    pts = [(x0 + tl, y0), (x1 - tr, y0), (x1, y0 + tr), (x1, y1 - br), (x1 - br, y1), (x0 + bl, y1), (x0, y1 - bl), (x0, y0 + tl)]
    out = []
    for p in pts:  # drop duplicate points when a cut is 0
        if not out or out[-1] != p:
            out.append(p)
    if out[0] == out[-1]:
        out.pop()
    return out


def octo(cx, cy, r, rot=22.5):
    return [(cx + r * math.cos(math.radians(rot + 45 * k)), cy + r * math.sin(math.radians(rot + 45 * k))) for k in range(8)]


def rot(pts, ang, cx, cy):
    a = math.radians(ang)
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


def tr(pts, dx, dy):
    return [(x + dx, y + dy) for x, y in pts]


def rect(x0, y0, x1, y1):
    return [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]


class C:
    """canvas in final px; internally 4x. glow layer blurred under the main layer."""

    def __init__(s, w, h, glow_r=4, gain=1.7, shadow=0):
        s.w, s.h, s.gr, s.gain, s.shadow = w, h, glow_r, gain, shadow
        s.m = Image.new("RGBA", (w * S, h * S), (0, 0, 0, 0))
        s.g = Image.new("RGBA", (w * S, h * S), (0, 0, 0, 0))

    def _sc(s, pts):
        return [(x * S, y * S) for x, y in pts]

    def poly(s, pts, fill=None, line=None, lw=2, glow=False):
        p = s._sc(pts)
        for lay in ([s.m, s.g] if glow else [s.m]):
            d = ImageDraw.Draw(lay, "RGBA")
            if fill and lay is s.m:
                d.polygon(p, fill=fill)
            if line:
                d.line(p + [p[0], p[1]], fill=line, width=int(lw * S), joint="curve")
                for q in p:
                    d.ellipse([q[0] - lw * S / 2, q[1] - lw * S / 2, q[0] + lw * S / 2, q[1] + lw * S / 2], fill=line)
        if glow and fill:  # fills glow too (dim)
            ImageDraw.Draw(s.g, "RGBA").polygon(p, fill=A(fill, min(fill[3], 120)))

    def ln(s, pts, w, col, glow=False):
        p = s._sc(pts)
        for lay in ([s.m, s.g] if glow else [s.m]):
            d = ImageDraw.Draw(lay, "RGBA")
            d.line(p, fill=col, width=int(w * S), joint="curve")
            for q in (p[0], p[-1]):
                d.ellipse([q[0] - w * S / 2, q[1] - w * S / 2, q[0] + w * S / 2, q[1] + w * S / 2], fill=col)

    def circ(s, cx, cy, r, fill=None, line=None, lw=2, glow=False):
        for lay in ([s.m, s.g] if glow else [s.m]):
            d = ImageDraw.Draw(lay, "RGBA")
            bb = [(cx - r) * S, (cy - r) * S, (cx + r) * S, (cy + r) * S]
            if fill:
                d.ellipse(bb, fill=fill)
            if line:
                d.ellipse(bb, outline=line, width=int(lw * S))

    def blob(s, cx, cy, r, col, power=2.0, strength=1.0, layer=None):
        """radial soft disc"""
        R = int(r * S)
        y, x = np.mgrid[-R:R, -R:R]
        d = np.sqrt(x * x + y * y) / R
        a = np.clip(1 - d, 0, 1) ** power * strength
        arr = np.zeros((2 * R, 2 * R, 4), np.uint8)
        arr[..., 0], arr[..., 1], arr[..., 2] = col[0], col[1], col[2]
        arr[..., 3] = (a * 255).astype(np.uint8)
        im = Image.fromarray(arr, "RGBA")
        lay = layer or s.m
        tmp = Image.new("RGBA", lay.size, (0, 0, 0, 0))
        tmp.paste(im, (int(cx * S) - R, int(cy * S) - R))
        lay.alpha_composite(tmp)

    def finish(s):
        out = s.m
        if s.gr:
            g = np.asarray(s.g).astype(np.float32)
            a = g[..., 3:4] / 255
            pm = Image.fromarray(np.concatenate([g[..., :3] * a, g[..., 3:4]], -1).astype(np.uint8), "RGBA")
            pm = pm.filter(ImageFilter.GaussianBlur(s.gr * S))
            b = np.asarray(pm).astype(np.float32)
            al = np.clip(b[..., 3:4] * s.gain, 0, 255)
            rgb = b[..., :3] / np.maximum(b[..., 3:4], 1) * 255
            gl = Image.fromarray(np.concatenate([np.clip(rgb, 0, 255), al], -1).astype(np.uint8), "RGBA")
            out = Image.alpha_composite(gl, out)
        if s.shadow:
            al = s.m.getchannel("A").filter(ImageFilter.GaussianBlur(s.shadow * S))
            al = al.point(lambda v: min(255, int(v * 0.85)))
            sh = Image.new("RGBA", s.m.size, (4, 8, 12, 0))
            sh.putalpha(al)
            out = Image.alpha_composite(sh, out)
        return out.resize((s.w, s.h), Image.LANCZOS)


# ---------------------------------------------------------------- HUD
def joystick_base(move=False):
    K = ORANGE if move else CYAN
    c = C(256, 256, glow_r=5)
    c.poly(octo(128, 128, 118), fill=hx("0E1418", 70))
    c.poly(octo(128, 128, 116), line=K, lw=5, glow=True)
    c.poly(octo(128, 128, 98), line=A(K, 110), lw=2)
    for k in range(8):  # outer notches + inner ticks
        a = math.radians(45 * k)
        for r0, r1, w, col in ((84, 94, 3, A(K, 200)), (108, 116, 7, K)):
            c.ln([(128 + r0 * math.cos(a), 128 + r0 * math.sin(a)), (128 + r1 * math.cos(a), 128 + r1 * math.sin(a))], w, col)
    for k in range(32):
        a = math.radians(11.25 * k + 5.6)
        if k % 4:
            c.ln([(128 + 76 * math.cos(a), 128 + 76 * math.sin(a)), (128 + 82 * math.cos(a), 128 + 82 * math.sin(a))], 2, A(K, 120))
    if move:  # four direction chevrons = move stick
        for ang in (0, 90, 180, 270):
            c.poly(rot([(128, 40), (142, 58), (128, 52), (114, 58)], ang, 128, 128), fill=A(ORANGE, 230), glow=True)
        c.poly(octo(128, 128, 30), line=A(K, 90), lw=2)
    else:  # crosshair ring = aim stick
        c.circ(128, 128, 30, line=A(K, 90), lw=2)
        for ang in (0, 90, 180, 270):
            c.ln([(128, 92), (128, 104)], 3, A(K, 150)) if ang == 0 else None
        for dx, dy in ((0, -1), (1, 0), (0, 1), (-1, 0)):
            c.ln([(128 + dx * 24, 128 + dy * 24), (128 + dx * 40, 128 + dy * 40)], 3, A(K, 140))
    return c.finish(), None


def joystick_knob(move=False):
    K = ORANGE if move else CYAN
    c = C(128, 128, glow_r=7, gain=1.4)
    c.blob(64, 64, 62, K, 1.6, 0.55, layer=c.g)
    c.circ(64, 64, 42, fill=hx("2A1608" if move else "0A2A30", 230), line=K, lw=4, glow=True)
    c.circ(64, 64, 30, line=A(K, 140), lw=2)
    c.blob(64, 64, 28, hx("FFD9B0" if move else "BFFDFF"), 1.2, 1.0)
    if move:
        c.poly(octo(64, 64, 12, 0), fill=WHITE)
    else:
        c.circ(64, 64, 11, fill=WHITE)
    return c.finish(), None


def joystick_arrow():
    c = C(64, 64, glow_r=3)  # points UP; rotate in Unity
    for dy, a in ((0, 255), (16, 120)):
        c.poly([(32, 8 + dy), (54, 32 + dy), (45, 38 + dy), (32, 24 + dy), (19, 38 + dy), (10, 32 + dy)], fill=A(CYAN, a), glow=(dy == 0))
    return c.finish(), None


def bar_frame():
    c = C(512, 48, glow_r=3, gain=1.4)
    c.poly(cham(4, 4, 508, 44, 14), fill=hx("0E1418", 215), line=CYAN, lw=2.5, glow=True)
    c.poly(cham(9, 9, 503, 39, 10), line=PLINE, lw=2)
    for x in (4, 508):  # end brackets
        s_ = 1 if x < 100 else -1
        c.poly([(x + s_ * 22, 4), (x + s_ * 36, 4), (x + s_ * 30, 10), (x + s_ * 18, 10)], fill=ORANGE)
    return c.finish(), (24, 20, 24, 20)


def bar_fill():
    c = C(128, 32, glow_r=0)
    c.poly(cham(0, 0, 128, 32, 10), fill=WHITE)
    c.poly(rect(10, 4, 118, 10), fill=(255, 255, 255, 255))
    c.poly(rect(10, 22, 118, 28), fill=(200, 200, 200, 255))  # slightly darker lower band, keeps tint readable
    img = c.finish()
    return img, (12, 12, 12, 12)


def bar_fill_flash():
    c = C(128, 48, glow_r=6, gain=1.5)
    c.poly(cham(22, 14, 106, 34, 6), fill=WHITE, glow=True)
    return c.finish(), (20, 20, 20, 20)


def bar_segment():
    c = C(6, 32, glow_r=0)
    c.poly(rect(1.5, 2, 4.5, 30), fill=(255, 255, 255, 230))
    return c.finish(), None


def boss_frame():
    c = C(1024, 56, glow_r=4, gain=1.5)
    L, R = 8, 1016
    body = cham(L + 14, 14, R - 14, 44, 10)
    c.poly(body, fill=hx("1A0E28", 225), line=TOXIC, lw=2.5, glow=True)
    c.poly(cham(L + 22, 20, R - 22, 38, 6), line=PURPLE, lw=3)
    # purple accent plates at the ends
    for s_, x in ((1, L), (-1, R)):
        c.poly([(x + s_ * 10, 28), (x + s_ * 44, 12), (x + s_ * 46, 44)], fill=PURPLE, line=TOXIC, lw=2.5, glow=True)
        # spikes top and bottom
        c.poly([(x + s_ * 20, 14), (x + s_ * 30, 6), (x + s_ * 40, 14)], fill=TOXIC, glow=True)
        c.poly([(x + s_ * 20, 42), (x + s_ * 30, 50), (x + s_ * 40, 42)], fill=TOXIC, glow=True)
    return c.finish(), (48, 20, 48, 20)


def heart_pts(sx=1.0):
    return [(32, 59), (5, 31), (5, 18), (14, 7), (26, 7), (32, 14), (38, 7), (50, 7), (59, 18), (59, 31)]


def icon_heart():
    c = C(64, 64, glow_r=2, gain=1.3, shadow=1.5)
    c.poly(heart_pts(), fill=hx("5A0F18"), line=HP_R, lw=3.5, glow=True)
    c.poly([(32, 50), (13, 30), (13, 22), (18, 15), (25, 15), (32, 22)], fill=HP_R)
    c.poly([(32, 22), (39, 15), (46, 15), (51, 22), (51, 30), (32, 50)], fill=hx("C42434"))
    c.poly([(17, 20), (24, 18), (20, 26)], fill=(255, 255, 255, 230))
    return c.finish(), None


def icon_skull():
    c = C(64, 64, glow_r=2, gain=1.3, shadow=1.5)
    sk = [(32, 5), (46, 9), (55, 21), (53, 36), (44, 44), (42, 58), (22, 58), (20, 44), (11, 36), (9, 21), (18, 9)]
    c.poly(sk, fill=PURPLE, line=TOXIC, lw=3.5, glow=True)
    c.poly([(12, 22), (28, 28), (25, 38), (14, 33)], fill=TOXIC)  # slanted alien eyes
    c.poly([(52, 22), (36, 28), (39, 38), (50, 33)], fill=TOXIC)
    c.poly([(30, 44), (34, 44), (32, 48)], fill=TOXIC)
    for x in (26, 32, 38):
        c.ln([(x, 51), (x, 58)], 2, TOXIC)
    c.poly([(32, 8), (36, 18), (28, 18)], fill=A(TOXIC, 190))
    return c.finish(), None


def pause():
    c = C(96, 96, glow_r=4)
    c.poly(cham(8, 8, 88, 88, 20), fill=hx("0E1418", 215), line=CYAN, lw=3.5, glow=True)
    c.poly(cham(15, 15, 81, 81, 14), line=PLINE, lw=2)
    for x in (31, 53):
        c.poly(rect(x, 29, x + 12, 67), fill=TXT)
    return c.finish(), None


# ---------------------------------------------------------------- Frames
def panel():
    c = C(256, 256, glow_r=3, gain=1.3)
    c.poly(cham(6, 6, 250, 250, 20), fill=PANEL, line=CYAN, lw=3, glow=True)
    c.poly(cham(13, 13, 243, 243, 15), line=PLINE, lw=2)
    for sx in (0, 1):
        for sy in (0, 1):
            x, y = (6, 6) if not sx else (250, 6)
            if sy:
                y = 250
            if sx:
                xs = -1
            else:
                xs = 1
            ys = -1 if sy else 1
            c.poly([(x + xs * 32, y), (x + xs * 24, y + ys * 8), (x + xs * 10, y + ys * 8)], fill=ORANGE)  # notch tab
            c.ln([(x + xs * 8, y + ys * 30), (x + xs * 8, y + ys * 24)], 3, CYAN)
    return c.finish(), (32, 32, 32, 32)


def button(state):
    c = C(256, 96, glow_r=3 if state != "Disabled" else 0, gain=1.3)
    if state == "Normal":
        c.poly(cham(6, 6, 250, 90, 18), fill=hx("10202A", 235), line=CYAN, lw=3, glow=True)
        c.poly(rect(24, 80, 232, 84), fill=A(CYAN, 150))
        c.poly([(6 + 18, 6), (6 + 46, 6), (6 + 38, 12), (6 + 18, 12)], fill=ORANGE)
    elif state == "Pressed":
        c.poly(cham(8, 10, 248, 90, 18), fill=hx("1D5560", 245), line=hx("BFFDFF"), lw=3, glow=True)
        c.poly(rect(24, 14, 232, 18), fill=A(hx("BFFDFF"), 130))
        c.poly([(8 + 18, 10), (8 + 46, 10), (8 + 38, 16), (8 + 18, 16)], fill=ORANGE)
    else:
        c.poly(cham(6, 6, 250, 90, 18), fill=hx("12181B", 220), line=hx("4A5A60"), lw=3)
        c.poly(rect(24, 80, 232, 84), fill=A(hx("4A5A60"), 120))
    return c.finish(), (36, 36, 36, 36)


def slot_base(c, line, fill, lw=3.5, glow=True):
    c.poly(cham(8, 8, 152, 152, 22), fill=fill, line=line, lw=lw, glow=glow)


def lock_glyph(c, cx, cy, sc, col, hole):
    """shared lock drawing, coordinates relative to a 128 box scaled by sc"""
    f = lambda x, y: (cx + (x - 64) * sc, cy + (y - 64) * sc)
    arc = [f(64 + 24 * math.cos(math.radians(a)), 46 + 24 * math.sin(math.radians(a))) for a in range(180, 361, 15)]
    c.ln([f(40, 64)] + arc + [f(88, 64)], 12 * sc, col)
    c.poly([f(*p) for p in cham(26, 56, 102, 114, 8)], fill=col, line=DK, lw=2 * sc)
    c.circ(*f(64, 80), 8 * sc, fill=hole)
    c.poly([f(60, 82), f(68, 82), f(70, 98), f(58, 98)], fill=hole)


def weapon_slot(state):
    c = C(160, 160, glow_r=6, gain=1.6)
    if state == "Normal":
        slot_base(c, CYAN, hx("0E1418", 205), glow=False)
        c.poly(cham(15, 15, 145, 145, 17), line=PLINE, lw=2)
        for x, y, sx, sy in ((8, 8, 1, 1), (152, 8, -1, 1), (8, 152, 1, -1), (152, 152, -1, -1)):
            c.ln([(x + sx * 4, y + sy * 34), (x + sx * 4, y + sy * 26)], 3, CYAN)
    elif state == "Selected":
        c.poly(cham(8, 8, 152, 152, 22), fill=hx("2A1608", 225), line=ORANGE, lw=5, glow=True)
        c.poly(cham(16, 16, 144, 144, 17), line=A(ORANGE, 150), lw=2)
        for x, y, sx, sy in ((8, 8, 1, 1), (152, 8, -1, 1), (8, 152, 1, -1), (152, 152, -1, -1)):
            c.poly([(x + sx * 40, y), (x + sx * 24, y + sy * 14), (x + sx * 14, y + sy * 14)], fill=hx("FFC27A"), glow=True)
    else:
        slot_base(c, hx("4A5A60"), hx("0A0F12", 200), glow=False)
        lock_glyph(c, 80, 80, 0.62, hx("6C7E85"), hx("12181B"))
    return c.finish(), (28, 28, 28, 28)


def cooldown_ring():
    c = C(160, 160, glow_r=0)
    c.poly(cham(8, 8, 152, 152, 22), line=WHITE, lw=10)
    # fully opaque ring so radial fill shows crisp edges
    return c.finish(), None


def card_frame(name):
    col = RARITY[name]
    c = C(360, 520, glow_r=6, gain=1.7)
    c.poly(cham(10, 10, 350, 510, 26), fill=hx("0E1418", 238), line=col, lw=4, glow=True)
    c.poly(cham(17, 17, 343, 503, 20), line=A(col, 90), lw=2)
    # icon well
    c.poly(cham(80, 38, 280, 198, 18), fill=hx("070B0E", 245), line=col, lw=3)
    c.poly(cham(80, 38, 280, 198, 18), fill=A(col, 38))
    for x, y, sx, sy in ((80, 38, 1, 1), (280, 38, -1, 1), (80, 198, 1, -1), (280, 198, -1, -1)):
        c.ln([(x + sx * 4, y + sy * 26), (x + sx * 4, y + sy * 4), (x + sx * 26, y + sy * 4)], 3, col, glow=True)
    # title strip
    c.poly(cham(28, 214, 332, 260, 12), fill=A(col, 70), line=col, lw=2.5)
    # description area
    c.poly(cham(28, 276, 332, 468, 12), fill=(0, 0, 0, 95), line=A(col, 110), lw=2)
    for y in (300, 322, 344):  # faint text-line hints removed at runtime by text; keep very subtle
        pass
    n = {"Common": 1, "Rare": 2, "Epic": 3, "Legendary": 4}[name]
    for i in range(4):
        cx = 180 + (i - 1.5) * 26
        d = [(cx, 480), (cx + 8, 488), (cx, 496), (cx - 8, 488)]
        c.poly(d, fill=col if i < n else None, line=col if i >= n else None, lw=2, glow=i < n)
    return c.finish(), (40, 40, 40, 40)


def card_glow():
    c = C(440, 600, glow_r=16, gain=1.5)
    c.poly(cham(50, 50, 390, 550, 26), fill=WHITE, line=WHITE, lw=10, glow=True)
    img = c.finish()
    # cut the middle slightly so only halo + faint interior remains
    hole = Image.new("L", img.size, 0)
    ImageDraw.Draw(hole).polygon(cham(54, 54, 386, 546, 24), fill=255)
    a = ImageChops.multiply(img.getchannel("A"), ImageChops.invert(hole))
    img.putalpha(a)
    return img, (120, 120, 120, 120)


def banner():
    c = C(768, 128, glow_r=4, gain=1.5)
    pts = [(46, 26), (722, 26), (762, 64), (722, 102), (46, 102), (6, 64)]
    c.poly(pts, fill=hx("0E1418", 225))
    c.ln([(46, 26), (722, 26)], 3, CYAN, glow=True)
    c.ln([(46, 102), (722, 102)], 3, CYAN, glow=True)
    c.ln([(46, 26), (6, 64), (46, 102)], 3, CYAN, glow=True)
    c.ln([(722, 26), (762, 64), (722, 102)], 3, CYAN, glow=True)
    c.ln([(60, 34), (708, 34)], 1.5, A(CYAN, 90))
    c.ln([(60, 94), (708, 94)], 1.5, A(CYAN, 90))
    c.poly([(28, 64), (44, 52), (44, 76)], fill=ORANGE, glow=True)
    c.poly([(740, 64), (724, 52), (724, 76)], fill=ORANGE, glow=True)
    for i, (y, l) in enumerate(((46, 70), (64, 100), (82, 70))):  # speed lines (stay within 110px borders)
        c.ln([(60 + 14, y), (60 + 14 + l * 0.6, y)], 2.5, A(CYAN, 200 - i * 20))
        c.ln([(708 - 14, y), (708 - 14 - l * 0.6, y)], 2.5, A(CYAN, 200 - i * 20))
    return c.finish(), (110, 40, 110, 40)


# ---------------------------------------------------------------- Icons
def ic(shadow=2.5):
    return C(128, 128, glow_r=3, gain=1.2, shadow=shadow)


def bullet_pts(tipc=False):
    return [(0, -26), (9, -14), (9, 22), (-9, 22), (-9, -14)]


def draw_bullet(c, ang, cx, cy, ox=0, oy=0, scale=1.0):
    pts = [(x * scale + ox, y * scale + oy) for x, y in bullet_pts()]
    body = rot(tr(pts, cx, cy), ang, cx, cy)
    c.poly(body, fill=WHITE, line=DK, lw=2.5)
    tip = [(0, -26), (9, -14), (-9, -14)]
    tip = rot(tr([(x * scale + ox, y * scale + oy) for x, y in tip], cx, cy), ang, cx, cy)
    c.poly(tip, fill=ORANGE, line=DK, lw=2.5)
    band = rot(tr([(x * scale + ox, y * scale + oy) for x, y in rect(-9, 10, 9, 15)], cx, cy), ang, cx, cy)
    c.poly(band, fill=CYAN)


def up_damage():
    c = ic()
    ix, iy = 100, 28  # impact point
    c.poly(star(ix, iy, 26, 9, 0, 8), fill=ORANGE, line=DK, lw=2.5)
    for dx, dy in ((-1, 0.2), (0.2, 1)):  # impact lines
        pass
    for a in (-20, 20, 0):
        pass
    # big plasma round, pointing up-right
    cx, cy = 56, 72
    body = [(0, -36), (17, -18), (17, 38), (-17, 38), (-17, -18)]
    c.poly(rot(tr(body, cx, cy), 45, cx, cy), fill=WHITE, line=DK, lw=3)
    c.poly(rot(tr([(0, -36), (17, -18), (-17, -18)], cx, cy), 45, cx, cy), fill=ORANGE, line=DK, lw=3)
    c.poly(rot(tr(rect(-17, 14, 17, 22), cx, cy), 45, cx, cy), fill=CYAN)
    c.poly(rot(tr(rect(-17, 28, 17, 33), cx, cy), 45, cx, cy), fill=CYAN)
    for off in (-10, 0, 10):  # trailing streaks
        c.ln(rot([(off, 46), (off, 62)], 45, 0, 0) and [(cx + p[0], cy + p[1]) for p in rot([(off, 46), (off, 62 + abs(off))], 45, 0, 0)], 4, A(CYAN, 220))
    return c.finish(), None


def up_firerate():
    c = ic()
    c.circ(64, 72, 42, fill=hx("0E1418", 255), line=WHITE, lw=10)
    c.poly(cham(52, 8, 76, 22, 3), fill=WHITE, line=DK, lw=2)
    c.poly(rot(rect(94, 16, 108, 28), 45, 101, 22), fill=CYAN, line=DK, lw=2)
    c.poly([(72, 44), (50, 76), (63, 76), (56, 100), (82, 66), (68, 66), (76, 44)], fill=ORANGE, line=DK, lw=2.5)
    return c.finish(), None


def up_multishot():
    c = ic()
    for ang in (-32, 32, 0):
        draw_bullet(c, ang, 64, 114, 0, -54, 1.2)
    return c.finish(), None


def up_pierce():
    c = ic()
    c.poly(cham(48, 12, 80, 116, 8), fill=CYAN, line=DK, lw=2.5)
    c.poly(rect(58, 22, 70, 106), fill=hx("1A7A82"))
    c.poly(rect(8, 58, 100, 70), fill=WHITE, line=DK, lw=2.5)
    c.poly([(98, 42), (124, 64), (98, 86)], fill=ORANGE, line=DK, lw=2.5)
    c.poly([(8, 48), (24, 58), (24, 70), (8, 80)], fill=CYAN, line=DK, lw=2)
    return c.finish(), None


def up_bulletspeed():
    c = ic()
    draw_bullet(c, 90, 82, 64)
    for y, x0, x1 in ((40, 12, 46), (64, 4, 40), (88, 16, 46)):
        c.ln([(x0, y), (x1, y)], 8, CYAN)
    return c.finish(), None


def star(cx, cy, ro, ri, ang=0, n=4):
    pts = []
    for k in range(2 * n):
        r = ro if k % 2 == 0 else ri
        a = math.radians(ang + 180 / n * k - 90)
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    return pts


def up_crit():
    c = ic()
    c.poly(star(64, 64, 58, 16, 45), fill=ORANGE, line=DK, lw=2.5)
    c.poly(star(64, 64, 56, 12, 0), fill=WHITE, line=DK, lw=2.5)
    c.circ(64, 64, 15, fill=hx("0E1418"), line=CYAN, lw=5)
    return c.finish(), None


def up_maxhp():
    c = ic()
    hp = [(64, 118), (10, 62), (10, 36), (28, 14), (52, 14), (64, 28), (76, 14), (100, 14), (118, 36), (118, 62)]
    c.poly(hp, fill=WHITE, line=DK, lw=2.5)
    c.poly([(64, 104), (22, 60), (22, 40), (34, 26), (50, 26), (64, 40)], fill=hx("D8E8EA"))
    c.poly([(64, 40), (78, 26), (94, 26), (106, 40), (106, 60), (64, 104)], fill=hx("B7CCD0"))
    c.poly([(54, 52), (74, 52), (74, 62), (84, 62), (84, 72), (74, 72), (74, 82), (54, 82), (54, 72), (44, 72), (44, 62), (54, 62)], fill=CYAN, line=DK, lw=2)
    return c.finish(), None


def up_heal():
    c = ic()
    c.poly(cham(26, 14, 102, 34, 6), line=WHITE, lw=9)  # handle
    c.poly(cham(8, 34, 120, 112, 12), fill=WHITE, line=DK, lw=2.5)
    c.poly([(52, 50), (76, 50), (76, 62), (88, 62), (88, 84), (76, 84), (76, 96), (52, 96), (52, 84), (40, 84), (40, 62), (52, 62)], fill=ORANGE, line=DK, lw=2.5)
    c.poly(rect(14, 40, 20, 106), fill=hx("B7CCD0"))
    return c.finish(), None


def up_magnet():
    c = ic()
    cx, cy, R, r = 64, 62, 48, 22
    outer = [(cx + R * math.cos(math.radians(a)), cy + R * math.sin(math.radians(a))) for a in range(180, -1, -10)]
    inner = [(cx + r * math.cos(math.radians(a)), cy + r * math.sin(math.radians(a))) for a in range(0, 181, 10)]
    body = [(16, 14), (16, cy)] + outer[1:-1] + [(112, cy), (112, 14), (88, 14), (88, cy)] + inner[1:-1] + [(40, cy), (40, 14)]
    c.poly(body, fill=WHITE, line=DK, lw=2.5)
    c.poly(rect(16, 14, 40, 38), fill=ORANGE, line=DK, lw=2.5)
    c.poly(rect(88, 14, 112, 38), fill=CYAN, line=DK, lw=2.5)
    for a in (35, 60, 90, 120, 145):  # field marks
        pass
    return c.finish(), None


def up_explosive():
    c = ic()
    c.circ(56, 78, 40, fill=hx("2A3A42"), line=WHITE, lw=7)
    c.poly(rot(cham(44, 24, 68, 42, 3), 35, 56, 78), fill=WHITE, line=DK, lw=2.5)
    c.ln([(70, 30), (84, 22), (92, 28)], 6, ORANGE)
    c.poly(star(100, 24, 22, 8, 0, 4), fill=hx("FFE27A"), line=DK, lw=2)
    c.poly(star(100, 24, 14, 6, 45, 4), fill=ORANGE)
    c.poly([(36, 66), (44, 56), (52, 62), (44, 70)], fill=A(CYAN, 255))
    return c.finish(), None


def w_blaster():
    c = ic()
    c.poly(cham(86, 46, 122, 60, 3), fill=hx("C9D8DB"), line=DK, lw=2.5)  # barrel
    c.poly(rect(112, 44, 122, 62), fill=ORANGE, line=DK, lw=2)
    c.poly([(8, 48), (22, 40), (90, 40), (96, 48), (96, 72), (44, 72), (40, 76), (8, 76)], fill=WHITE, line=DK, lw=2.5)  # body + stock
    c.poly([(40, 72), (60, 72), (52, 108), (32, 108)], fill=hx("C9D8DB"), line=DK, lw=2.5)  # grip
    c.poly(cham(48, 48, 80, 62, 3), fill=CYAN, line=DK, lw=2)  # cell
    c.poly(cham(56, 28, 84, 40, 3), fill=WHITE, line=DK, lw=2.5)  # sight
    return c.finish(), None


def w_shotgun():
    c = ic()
    c.poly(rect(40, 46, 122, 58), fill=WHITE, line=DK, lw=2.5)  # barrel
    c.poly(rect(40, 58, 118, 68), fill=hx("C9D8DB"), line=DK, lw=2.5)  # mag tube
    c.poly(rect(118, 44, 124, 60), fill=ORANGE, line=DK, lw=2)
    c.poly(cham(60, 62, 96, 80, 4), fill=CYAN, line=DK, lw=2.5)  # pump
    c.poly([(26, 42), (50, 42), (50, 74), (34, 74)], fill=WHITE, line=DK, lw=2.5)  # receiver
    c.poly([(4, 54), (28, 46), (34, 74), (22, 94), (4, 94)], fill=hx("C9D8DB"), line=DK, lw=2.5)  # stock
    c.poly([(38, 74), (52, 74), (48, 94), (36, 94)], fill=WHITE, line=DK, lw=2.5)
    return c.finish(), None


def w_laser():
    c = ic()
    body = [(10, 64), (28, 46), (82, 46), (96, 54), (118, 54), (118, 70), (96, 70), (82, 78), (28, 78)]
    c.poly(body, fill=WHITE, line=DK, lw=2.5)
    for x in (40, 54, 68):
        c.poly(rect(x, 50, x + 7, 74), fill=CYAN, line=DK, lw=1.5)
    c.circ(106, 62, 6, fill=hx("BFFDFF"), line=DK, lw=2)
    c.poly([(26, 78), (46, 78), (38, 106), (22, 106)], fill=hx("C9D8DB"), line=DK, lw=2.5)
    c.poly([(70, 30), (86, 46), (62, 46)], fill=ORANGE, line=DK, lw=2.5)
    c.ln([(118, 62), (126, 62)], 5, CYAN)
    return c.finish(), None


def w_rocket():
    c = ic()
    c.poly([(98, 42), (126, 60), (98, 78)], fill=ORANGE, line=DK, lw=2.5)  # warhead
    c.poly(cham(14, 38, 100, 82, 8), fill=WHITE, line=DK, lw=2.5)  # tube
    c.poly(rect(34, 38, 44, 82), fill=CYAN)
    c.poly(rect(78, 38, 88, 82), fill=CYAN)
    c.poly(cham(2, 32, 20, 88, 4), fill=hx("C9D8DB"), line=DK, lw=2.5)  # rear
    c.poly([(50, 82), (70, 82), (64, 110), (46, 110)], fill=hx("C9D8DB"), line=DK, lw=2.5)
    c.poly(cham(46, 24, 76, 38, 3), fill=WHITE, line=DK, lw=2.5)
    return c.finish(), None


def icon_xp():
    c = C(128, 128, glow_r=9, gain=1.5, shadow=0)
    c.blob(64, 64, 62, CYAN, 1.8, 0.6, layer=c.g)
    top, left, right, bot = (64, 8), (24, 48), (104, 48), (64, 120)
    c.poly([top, right, bot, left], fill=hx("19B9C8"), line=DK, lw=3, glow=True)
    c.poly([top, (64, 48), left], fill=hx("BFFDFF"))
    c.poly([top, right, (64, 48)], fill=hx("5CEBF5"))
    c.poly([left, (64, 48), bot], fill=hx("19A9B8"))
    c.poly([right, (64, 48), bot], fill=hx("0E7F8E"))
    c.poly([(64, 8), (104, 48), (64, 120), (24, 48)], line=hx("0A1014"), lw=3)
    c.poly([(36, 46), (48, 46), (44, 58)], fill=WHITE)
    return c.finish(), None


def slash(p0, p1, ctrl, w, n=24):
    pts_a, pts_b = [], []
    for i in range(n + 1):
        t = i / n
        x = (1 - t) ** 2 * p0[0] + 2 * t * (1 - t) * ctrl[0] + t * t * p1[0]
        y = (1 - t) ** 2 * p0[1] + 2 * t * (1 - t) * ctrl[1] + t * t * p1[1]
        dx = 2 * (1 - t) * (ctrl[0] - p0[0]) + 2 * t * (p1[0] - ctrl[0])
        dy = 2 * (1 - t) * (ctrl[1] - p0[1]) + 2 * t * (p1[1] - ctrl[1])
        L = math.hypot(dx, dy)
        nx, ny = -dy / L, dx / L
        ww = w * math.sin(math.pi * min(0.97, max(0.03, t))) ** 0.8 / 2
        pts_a.append((x + nx * ww, y + ny * ww))
        pts_b.append((x - nx * ww, y - ny * ww))
    return pts_a + pts_b[::-1]


def icon_wave():
    c = ic()
    for dx in (-34, 0, 34):
        p0, p1, ct = (46 + dx, 10), (30 + dx, 118), (66 + dx, 62)
        c.poly(slash(p0, p1, ct, 24), fill=ORANGE, line=DK, lw=2.5)
        c.poly(slash((p0[0] + 1, p0[1] + 18), (p1[0] + 1, p1[1] - 20), (ct[0] + 1, ct[1]), 10), fill=WHITE)
    return c.finish(), None


def icon_lock():
    c = ic()
    lock_glyph(c, 64, 64, 1.0, WHITE, CYAN)
    return c.finish(), None


# ---------------------------------------------------------------- FX
def vignette(damage=True):
    W, H = 1024, 576
    y, x = np.mgrid[0:H, 0:W].astype(np.float32)
    nx, ny = (x + .5) / W * 2 - 1, (y + .5) / H * 2 - 1
    if damage:
        d = (np.abs(nx) ** 3 + np.abs(ny * 1.35) ** 3) ** (1 / 3)  # rounded-rect distance
        a = np.clip((d - 0.62) / 0.55, 0, 1) ** 1.6
        a = np.clip(a * 0.95, 0, 0.85)
        col = (255, 28, 28)
    else:
        d = (np.abs(nx) ** 4 + np.abs(ny * 1.3) ** 4) ** (1 / 4)
        a = np.clip((d - 0.78) / 0.45, 0, 1) ** 2.0 * 0.7
        col = (230, 20, 30)
    arr = np.zeros((H, W, 4), np.uint8)
    arr[..., 0], arr[..., 1], arr[..., 2] = col
    arr[..., 3] = (a * 255).astype(np.uint8)
    return Image.fromarray(arr, "RGBA"), None


def hitmarker():
    c = C(64, 64, glow_r=0, shadow=1.5)
    for sx in (-1, 1):
        for sy in (-1, 1):
            c.ln([(32 + sx * 9, 32 + sy * 9), (32 + sx * 24, 32 + sy * 24)], 6, DK)
            c.ln([(32 + sx * 9, 32 + sy * 9), (32 + sx * 24, 32 + sy * 24)], 3.5, WHITE)
    return c.finish(), None


def spark():
    c = C(32, 32, glow_r=0)
    c.blob(16, 16, 15, WHITE, 2.2, 0.9)
    c.blob(16, 16, 6, WHITE, 1.0, 1.0)
    return c.finish(), None


def shine():
    W, H = 256, 64
    y, x = np.mgrid[0:H, 0:W].astype(np.float32)
    u = x - (H - y) * 0.9  # diagonal lean
    a = np.exp(-((u - 128 + 20) / 22) ** 2) * 0.85 + np.exp(-((u - 128 - 40) / 6) ** 2) * 0.5
    a *= np.clip(x / 30, 0, 1) * np.clip((W - x) / 30, 0, 1)
    arr = np.full((H, W, 4), 255, np.uint8)
    arr[..., 3] = (np.clip(a, 0, 1) * 255).astype(np.uint8)
    return Image.fromarray(arr, "RGBA"), None


# ---------------------------------------------------------------- registry
REG = [
    ("HUD", "UI_Joystick_Base", joystick_base), ("HUD", "UI_Joystick_Knob", joystick_knob), ("HUD", "UI_Joystick_Base_Move", lambda: joystick_base(True)), ("HUD", "UI_Joystick_Knob_Move", lambda: joystick_knob(True)), ("HUD", "UI_Joystick_Arrow", joystick_arrow),
    ("HUD", "UI_Bar_Frame", bar_frame), ("HUD", "UI_Bar_Fill", bar_fill), ("HUD", "UI_Bar_FillFlash", bar_fill_flash),
    ("HUD", "UI_Bar_Segment", bar_segment), ("HUD", "UI_Boss_BarFrame", boss_frame), ("HUD", "UI_Icon_Heart", icon_heart),
    ("HUD", "UI_Icon_Skull", icon_skull), ("HUD", "UI_Pause", pause),
    ("Frames", "UI_Panel", panel),
    ("Frames", "UI_Button_Normal", lambda: button("Normal")), ("Frames", "UI_Button_Pressed", lambda: button("Pressed")),
    ("Frames", "UI_Button_Disabled", lambda: button("Disabled")),
    ("Frames", "UI_WeaponSlot_Normal", lambda: weapon_slot("Normal")), ("Frames", "UI_WeaponSlot_Selected", lambda: weapon_slot("Selected")),
    ("Frames", "UI_WeaponSlot_Locked", lambda: weapon_slot("Locked")), ("Frames", "UI_WeaponSlot_CooldownRing", cooldown_ring),
    *[("Frames", f"UI_Card_Frame_{n}", (lambda n=n: card_frame(n))) for n in RARITY],
    ("Frames", "UI_Card_Glow", card_glow), ("Frames", "UI_Banner", banner),
    ("Icons", "UI_Up_Damage", up_damage), ("Icons", "UI_Up_FireRate", up_firerate), ("Icons", "UI_Up_Multishot", up_multishot),
    ("Icons", "UI_Up_Pierce", up_pierce), ("Icons", "UI_Up_BulletSpeed", up_bulletspeed), ("Icons", "UI_Up_Crit", up_crit),
    ("Icons", "UI_Up_MaxHP", up_maxhp), ("Icons", "UI_Up_Heal", up_heal), ("Icons", "UI_Up_Magnet", up_magnet),
    ("Icons", "UI_Up_Explosive", up_explosive),
    ("Icons", "UI_Weapon_Blaster", w_blaster), ("Icons", "UI_Weapon_Shotgun", w_shotgun), ("Icons", "UI_Weapon_Laser", w_laser),
    ("Icons", "UI_Weapon_Rocket", w_rocket),
    ("Icons", "UI_Icon_XP", icon_xp), ("Icons", "UI_Icon_Wave", icon_wave), ("Icons", "UI_Icon_Lock", icon_lock),
    ("FX", "UI_Vignette_Damage", lambda: vignette(True)), ("FX", "UI_Vignette_LowHP", lambda: vignette(False)),
    ("FX", "UI_Hitmarker", hitmarker), ("FX", "UI_Spark", spark), ("FX", "UI_Shine", shine),
]


def font(name, size):
    return ImageFont.truetype(f"{FONTS}/{name}.ttf", size)


def nine(img, b, size):
    L, T, R, B = b
    sw, sh = img.size
    w, h = size
    out = Image.new("RGBA", size, (0, 0, 0, 0))
    xs_src = [0, L, sw - R, sw]
    ys_src = [0, T, sh - B, sh]
    xs_dst = [0, L, w - R, w]
    ys_dst = [0, T, h - B, h]
    for i in range(3):
        for j in range(3):
            sb = (xs_src[i], ys_src[j], xs_src[i + 1], ys_src[j + 1])
            db = (xs_dst[i], ys_dst[j], xs_dst[i + 1], ys_dst[j + 1])
            dw, dh = db[2] - db[0], db[3] - db[1]
            if dw <= 0 or dh <= 0 or sb[2] <= sb[0] or sb[3] <= sb[1]:
                continue
            out.alpha_composite(img.crop(sb).resize((dw, dh), Image.LANCZOS), (db[0], db[1]))
    return out


def tint(img, col):
    r, g, b, a = img.split()
    t = Image.new("RGB", img.size, col[:3])
    rgb = ImageChops.multiply(Image.merge("RGB", (r, g, b)), t)
    return Image.merge("RGBA", (*rgb.split(), a))


def sheet(items, bg, path, label_col):
    maxw, maxh, pad, lab, width = 400, 220, 24, 28, 2000
    lf = font("Rajdhani-SemiBold", 20)
    cells = []
    for name, im in items:
        k = min(1, maxw / im.width, maxh / im.height)
        if im.width < 128 and im.height < 128:
            k = 1
        cells.append((name, im.resize((max(1, int(im.width * k)), max(1, int(im.height * k))), Image.LANCZOS)))
    x = y = pad
    rowh = 0
    pos = []
    for name, im in cells:
        cw = max(im.width, 150)
        if x + cw > width - pad:
            x = pad
            y += rowh + lab + pad
            rowh = 0
        pos.append((x, y, cw))
        x += cw + pad
        rowh = max(rowh, im.height)
    H = y + rowh + lab + pad
    sh = Image.new("RGBA", (width, H), bg)
    d = ImageDraw.Draw(sh)
    for (name, im), (x, y, cw) in zip(cells, pos):
        sh.alpha_composite(im, (x + (cw - im.width) // 2, y))
        rh = max(c_[1].height for c_, p_ in zip(cells, pos) if p_[1] == y)
        d.text((x + cw // 2, y + rh + 6), name.replace("UI_", ""), font=lf, fill=label_col, anchor="mt")
    sh.convert("RGB").save(path)


def mockup(sp):
    W, H = 1920, 1080
    bg = Image.open(SHOT).convert("RGB")
    k = H / bg.height
    bg = bg.resize((int(bg.width * k), H), Image.LANCZOS)
    bg = bg.crop(((bg.width - W) // 2, 0, (bg.width - W) // 2 + W, H)).convert("RGBA")
    m = bg.copy()
    d = ImageDraw.Draw(m)
    P = lambda n: sp[n][0]
    B = lambda n: sp[n][1]

    def put(img, xy, anchor="lt"):
        x, y = xy
        if anchor == "mt":
            x -= img.width // 2
        elif anchor == "mm":
            x -= img.width // 2
            y -= img.height // 2
        elif anchor == "rt":
            x -= img.width
        m.alpha_composite(img, (int(x), int(y)))

    def text(xy, s, f, col=TXT, anchor="lt", stroke=3):
        ImageDraw.Draw(m).text(xy, s, font=f, fill=col, anchor=anchor, stroke_width=stroke, stroke_fill=(8, 12, 16, 255))

    def bar(x, y, w, h, frac, col, frame="UI_Bar_Frame"):
        put(nine(P(frame), B(frame), (w, h)), (x, y))
        fw = int((w - 16) * frac)
        fill = tint(nine(P("UI_Bar_Fill"), B("UI_Bar_Fill"), (fw, h - 16)), col)
        put(fill, (x + 8, y + 8))

    # HP
    put(P("UI_Icon_Heart").resize((72, 72), Image.LANCZOS), (40, 28))
    bar(112, 36, 420, 48, 0.72, HP_G)
    text((322, 60), "144 / 200", font("ChakraPetch-Bold", 22), anchor="mm", stroke=3)
    # XP bar
    bar(640, 36, 640, 40, 0.55, hx("3FF6FF"))
    for i in range(1, 10):
        put(P("UI_Bar_Segment").resize((4, 24)), (640 + 8 + (624 * i // 10), 44))
    text((616, 56), "LV 12", font("ChakraPetch-Bold", 30), CYAN, "rm")
    # boss bar
    put(nine(P("UI_Boss_BarFrame"), B("UI_Boss_BarFrame"), (900, 56)), (510, 140))
    put(tint(nine(P("UI_Bar_Fill"), B("UI_Bar_Fill"), (int(780 * .7), 20)), TOXIC), (570, 158))
    put(P("UI_Icon_Skull"), (524, 136))
    text((960, 124), "BROOD TITAN", font("Audiowide-Regular", 26), TOXIC, "mb")
    # wave + pause
    put(nine(P("UI_Banner"), B("UI_Banner"), (360, 88)), (1370, 22))
    text((1550, 66), "WAVE 7", font("Audiowide-Regular", 38), TXT, "mm", 3)
    put(P("UI_Pause").resize((84, 84), Image.LANCZOS), (1806, 24))
    # weapon slots: bottom-centre between the sticks, 120px, raised
    wicons = ["UI_Weapon_Blaster", "UI_Weapon_Shotgun", "UI_Weapon_Laser", "UI_Weapon_Rocket"]
    states = ["Selected", "Normal", "Normal", "Locked"]
    SZ = 120
    x0, y0 = (W - (4 * SZ + 3 * 14)) // 2, 880
    for i, (wi, st) in enumerate(zip(wicons, states)):
        x, y = x0 + i * (SZ + 14), y0
        put(P(f"UI_WeaponSlot_{st}").resize((SZ, SZ), Image.LANCZOS), (x, y))
        ic_ = P(wi).resize((84, 84), Image.LANCZOS)
        if st == "Locked":
            ic_ = tint(ic_, (90, 100, 105))
        put(ic_, (x + 18, y + 18))
        text((x + 12, y + 8), str(i + 1), font("ChakraPetch-Bold", 18), ORANGE if st == "Selected" else DIM, "lt", 2)
    ring = P("UI_WeaponSlot_CooldownRing")  # 30% cooldown sweep on slot 2
    arr = np.asarray(ring).copy()
    yy, xx = np.mgrid[0:160, 0:160]
    ang = (np.degrees(np.arctan2(xx - 80, -(yy - 80))) + 360) % 360
    arr[ang > 110] = 0
    put(Image.fromarray(arr).resize((SZ, SZ), Image.LANCZOS), (x0 + SZ + 14, y0))
    # twin sticks: move (left, orange) + aim (right, cyan)
    put(P("UI_Joystick_Base_Move"), (90, 740))
    put(P("UI_Joystick_Knob_Move"), (90 + 64 - 18, 740 + 64 + 14))
    put(P("UI_Joystick_Base"), (1574, 740))
    put(P("UI_Joystick_Knob"), (1574 + 64 + 30, 740 + 64 - 20))
    put(rot_img(P("UI_Joystick_Arrow"), -45), (1574 + 128 + 70, 740 + 128 - 85), "mm")
    # dim overlay + level up
    ov = Image.new("RGBA", (W, H), (4, 8, 12, 150))
    m.alpha_composite(ov)
    put(nine(P("UI_Banner"), B("UI_Banner"), (700, 110)), (960, 190), "mt")
    text((960, 245), "LEVEL UP", font("Audiowide-Regular", 52), hx("FFC27A"), "mm", 4)
    cards = [("Common", "UI_Up_Damage", "SHARP ROUNDS", "+15% bullet damage"), ("Epic", "UI_Up_Multishot", "TRIPLE TAP", "Fire 3 bullets per shot in a spread"),
             ("Legendary", "UI_Up_Explosive", "BLAST RADIUS", "Bullets explode on impact for area damage")]
    for i, (rar, icn, title, desc) in enumerate(cards):
        x, y = 960 + (i - 1) * 400 - 180, 330
        put(tint(P("UI_Card_Glow"), RARITY[rar]), (x - 40, y - 40))
        put(P(f"UI_Card_Frame_{rar}"), (x, y))
        put(P(icn), (x + 116, y + 54))
        text((x + 180, y + 238), title, font("Rajdhani-Bold", 30), TXT, "mm", 2)
        # wrap desc
        words, lines, cur = desc.split(), [], ""
        f = font("Rajdhani-SemiBold", 28)
        for w_ in words:
            t = (cur + " " + w_).strip()
            if d.textlength(t, font=f) > 250:
                lines.append(cur)
                cur = w_
            else:
                cur = t
        lines.append(cur)
        for j, ln_ in enumerate(lines):
            text((x + 180, y + 312 + j * 34), ln_, f, hx("C9D8DB"), "mm", 2)
        text((x + 180, y + 440), rar.upper(), font("ChakraPetch-Bold", 22), RARITY[rar], "mm", 2)
    # low-hp vignette hint
    m.convert("RGB").save(f"{TOOLS}/renders/ui_mockup.png")


def rot_img(im, a):
    return im.rotate(a, resample=Image.BICUBIC, expand=True)


def main():
    sp = {}
    man = []
    for folder, name, fn in REG:
        img, border = fn()
        os.makedirs(f"{ROOT}/{folder}", exist_ok=True)
        img.save(f"{ROOT}/{folder}/{name}.png")
        sp[name] = (img, border)
        man.append({"name": name, "path": f"Assets/UI/Sprites/{folder}/{name}.png", "size": list(img.size),
                    "border_LTRB": list(border) if border else None})
    json.dump({"note": "9-slice borders in final px (L,T,R,B); null = not sliced. Joystick_Arrow points UP. "
                       "Bar_Fill/Card_Glow/Shine/CooldownRing are white for tinting.", "sprites": man},
              open(f"{TOOLS}/ui_sprites_manifest.json", "w"), indent=1)
    os.makedirs(f"{TOOLS}/renders", exist_ok=True)
    items = [(n, sp[n][0]) for _, n, _ in REG]
    sheet(items, hx("101418"), f"{TOOLS}/renders/ui_sheet_dark.png", TXT)
    sheet(items, hx("6E5E4E"), f"{TOOLS}/renders/ui_sheet_ground.png", hx("101418"))
    mockup(sp)
    print("ok", len(REG))


if __name__ == "__main__":
    main()
