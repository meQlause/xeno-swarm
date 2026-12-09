import numpy as np
from PIL import Image
import os
OUT = r"D:/game/AlienLastStand/Assets/VFX/Textures"
N = 256
os.makedirs(OUT, exist_ok=True)
y, x = np.mgrid[0:N, 0:N].astype(np.float32)
u = (x + 0.5) / N * 2 - 1
v = (y + 0.5) / N * 2 - 1
r = np.sqrt(u * u + v * v)
ang = np.arctan2(v, u)
rng = np.random.default_rng(1234)

def save(name, a):
    a = np.clip(a, 0, 1)
    edge = np.clip((1 - r) * 8, 0, 1)  # force transparent borders
    a = a * edge
    img = np.zeros((N, N, 4), np.uint8)
    img[..., :3] = 255
    img[..., 3] = (a * 255).astype(np.uint8)
    Image.fromarray(img, "RGBA").save(os.path.join(OUT, name + ".png"))

def noise(scale, seed):
    g = np.random.default_rng(seed).random((scale, scale)).astype(np.float32)
    im = Image.fromarray((g * 255).astype(np.uint8)).resize((N, N), Image.BICUBIC)
    return np.asarray(im, np.float32) / 255

# soft glow: hot core + wide falloff
save("VFX_Glow", np.exp(-r * r * 5) * 0.9 + np.exp(-r * r * 40) * 0.4)
# hard spark streak: thin horizontal lens, pointed ends
streak = np.exp(-(v / 0.12) ** 2) * np.clip(1 - np.abs(u), 0, 1) ** 1.5
save("VFX_Spark", streak + np.exp(-(v / 0.05) ** 2) * (np.abs(u) < 0.9))
# 4-point star flare
star = np.exp(-(u / 0.035) ** 2) * np.clip(1 - np.abs(v), 0, 1) ** 2 + np.exp(-(v / 0.035) ** 2) * np.clip(1 - np.abs(u), 0, 1) ** 2
d = np.exp(-((u + v) / 0.03) ** 2) * np.clip(1 - r, 0, 1) ** 3 * 0.35 + np.exp(-((u - v) / 0.03) ** 2) * np.clip(1 - r, 0, 1) ** 3 * 0.35
save("VFX_Star", star + d + np.exp(-r * r * 30) * 0.8)
# shockwave ring
save("VFX_Ring", np.exp(-((r - 0.78) / 0.09) ** 2) + np.exp(-((r - 0.78) / 0.03) ** 2) * 0.6)
# goo splat: irregular blob with lobes and satellite droplets
lobes = 0.55 + 0.12 * np.sin(ang * 5 + 1) + 0.09 * np.sin(ang * 9 + 2) + 0.07 * np.sin(ang * 13)
blob = np.clip((lobes - r) / 0.06, 0, 1)
for _ in range(14):
    a = rng.uniform(0, 2 * np.pi); d0 = rng.uniform(0.6, 0.85); s = rng.uniform(0.03, 0.08)
    blob = np.maximum(blob, np.clip((s - np.hypot(u - np.cos(a) * d0, v - np.sin(a) * d0)) / 0.02, 0, 1))
shade = 0.75 + 0.25 * noise(8, 5)
save("VFX_GooSplat", blob * 1.0)
# smoke puff: noisy soft cloud
cloud = np.exp(-r * r * 2.5) * (0.5 + 0.9 * noise(6, 9) * 0.6 + 0.4 * noise(16, 3) * 0.5)
save("VFX_Smoke", cloud * 0.9)
# droplet: teardrop, point up
t = (v + 1) / 2
w = np.where(v < 0.3, 0.45 * np.sqrt(np.clip((v + 0.8) / 1.1, 0, 1)), 0)
body = np.clip(((0.4 - np.hypot(u, v - 0.3)) / 0.05), 0, 1)
tip = np.clip((w * 0.5 - np.abs(u)) / 0.04, 0, 1) * ((v > -0.85) & (v < 0.3))
hi = np.exp(-(np.hypot(u + 0.12, v - 0.2) / 0.1) ** 2) * 0.3
save("VFX_Droplet", np.maximum(body, tip) * 0.8 + hi)
# shard: sharp elongated diamond with bright edge, pointing up
hw = 0.3 * np.clip(np.minimum((v + 0.9) / 0.7, (0.9 - v) / 1.1), 0, 1)
sh = np.clip((hw - np.abs(u)) / 0.04, 0, 1)
save("VFX_Shard", sh * (0.65 + 0.35 * np.clip(1 - np.abs(u) / np.maximum(hw, 0.02), 0, 1)))
# scorch: irregular burnt blotch, dense center, noisy ragged edge
rag = 0.6 + 0.05 * np.sin(ang * 3 + 2) + 0.03 * np.sin(ang * 7) + 0.12 * (noise(6, 21) - 0.5)
sc = np.clip((rag - r) / 0.3, 0, 1) ** 0.7 * (0.8 + 0.2 * noise(10, 8))
save("VFX_Scorch", sc)
print("ok")
