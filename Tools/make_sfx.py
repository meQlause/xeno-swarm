"""Synthesizes all game SFX as 44.1kHz 16-bit mono WAVs (100% original, commercial-safe).
Usage: python make_sfx.py <output_dir>
Dark/heavy redesign: body 60-300 Hz, little energy above ~5 kHz, short synthetic reverb tails, light saturation.
Every sound uses its own fixed seed, so output is deterministic. Pitch variation is applied at runtime."""
import sys, os
import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, sosfilt, fftconvolve

SR = 44100


def t(d): return np.arange(int(SR * d)) / SR
def R(seed): return np.random.default_rng(seed)
def nz(r, d): return r.uniform(-1, 1, int(SR * d))
def env(d, a=0.002, k=8.0):
    x = t(d); e = np.exp(-k * x / d)
    n = max(1, int(a * SR)); e[:n] *= np.linspace(0, 1, n)
    return e
def glide(f0, f1, d, curve=3.0):
    x = t(d); return f1 + (f0 - f1) * np.exp(-curve * x / d)
def osc(f, shape="saw"):
    ph = np.cumsum(f) / SR
    if shape == "saw": return 2 * (ph % 1) - 1
    if shape == "square": return np.sign(np.sin(2 * np.pi * ph))
    return np.sin(2 * np.pi * ph)
def sweep(f0, f1, d, shape="sine", curve=3.0): return osc(glide(f0, f1, d, curve), shape)
def tone(f, d, shape="sine"): return osc(np.full(int(SR * d), float(f)), shape)
def sos(kind, f): return butter(2, f, kind, fs=SR, output="sos")
def lp(x, f): return sosfilt(sos("lowpass", f), x)
def hp(x, f): return sosfilt(sos("highpass", f), x)
def bp(x, lo, hi): return sosfilt(sos("bandpass", [lo, hi]), x)
def mix(*parts):
    out = np.zeros(max(len(p) for p in parts))
    for p in parts: out[:len(p)] += p
    return out
def at(x, offset, total):
    out = np.zeros(int(SR * total)); i = int(SR * offset); out[i:i + len(x)] += x[:len(out) - i]
    return out
def drive(x, k=2.0): return np.tanh(k * x) / np.tanh(k)
def pitched(x, p):
    n = int(len(x) / p)
    return np.interp(np.arange(n) * p, np.arange(len(x)), x)
def form(x, freqs): return sum(bp(x, f * 0.78, f * 1.28) for f in freqs)
def shelf_cut(x, f, amount): return x - amount * hp(x, f)
def pfilt(x, fc, kind="lp", order=2):
    X = np.fft.rfft(x); f = np.fft.rfftfreq(len(x), 1 / SR)
    g = (1 / np.sqrt(1 + (f / fc) ** (2 * order))) if kind == "lp" else ((f / fc) ** order / np.sqrt(1 + (f / fc) ** (2 * order)))
    return np.fft.irfft(X * g, len(x))
def reverb(x, rt, wet, damp=2000, seed=1, pre=0.012):
    n = int(SR * rt * 1.2); r = R(seed); k = np.arange(n) / SR
    ir = lp(r.standard_normal(n), damp) * np.exp(-6.9 * k / rt)
    ir = np.concatenate([np.zeros(int(SR * pre)), ir / np.sqrt(np.sum(ir ** 2))])
    w = wet * fftconvolve(x, ir)
    w[:len(x)] += x
    return w
def grain(r, d, cut, p, k=6):
    x = pitched(lp(nz(r, d), cut), p)
    return x * np.exp(-k * np.arange(len(x)) / len(x))
def pad(freqs, d, a=0.5, cut=1100, seed=0):
    x = t(d); out = 0
    for i, f in enumerate(freqs):
        v = 1 + 0.004 * np.sin(2 * np.pi * 4.6 * x + i)
        out = out + sum(osc(f * v * (1 + dt)) for dt in (-0.004, 0, 0.004)) / 3
    return lp(out, cut) * np.minimum(1, x / a) * np.exp(-2.6 * x / d)


def svf_lowpass(x, fc0, fc1, damp):
    n = len(x); fc = fc1 + (fc0 - fc1) * np.exp(-5 * np.arange(n) / n)
    g = 2 * np.sin(np.pi * np.minimum(fc, 5500) / SR)
    low = band = 0.0; out = np.empty(n)
    for i in range(n):
        low += g[i] * band
        band += g[i] * (x[i] - low - damp * band)
        out[i] = low
    return out


# ---------- weapons ----------
def blaster(seed, f0, f1, cut0, sub0, pitch):
    r = R(seed); f0 *= 0.92; sub0 *= 0.92
    saws = sweep(f0, f1, 0.14, "saw", 7) + 0.8 * sweep(f0 * 1.012, f1 * 1.012, 0.14, "square", 7)
    body = svf_lowpass(saws, cut0 * 0.65, 450, 0.3) * env(0.14, 0.0008, 9)
    sub = sweep(sub0, 40, 0.1, "sine", 5) * env(0.1, 0.001, 6)
    crack = hp(nz(r, 0.006), 1800 * pitch) * env(0.006, 0.0002, 5)
    tail = 0.1 * bp(nz(r, 0.05), 900, 3200) * env(0.05, 0.002, 6)
    x = drive(mix(0.6 * body, 0.85 * sub, 0.45 * crack, at(tail, 0.01, 0.06)), 1.8)
    return shelf_cut(x, 3200, 0.7)
def shotgun_blast():
    r = R(410)
    x = drive(mix(0.9 * lp(nz(r, 0.45), 1800) * env(0.45, 0.001, 8),
                  0.9 * sweep(85, 32, 0.4) * env(0.4, 0.001, 5),
                  0.3 * bp(nz(r, 0.03), 800, 3000) * env(0.03, 0.0005, 8)), 3)
    return reverb(x, 0.4, 0.2, 1500, 411)
def laser_beam_loop():
    x = t(1.0)
    y = 0.5 * (osc(np.full(len(x), 196.0)) + osc(np.full(len(x), 199.0))) * (0.8 + 0.2 * np.sin(2 * np.pi * 8 * x))
    return pfilt(y, 1400)                                             # periodic filter keeps the 1s loop seamless
def rocket_launch():
    r = R(412)
    x = mix(0.7 * bp(nz(r, 0.8), 120, 1800) * np.linspace(0.2, 1, int(SR * 0.8)) * env(0.8, 0.05, 2),
            0.6 * sweep(70, 140, 0.8) * env(0.8, 0.01, 3))
    return reverb(x, 0.5, 0.2, 1500, 413)
def explosion():
    r = R(414)
    sparks = hp(nz(r, 0.6), 400) * (r.random(int(SR * 0.6)) > 0.985) * env(0.6, 0.001, 5)
    x = drive(mix(1.0 * lp(nz(r, 1.6), 600) * env(1.6, 0.002, 5),
                  1.0 * sweep(95, 24, 1.3, "sine", 2.5) * env(1.3, 0.002, 3),
                  0.5 * bp(nz(r, 0.06), 150, 2000) * env(0.06, 0.0005, 6),
                  0.5 * lp(sparks, 1800)), 2.6)
    return reverb(x, 1.3, 0.3, 1400, 415)
def weapon_switch():
    r = R(416)
    click = lambda: 0.6 * bp(nz(r, 0.03), 700, 3000) * env(0.03, 0.0005, 8)
    thunk = 0.5 * sweep(160, 80, 0.05) * env(0.05, 0.001, 7)
    return mix(click(), thunk, at(click(), 0.09, 0.15))
def weapon_overheat():
    r = R(417); d = 0.9
    hiss = 0.55 * bp(nz(r, d), 1000, 4200) * env(d, 0.02, 3.5)
    beeps = mix(*[at(0.35 * tone(660, 0.09) * env(0.09, 0.004, 3), o, d) for o in (0.0, 0.14)])
    return mix(hiss, beeps, 0.5 * sweep(140, 60, 0.3) * env(0.3, 0.002, 5))
def weapon_ready():
    r = R(418)
    click = 0.6 * bp(nz(r, 0.015), 600, 2800) * env(0.015, 0.0003, 8)
    return mix(click, at(0.45 * tone(520, 0.09) * env(0.09, 0.003, 6), 0.02, 0.12))


# ---------- aliens ----------
def alien_hit():
    r = R(501)
    thud = 0.9 * sweep(150, 60, 0.14, "sine", 4) * env(0.14, 0.001, 9)
    wet = 0.6 * lp(nz(r, 0.07), 900) * env(0.07, 0.0008, 8)
    crunch = mix(*[at(0.5 * grain(r, 0.006, 2500, 0.7, 5), o, 0.12) for o in (0.01, 0.032)])
    return reverb(drive(mix(thud, wet, crunch), 1.6), 0.15, 0.15, 1200, 502)
def alien_death():
    r = R(503); d = 0.95; x = t(d)
    f = (60 + 120 * np.exp(-3.4 * x / d)) * (1 + 0.07 * np.sin(2 * np.pi * 6.5 * x))
    v = osc(f)
    voice = 0.6 * form(v, (450, 850)) + 0.5 * lp(v, 350)
    gur = 0.65 + 0.35 * np.sin(2 * np.pi * 23 * x)
    ve = np.minimum(1, x / 0.05) * np.exp(-3.2 * x / d)
    breath = 0.35 * bp(nz(r, d), 200, 900)
    crunch = 0.9 * lp(nz(r, 0.1), 1800) * env(0.1, 0.0005, 7)
    clicks = mix(*[at(0.7 * grain(r, 0.008, 2200, 0.6), o, d)
                   for o in (0.0, 0.021, 0.046, 0.074, 0.11)])
    thump = 0.9 * sweep(95, 38, 0.3, "sine", 4) * env(0.3, 0.001, 5)
    y = drive(mix(0.9 * voice * gur * ve, breath * gur * ve, crunch, clicks, thump), 1.6)
    return reverb(y, 0.4, 0.25, 1600, 504)
def alien_attack():
    r = R(505); d = 0.55; x = t(d)
    f = (115 + 45 * np.minimum(1, x / 0.28) - 70 * np.clip((x - 0.28) / 0.1, 0, 1)) * (1 + 0.03 * np.sin(2 * np.pi * 9 * x))
    v = osc(f)
    snarl = (0.6 * form(v, (400, 900)) + 0.5 * lp(v, 300)) * (0.55 + 0.45 * np.sin(2 * np.pi * 28 * x))
    hiss = bp(nz(r, d), 500, 2800)
    e = np.minimum(1, x / 0.22) ** 1.5 * np.where(x < 0.3, 1, np.exp(-9 * (x - 0.3)))
    return reverb(drive(mix(0.8 * snarl * e, 0.55 * hiss * e), 1.8), 0.25, 0.15, 1400, 506)
def crawler_step(seed, p):
    r = R(seed)
    tap = lambda off, g: at(g * mix(bp(nz(r, 0.03), 120, 800) * env(0.03, 0.0005, 8), 0.8 * sweep(110, 65, 0.04) * env(0.04, 0.001, 7)), off, 0.14)
    return pitched(mix(tap(0, 1), tap(0.038, 0.6), tap(0.075, 0.4)), p)
def player_step(seed, p):
    r = R(seed)
    return pitched(drive(mix(0.7 * bp(nz(r, 0.12), 120, 700) * env(0.12, 0.001, 9),
                             0.5 * sweep(110, 60, 0.1) * env(0.1, 0.001, 8)), 2), p)
def burrow_rumble():
    r = R(302); d = 1.4; sw = np.sin(np.pi * t(d)) ** 2
    return mix(0.9 * lp(nz(r, d), 150) * sw, 0.7 * sweep(45, 30, d, "sine", 1) * sw,
               0.3 * bp(nz(r, d), 100, 450) * sw * (0.5 + 0.5 * np.sin(2 * np.pi * 11 * t(d))))


# ---------- boss ----------
def boss_roar():
    r = R(306); d = 3.2; x = t(d)
    f0 = 68 + 30 * np.sin(np.pi * x / d) + 4 * np.sin(2 * np.pi * 7 * x)
    sub = osc(f0 * 0.6, "sine")
    saws = lp(osc(f0) + 0.8 * osc(f0 * 1.011) + 0.8 * osc(f0 * 0.989) + 0.3 * osc(f0 * 2), 1800)
    m = 0.5 + 0.5 * np.sin(2 * np.pi * 0.35 * x - 1.2)
    voice = (1 - m) * form(saws, (320, 700)) + m * form(saws, (550, 1150)) + 0.5 * lp(saws, 300)
    growl = 0.65 + 0.35 * np.sin(2 * np.pi * 17 * x + 2 * np.sin(2 * np.pi * 1.3 * x))
    breath = bp(nz(r, d), 120, 1400) * (0.5 + 0.5 * np.sin(np.pi * x / d))
    e = np.minimum(1, x / 0.35) * np.exp(-1.4 * np.maximum(0, x - 1.1))
    y = drive(mix(0.9 * sub * e, 0.8 * voice * growl * e, 0.3 * breath * e), 2.2)
    return reverb(y, 1.8, 0.35, 1700, 307)
def boss_stomp():
    r = R(307)
    y = drive(mix(1.0 * sweep(70, 26, 0.9, "sine", 3.5) * env(0.9, 0.002, 4),
                  0.9 * lp(nz(r, 0.8), 200) * env(0.8, 0.001, 5),
                  0.5 * bp(nz(r, 0.05), 100, 700) * env(0.05, 0.0005, 7)), 2.8)
    return reverb(y, 0.8, 0.2, 900, 308)
def boss_step():
    r = R(301)
    y = drive(mix(1.0 * sweep(60, 30, 0.5, "sine", 4) * env(0.5, 0.002, 5),
                  0.7 * lp(nz(r, 0.4), 170) * env(0.4, 0.001, 6),
                  0.3 * bp(nz(r, 0.04), 100, 600) * env(0.04, 0.0005, 8)), 2.5)
    return reverb(y, 0.5, 0.15, 800, 309)
def boss_spit():
    r = R(311); d = 0.5; x = t(d)
    burble = np.clip(lp(nz(r, d), 40) * 6 + 0.6, 0.1, 1.2)
    ooze = bp(nz(r, d), 180, 1100) * burble * env(d, 0.04, 4)
    voice = lp(sweep(300, 90, 0.3, "saw", 4), 600) * env(0.3, 0.003, 6)
    pops = mix(*[at(0.5 * sweep(260, 120, 0.05, "sine", 3) * env(0.05, 0.002, 6), o, d) for o in (0.08, 0.17, 0.26)])
    return reverb(drive(mix(0.8 * ooze, 0.5 * voice, pops), 1.6), 0.3, 0.2, 1200, 312)
def boss_death():
    r = R(313); d = 4.0; x = t(d)
    f = (95 * np.exp(-0.55 * x) + 22) * (1 + (0.03 + 0.05 * x / d) * np.sin(2 * np.pi * 4.5 * x))
    s = lp(osc(f) + 0.7 * osc(f * 1.006), 1500)
    m = np.clip(x / d, 0, 1)
    voice = (1 - m) * form(s, (500, 1000)) + m * form(s, (280, 600)) + 0.5 * lp(s, 280)
    ae = np.minimum(1, x / 0.1) * np.exp(-0.9 * x) * (0.6 + 0.4 * np.sin(2 * np.pi * 9 * x))
    rumble = lp(nz(r, d), 220) * np.exp(-0.6 * x)
    crackle = lp((r.random(len(x)) > 0.9994) * r.uniform(-1, 1, len(x)), 1500) * 10 * np.exp(-0.5 * x)
    boom = at(mix(sweep(65, 22, 1.4, "sine", 3) * env(1.4, 0.002, 3), 0.5 * lp(nz(r, 0.6), 300) * env(0.6, 0.002, 5)), 1.6, d)
    y = drive(mix(0.8 * voice * ae, 0.6 * rumble, 0.5 * crackle, boom), 2.0)
    return reverb(y, 2.2, 0.35, 1500, 314)


# ---------- player ----------
def player_hurt():
    r = R(601); d = 0.35; x = t(d)
    body = 0.8 * sweep(120, 55, 0.18, "sine", 4) * env(0.18, 0.001, 7)
    muffled = 0.6 * lp(nz(r, 0.09), 700) * env(0.09, 0.001, 7)
    f = (130 - 35 * x / d) * (1 + 0.04 * np.sin(2 * np.pi * 7 * x))
    grunt = at(0.8 * lp(form(osc(f), (450, 900)), 1200) * np.minimum(1, x / 0.02) * np.exp(-6 * x / d), 0.03, d)
    return reverb(drive(mix(body, muffled, grunt), 1.5), 0.25, 0.15, 1200, 602)
def player_death():
    r = R(603); d = 5.0
    fall = mix(0.9 * sweep(90, 35, 0.5, "sine", 4) * env(0.5, 0.002, 4), 0.7 * lp(nz(r, 0.35), 500) * env(0.35, 0.001, 6),
               at(mix(0.5 * sweep(80, 40, 0.3, "sine", 4) * env(0.3, 0.002, 6), 0.3 * lp(nz(r, 0.15), 400) * env(0.15, 0.001, 7)), 0.28, 0.6))
    beats = 0
    for o, g in ((1.0, 0.9), (1.9, 0.7), (3.0, 0.5)):
        lub = 0.9 * g * sweep(58, 38, 0.3, "sine", 4) * np.exp(-14 * t(0.3))
        dub = 0.7 * g * sweep(50, 34, 0.3, "sine", 4) * np.exp(-16 * t(0.3))
        beats = beats + at(lub, o, d) + at(dub, o + 0.3, d)
    x = t(d - 0.8)
    f = np.where(x < 1.6, 196.0, 196.0 * (164.8 / 196.0) ** np.clip((x - 1.6) / 0.8, 0, 1)) * (1 + 0.006 * np.sin(2 * np.pi * 5 * x))
    mourn = lp(osc(f) + 0.5 * osc(f * 1.005), 900) * np.minimum(1, x / 1.0) * np.exp(-0.6 * x)
    drone = (tone(82.4, d - 0.5) + 0.6 * tone(98.0, d - 0.5)) * np.minimum(1, t(d - 0.5) / 1.2) * np.exp(-0.3 * t(d - 0.5))
    y = drive(mix(fall, 0.9 * beats, at(0.5 * mourn, 0.8, d), at(0.35 * drone, 0.5, d)), 1.5)
    return reverb(y, 1.8, 0.3, 1400, 604)
def game_over():
    r = R(605)
    c1 = mix(pad((146.8, 174.6, 220.0), 3.2), 0.8 * tone(73.4, 3.2) * np.minimum(1, t(3.2) / 0.5) * np.exp(-2 * t(3.2) / 3.2))
    c2 = mix(pad((123.5, 146.8, 185.0), 4.2), 0.9 * tone(61.7, 4.2) * np.minimum(1, t(4.2) / 0.5) * np.exp(-1.8 * t(4.2) / 4.2))
    bow = 0.12 * bp(nz(r, 6.0), 300, 1400) * np.minimum(1, t(6.0) / 0.8) * np.exp(-1.0 * t(6.0))
    y = mix(at(c1, 0.0, 6.0), at(c2, 1.9, 6.0), bow)
    return reverb(y, 2.6, 0.4, 1400, 606)
def low_hp_heartbeat_loop():
    d = 1.0; x = t(0.3)
    lub = 0.9 * sweep(52, 34, 0.3, "sine", 4) * np.exp(-12 * x) + 0.4 * lp(R(607).uniform(-1, 1, len(x)), 140) * np.exp(-30 * x)
    dub = 0.7 * sweep(46, 32, 0.3, "sine", 4) * np.exp(-14 * x)
    return mix(at(lub, 0.0, d), at(dub, 0.3, d), 0.06 * tone(40, d))


# ---------- world ----------
def barricade_hit():
    r = R(304)
    return reverb(drive(mix(0.8 * sweep(150, 60, 0.16, "sine", 4) * env(0.16, 0.001, 7),
                            0.7 * bp(nz(r, 0.1), 150, 1200) * env(0.1, 0.001, 8)), 2), 0.2, 0.15, 1000, 330)
def barricade_break():
    r = R(331)
    cracks = sum(at(0.6 * bp(nz(r, 0.03), 150, 1600) * env(0.03, 0.0005, 8), o, 0.9) for o in (0.0, 0.07, 0.13, 0.22, 0.31, 0.42))
    y = drive(mix(cracks, 0.8 * lp(nz(r, 0.7), 600) * env(0.7, 0.002, 5),
                  0.9 * sweep(110, 40, 0.5, "sine", 4) * env(0.5, 0.002, 4)), 2.2)
    return reverb(y, 0.7, 0.25, 1200, 332)
def crystal_shatter():
    r = R(333)
    chimes = sum(a * (tone(f, 0.9) + tone(f * 1.003, 0.9)) * env(0.9, 0.001, k)
                 for f, a, k in ((1320, 0.4, 5), (1760, 0.3, 7), (2349, 0.22, 9), (2960, 0.12, 11)))
    shards = bp(nz(r, 0.4), 1800, 5200) * (r.random(int(SR * 0.4)) > 0.96) * env(0.4, 0.001, 5)
    thump = 0.7 * sweep(130, 55, 0.25, "sine", 4) * env(0.25, 0.001, 6)
    return reverb(mix(chimes, 0.5 * bp(nz(r, 0.05), 1500, 4500) * env(0.05, 0.0005, 8), 0.7 * shards, thump), 0.9, 0.3, 2800, 334)
def crate_hit():
    r = R(341)
    knock = 0.8 * sweep(210, 120, 0.12, "sine", 4) * env(0.12, 0.001, 9)
    wood = 0.6 * bp(nz(r, 0.08), 300, 1800) * env(0.08, 0.0005, 9)
    bracket = at(0.25 * bp(nz(r, 0.12), 2500, 5000) * env(0.12, 0.001, 14), 0.02, 0.2)
    return reverb(drive(mix(knock, wood, bracket), 1.8), 0.15, 0.12, 1200, 342)
def crate_break():
    r = R(343)
    splinters = sum(at(0.55 * bp(nz(r, 0.03), 400, 2400) * env(0.03, 0.0005, 8), o, 0.8) for o in (0.0, 0.05, 0.1, 0.17, 0.26))
    clatter = at(0.3 * bp(nz(r, 0.25), 2200, 5200) * env(0.25, 0.001, 9), 0.08, 0.5)
    thud = 0.8 * sweep(150, 55, 0.35, "sine", 4) * env(0.35, 0.002, 5)
    return reverb(drive(mix(splinters, clatter, thud, 0.5 * lp(nz(r, 0.5), 700) * env(0.5, 0.002, 6)), 2.0), 0.5, 0.2, 1400, 344)
def barrel_hit():
    r = R(345)
    ring = sum(a * tone(f, 0.5) * env(0.5, 0.001, k) for f, a, k in ((185, 0.5, 7), (342, 0.35, 9), (611, 0.2, 12)))
    clang = 0.5 * bp(nz(r, 0.05), 600, 3800) * env(0.05, 0.0005, 9)
    return reverb(drive(mix(ring, clang, 0.5 * sweep(160, 90, 0.1, "sine", 4) * env(0.1, 0.001, 8)), 1.6), 0.35, 0.2, 2000, 346)
def barrel_break():
    r = R(347)
    ring = sum(a * tone(f, 0.8) * env(0.8, 0.001, k) for f, a, k in ((150, 0.45, 5), (287, 0.3, 7), (533, 0.2, 9)))
    crunch = sum(at(0.5 * bp(nz(r, 0.04), 500, 3000) * env(0.04, 0.0005, 8), o, 0.9) for o in (0.0, 0.06, 0.14, 0.23))
    boom = 0.8 * sweep(120, 38, 0.5, "sine", 4) * env(0.5, 0.002, 4)
    return reverb(drive(mix(ring, crunch, boom, 0.5 * lp(nz(r, 0.6), 800) * env(0.6, 0.002, 5)), 2.2), 0.7, 0.25, 1600, 348)
def jump_whoosh():
    r = R(335); d = 0.4
    air = 0.7 * bp(nz(r, d), 300, 2200) * np.sin(np.pi * t(d)) ** 2
    return mix(air, 0.3 * sweep(180, 420, d, "sine", 1.5) * env(d, 0.05, 4))
def land_thud():
    r = R(336)
    return drive(mix(0.9 * sweep(110, 42, 0.25, "sine", 4) * env(0.25, 0.001, 6), 0.5 * lp(nz(r, 0.1), 1000) * env(0.1, 0.001, 9)), 2)
def ambience_alien_planet():
    r = R(337); d = 20.0; x = t(d); n = len(x)
    wind = pfilt(pfilt(r.standard_normal(n), 300), 30, "hp"); wind = wind / np.max(np.abs(wind))
    wind = wind * (0.65 + 0.35 * np.sin(2 * np.pi * 0.15 * x + 1))
    moan = pfilt(pfilt(r.standard_normal(n), 420), 120, "hp"); moan = 0.3 * moan / np.max(np.abs(moan)) * (0.5 + 0.5 * np.sin(2 * np.pi * 0.1 * x))
    drone = sum(a * np.sin(2 * np.pi * f * x + p) * (0.6 + 0.4 * np.sin(2 * np.pi * m * x + p))
                for f, a, p, m in ((41.25, 0.22, 0.0, 0.05), (55.0, 0.15, 1.0, 0.1), (61.5, 0.12, 2.0, 0.15)))
    groans = 0
    for off, f0, f1 in ((3.5, 95, 58), (9.0, 80, 52), (15.2, 105, 62)):
        gd = 2.2; gx = t(gd); f = glide(f0, f1, gd, 1.5) * (1 + 0.04 * np.sin(2 * np.pi * 5 * gx))
        gs = lp(form(osc(f), (400, 800)) + 0.5 * lp(osc(f), 250), 700)
        groans = groans + at(0.45 * gs * np.sin(np.pi * gx / gd) ** 2, off, d)
    creaks = 0
    for off in (6.5, 17.0):
        cd = 0.7; cx = t(cd); cr = lp(osc(glide(150, 215, cd, 1.0)) * (0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 38 * cx))), 700)
        creaks = creaks + at(0.12 * cr * np.sin(np.pi * cx / cd) ** 2, off, d)
    pulses = sum(at(0.4 * sweep(55, 35, 0.9, "sine", 3) * env(0.9, 0.05, 4), o, d) for o in (5.0, 12.0, 18.5))
    return 0.6 * wind + moan + drone + groans + creaks + pulses


# ---------- ui ----------
def ui_click():
    r = R(701)
    return mix(0.5 * bp(nz(r, 0.02), 800, 3500) * env(0.02, 0.0005, 8), 0.5 * sweep(260, 140, 0.03) * env(0.03, 0.0005, 8))
def ui_two(a, b):
    return 0.5 * mix(tone(a, 0.09) * env(0.09, 0.004, 5), at(tone(b, 0.14) * env(0.14, 0.004, 6), 0.07, 0.2))
def ui_confirm(): return ui_two(392, 587)
def ui_back(): return ui_two(587, 392)
def ui_pause():
    r = R(702)
    return 0.5 * mix(sweep(260, 120, 0.18, "sine", 2) * env(0.18, 0.003, 5), 0.4 * bp(nz(r, 0.03), 600, 2500) * env(0.03, 0.0005, 8))
def ui_card_slam(seed):
    r = R(seed)
    return drive(mix(0.8 * sweep(150, 55, 0.2, "sine", 4) * env(0.2, 0.001, 6),
                     0.6 * bp(nz(r, 0.08), 200, 2200) * env(0.08, 0.0005, 8)), 2)
def pickup_xp():
    return 0.5 * (sweep(520, 780, 0.11, "sine", -2) + 0.25 * sweep(1040, 1560, 0.11, "sine", -2)) * env(0.11, 0.004, 4)
def chime(freqs, step, ring, seed, rt=0.6, wet=0.25, g=0.5):
    d = step * len(freqs) + ring
    y = mix(*[at(g * (tone(f, ring) + 0.25 * tone(f * 2, ring)) * env(ring, 0.006, 5), i * step, d) for i, f in enumerate(freqs)])
    return reverb(y, rt, wet, 2000, seed)
def level_up(): return chime((392, 494, 587, 784), 0.1, 0.45, 703)
def multi_kill(): return chime((392, 494, 587, 784, 988), 0.1, 0.4, 704, 0.5, 0.2)
def wave_start():
    r = R(705); d = 2.4; x = t(d)
    def hit(o):
        drum = drive(mix(0.9 * sweep(100, 38, 0.9, "sine", 3.5) * env(0.9, 0.002, 4), 0.5 * lp(nz(r, 0.3), 260) * env(0.3, 0.001, 6)), 2)
        hx = t(1.3); m = np.clip(hx / 0.8, 0, 1)
        saws = osc(np.full(len(hx), 73.4)) + 0.8 * osc(np.full(len(hx), 74.1)) + 0.6 * osc(np.full(len(hx), 110.0))
        horn = ((1 - m) * lp(saws, 400) + m * lp(saws, 1000)) * np.minimum(1, hx / 0.25) * np.exp(-2.2 * hx / 1.3)
        return at(drum, o, d) + at(0.55 * horn, o, d)
    return reverb(drive(mix(hit(0.0), 0.8 * hit(0.9)), 1.5), 1.4, 0.3, 1400, 706)


def roll(seed, scrape_cut, thud_f):
    r = R(seed); d = 0.45
    sc = 0.55 * bp(nz(r, 0.34), 300, scrape_cut) * np.minimum(1, t(0.34) / 0.04) * np.exp(-3.0 * t(0.34) / 0.34)
    sc = sc * (0.6 + 0.4 * np.abs(lp(nz(r, 0.34), 40)) / 0.15).clip(0, 1.2)
    grit = mix(*[at(0.5 * grain(r, 0.01, 2600, 0.8), o, d) for o in np.sort(r.uniform(0.02, 0.3, 9))])
    thud = mix(0.95 * sweep(thud_f, 45, 0.16, "sine", 4) * env(0.16, 0.002, 6), 0.4 * lp(nz(r, 0.08), 400) * env(0.08, 0.001, 8))
    return reverb(drive(mix(sc, grit, at(thud, 0.27, d)), 1.6), 0.2, 0.15, 1300, seed + 1)[:int(SR * d)]
def jump_start(seed, rumble_f, hiss_hi):
    r = R(seed); d = 0.6; x = t(d)
    burst = np.minimum(1, x / 0.015) * np.exp(-3.2 * x / d)
    hiss = 0.8 * bp(nz(r, d), 900, hiss_hi) * burst
    rumble = 0.9 * sweep(rumble_f * 1.5, rumble_f, d, "saw", 2.5)
    rumble = lp(rumble, 180) * np.minimum(1, x / 0.05) * np.exp(-2.4 * x / d)
    ignite = 0.7 * lp(nz(r, 0.05), 500) * env(0.05, 0.0005, 6)
    return reverb(drive(mix(hiss, rumble, ignite), 1.8), 0.35, 0.18, 1500, seed + 1)[:int(SR * d)]
def jump_land(seed, thud_f, puff_cut):
    r = R(seed); d = 0.35
    thud = 0.95 * sweep(thud_f, 42, 0.2, "sine", 4) * env(0.2, 0.001, 6)
    dirt = 0.8 * lp(nz(r, 0.12), 1500) * env(0.12, 0.0005, 7)
    crunch = mix(*[at(0.4 * grain(r, 0.008, 2400, 0.7), o, d) for o in (0.012, 0.035, 0.06)])
    puff = 0.4 * bp(nz(r, 0.2), 700, puff_cut) * np.minimum(1, t(0.2) / 0.02) * np.exp(-5 * t(0.2) / 0.2)
    return reverb(drive(mix(thud, dirt, crunch, at(puff, 0.03, d)), 1.7), 0.18, 0.15, 1300, seed + 1)[:int(SR * d)]
def jump_ready(seed, f):
    r = R(seed); d = 0.25
    click = 0.5 * bp(nz(r, 0.012), 500, 2200) * env(0.012, 0.0003, 8)
    body = 0.5 * sweep(f * 0.7, f * 0.6, 0.05) * env(0.05, 0.001, 7)
    ring = 0.35 * (tone(f, 0.18) + 0.3 * tone(f * 1.5, 0.18)) * env(0.18, 0.004, 6)
    return reverb(drive(mix(click, body, at(ring, 0.045, d)), 1.3), 0.12, 0.12, 1200, seed + 1)[:int(SR * d)]


# ---------- skills ----------
def shockwave(seed, f0, rush_hi):
    r = R(seed); d = 0.9
    thump = 1.0 * sweep(f0, 30, 0.5, "sine", 4) * env(0.5, 0.001, 4.5)
    crack = 0.6 * lp(nz(r, 0.05), 900) * env(0.05, 0.0005, 7)
    rush = 0.8 * bp(nz(r, 0.7), 150, rush_hi) * np.minimum(1, t(0.7) / 0.05) * np.exp(-4.0 * t(0.7) / 0.7)
    return reverb(drive(mix(thump, crack, at(rush, 0.02, d)), 2.2), 0.6, 0.25, 1400, seed + 1)[:int(SR * d)]
def echo_deploy(seed, f0, trem):
    r = R(seed); d = 0.8; x = t(d)
    ph = sweep(f0, f0 * 2.2, d, "sine", -1.5) + 0.7 * sweep(f0 * 1.007, f0 * 2.21, d, "sine", -1.5)
    ph = ph * (0.65 + 0.35 * np.sin(2 * np.pi * trem * x)) * np.minimum(1, x / 0.08) * np.exp(-2.4 * x / d)
    air = 0.3 * bp(nz(r, d), 600, 3200) * np.sin(np.pi * x / d) ** 2
    low = 0.35 * sweep(90, 60, 0.3, "sine", 3) * env(0.3, 0.01, 5)
    return reverb(drive(mix(0.5 * ph, air, low), 1.3), 0.7, 0.3, 2400, seed + 1)[:int(SR * d)]
def echo_blast(seed, pitch):
    r = R(seed); d = 0.5
    pop = hp(nz(r, 0.012), 1500 * pitch) * env(0.012, 0.0002, 5)
    zap = 0.7 * sweep(1300 * pitch, 110, 0.14, "saw", 6) * env(0.14, 0.0005, 7)
    crackle = mix(*[at(0.6 * grain(r, 0.005, 3000, 0.9), o, d) for o in np.sort(r.uniform(0.01, 0.2, 8))])
    body = 0.9 * sweep(130, 45, 0.25, "sine", 4) * env(0.25, 0.001, 6)
    return reverb(drive(mix(0.8 * pop, lp(zap, 2400), crackle, body), 2.0), 0.3, 0.2, 1800, seed + 1)[:int(SR * d)]
def siege_servo(seed, rising, d):
    r = R(seed); x = t(d)
    f = glide(110, 190, d, 1.2) if rising else glide(190, 85, d, 1.2)
    servo = lp(osc(f) + 0.5 * osc(f * 2.02), 700) * np.minimum(1, x / 0.03) * np.exp(-2.0 * x / d)
    return servo + 0.2 * bp(nz(r, d), 300, 1500) * np.exp(-3 * x / d)
def siege_plant(seed, pitch):
    r = R(seed); d = 0.7
    clamp = mix(0.9 * sweep(140 * pitch, 48, 0.18, "sine", 4) * env(0.18, 0.001, 6),
                0.6 * bp(nz(r, 0.03), 700, 2400) * env(0.03, 0.0004, 8))
    lock = mix(0.7 * bp(nz(r, 0.02), 900, 3000) * env(0.02, 0.0003, 8), 0.5 * tone(95 * pitch, 0.1) * env(0.1, 0.002, 6))
    y = mix(clamp, at(0.55 * siege_servo(seed + 3, False, 0.35), 0.05, d), at(lock, 0.42, d))
    return reverb(drive(y, 1.8), 0.25, 0.15, 1300, seed + 1)[:int(SR * d)]
def siege_unplant(seed, pitch):
    r = R(seed); d = 0.55
    release = mix(0.8 * bp(nz(r, 0.025), 800, 2800) * env(0.025, 0.0003, 8), 0.5 * sweep(110 * pitch, 60, 0.1) * env(0.1, 0.001, 6))
    y = mix(release, at(0.5 * siege_servo(seed + 3, True, 0.32), 0.04, d), at(0.7 * sweep(120, 45, 0.15, "sine", 4) * env(0.15, 0.001, 6), 0.34, d))
    return reverb(drive(y, 1.6), 0.2, 0.12, 1300, seed + 1)[:int(SR * d)]
def brace_ready(seed, f):
    r = R(seed); d = 0.3
    click = 0.7 * bp(nz(r, 0.012), 500, 2000) * env(0.012, 0.0002, 8)
    thud = 0.8 * sweep(f, f * 0.55, 0.08, "sine", 4) * env(0.08, 0.001, 7)
    ring = 0.3 * lp(tone(f * 1.5, 0.2, "saw"), 500) * env(0.2, 0.004, 6)
    return reverb(drive(mix(click, thud, at(ring, 0.03, d)), 1.5), 0.15, 0.12, 1100, seed + 1)[:int(SR * d)]
def perfect_dodge(seed, f0):
    r = R(seed); d = 1.1; x = t(d)
    whoosh = 0.8 * bp(nz(r, d), 250, 2600) * np.minimum(1, x / 0.06) * np.exp(-3.0 * x / d)
    drop = 0.6 * lp(sweep(f0, f0 * 0.12, d, "saw", 2.2), 900) * np.minimum(1, x / 0.04) * np.exp(-2.4 * x / d)
    sub = 0.7 * sweep(70, 32, d, "sine", 2.5) * np.exp(-2.0 * x / d)
    return reverb(drive(mix(whoosh, drop, sub), 1.7), 0.5, 0.25, 1500, seed + 1)[:int(SR * d)]
def last_breath(seed, f):
    r = R(seed); d = 1.2
    beat = lambda: mix(1.0 * sweep(f, 38, 0.14, "sine", 4) * env(0.14, 0.001, 6), 0.4 * lp(nz(r, 0.04), 300) * env(0.04, 0.0005, 7))
    gx = t(0.5)
    gasp = 0.7 * form(lp(nz(r, 0.5), 1600), (500, 1100)) * np.sin(np.pi * gx / 0.5) ** 1.5
    y = mix(beat(), at(0.8 * beat(), 0.23, d), at(gasp, 0.55, d))
    return reverb(drive(y, 1.5), 0.5, 0.25, 1400, seed + 1)[:int(SR * d)]
def sixth_sense(seed, f):
    d = 1.0; x = t(d)
    swell = np.sin(np.pi * np.minimum(1, x / 0.9)) ** 2
    y = 0.8 * tone(f, d) * swell + 0.4 * lp(tone(f * 2.01, d, "saw"), 300) * swell
    y = y * (0.7 + 0.3 * np.sin(2 * np.pi * 6 * x))
    return reverb(drive(0.7 * y, 1.4), 0.6, 0.3, 1200, seed + 1)[:int(SR * d)]
def flicker_roll(seed, lo, hi):
    r = R(seed); d = 0.2; x = t(d)
    cut = 0.9 * bp(nz(r, d), lo, hi) * np.minimum(1, x / 0.015) * np.exp(-9 * x / d)
    tap = 0.5 * sweep(150, 70, 0.05) * env(0.05, 0.001, 7)
    return drive(mix(cut, tap), 1.4)[:int(SR * d)]
def dancer_shot(seed, f):
    r = R(seed); d = 0.18
    spark = 0.7 * lp(sweep(f * 1.8, f, 0.1, "saw", 6), 3600) * env(0.1, 0.0005, 7)
    ping = 0.4 * tone(f * 2.5, 0.12) * env(0.12, 0.001, 7)
    crack = 0.4 * hp(nz(r, 0.006), 2200) * env(0.006, 0.0002, 5)
    return drive(mix(spark, at(ping, 0.01, d), crack), 1.3)[:int(SR * d)]
def blitz_punch(seed, f):
    r = R(seed); d = 0.4
    punch = 1.0 * sweep(f, 42, 0.2, "sine", 4) * env(0.2, 0.001, 6)
    crack = 0.6 * hp(nz(r, 0.012), 1200) * env(0.012, 0.0002, 6)
    dirt = 0.7 * lp(nz(r, 0.1), 1200) * env(0.1, 0.0005, 7)
    return reverb(drive(mix(punch, crack, dirt), 2.0), 0.2, 0.15, 1300, seed + 1)[:int(SR * d)]


SOUNDS = {
    "blaster_shot_01": lambda: blaster(401, 1400, 180, 5000, 90, 1.0),
    "blaster_shot_02": lambda: blaster(402, 1250, 150, 5200, 95, 0.9),
    "blaster_shot_03": lambda: blaster(403, 1450, 190, 4400, 85, 1.05),
    "blaster_shot_04": lambda: blaster(404, 1350, 170, 4800, 100, 0.97),
}
for i, (sd, pt) in enumerate(((201, 1.0), (202, 0.93), (203, 1.08)), 1):
    SOUNDS[f"player_step_{i:02d}"] = lambda sd=sd, pt=pt: player_step(sd, pt)
    SOUNDS[f"crawler_step_{i:02d}"] = lambda sd=sd, pt=pt: crawler_step(sd + 50, pt)
for i, sd in enumerate((211, 212), 1):
    SOUNDS[f"ui_card_slam_{i:02d}"] = lambda sd=sd: ui_card_slam(sd)
for i, (sd, sc, th) in enumerate(((801, 2400, 110), (802, 2000, 95), (803, 2800, 125)), 1):
    SOUNDS[f"roll_{i:02d}"] = lambda sd=sd, sc=sc, th=th: roll(sd, sc, th)
for i, (sd, rf, hh) in enumerate(((811, 62, 4200), (812, 55, 3600), (813, 70, 4600)), 1):
    SOUNDS[f"jump_start_{i:02d}"] = lambda sd=sd, rf=rf, hh=hh: jump_start(sd, rf, hh)
for i, (sd, tf, pc) in enumerate(((821, 120, 2800), (822, 100, 2400), (823, 135, 3200)), 1):
    SOUNDS[f"jump_land_{i:02d}"] = lambda sd=sd, tf=tf, pc=pc: jump_land(sd, tf, pc)
for i, (sd, fr) in enumerate(((831, 330), (832, 290), (833, 370)), 1):
    SOUNDS[f"jump_ready_{i:02d}"] = lambda sd=sd, fr=fr: jump_ready(sd, fr)
for fn in (shotgun_blast, laser_beam_loop, rocket_launch, explosion, weapon_switch, weapon_overheat, weapon_ready,
           alien_hit, alien_death, alien_attack, burrow_rumble,
           boss_roar, boss_stomp, boss_step, boss_spit, boss_death,
           player_hurt, player_death, game_over, low_hp_heartbeat_loop,
           barricade_hit, barricade_break, crystal_shatter, crate_hit, crate_break, barrel_hit, barrel_break, jump_whoosh, land_thud, ambience_alien_planet,
           ui_click, ui_confirm, ui_back, ui_pause, pickup_xp, level_up, multi_kill, wave_start):
    SOUNDS[fn.__name__] = fn

SKILL_VARIANTS = {
    "shockwave": (shockwave, ((901, 110, 2600), (902, 95, 2200), (903, 125, 3000))),
    "echo_deploy": (echo_deploy, ((911, 330, 13), (912, 290, 11), (913, 370, 15))),
    "echo_blast": (echo_blast, ((921, 1.0), (922, 0.9), (923, 1.12))),
    "siege_plant": (siege_plant, ((931, 1.0), (932, 0.9), (933, 1.1))),
    "siege_unplant": (siege_unplant, ((941, 1.0), (942, 0.9), (943, 1.1))),
    "brace_ready": (brace_ready, ((951, 105), (952, 92), (953, 118))),
    "perfect_dodge": (perfect_dodge, ((961, 900), (962, 780), (963, 1020))),
    "last_breath": (last_breath, ((971, 75), (972, 66), (973, 84))),
    "sixth_sense": (sixth_sense, ((981, 58), (982, 52), (983, 64))),
    "flicker_roll": (flicker_roll, ((991, 1400, 5200), (992, 1200, 4600), (993, 1600, 5600))),
    "dancer_shot": (dancer_shot, ((1001, 1500), (1002, 1350), (1003, 1650))),
    "blitz_punch": (blitz_punch, ((1011, 150), (1012, 130), (1013, 170))),
}
for skill_name, (skill_fn, skill_args) in SKILL_VARIANTS.items():
    for i, args in enumerate(skill_args, 1):
        SOUNDS[f"{skill_name}_{i:02d}"] = lambda fn=skill_fn, args=args: fn(*args)

CUTOFF = {"crystal_shatter": 7000, "blaster": 6000}
GAIN = {"crawler_step": 0.5, "pickup_xp": 0.7, "ui_click": 0.7}


def render(name, x):
    loop = name.endswith("_loop") or name.startswith("ambience")
    if not loop:
        x = hp(lp(x, next((v for k, v in CUTOFF.items() if name.startswith(k)), 5000)), 25)
    x = 0.89 * x / (np.max(np.abs(x)) or 1.0) * next((v for k, v in GAIN.items() if name.startswith(k)), 1.0)
    if not loop:
        n = min(len(x), int(0.02 * SR)); x[-n:] *= np.linspace(1, 0, n)
    return (x * 32767).astype(np.int16)


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else "."
    os.makedirs(out, exist_ok=True)
    for name, fn in SOUNDS.items():
        data = render(name, fn())
        assert len(data) > 0 and np.abs(data.astype(int)).max() <= 32767, name
        wavfile.write(os.path.join(out, name + ".wav"), SR, data)
        print(f"{name}.wav  {len(data) / SR:.2f}s")
