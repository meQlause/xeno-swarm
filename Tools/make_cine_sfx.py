import sys, os
import numpy as np
import soundfile as sf
from scipy.signal import sosfilt
from scipy.ndimage import minimum_filter1d, uniform_filter1d
import make_sfx as m

SR = 48000
m.SR = SR
FILE_PEAK = 0.708
DURATION = 63.0


def seconds(d): return int(SR * d)
def put(buf, x, i):
    j = min(len(buf), i + len(x))
    if j > i: buf[i:j] += x[:j - i]
def fit(x, d):
    n = seconds(d); out = np.zeros(n); out[:min(n, len(x))] = x[:n]; return out
def unit(x): return x / (np.std(x) + 1e-9)
def cn(r, d, lo, hi): return unit(m.pfilt(m.pfilt(r.standard_normal(seconds(d)), hi), lo, "hp"))
def slow(r, d, f): return unit(m.lp(r.standard_normal(seconds(d)), f))
def fades(x, fi, fo):
    n = len(x); a = min(n, seconds(fi)); b = min(n, seconds(fo))
    if a: x[:a] *= np.linspace(0, 1, a) ** 1.5
    if b: x[-b:] *= np.linspace(1, 0, b) ** 1.5
    return x
def hann(d): return np.hanning(seconds(d))
def pair(f):
    def g(*a): return np.stack([f(*a, ch=0), f(*a, ch=1)], 1)
    g.__name__ = f.__name__
    return g
def delay(x, d): return np.concatenate([np.zeros(seconds(d)), x])[:len(x)]


def burst(r, d, lo, hi, k):
    return cn(r, d, lo, hi) * np.exp(-k * np.arange(seconds(d)) / seconds(d))


def drops(r, d, rate, flo, fhi, decay, amp):
    buf = np.zeros(seconds(d)); length = seconds(0.03); k = np.arange(length) / SR
    for i in r.integers(0, len(buf), int(rate * d)):
        f = r.uniform(flo, fhi)
        g = amp * r.lognormal(0, 0.7) * np.sin(2 * np.pi * f * k + r.uniform(0, 6.28)) * np.exp(-decay * k)
        g[:seconds(0.002)] += 0.8 * amp * r.uniform(-1, 1, seconds(0.002))
        put(buf, g, i)
    return buf


def rain_core(r, d, density, cut):
    hiss = 0.32 * cn(r, d, 1500, 9000) * (1 + 0.12 * slow(r, d, 0.5))
    body = 0.3 * cn(r, d, 200, 1200)
    small = drops(r, d, 260 * density, 1800, 5500, 220, 0.9)
    large = drops(r, d, 9 * density, 500, 1400, 90, 2.4)
    return m.pfilt(hiss + body + small + large, cut)


@pair
def rain_canopy(d, ch): return rain_core(m.R(1100 + ch), d, 1.0, 9500)
@pair
def rain_muffled(d, ch): return m.pfilt(rain_core(m.R(1120 + ch), d, 0.8, 1000), 800, "lp", 1)
@pair
def rain_faint(d, ch): return 0.6 * rain_core(m.R(1140 + ch), d, 0.4, 2200)


@pair
def static_swell(d, ch):
    r = m.R(1200 + ch); x = m.t(d)
    swell = np.sin(np.pi * np.clip(x / d, 0, 1)) ** 2
    crackle = m.hp(drops(r, d, 40, 1500, 5000, 300, 1.5), 800)
    return (0.9 * cn(r, d, 400, 7000) + 0.5 * crackle) * swell * (0.7 + 0.3 * slow(r, d, 12))


def broken_digital(d):
    r = m.R(1210); out = np.zeros(seconds(d)); pos = 0.0
    while pos < d - 0.06:
        length = r.uniform(0.025, 0.09)
        f = float(r.choice([620, 940, 1380, 1760, 2310, 3100]))
        seg = m.tone(f, length, "square") * np.hanning(seconds(length)) ** 0.3
        seg = np.repeat(seg[::5], 5)[:len(seg)]
        if r.random() < 0.3: seg = 0.6 * m.lp(r.uniform(-1, 1, len(seg)), 5000)
        put(out, np.round(seg * 4) / 4, seconds(pos))
        pos += length + r.uniform(0.01, 0.07)
    return m.lp(out, 5500) * (0.5 + 0.5 * (r.random(len(out)) > 0.02))


def radio_click(d):
    r = m.R(1220)
    tick = 0.9 * m.hp(m.nz(r, 0.006), 900) * m.env(0.006, 0.0002, 5)
    thump = 0.8 * m.sweep(180, 70, 0.05, "sine", 4) * m.env(0.05, 0.001, 7)
    tail = 0.25 * m.bp(m.nz(r, 0.09), 1500, 5000) * m.env(0.09, 0.001, 5)
    return fit(m.mix(tick, thump, m.at(tail, 0.004, 0.2)), d)


@pair
def storm_wind(d, ch):
    r = m.R(1300 + ch); x = m.t(d)
    gust = np.clip(0.55 + 0.4 * slow(r, d, 0.45), 0.15, 1.3)
    low = cn(r, d, 70, 500)
    high = cn(r, d, 300, 2800) * gust ** 2
    howl = 0.25 * cn(r, d, 520, 760) * (0.5 + 0.5 * np.sin(2 * np.pi * 0.31 * x + ch))
    return (low * gust + 0.55 * high + howl) * np.minimum(1, x / 0.35)


@pair
def thunder_distant(d, ch):
    r = m.R(1310 + ch); x = m.t(d); env = np.zeros(len(x))
    for off, amp in zip(np.sort(r.uniform(0.0, 2.2, 7)), r.uniform(0.4, 1.0, 7)):
        s = np.maximum(0, x - off)
        env += amp * np.minimum(1, s / 0.25) * np.exp(-1.3 * s) * (x >= off)
    rumble = cn(r, d, 25, 260) * env * (0.7 + 0.3 * slow(r, d, 8))
    sub = 0.5 * m.tone(44, d) * env
    return fades(m.drive(rumble + sub, 1.5), 0.3, 1.2)


def engine_far(d):
    x = m.t(d); u = x / d; s = 3 * u ** 2 - 2 * u ** 3
    f = 58 * (1.22 - 0.44 * s); near = np.exp(-((u - 0.45) / 0.28) ** 2)
    core = m.lp(m.osc(f, "saw"), 420) + 0.5 * m.lp(m.osc(f * 2.01, "saw"), 900) * near
    r = m.R(1320); air = 0.4 * cn(r, d, 80, 400) * near
    y = fades(m.drive(core * (0.2 + near) + air, 1.4), 0.5, 0.6)
    y = m.reverb(y, 1.0, 0.35, 1200, 1321)[:len(x)]
    th = np.pi / 4 * (1 + 0.9 * (2 * s - 1))
    return np.stack([y * np.cos(th), y * np.sin(th)], 1)


def engine_hum(d, strain=0.0):
    r = m.R(1330); x = m.t(d)
    f0 = 46 * (1 + 0.004 * np.sin(2 * np.pi * 0.7 * x)) * (1 + 0.12 * strain * (x / d) ** 2)
    amps = (0.3, 0.8, 0.8, 0.6, 0.4)
    core = sum(a * m.osc(f0 * (i + 1), "sine") for i, a in enumerate(amps))
    buzz = 0.3 * m.lp(m.osc(f0 * 2, "saw"), 500)
    air = 0.25 * cn(r, d, 80, 350)
    flutter = 0.92 + 0.08 * np.sin(2 * np.pi * (3.1 + 3 * strain) * x) + 0.06 * strain * slow(r, d, 9)
    return fades(m.drive((core + buzz + air) * flutter, 1.3), 0.5, 0.5)


def engine_hum_strain(d): return engine_hum(d, 1.0)


def creak(r, d, f0):
    x = m.t(d)
    saw = r.standard_normal(len(x)) * (0.5 + 0.5 * np.abs(slow(r, d, 2)) ** 0.7)
    return m.form(saw, (500, 820, 1500)) * np.hanning(len(x)) ** 2


def creak_series(d, seed, events):
    r = m.R(seed); out = np.zeros(seconds(d))
    for off, dur, f0, amp in events:
        put(out, amp * creak(r, dur, f0), seconds(off))
    return m.reverb(out, 0.5, 0.2, 1500, seed + 1)[:len(out)]


def frame_creaks(d): return creak_series(d, 1340, ((1.1, 0.8, 130, 1.0), (3.4, 0.5, 170, 0.6), (4.1, 0.9, 110, 0.9),
                                                   (7.0, 0.6, 150, 0.5), (8.3, 0.7, 125, 0.45)))
def frame_creaks_late(d): return creak_series(d, 1350, ((0.3, 1.0, 100, 0.8), (1.5, 0.8, 115, 1.0), (2.6, 0.9, 90, 1.2)))


def instrument_beeps(d):
    out = np.zeros(seconds(d))
    for off, f in ((0.6, 1320), (2.4, 990), (2.58, 1320), (5.0, 990), (7.3, 1320), (7.5, 1320)):
        put(out, 0.5 * m.tone(f, 0.07) * np.hanning(seconds(0.07)), seconds(off))
    return m.reverb(m.lp(out, 2400), 0.3, 0.15, 2000, 1360)[:len(out)]


def glove_rustle(d):
    r = m.R(1370); out = 0.5 * cn(r, d, 250, 1200) * np.sin(np.pi * m.t(d) / d) ** 2 * slow(r, d, 6).clip(-1, 1) ** 2
    for off in np.sort(r.uniform(0.1, d - 0.1, 22)):
        n = r.uniform(0.01, 0.045)
        put(out, 0.5 * burst(r, n, 2000, 6500, 4) * r.uniform(0.3, 1.0), seconds(off))
    return m.lp(out, 6500)


def breath_phase(r, d, peak, shape):
    u = np.linspace(0, 1, seconds(d)); e = u ** shape * (1 - u) ** (3 - shape)
    y = cn(r, d, 350, 2400) * e / e.max()
    return y + 0.5 * delay(y, 0.004) + 0.3 * delay(y, 0.009)


def helmet_breath(d):
    r = m.R(1380); out = np.zeros(seconds(d))
    put(out, 0.6 * breath_phase(r, 0.8, 1, 1.4), seconds(0.15))
    put(out, 0.5 * breath_phase(r, 0.95, 1, 0.9), seconds(1.15))
    return m.lp(m.reverb(out, 0.12, 0.3, 1500, 1381)[:len(out)], 2600)


def harness_creak(d):
    r = m.R(1390); out = np.zeros(seconds(d))
    put(out, 0.7 * creak(r, 0.6, 200), seconds(0.1))
    put(out, 0.5 * m.bp(m.nz(r, 0.02), 1200, 3500) * m.env(0.02, 0.0003, 8), seconds(0.85))
    return m.lp(out, 3500)


@pair
def radio_display_static(d, ch):
    r = m.R(1400 + ch); x = m.t(d); n = len(x)
    fade = (0.5 + 0.5 * np.sin(2 * np.pi * x / 2.7 - 1.2)) ** 2
    beacon = m.tone(880, d) * (0.6 + 0.4 * np.sign(np.sin(2 * np.pi * 7 * x)))
    sig = m.bp(beacon * (1 + 0.1 * slow(m.R(1410), d, 30)), 600, 2500) * fade
    static = cn(r, d, 300, 6500) * (0.45 + 0.2 * slow(r, d, 5)) * (1 - 0.5 * fade)
    y = static + 1.2 * sig + 0.4 * m.hp(drops(r, d, 30, 1200, 4500, 260, 1.5), 800)
    gate = np.ones(n); gr = m.R(1411)
    for off in np.sort(gr.uniform(0.2, d - 0.3, 9)):
        a = seconds(off); gate[a:a + seconds(gr.uniform(0.03, 0.14))] = 0
    return y * uniform_filter1d(gate, seconds(0.002))


def lightning_crack(d):
    r = m.R(1500)
    snap = 1.4 * m.hp(m.nz(r, 0.012), 700) * m.env(0.012, 0.0001, 4)
    tear = 0.9 * burst(r, 0.4, 1200, 9000, 6) * (r.random(seconds(0.4)) > 0.4)
    rip = 0.7 * burst(r, 0.3, 400, 3000, 5)
    body = 0.9 * m.sweep(150, 50, 0.2, "sine", 4) * m.env(0.2, 0.001, 6)
    y = m.drive(m.mix(snap, tear, rip, body), 2.5)
    return fit(m.reverb(y, 0.8, 0.18, 4000, 1501), d)


def thunder_boom(d):
    r = m.R(1510); x = m.t(d)
    sub = cn(r, d, 14, 40) * np.exp(-2.4 * x)
    body = cn(r, d, 150, 900) * np.exp(-2.8 * x)
    mids = 0.5 * cn(r, d, 150, 900) * np.exp(-4.0 * x)
    y = m.drive(m.mix(1.0 * sub * np.minimum(1, x / 0.02), 0.9 * body, mids), 2.4)
    return fades(m.reverb(y, 1.2, 0.25, 900, 1511)[:len(x)], 0.003, 0.7)


def suit_movement(d):
    r = m.R(1520); out = np.zeros(seconds(d))
    for off, amp in ((0.05, 1.0), (0.33, 0.8), (0.62, 1.0), (0.95, 0.7), (1.25, 0.6)):
        n = r.uniform(0.1, 0.18)
        put(out, amp * cn(r, n, 300, 3500) * np.hanning(seconds(n)) * 0.7, seconds(off))
    rasp = cn(r, 0.18, 1000, 5000) * (0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 220 * m.t(0.18))))
    put(out, 0.35 * rasp * np.hanning(seconds(0.18)), seconds(0.5))
    for off in (0.06, 1.0): put(out, 0.8 * m.sweep(110, 60, 0.08, "sine", 4) * m.env(0.08, 0.002, 6), seconds(off))
    return m.lp(out, 5500)


def breath_held(d):
    r = m.R(1530); out = np.zeros(seconds(d))
    gasp = cn(r, 0.35, 400, 2600) * (m.t(0.35) / 0.35) ** 0.7 * np.exp(-6 * np.maximum(0, m.t(0.35) - 0.25))
    put(out, 0.6 * gasp, seconds(0.05))
    for off in (0.6, 0.88): put(out, 0.35 * m.sweep(70, 45, 0.12, "sine", 4) * m.env(0.12, 0.003, 6), seconds(off))
    return m.lp(m.reverb(out, 0.12, 0.25, 1500, 1531)[:len(out)], 2600)


def creature_roar_sub(d):
    r = m.R(1600); x = m.t(d)
    f = 31 + 9 * np.sin(np.pi * x / d) + 1.5 * np.sin(2 * np.pi * 0.9 * x)
    rate = 6 + 5 * x / d
    growl = 0.55 + 0.45 * np.sin(2 * np.pi * np.cumsum(rate) / SR)
    sub = m.osc(f, "sine") * growl
    harm = m.drive(3 * m.osc(f, "sine"), 5)
    mid = m.form(harm, (110, 220, 330)) * growl + 0.3 * cn(r, d, 150, 700) * growl
    env = (1 - np.exp(-x / 0.9)) * np.exp(-1.1 * np.maximum(0, x - 1.4))
    y = m.drive(m.mix(0.6 * sub * env, 0.75 * mid * env), 1.6)
    return m.reverb(y, 2.0, 0.3, 700, 1601)[:len(x)]


@pair
def wind_wave(d, ch):
    r = m.R(1610 + ch); u = np.linspace(0, 1, seconds(d)); env = np.sin(np.pi * u) ** 2
    return (cn(r, d, 60, 400) + u * 0.8 * cn(r, d, 500, 2200)) * env


def hull_groan(d):
    r = m.R(1620); x = m.t(d)
    f = m.glide(62, 48, d, 1.0) * (1 + 0.02 * np.sin(2 * np.pi * 4 * x))
    stack = sum(a * m.osc(f * p, "saw") for a, p in ((1, 1), (0.6, 1.5), (0.5, 2.28), (0.35, 3.1)))
    ring = m.form(stack, (180, 420, 760, 1300)) + 0.4 * m.lp(stack, 200)
    rough = 0.65 + 0.35 * np.sign(np.sin(2 * np.pi * 22 * x)) * slow(r, d, 30).clip(-1, 1)
    y = m.drive(ring * rough * np.sin(np.pi * x / d) ** 1.5, 1.8)
    return m.reverb(y, 1.5, 0.3, 1200, 1621)[:len(x)]


def gated(sig, d, on, off):
    x = m.t(d); gate = ((x % (on + off)) < on).astype(float)
    return sig * m.lp(gate, 160)


def alarm_primary(d): return m.reverb(gated(m.lp(m.tone(880, d, "square"), 3500), d, 0.2, 0.2), 0.3, 0.15, 2500, 1630)[:seconds(d)]
def alarm_siren(d):
    f = 650 + 250 * np.sin(2 * np.pi * 0.9 * m.t(d))
    return m.reverb(m.lp(m.osc(f, "saw"), 2200), 0.3, 0.15, 2000, 1631)[:seconds(d)]
def alarm_klaxon(d):
    sig = m.lp(m.tone(311, d, "square") + m.tone(330, d, "square"), 1400)
    return m.reverb(gated(sig, d, 0.5, 0.15), 0.3, 0.15, 1500, 1632)[:seconds(d)]


def metal_impact(d):
    r = m.R(1700); x = m.t(d)
    hit = m.mix(1.6 * cn(r, 0.015, 100, 9000) * m.env(0.015, 0.00005, 5), 1.4 * cn(r, 0.01, 2000, 8000) * m.env(0.01, 0.00005, 3))
    slam = 1.0 * cn(r, 0.08, 300, 6000) * m.env(0.08, 0.0001, 6)
    thump = 1.1 * cn(r, 0.5, 14, 40) * m.env(0.5, 0.001, 4)
    rings = sum(r.uniform(0.5, 1) * m.tone(f, d) * np.exp(-r.uniform(2, 7) * x)
                for f in (1130, 1840, 2760))
    debris = np.zeros(len(x))
    for off in r.uniform(0.05, 1.0, 25): put(debris, 0.3 * burst(r, 0.02, 500, 4000, 5), seconds(off))
    y = m.drive(m.mix(m.at(hit, 0, d), slam, thump, 0.35 * rings, debris), 2.6)
    return fades(m.reverb(y, 0.6, 0.25, 3000, 1701)[:len(x)], 0.002, 0.3)


def glass_crack(d):
    r = m.R(1710); out = np.zeros(seconds(d))
    put(out, 1.0 * m.hp(m.nz(r, 0.01), 1500) * m.env(0.01, 0.0001, 4), 0)
    for u in np.sort(r.random(55)) ** 1.7:
        n = 0.025; k = m.t(n); f = r.uniform(2500, 6000)
        put(out, r.uniform(0.3, 0.9) * (0.6 * np.sin(2 * np.pi * f * k) + burst(r, n, 2000, 8000, 5)) * np.exp(-90 * k), seconds(u * d * 0.85))
    zip_ = cn(r, 0.7, 1500, 6500) * (0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 60 * m.t(0.7)))) * m.env(0.7, 0.05, 3)
    put(out, 0.4 * zip_, seconds(0.1))
    return m.lp(out, 8500)


def engine_scream_die(d):
    r = m.R(1720); x = m.t(d)
    up = np.clip(x / 1.4, 0, 1); down = np.clip((x - 1.8) / 1.9, 0, 1)
    f = (110 + 410 * up ** 1.5) * (1 - 0.93 * down ** 0.8) * (1 + 0.02 * np.sin(2 * np.pi * 12 * x))
    sig = m.lp(m.osc(f, "saw") + 0.6 * m.osc(f * 1.5, "square"), 3500) + 0.4 * cn(r, d, 200, 2500) * up
    amp = (0.3 + 0.7 * up) * (1 - down) ** 1.3
    spt = np.where(down > 0, (r.random(len(x)) > 0.5 * down).astype(float), 1.0)
    y = m.drive(sig * amp * uniform_filter1d(spt, seconds(0.02)), 2.5)
    return m.reverb(y, 0.4, 0.15, 2500, 1721)[:len(x)]


def metal_tear(d):
    r = m.R(1730); x = m.t(d); rate = 25 + 65 * slow(r, d, 2).clip(-1, 1) ** 2
    pulse = 0.4 + 0.6 * np.abs(np.sin(np.pi * np.cumsum(rate) / SR))
    rip = cn(r, d, 500, 3500) * pulse * np.sin(np.pi * x / d) ** 0.6
    groan = 0.6 * m.form(m.osc(m.glide(120, 70, d, 1.5), "saw"), (300, 700)) * np.hanning(len(x))
    return m.drive(rip + groan, 2.4)


@pair
def wind_rush(d, ch):
    r = m.R(1740 + ch); x = m.t(d)
    buffet = 0.75 + 0.25 * np.sin(2 * np.pi * 9 * x + ch)
    return cn(r, d, 100, 3500) * buffet * np.minimum(1, x / 0.4)


@pair
def crater_wind(d, ch):
    r = m.R(1900 + ch)
    gust = 0.75 + 0.25 * slow(r, d, 0.2)
    return (cn(r, d, 60, 600) * gust + 0.2 * cn(r, d, 600, 1800) * gust ** 2) * np.minimum(1, m.t(d) / 1.2)


@pair
def fire_crackle(d, ch):
    r = m.R(1910 + ch); out = 0.12 * cn(r, d, 100, 700)
    for off in r.uniform(0, d - 0.05, int(9 * d)):
        n = r.uniform(0.004, 0.018)
        put(out, r.lognormal(-0.3, 0.7) * 0.5 * burst(r, n, 700, 4000, 5), seconds(off))
    for off in r.uniform(0, d - 0.1, int(0.6 * d)):
        put(out, 0.5 * m.sweep(220, 120, 0.04, "sine", 4) * m.env(0.04, 0.001, 6), seconds(off))
    return out


def metal_ticks(d):
    r = m.R(1920); out = np.zeros(seconds(d)); pos = 0.2; amp = 1.0
    while pos < d - 0.2:
        f = r.uniform(700, 1800); k = m.t(0.2)
        tick = (np.sin(2 * np.pi * f * k) + 0.6 * np.sin(2 * np.pi * f * 1.52 * k)) * np.exp(-r.uniform(35, 70) * k)
        put(out, 0.5 * amp * tick, seconds(pos))
        pos += 0.3 + r.uniform(0, 0.5) + 0.12 * pos; amp *= 0.93
    return m.reverb(m.lp(out, 4500), 0.6, 0.25, 2500, 1921)[:len(out)]


@pair
def alien_far(d, ch):
    r = m.R(1930 + ch); out = np.zeros(seconds(d))
    for off in np.sort(r.uniform(0, d - 1.4, 6)):
        n = r.uniform(0.4, 1.2); f = r.uniform(3000, 5200); rate = r.uniform(22, 45); k = m.t(n)
        am = 0.5 + 0.5 * np.sign(np.sin(2 * np.pi * rate * k))
        put(out, 0.3 * np.sin(2 * np.pi * f * k + 40 * np.sin(2 * np.pi * 5 * k)) * am * np.hanning(len(k)), seconds(off))
    for off in (1.8, 5.0):
        n = 1.6; k = m.t(n)
        call = m.form(m.osc(m.glide(130, 90, n, 1.5), "saw"), (350, 700)) * np.hanning(len(k)) * (0.7 + 0.3 * np.sin(2 * np.pi * 14 * k))
        put(out, 0.25 * m.lp(call, 800), seconds(off + 0.4 * ch))
    return m.reverb(m.lp(out, 5500), 2.2, 0.6, 2500, 1931 + ch)[:len(out)]


def explosion_layer(seed, d, scale):
    r = m.R(seed); x = m.t(d)
    crack = 1.6 * cn(r, 0.012, 2000, 8000) * m.env(0.012, 0.00005, 3)
    blast = 1.3 * cn(r, 0.03, 80, 9000) * m.env(0.03, 0.00005, 4)
    kick = 1.4 * m.sweep(120, 60, 0.3, "sine", 5) * m.env(0.3, 0.0003, 4)
    boom = m.sweep(110, 30, d, "sine", 2.0) * np.exp(-2.2 * x / scale)
    turbulence = np.clip(0.6 + 0.5 * slow(r, d, 4), 0, 1.4)
    rumble = cn(r, d, 80, 400) * turbulence * np.exp(-1.5 * x / scale)
    falling = m.lp(m.osc(m.glide(170, 55, d, 1.2), "saw"), 500) * np.clip(0.6 + 0.5 * slow(r, d, 3), 0, 1.3) * np.exp(-1.8 * x / scale)
    punch = cn(r, d, 60, 900) * np.exp(-3.0 * x / scale)
    hiss = 0.2 * m.lp(cn(r, d, 400, 3000), 2500) * np.exp(-3 * x / scale)
    crackle = np.zeros(len(x))
    for off in r.uniform(0.1, d * 0.8, int(30 * d)): put(crackle, 0.4 * burst(r, 0.012, 600, 5000, 5), seconds(off))
    y = m.drive(m.mix(crack, blast, kick, 1.1 * boom, 0.8 * punch, rumble, 0.8 * falling, hiss, 0.7 * crackle), 2.4)
    n = seconds(0.2); w = np.linspace(1, 0, n) ** 0.7; peak = np.abs(y).max()
    y[:n] = y[:n] * (1 - w) + np.tanh(4 * y[:n] / peak) * peak * w
    return y


def explosion_stereo(seed, d, scale):
    a, b = explosion_layer(seed, d, scale), explosion_layer(seed + 7, d, scale)
    side = (a - b) / 2 * np.exp(-m.t(d) / 0.3)
    mid = (a + b) / 2
    chans = [fades(m.reverb(c, 1.2, 0.25, 1800, seed + 1 + i)[:len(mid)], 0.0, 0.5) for i, c in enumerate((mid + side, mid - side))]
    return np.stack(chans, 1)


def explosion_main(d): return explosion_stereo(1750, d, 1.6)
def explosion_secondary(d): return 0.8 * explosion_stereo(1760, d, 1.0)


def shell_ring(d):
    x = m.t(d)
    ring = m.tone(6300, d) + 0.5 * m.tone(3400, d)
    return ring * np.minimum(1, x / 0.05) * np.exp(-3.0 * x / d)


def creature_body_hit(d):
    r = m.R(1770); x = m.t(d)
    thud = 1.4 * cn(r, d, 14, 40) * np.exp(-3.0 * x)
    kick = 0.8 * cn(r, 0.28, 150, 700) * m.env(0.28, 0.0003, 4)
    wet = 0.9 * cn(r, d, 120, 1200) * np.exp(-5 * x)
    slap = 0.8 * m.form(cn(r, 0.15, 100, 3000), (180, 420)) * m.env(0.15, 0.001, 6)
    mids = 0.5 * cn(r, d, 150, 600) * np.exp(-3 * x)
    y = m.drive(m.mix(thud, wet, m.at(slap, 0, d), mids, kick), 2.2)
    return fades(m.reverb(y, 0.8, 0.25, 700, 1771)[:len(x)], 0.001, 0.4)


def drone_pressure(d):
    x = m.t(d)
    y = m.tone(38, d) + 0.8 * m.tone(38.9, d) + 0.5 * m.tone(57, d) + 0.35 * m.tone(114.4, d) * (0.6 + 0.4 * np.sin(2 * np.pi * 0.4 * x))
    return m.drive(y * (0.85 + 0.15 * np.sin(2 * np.pi * 0.23 * x)), 1.3)


def creature_bellow(d):
    x = m.t(d); f = m.glide(100, 70, d, 1.0) * (1 + 0.03 * np.sin(2 * np.pi * 9 * x))
    voice = m.form(m.osc(f, "saw"), (300, 700)) + 0.4 * m.form(m.osc(m.glide(1300, 800, d, 1.5), "saw"), (900,))
    y = m.lp(voice * np.hanning(len(x)) ** 1.3, 900)
    return m.reverb(y, 2.0, 0.6, 700, 1781)[:len(x)]


def varlp(x, fc):
    versions = [sosfilt(m.sos("lowpass", 200 * 2 ** k), x) for k in range(7)] + [x]
    kf = np.clip(np.log2(np.maximum(fc, 200) / 200), 0, 6.999); k0 = kf.astype(int); frac = kf - k0
    stack = np.stack(versions); idx = np.arange(len(x))
    return stack[k0, idx] * (1 - frac) + stack[k0 + 1, idx] * frac


@pair
def gas_hiss(d, ch):
    r = m.R(2000 + ch); pulses = np.clip(0.6 + 0.5 * slow(r, d, 3), 0, 1.3)
    return fades((cn(r, d, 2500, 9000) + 0.3 * cn(r, d, 600, 2500)) * pulses, 0.3, 0.4)


def electric_sparks(d):
    r = m.R(2010); out = np.zeros(seconds(d))
    for off in r.uniform(0, d - 0.2, int(6 * d)):
        n = r.uniform(0.02, 0.08); k = m.t(n)
        zap = m.lp(m.osc(m.glide(r.uniform(1200, 3000), r.uniform(200, 600), n, 3), "saw"), 3500) * np.exp(-30 * k)
        put(out, r.uniform(0.3, 1.0) * zap, seconds(off))
        put(out, r.uniform(0.3, 1.0) * m.hp(m.nz(r, 0.003), 2000) * m.env(0.003, 0.00005, 3), seconds(off))
    return out


def engine_sputter(d):
    r = m.R(2020); out = np.zeros(seconds(d)); pos = 0.1; gap = 0.12
    while pos < d - 0.3:
        thump = m.mix(m.sweep(95, 48, 0.14, "sine", 4) * m.env(0.14, 0.001, 5), 0.6 * burst(r, 0.12, 100, 900, 5))
        put(out, r.uniform(0.5, 1.0) * thump, seconds(pos))
        pos += gap; gap *= r.uniform(0.95, 1.5)
    return m.reverb(m.drive(out, 1.8), 0.3, 0.15, 1500, 2021)[:len(out)]


def frame_rattle(d):
    r = m.R(2030); x = m.t(d)
    gate = m.lp((slow(r, d, 35) > 0.3).astype(float), 300)
    buzz = m.tone(68, d) * (0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 17 * x)))
    return m.lp((cn(r, d, 150, 1500) * gate + 0.3 * buzz) * (0.6 + 0.4 * slow(r, d, 3)), 3000)


def stall_warning(d):
    x = m.t(d); f = np.where(np.sin(2 * np.pi * 3 * x) > 0, 1000.0, 1400.0)
    warble = m.lp(m.osc(f, "square"), 3500) * 0.6
    r = m.R(2040); clack = np.zeros(len(x))
    for off in np.arange(0, d - 0.1, 0.11): put(clack, 0.5 * burst(r, 0.015, 800, 2500, 5), seconds(off))
    return warble + clack


def altitude_beep(d):
    out = np.zeros(seconds(d)); pos = 0.0; gap = 0.55
    while pos < d - 0.1:
        put(out, 0.6 * (m.tone(1760, 0.05) + 0.3 * m.tone(3520, 0.05)) * np.hanning(seconds(0.05)), seconds(pos))
        pos += gap; gap = max(0.07, gap * 0.82)
    return m.reverb(m.lp(out, 4000), 0.25, 0.12, 2500, 2050)[:len(out)]


def gauge_ticks(d):
    r = m.R(2060); out = np.zeros(seconds(d))
    for off in r.uniform(0, d - 0.05, int(14 * d)): put(out, 0.4 * burst(r, 0.006, 1500, 4000, 4), seconds(off))
    return m.lp(out, 4500)


@pair
def wind_roar_rising(d, ch):
    r = m.R(2070 + ch); u = np.linspace(0, 1, seconds(d)); gain = 0.15 + 0.85 * u ** 2
    body = varlp(cn(r, d, 100, 2500), 400 * 30 ** u)
    return (body + 0.6 * cn(r, d, 60, 300)) * gain * (0.85 + 0.15 * np.sin(2 * np.pi * 8 * m.t(d) + ch))


def engine_whine_down(d):
    x = m.t(d); f = m.glide(900, 150, d, 1.5)
    y = m.lp(m.osc(f, "saw"), 2500) + 0.5 * m.osc(f * 2, "sine")
    return fades(m.drive(y * np.exp(-0.6 * x), 1.4), 0.1, 0.5)


@pair
def fire_whoosh(d, ch):
    r = m.R(2080 + ch); out = np.zeros(seconds(d))
    for off, dur in ((0.2, 1.4), (1.6, 1.2), (2.9, 1.0)):
        w = (cn(r, dur, 250, 3000) + 0.8 * cn(r, dur, 80, 500)) * np.sin(np.pi * np.linspace(0, 1, seconds(dur))) ** 2
        put(out, w, seconds(off + 0.1 * ch))
    for off in r.uniform(0, d - 0.1, int(25 * d)): put(out, 0.3 * burst(r, 0.012, 600, 5000, 5), seconds(off))
    return out


def engine_howl_dying(d):
    r = m.R(2090); x = m.t(d)
    f = m.glide(380, 110, d, 1.2) * (1 + 0.03 * np.sin(2 * np.pi * 6 * x))
    voice = m.lp(m.osc(f, "saw"), 1800) + 0.5 * m.form(m.osc(f, "saw"), (500, 1000)) + 0.3 * cn(r, d, 200, 1500)
    return fades(m.drive(voice * np.minimum(1, x / 0.3) * np.exp(-0.5 * x), 2.0), 0.0, 0.5)


@pair
def doppler_rush(d, ch):
    r = m.R(2100 + ch); u = np.linspace(0, 1, seconds(d))
    return varlp(cn(r, d, 300, 9000), 500 * 24 ** u) * np.exp(5 * (u - 1)) * 3


@pair
def rumble_build(d, ch):
    r = m.R(2110 + ch); u = np.linspace(0, 1, seconds(d))
    sub = m.tone(34 + ch, d) * u ** 2
    return sub + cn(r, d, 40, 250) * u ** 2 + 0.6 * cn(r, d, 100, 400) * u ** 1.5 * (0.7 + 0.3 * slow(r, d, 4))


def crunch_layer(seed, d, scale):
    r = m.R(seed); x = m.t(d)
    blast = 1.6 * cn(r, 0.03, 100, 9000) * m.env(0.03, 0.00005, 4)
    thump = 1.2 * m.sweep(85, 26, 0.8, "sine", 3) * m.env(0.8, 0.0003, 3.5)
    crunch = np.zeros(len(x))
    for off in np.sort(r.random(int(70 * scale))) ** 1.5 * 0.9:
        n = r.uniform(0.02, 0.08); put(crunch, r.uniform(0.3, 1) * burst(r, n, 300, 5000, 4), seconds(off * scale))
    rings = sum(r.uniform(0.4, 1) * m.tone(f, d) * np.exp(-r.uniform(3, 8) * x) for f in (143, 260, 410, 620, 980, 1700))
    y = m.drive(m.mix(blast, thump, 0.9 * crunch, 0.25 * rings), 2.4)
    return fades(m.reverb(y, 0.8, 0.2, 2500, seed + 1)[:len(x)], 0.0, 0.4)


def crunch_impact(d): return crunch_layer(2120, d, 1.0)
def final_crunch(d): return crunch_layer(2130, d, 0.5)


@pair
def scrape_grind(d, ch):
    r = m.R(2140 + ch); x = m.t(d)
    pulse = 0.5 + 0.5 * np.abs(np.sin(np.pi * np.cumsum(30 + 60 * np.abs(slow(r, d, 2).clip(-1, 1))) / SR))
    f = 1100 + 400 * slow(m.R(2149), d, 1.5)
    screech = m.bp(m.osc(f, "saw"), 900, 2800) * (0.3 + 0.3 * np.abs(slow(m.R(2149), d, 3)))
    y = m.drive(cn(r, d, 300, 3500) * pulse + 0.5 * screech + 0.8 * cn(r, d, 60, 300), 2.0)
    return y * np.minimum(1, x / 0.15) * np.exp(-0.9 * np.maximum(0, x - 2.4))


@pair
def gravel_spray(d, ch):
    r = m.R(2150 + ch); out = np.zeros(seconds(d))
    for off in d * np.sort(r.random(int(220 * d))) ** 1.5:
        put(out, 0.3 * burst(r, 0.006, 2500, 8000, 5), seconds(off))
    return out


def debris_bounce(d):
    r = m.R(2160); out = np.zeros(seconds(d)); pos = 0.0; gap = 0.55; amp = 1.0
    while pos < d - 0.3:
        thud = m.mix(m.sweep(150, 60, 0.15, "sine", 4) * m.env(0.15, 0.001, 5), 0.3 * m.tone(r.uniform(600, 1500), 0.2) * m.env(0.2, 0.001, 8))
        put(out, amp * thud, seconds(pos)); pos += gap; gap = max(0.04, gap * 0.72); amp *= 0.75
    return m.reverb(m.drive(out, 1.5), 0.4, 0.2, 2000, 2161)[:len(out)]


def muffled_shudder(d):
    r = m.R(2170); x = m.t(d)
    body = m.lp(cn(r, d, 30, 220) * (0.5 + 0.5 * np.abs(slow(r, d, 4))), 180) * np.exp(-0.5 * x) * np.minimum(1, x / 0.1)
    for off in (0.4, 1.3): put(body, 0.6 * m.sweep(80, 40, 0.2, "sine", 4) * m.env(0.2, 0.002, 5), seconds(off))
    return fades(body, 0.0, 0.5)


def electric_whine(d):
    x = m.t(d)
    return m.lp(m.osc(m.glide(2400, 250, d, 1.2), "sine") * np.exp(-1.2 * x) + 0.3 * m.tone(120, d) * np.exp(-1.2 * x), 3000)


def relay_off(d):
    r = m.R(2180)
    click = 0.8 * m.bp(m.nz(r, 0.015), 700, 2500) * m.env(0.015, 0.0002, 8)
    thump = 0.7 * m.sweep(140, 70, 0.04, "sine", 4) * m.env(0.04, 0.001, 7)
    return fit(m.mix(click, thump), d)


STEMS = {
    "static_swell": (static_swell, 0), "broken_digital": (broken_digital, 0), "radio_click": (radio_click, 0),
    "storm_wind": (storm_wind, 0), "thunder_distant": (thunder_distant, 0), "engine_far": (engine_far, 0),
    "rain_canopy": (rain_canopy, 0), "engine_hum": (engine_hum, 0), "frame_creaks": (frame_creaks, 0),
    "instrument_beeps": (instrument_beeps, 0.3), "rain_muffled": (rain_muffled, 0), "glove_rustle": (glove_rustle, 0.1),
    "helmet_breath": (helmet_breath, 0), "harness_creak": (harness_creak, -0.2), "radio_display_static": (radio_display_static, 0),
    "lightning_crack": (lightning_crack, 0), "thunder_boom": (thunder_boom, 0), "rain_faint": (rain_faint, 0),
    "engine_hum_strain": (engine_hum_strain, 0), "frame_creaks_late": (frame_creaks_late, -0.2),
    "suit_movement": (suit_movement, 0), "breath_held": (breath_held, 0), "creature_roar_sub": (creature_roar_sub, 0),
    "wind_wave": (wind_wave, 0), "hull_groan": (hull_groan, -0.3), "alarm_primary": (alarm_primary, -0.4),
    "alarm_siren": (alarm_siren, 0.4), "alarm_klaxon": (alarm_klaxon, 0), "metal_impact": (metal_impact, 0),
    "glass_crack": (glass_crack, 0.15), "engine_scream_die": (engine_scream_die, 0), "metal_tear": (metal_tear, -0.2),
    "wind_rush": (wind_rush, 0), "drone_pressure": (drone_pressure, 0), "shell_ring": (shell_ring, 0),
    "gas_hiss": (gas_hiss, 0), "electric_sparks": (electric_sparks, 0.2), "engine_sputter": (engine_sputter, 0), "frame_rattle": (frame_rattle, -0.15),
    "stall_warning": (stall_warning, -0.3), "altitude_beep": (altitude_beep, 0.3), "gauge_ticks": (gauge_ticks, 0.25),
    "wind_roar_rising": (wind_roar_rising, 0), "engine_whine_down": (engine_whine_down, 0), "fire_whoosh": (fire_whoosh, 0),
    "engine_howl_dying": (engine_howl_dying, 0), "doppler_rush": (doppler_rush, 0), "rumble_build": (rumble_build, 0),
    "crunch_impact": (crunch_impact, 0), "final_crunch": (final_crunch, 0), "scrape_grind": (scrape_grind, 0),
    "gravel_spray": (gravel_spray, 0), "debris_bounce": (debris_bounce, 0.2), "muffled_shudder": (muffled_shudder, 0),
    "electric_whine": (electric_whine, 0.2), "relay_off": (relay_off, -0.1), "crater_wind": (crater_wind, 0),
    "fire_crackle": (fire_crackle, 0), "metal_ticks": (metal_ticks, 0.25), "alien_far": (alien_far, 0),
    "rain_muffled_b": (rain_muffled, 0),
    "creature_body_hit": (creature_body_hit, 0), "explosion_main": (explosion_main, 0),
    "explosion_secondary": (explosion_secondary, 0), "creature_bellow": (creature_bellow, 0.2),
}

DURATIONS = {
    "static_swell": 3.0, "broken_digital": 1.3, "radio_click": 0.3, "storm_wind": 5.8, "thunder_distant": 4.6,
    "engine_far": 4.4, "rain_canopy": 5.6, "engine_hum": 16.4, "frame_creaks": 9.3, "instrument_beeps": 9.0,
    "rain_muffled": 11.4, "glove_rustle": 2.2, "helmet_breath": 2.2, "harness_creak": 1.5, "radio_display_static": 5.4,
    "lightning_crack": 1.6, "thunder_boom": 2.2, "rain_faint": 3.4, "engine_hum_strain": 6.0, "frame_creaks_late": 4.0,
    "suit_movement": 1.6, "breath_held": 1.1, "creature_roar_sub": 3.6, "wind_wave": 3.0, "hull_groan": 3.2,
    "alarm_primary": 5.8, "alarm_siren": 5.2, "alarm_klaxon": 4.7, "metal_impact": 2.8, "glass_crack": 2.4,
    "engine_scream_die": 3.7, "metal_tear": 2.6, "wind_rush": 3.6, "crater_wind": 8.0,
    "fire_crackle": 7.6, "metal_ticks": 7.4, "alien_far": 6.8, "rain_muffled_b": 5.0, "drone_pressure": 3.2, "shell_ring": 1.0, "gas_hiss": 3.5, "electric_sparks": 3.3, "engine_sputter": 3.5, "frame_rattle": 3.5,
    "stall_warning": 3.5, "altitude_beep": 3.3, "gauge_ticks": 3.5, "wind_roar_rising": 7.5, "engine_whine_down": 3.6, "fire_whoosh": 4.0,
    "engine_howl_dying": 4.0, "doppler_rush": 3.0, "rumble_build": 4.0, "crunch_impact": 2.4, "final_crunch": 1.0,
    "scrape_grind": 3.7, "gravel_spray": 3.5, "debris_bounce": 3.5, "muffled_shudder": 3.0, "electric_whine": 3.0, "relay_off": 0.3,
    "creature_body_hit": 1.6, "explosion_main": 3.4, "explosion_secondary": 2.2, "creature_bellow": 0.9,
}


def stereo(x, pan):
    if x.ndim == 2: return x
    a = (pan + 1) * np.pi / 4
    return np.stack([x * np.cos(a), x * np.sin(a)], 1)


def build_stem(name):
    fn, pan = STEMS[name]
    y = stereo(fn(DURATIONS[name]), pan)
    y = y - y.mean(axis=0)
    return FILE_PEAK * y / np.abs(y).max()


GAIN_KEYS_RAIN_A = ((13.0, -22), (17.0, -22), (19.0, -26), (24.0, -26))
GAIN_KEYS_RAIN_B = ((27.0, -30), (29.0, -34), (30.3, -52), (31.2, -52))

PLACEMENTS = [
    ("static_swell", 0.0, -9, 3.0, 0.02, 0.05, ()),
    ("broken_digital", 1.3, -13, 3.0, 0.01, 0.05, ()),
    ("radio_click", 2.75, -9, 3.0, 0.0, 0.05, ()),
    ("storm_wind", 3.0, -5, 8.8, 0.15, 0.8, ()),
    ("thunder_distant", 3.6, -9, 8.2, 0.1, 0.5, ()),
    ("engine_far", 4.0, -14, 8.4, 0.1, 0.5, ()),
    ("rain_canopy", 8.0, -9, 13.6, 0.4, 0.6, ()),
    ("engine_hum", 8.0, -21, 24.0, 0.5, 0.02, ()),
    ("frame_creaks", 8.0, -21, 17.3, 0.1, 0.5, ()),
    ("instrument_beeps", 8.2, -25, 17.2, 0.1, 0.5, ()),
    ("rain_muffled", 13.0, -22, 24.0, 0.8, 0.02, GAIN_KEYS_RAIN_A),
    ("glove_rustle", 13.5, -22, 15.8, 0.05, 0.1, ()),
    ("helmet_breath", 16.4, -20, 18.6, 0.05, 0.1, ()),
    ("harness_creak", 17.7, -20, 19.0, 0.05, 0.1, ()),
    ("radio_display_static", 19.0, -14, 24.0, 0.3, 0.02, ()),
    ("lightning_crack", 24.0, -4, 25.6, 0.0, 0.2, ()),
    ("thunder_boom", 24.04, -6, 26.2, 0.0, 0.7, ()),
    ("rain_faint", 24.4, -31, 27.8, 0.6, 0.6, ()),
    ("rain_muffled_b", 27.0, -30, 31.2, 0.6, 0.3, GAIN_KEYS_RAIN_B),
    ("engine_hum_strain", 26.9, -23, 30.3, 0.6, 1.2, ()),
    ("suit_movement", 27.1, -11, 28.7, 0.0, 0.05, ()),
    ("breath_held", 28.2, -17, 29.3, 0.0, 0.1, ()),
    ("creature_roar_sub", 28.9, -13, 30.8, 0.0, 1.4, ()),
    ("wind_wave", 29.3, -26, 30.3, 0.0, 0.5, ()),
    ("hull_groan", 29.1, -22, 30.4, 0.0, 0.9, ()),
    ("drone_pressure", 28.8, -22, 31.2, 1.0, 0.5, ((28.8, -22), (30.5, -42), (31.2, -46))),
    ("frame_creaks_late", 30.3, -32, 31.2, 0.0, 0.2, ()),
    ("alarm_primary", 32.9, -17, 38.5, 0.0, 0.6, ()),
    ("creature_body_hit", 32.0, -2, 33.6, 0.0, 0.2, ()),
    ("metal_impact", 32.0, -4, 35.0, 0.0, 0.1, ()),
    ("explosion_main", 32.0, 0, 35.7, 0.0, 0.3, ()),
    ("creature_bellow", 32.6, -22, 33.5, 0.05, 0.3, ()),
    ("explosion_secondary", 34.2, -10, 36.4, 0.0, 0.5, ()),
    ("shell_ring", 32.12, -34, 33.1, 0.02, 0.4, ()),
    ("glass_crack", 32.05, -9, 34.65, 0.0, 0.2, ()),
    ("engine_scream_die", 32.4, -9, 36.1, 0.05, 0.1, ()),
    ("alarm_siren", 33.4, -19, 38.5, 0.1, 0.6, ()),
    ("alarm_klaxon", 34.0, -20, 38.5, 0.05, 0.6, ()),
    ("metal_tear", 33.1, -10, 35.7, 0.0, 0.03, ()),
    ("wind_rush", 33.5, -10, 36.8, 0.3, 0.8, ()),
    ("gas_hiss", 35.0, -16, 38.5, 0.3, 0.5, ()),
    ("electric_sparks", 35.2, -15, 38.5, 0.05, 0.3, ()),
    ("engine_sputter", 35.0, -13, 38.5, 0.0, 0.5, ()),
    ("frame_rattle", 35.0, -22, 38.5, 0.2, 0.5, ()),
    ("stall_warning", 38.5, -12, 42.0, 0.05, 0.3, ()),
    ("altitude_beep", 38.7, -11, 42.0, 0.0, 0.3, ()),
    ("gauge_ticks", 38.5, -20, 42.0, 0.1, 0.3, ()),
    ("engine_whine_down", 38.5, -15, 42.5, 0.1, 0.5, ()),
    ("wind_roar_rising", 38.5, -22, 46.0, 0.3, 0.02, ((38.5, -36), (42.0, -24), (46.0, -9))),
    ("fire_whoosh", 42.0, -9, 46.0, 0.2, 0.02, ()),
    ("engine_howl_dying", 42.0, -11, 46.0, 0.1, 0.02, ()),
    ("doppler_rush", 43.0, -8, 46.0, 1.0, 0.02, ()),
    ("rumble_build", 42.0, -11, 46.0, 0.3, 0.02, ()),
    ("crunch_impact", 46.0, 0, 48.4, 0.0, 0.5, ()),
    ("scrape_grind", 46.3, -15, 50.0, 0.0, 0.3, ()),
    ("gravel_spray", 46.2, -22, 49.7, 0.0, 0.3, ()),
    ("debris_bounce", 46.5, -19, 50.0, 0.0, 0.3, ()),
    ("metal_tear", 47.0, -17, 48.8, 0.0, 0.3, ()),
    ("final_crunch", 49.3, -6, 50.3, 0.0, 0.3, ()),
    ("muffled_shudder", 50.0, -14, 53.0, 0.0, 0.5, ()),
    ("hull_groan", 50.3, -22, 52.6, 0.0, 0.6, ()),
    ("frame_creaks_late", 51.0, -26, 53.0, 0.0, 0.3, ()),
    ("electric_sparks", 50.2, -22, 52.2, 0.0, 0.5, ()),
    ("electric_whine", 50.0, -24, 53.0, 0.0, 0.6, ()),
    ("alarm_primary", 50.0, -19, 51.3, 0.03, 0.03, ()),
    ("alarm_siren", 50.0, -21, 51.9, 0.03, 0.03, ()),
    ("alarm_klaxon", 50.0, -22, 52.6, 0.03, 0.03, ()),
    ("relay_off", 52.0, -14, 52.3, 0.0, 0.02, ()),
    ("relay_off", 52.35, -14, 52.65, 0.0, 0.02, ()),
    ("relay_off", 52.8, -12, 53.0, 0.0, 0.02, ()),
    ("crater_wind", 55.0, -13, 63.0, 1.2, 0.6, ()),
    ("fire_crackle", 55.4, -14, 63.0, 0.6, 0.6, ()),
    ("metal_ticks", 55.6, -15, 63.0, 0.0, 0.6, ()),
    ("alien_far", 56.2, -22, 63.0, 0.6, 0.6, ()),
]

SECTIONS = (
    ("01_black_static", 0, 3), ("02_exterior_storm", 3, 8), ("03_cockpit_rain", 8, 13), ("04_photo_insert", 13, 16),
    ("05_kai_glance", 16, 19), ("06_radio_display", 19, 24), ("07_lightning_silence", 24, 27), ("08_suit_breath", 27, 29),
    ("09_creature_passes", 29, 32), ("10_hit_explosion", 32, 35), ("11_smoke_cockpit", 35, 38.5), ("12_instruments", 38.5, 42),
    ("13_falling", 42, 46), ("14_ground_impact", 46, 50), ("15_slide_inside", 50, 53), ("16_silence", 53, 55), ("17_crater_dusk", 55, 63),
)


DUCKS = ((32.0, 0.4, 0.9, 10.0), (34.2, 0.15, 0.6, 6.0), (46.0, 0.35, 0.9, 8.0))
DUCK_EXEMPT = {"creature_body_hit", "explosion_main", "explosion_secondary", "creature_bellow", "crunch_impact", "final_crunch", "crater_wind", "fire_crackle", "metal_ticks", "alien_far"}


def duck_db(times):
    out = np.zeros(len(times))
    for start, hold, release, depth in DUCKS:
        env = np.where(times < start, np.clip(1 - (start - times) / 0.03, 0, 1), np.where(times < start + hold, 1.0, np.clip(1 - (times - start - hold) / release, 0, 1)))
        out -= depth * env
    return out


def place(master, name, stem, start, db, end, fi, fo, keys):
    n = min(len(stem), seconds(end - start))
    x = np.stack([fades(stem[:n, c].copy(), fi, fo) for c in (0, 1)], 1)
    gain = np.full(n, float(db))
    if keys:
        times, dbs = zip(*keys)
        gain = np.interp(start + np.arange(n) / SR, times, dbs)
    if name not in DUCK_EXEMPT: gain = gain + duck_db(start + np.arange(n) / SR)
    put(master, x * (10 ** (gain / 20))[:, None], seconds(start))


HIT = {"creature_body_hit", "metal_impact", "explosion_main"}
CRASH = {"crunch_impact", "final_crunch"}
LATE = {"shell_ring"}


def mix_all(stems):
    buses = {k: np.zeros((seconds(DURATION), 2)) for k in ("hit", "bed", "late", "crash")}
    for name, start, db, end, fi, fo, keys in PLACEMENTS:
        bus = buses["hit" if name in HIT else "crash" if name in CRASH else "late" if name in LATE else "bed"]
        place(bus, name, stems[name], start, db, min(end, DURATION), fi, fo, keys)
    return buses


def kweight(x):
    shelf = ([1.53512485958697, -2.69169618940638, 1.19839281085285], [1.0, -1.69065929318241, 0.73248077421585])
    high = ([1.0, -2.0, 1.0], [1.0, -1.99004745483398, 0.99007225036621])
    from scipy.signal import lfilter
    return lfilter(*high, lfilter(*shelf, x, axis=0), axis=0)


def lufs(x, gated=True):
    z = kweight(x); step = seconds(0.1); size = seconds(0.4)
    blocks = np.array([np.sum(np.mean(z[i:i + size] ** 2, axis=0)) for i in range(0, len(z) - size + 1, step)])
    if not gated: return -0.691 + 10 * np.log10(np.sum(np.mean(z ** 2, axis=0)) + 1e-12)
    loud = -0.691 + 10 * np.log10(blocks + 1e-12)
    keep = blocks[loud > -70]
    rel = -0.691 + 10 * np.log10(keep.mean()) - 10
    return -0.691 + 10 * np.log10(blocks[loud > max(-70, rel)].mean())


def limit(x, ceil):
    peak = np.abs(x).max(axis=1); g = np.minimum(1, ceil / np.maximum(peak, 1e-9))
    w = seconds(0.006)
    g = uniform_filter1d(minimum_filter1d(g, 2 * w + 1), w)
    return x * g[:, None]


def true_peak_db(x):
    from scipy.signal import resample_poly
    return 20 * np.log10(np.abs(resample_poly(x, 4, 1, axis=0)).max())


SHELL_START = 32.12
SHELL_LENGTH = 0.6
HIT_WINDOW = (32.0, 32.3)
SILENCES = ((31.2, 32.0), (53.0, 55.0))
CRASH_WINDOW = (46.0, 46.4)
CRASH_PEAK_DB = -5.0
BED_CEIL_DB = -7.5


def shell_shock(x):
    a = seconds(SHELL_START); n = seconds(SHELL_LENGTH); seg = x[a:a + n]
    versions = [sosfilt(m.sos("lowpass", 300 * 2 ** k), seg, axis=0) for k in range(7)]
    kf = np.clip(6 * np.arange(n) / n, 0, 5.999); k0 = kf.astype(int); frac = (kf - k0)[:, None]
    stack = np.stack(versions)
    wet = stack[k0, np.arange(n)] * (1 - frac) + stack[k0 + 1, np.arange(n)] * frac
    ramp = np.minimum(1, np.arange(n) / seconds(0.01))[:, None]
    out = x.copy(); out[a:a + n] = seg * (1 - ramp) + wet * ramp
    return out


def render(parts, gh, gb):
    y = parts["hit"] * gh + parts["crash"] + parts["late"] * gb + limit(parts["bed"] * gb, 10 ** (BED_CEIL_DB / 20))
    for start, end in SILENCES: y[seconds(start):seconds(end)] = 0
    return y


def solve_bed_gain(parts, gh, target):
    lo, hi = -40.0, 20.0
    for _ in range(14):
        mid = (lo + hi) / 2
        lo, hi = (mid, hi) if lufs(render(parts, gh, 10 ** (mid / 20))) < target else (lo, mid)
    return 10 ** (lo / 20)


def master_bus(buses, target):
    sos_hp = m.sos("highpass", 28)
    parts = {k: sosfilt(sos_hp, v, axis=0) for k, v in buses.items()}
    parts["hit"], parts["bed"] = shell_shock(parts["hit"]), shell_shock(parts["bed"])
    a, b = seconds(HIT_WINDOW[0]), seconds(HIT_WINDOW[1])
    gh = 10 ** (-1.6 / 20) / np.abs(parts["hit"][a:b]).max()
    c, e = seconds(CRASH_WINDOW[0]), seconds(CRASH_WINDOW[1])
    parts["crash"] = parts["crash"] * 10 ** (CRASH_PEAK_DB / 20) / np.abs(parts["crash"][c:e]).max()
    for _ in range(4):
        y = render(parts, gh, solve_bed_gain(parts, gh, target))
        excess = true_peak_db(y) + 1.05
        if abs(excess) < 0.15: break
        gh *= 10 ** (-excess / 20)
    return y


def band_shares(x):
    mono = x.mean(axis=1); spec = np.abs(np.fft.rfft(mono)) ** 2; f = np.fft.rfftfreq(len(mono), 1 / SR)
    tot = spec.sum() + 1e-18
    return [100 * spec[(f >= a) & (f < b)].sum() / tot for a, b in ((0, 60), (60, 300), (300, 3000), (3000, 24000))]


def analyse(y):
    rows = []
    for name, a, b in SECTIONS:
        s = y[seconds(a):seconds(b)]
        rows.append((name, a, b, 20 * np.log10(np.abs(s).max() + 1e-9), lufs(s, False), band_shares(s)))
    return rows


def spectrograms(y, folder):
    import matplotlib
    matplotlib.use("Agg")
    import matplotlib.pyplot as plt
    for name, a, b in SECTIONS:
        s = y[seconds(a):seconds(b)].mean(axis=1)
        fig, ax = plt.subplots(figsize=(10, 3.2))
        ax.specgram(s + 1e-9, NFFT=2048, Fs=SR, noverlap=1536, vmin=-130, vmax=-30, cmap="magma", xextent=(a, b))
        ax.set_ylim(0, 12000); ax.set_title(f"{name}  {a}-{b}s"); ax.set_xlabel("s"); ax.set_ylabel("Hz")
        fig.tight_layout(); fig.savefig(os.path.join(folder, f"spec_{name}.png"), dpi=80); plt.close(fig)


def write_readme(folder, rows, total, peak, tp):
    lines = ["# Prolog Signal soundtrack", "",
             "Synthesised only with tools/make_cine_sfx.py (helpers from make_sfx.py). Deterministic. No voices, music or external audio.", "",
             f"Mix: Prolog_Signal_mix.wav, {DURATION:.0f} s, 48 kHz stereo 24-bit. Integrated {total:.1f} LUFS, sample peak {peak:.1f} dBFS, true peak {tp:.1f} dBTP.", "",
             "## Stems", "", "Each stem is a stereo 48 kHz 16-bit WAV normalised to -3 dBFS. Start, gain and end are absolute in the cutscene timeline;",
             "fade in/out in seconds; keys are (time, dB) gain automation. Stems cut at `end` with the fade-out given.", "",
             "| stem (generator) | start s | gain dB | end s | fade in | fade out | gain keys |", "|---|---|---|---|---|---|---|"]
    for name, start, db, end, fi, fo, keys in PLACEMENTS:
        lines.append(f"| {name} | {start} | {db} | {end} | {fi} | {fo} | {list(keys) if keys else '-'} |")
    lines += ["", "rain_muffled_b reuses the rain_muffled generator with its own duration.", "",
              "## Sections", "", "| section | peak dBFS | LUFS (ungated) | <60 Hz % | 60-300 % | 300-3k % | >3k % |", "|---|---|---|---|---|---|---|"]
    for name, a, b, pk, ls, sh in rows:
        lines.append(f"| {name} ({a}-{b} s) | {pk:.1f} | {ls:.1f} | " + " | ".join(f"{v:.1f}" for v in sh) + " |")
    with open(os.path.join(folder, "README.md"), "w") as fh: fh.write("\n".join(lines) + "\n")


def main(folder):
    os.makedirs(os.path.join(folder, "stems"), exist_ok=True)
    stems = {name: build_stem(name) for name in STEMS}
    for name, data in stems.items():
        sf.write(os.path.join(folder, "stems", name + ".wav"), data, SR, subtype="PCM_16")
    y = master_bus(mix_all(stems), -19.0)
    sf.write(os.path.join(folder, "Prolog_Signal_mix.wav"), y, SR, subtype="PCM_24")
    rows = analyse(y); spectrograms(y, folder)
    total, peak, tp = lufs(y), 20 * np.log10(np.abs(y).max()), true_peak_db(y)
    write_readme(folder, rows, total, peak, tp)
    print(f"LUFS {total:.2f} peak {peak:.2f} tp {tp:.2f} len {len(y) / SR:.2f}")
    for row in rows: print(row[0], f"pk {row[3]:.1f} lufs {row[4]:.1f}", [round(float(v), 1) for v in row[5]])


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else ".")
