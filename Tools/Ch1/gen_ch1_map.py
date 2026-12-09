"""Ch1 Wreck map generator (stage 1). Reads Docs/Ch1_Layout.json, writes out/height.raw (float32 NxN, row=z, col=x),
out/splat.raw (float32 512x512x4), out/placements.json and preview PNGs.
Run: python gen_ch1_map.py   (stages 2-3 re-run it, then the Unity loaders in unity/)"""
import json, math, os
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as ndi
from contourpy import contour_generator

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")
os.makedirs(OUT, exist_ok=True)
L = json.load(open("D:/game/AlienLastStand/Docs/Ch1_Layout.json"))

N = 1025
X0, Z0, SX, SZ = -720.0, -960.0, 1440.0, 1340.0
XS = X0 + np.arange(N) * SX / (N - 1)
ZS = Z0 + np.arange(N) * SZ / (N - 1)
GX, GZ = np.meshgrid(XS, ZS)
CELL = np.array([SX / (N - 1), SZ / (N - 1)])
rng = np.random.default_rng(7)
RING_C, RING_R = np.array([30.0, -295.0]), np.array([650.0, 620.0])
MASSIF_C, MASSIF_R = np.array([80.0, -330.0]), 140.0

P = np.array(L["mainPath"]["polyline"], float)
SEGLEN = np.hypot(*np.diff(P, axis=0).T)
CUM = np.concatenate([[0], np.cumsum(SEGLEN)])
TOTAL = CUM[-1]
AREAS = {a["id"]: a for a in L["areas"]}


def cumlen(pts):
    return np.concatenate([[0], np.cumsum(np.hypot(*np.diff(pts, axis=0).T))])


def poly_nearest(pts, cum, px, pz):
    best = np.full(px.shape, 1e9)
    bests = np.zeros(px.shape)
    for i in range(len(pts) - 1):
        a, d = pts[i], pts[i + 1] - pts[i]
        ln2 = d @ d
        t = np.clip(((px - a[0]) * d[0] + (pz - a[1]) * d[1]) / ln2, 0, 1)
        dist = np.hypot(px - (a[0] + t * d[0]), pz - (a[1] + t * d[1]))
        m = dist < best
        best = np.where(m, dist, best)
        bests = np.where(m, cum[i] + t * math.sqrt(ln2), bests)
    return best, bests


def smooth(x):
    x = np.clip(x, 0, 1)
    return x * x * (3 - 2 * x)


def gblur(a, sigma_m):
    return ndi.gaussian_filter(a, [sigma_m / CELL[1], sigma_m / CELL[0]], mode="nearest")


def noise(sigma_m, amp):
    n = ndi.gaussian_filter(rng.standard_normal((N, N)), sigma_m / CELL.mean(), mode="wrap")
    return n / n.std() * amp


def raster_polygon(poly):
    img = Image.new("L", (N, N), 0)
    pix = [((x - X0) / SX * (N - 1), (y - Z0) / SZ * (N - 1)) for x, y in poly]
    ImageDraw.Draw(img).polygon(pix, fill=255)
    return np.array(img) > 0


PROFILE_S = [0, 55, 85, 115, 410, 450, 515, 560, 780, 830, 960, 1010, 1490, 1690, 2010, 2112]
PROFILE_Y = [0, 0, 5, 0, 1, -6, -6, 0, 1, 4, 4, -1, -1, 14, 14, 8]
PS = np.arange(0, TOTAL + 1, 1.0)
PY = np.interp(PS, PROFILE_S, PROFILE_Y)
PY[(PS >= 55) & (PS <= 115)] = 0
PY[(PS >= 410) & (PS <= 560)] = 0
PY = ndi.gaussian_filter1d(PY, 10, mode="nearest")


def profile_y(s):
    return np.interp(s, PS, PY)


def exit_halfwidth(s):
    w = np.full(s.shape, 50.0)
    w = np.where(s > 2030, 50 - 48 * smooth((s - 2030) / 28), w)
    w = np.where(s > 2058, 2.0, w)
    return np.where(s > 2092, 2 + 22 * smooth((s - 2092) / 14), w)


D_MAIN, S_MAIN = poly_nearest(P, CUM, GX, GZ)
INSIDE = D_MAIN < exit_halfwidth(S_MAIN)
for area in L["areas"]:
    INSIDE |= raster_polygon(area["outline"])
BRANCHES = L["branches"] + [L["optionalLoop"]]
for br in BRANCHES:
    bp = np.array(br["polyline"], float)
    INSIDE |= poly_nearest(bp, cumlen(bp), GX, GZ)[0] < br["capsuleRadiusM"]
INSIDE = ndi.binary_opening(INSIDE, iterations=1) | (D_MAIN < 3)
D_OUT, IDX = ndi.distance_transform_edt(~INSIDE, sampling=(CELL[1], CELL[0]), return_indices=True)
D_IN = ndi.distance_transform_edt(INSIDE, sampling=(CELL[1], CELL[0]))

CRATER_R, CRATER_EDGE_Y = 19.6, 2.3
R_ORIGIN = np.hypot(GX, GZ)


def area_outline_radius(area):
    cx, cz = area["centre"]
    pts = np.array(area["outline"], float) - [cx, cz]
    ang, rad = np.arctan2(pts[:, 1], pts[:, 0]), np.hypot(pts[:, 0], pts[:, 1])
    order = np.argsort(ang)
    ang, rad = ang[order], rad[order]
    ang3 = np.concatenate([ang - 2 * math.pi, ang, ang + 2 * math.pi])
    return lambda th: np.interp(th, ang3, np.tile(rad, 3))


def inside_ground():
    g = profile_y(S_MAIN)
    th = np.arctan2(GZ, GX)
    edge = area_outline_radius(AREAS["A1"])(th)
    ridge = 5.0 * np.exp(-(((R_ORIGIN - (edge - 5.0)) / 8.0) ** 2))
    g = g + ridge * (1 - smooth((R_ORIGIN - 100) / 40))
    lip = CRATER_EDGE_Y * (1 - smooth((R_ORIGIN - CRATER_R) / 18))
    g = g + np.where(R_ORIGIN < CRATER_R, 0, lip * (1 - smooth((R_ORIGIN - 60) / 20)))
    r3 = np.hypot(GX - 335.0, GZ - (-215.0))
    g = g - 6.0 * (1 - smooth((r3 - 24) / 36))
    g = g + (noise(25, 0.45) + noise(7, 0.1)) * smooth(R_ORIGIN / 40 - 0.5)
    rim = np.interp(R_ORIGIN, [0, 15, 16, 17, 18, 19, 19.6], [0, 0, 0.09, 0.44, 1.08, 1.74, 2.3]) - 0.4
    return np.where(R_ORIGIN < CRATER_R, rim, g)


G_IN = inside_ground()
EDGE = G_IN[IDX[0], IDX[1]]


def drop_mask():
    m = (GX > -160) & (GX < -40) & (GZ > -190) & (GZ < 60) & (EDGE > 6)
    m |= (GX > -250) & (GX < -120) & (GZ > -520) & (GZ < -300) & (EDGE > 4) & (GX > -235)
    m |= (GX > 250) & (EDGE > 2.5) & (GZ < -430) & (GZ > -620) & (GX > 300)
    return gblur(m.astype(float), 25)


def ridged(sigma, octaves=2):
    out = np.zeros((N, N))
    for k in range(octaves):
        out += (1 - np.clip(np.abs(noise(sigma / (2 ** k), 1.0)) * 0.9, 0, 1)) / (2 ** k)
    return out / (2 - 2 ** (1 - octaves))


def outside_height():
    wall = EDGE + 12.0 * smooth(D_OUT / 8.0)
    amp = 16.0 + 78.0 * smooth((D_OUT - 8) / 170.0)
    body = amp * (0.5 + 0.7 * ridged(70)) * smooth((D_OUT - 2) / 22.0)
    raw = wall + body + noise(14, 2.6) * smooth((D_OUT - 8) / 25) + noise(5, 0.7) * smooth(D_OUT / 10)
    rn = np.hypot((GX - RING_C[0]) / RING_R[0], (GZ - RING_C[1]) / RING_R[1])
    return lerp(raw, gblur(raw, 6), smooth((D_OUT - 30) / 60)), rn


def lerp(a, b, t):
    return a + (b - a) * t


OUT_H, RN = outside_height()
H = np.where(INSIDE, G_IN, OUT_H)
EDGE_D = np.minimum.reduce([GX - X0, X0 + SX - GX, GZ - Z0, Z0 + SZ - GZ])
H = np.where(INSIDE, H, lerp(-6.0, H, smooth(EDGE_D / 110.0)))
H = np.clip(H, -7.5, 150.0)
H.astype("<f4").tofile(os.path.join(OUT, "height.raw"))


def height_at(x, z):
    fx = (x - X0) / SX * (N - 1)
    fz = (z - Z0) / SZ * (N - 1)
    return float(ndi.map_coordinates(H, [[fz], [fx]], order=1)[0])


def main_point(s):
    i = min(np.searchsorted(CUM, s, side="right") - 1, len(P) - 2)
    t = (s - CUM[i]) / SEGLEN[i]
    return P[i] + (P[i + 1] - P[i]) * t


def slope_deg():
    gz, gx = np.gradient(H, CELL[1], CELL[0])
    return np.degrees(np.arctan(np.hypot(gx, gz)))


SLOPE = slope_deg()


def build_splat():
    sand, dark, rock, vio = np.ones((N, N)), np.zeros((N, N)), np.zeros((N, N)), np.zeros((N, N))
    rock = smooth((SLOPE - 18) / 18) + smooth((D_OUT - 4) / 10) * 0.8
    r3 = np.hypot(GX - 335.0, GZ + 215.0)
    dark = 1 - smooth((R_ORIGIN - 14) / 22)
    dark = np.maximum(dark, 1 - smooth((r3 - 30) / 40))
    for aid in ("A4", "A2"):
        dark = np.maximum(dark, gblur(raster_polygon(AREAS[aid]["outline"]).astype(float), 12) * (0.9 if aid == "A4" else 0.35))
    vio = gblur(raster_polygon(AREAS["A5"]["outline"]).astype(float), 14)
    p1, p2, p3 = noise(45, 1.0), noise(16, 1.0), noise(24, 1.0)
    dark = np.maximum(dark, smooth((0.8 * p1 + 0.4 * p2 - 0.05) / 0.45))
    rock = np.maximum(rock, smooth((p3 + 0.35 * p2 - 1.15) / 0.5) * 0.85)
    dark, rock, vio = gblur(dark, 4), gblur(np.clip(rock, 0, 1), 4), gblur(vio, 4)
    w = np.stack([sand, dark, np.clip(rock, 0, 1), vio], -1)
    w[..., 1] *= 1 - w[..., 2]
    w[..., 3] *= 1 - w[..., 2]
    w[..., 0] *= (1 - w[..., 1]) * (1 - w[..., 2]) * (1 - w[..., 3])
    w = w / np.maximum(w.sum(-1, keepdims=True), 1e-4)
    w = w[:1024, :1024].reshape(512, 2, 512, 2, 4).mean((1, 3))
    return w.astype("<f4")


build_splat().tofile(os.path.join(OUT, "splat.raw"))


np.savez_compressed(os.path.join(OUT, 'field.npz'), H=H, INSIDE=INSIDE, D_IN=D_IN, D_OUT=D_OUT, D_MAIN=D_MAIN, S_MAIN=S_MAIN, SLOPE=SLOPE, RN=RN)
print('terrain done', H.min(), H.max())
