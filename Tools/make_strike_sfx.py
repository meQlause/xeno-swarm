"""Synthesizes the sound of every alien and boss attack as 44.1kHz 16-bit mono WAVs (original, commercial-safe).
Usage: python Tools/make_strike_sfx.py [output_dir]"""
import os
import sys

import numpy as np
from scipy.io import wavfile

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from make_sfx import SR, R, at, bp, drive, env, form, glide, grain, hp, lp, mix, nz, osc, render, reverb, sweep, t, tone  # noqa: E402


def swell(length, peak=0.7):
    """Rises until the peak, then falls: a wind-up that leads into the strike."""
    x = t(length) / length
    return np.where(x < peak, (x / peak) ** 1.6, np.clip((1 - x) / (1 - peak), 0, 1))


def thud(low, length, start=110):
    return sweep(start, low, length, "sine", 4) * env(length, 0.001, 5)


def crackle(r, length, density, cut, seed_pitch=1.0):
    out = np.zeros(int(SR * length))
    for _ in range(density):
        bit = grain(r, r.uniform(0.006, 0.022), cut, r.uniform(0.7, 1.3) * seed_pitch) * r.uniform(0.3, 1)
        start = int(r.uniform(0, max(1, len(out) - len(bit))))
        out[start:start + len(bit)] += bit[:len(out) - start]
    return out


def bubbles(r, length, count, low, high):
    parts = []
    for _ in range(count):
        size, base = r.uniform(0.03, 0.08), r.uniform(low, high)
        parts.append(at(sweep(base, base * 2.1, size, "sine", -2) * env(size, 0.004, 5) * r.uniform(0.4, 1),
                        r.uniform(0, length - 0.09), length))
    return mix(*parts)


def whoosh(r, length, low, high, peak=0.4):
    return bp(nz(r, length), low, high) * swell(length, peak)


def throat(r, length, start, stop, flutter, formants):
    x = t(length)
    voice = osc(glide(start, stop, length, 2) * (1 + 0.06 * np.sin(2 * np.pi * flutter * x)), "saw")
    return form(voice + 0.35 * nz(r, length), formants) * (0.65 + 0.35 * np.sin(2 * np.pi * flutter * 1.7 * x))


def rumble(r, length, cut=170):
    return lp(nz(r, length), cut) * 3 * (0.7 + 0.3 * np.sin(2 * np.pi * 11 * t(length)))


def bells(freqs, length, decay):
    return sum(tone(freq, length) * env(length, 0.001, decay + index) / (1 + index * 0.4) for index, freq in enumerate(freqs))


def acid_charge(r):
    return mix(0.8 * bubbles(r, 0.42, 16, 180, 480), 0.4 * bp(nz(r, 0.42), 700, 2600)) * swell(0.42, 0.85)


def acid_spit(r):
    wet = bp(nz(r, 0.22), 400, 2400) * env(0.22, 0.004, 6)
    return drive(mix(wet, 0.9 * sweep(420, 120, 0.16) * env(0.16, 0.002, 6), 0.5 * bubbles(r, 0.3, 6, 260, 620)), 1.8)


def acid_splash(r):
    slap = lp(nz(r, 0.12), 1500) * env(0.12, 0.001, 8)
    fizz = bp(nz(r, 0.7), 1800, 4600) * (r.random(int(SR * 0.7)) > 0.7) * env(0.7, 0.01, 4)
    return mix(slap, 0.6 * fizz, 0.6 * bubbles(r, 0.6, 9, 200, 520))


def ground_crack(r):
    return mix(rumble(r, 0.9) * swell(0.9, 0.8), 1.4 * crackle(r, 0.9, 34, 2200, 0.8) * swell(0.9, 0.85))


def eruption(r):
    burst = lp(nz(r, 0.8), 900) * env(0.8, 0.002, 6)
    return reverb(drive(mix(burst, thud(30, 0.6), 0.9 * at(crackle(r, 0.7, 26, 2400), 0.05, 0.85)), 2.4), 0.5, 0.18, 1400, 9)


def spore_hiss(r):
    return mix(bp(nz(r, 0.6), 1200, 3800), 0.5 * bp(nz(r, 0.6), 300, 700)) * swell(0.6, 0.85)


def spore_burst(r):
    puff = bp(nz(r, 0.5), 160, 1100) * env(0.5, 0.003, 6)
    dust = bp(nz(r, 0.8), 1600, 4200) * env(0.8, 0.02, 4)
    return mix(1.2 * puff, 0.45 * dust, 0.8 * sweep(170, 60, 0.18) * env(0.18, 0.001, 6))


def shell_grind(r):
    rasp = bp(osc(glide(46, 78, 0.45, -1.5), "saw") * (0.5 + nz(r, 0.45)), 160, 1500)
    return mix(rasp, 0.4 * crackle(r, 0.45, 16, 1800)) * swell(0.45, 0.8)


def shell_slam(r):
    knock = (tone(148, 0.3) + 0.6 * tone(231, 0.3)) * env(0.3, 0.001, 9)
    return reverb(drive(mix(thud(34, 0.45, 130), 0.7 * knock, 0.7 * lp(nz(r, 0.2), 1300) * env(0.2, 0.001, 7)), 2.2), 0.4, 0.2, 1500, 4)


def stalker_hiss(r):
    breath = bp(nz(r, 0.5), 1500, 4300) * (0.6 + 0.4 * np.sin(2 * np.pi * 31 * t(0.5)))
    return mix(breath, 0.6 * throat(r, 0.5, 150, 95, 23, (420, 900))) * swell(0.5, 0.75)


def stalker_slash(r):
    first, second = whoosh(r, 0.16, 700, 4200, 0.3), whoosh(r, 0.16, 500, 3600, 0.3)
    rip = bp(nz(r, 0.1), 900, 3000) * (r.random(int(SR * 0.1)) > 0.5) * env(0.1, 0.001, 5)
    return mix(first, at(second, 0.07, 0.3), at(0.8 * rip, 0.06, 0.3), at(0.7 * thud(60, 0.12), 0.06, 0.3))


def hollow_wail(r):
    x = t(1.0)
    voice = osc(glide(240, 410, 1.0, -1.2) * (1 + 0.025 * np.sin(2 * np.pi * 5.5 * x)), "saw")
    air = bp(nz(r, 1.0), 500, 1900)
    return reverb(mix(form(voice, (480, 1150, 2300)), 0.35 * air) * swell(1.0, 0.6), 0.9, 0.4, 2200, 5)


def hollow_grasp(r):
    return reverb(mix(whoosh(r, 0.35, 250, 1700, 0.25), 0.7 * thud(48, 0.25, 90),
                      0.6 * throat(r, 0.4, 210, 120, 17, (520, 1300)) * env(0.4, 0.01, 4)), 0.6, 0.3, 1900, 6)


def flesh_tear(r):
    strands = bp(nz(r, 0.7), 500, 2600) * (r.random(int(SR * 0.7)) > 0.8) * swell(0.7, 0.7)
    return drive(mix(1.6 * strands, 0.8 * bubbles(r, 0.7, 14, 120, 320), 0.5 * throat(r, 0.7, 70, 130, 13, (300, 800))), 1.7)


def mimic_bite(r):
    snap = bp(nz(r, 0.03), 800, 3800) * env(0.03, 0.0003, 7)
    crunch = crackle(r, 0.22, 18, 2600, 0.9)
    return drive(mix(snap, 0.9 * thud(58, 0.2, 170), at(crunch, 0.03, 0.3), 0.5 * bubbles(r, 0.3, 6, 160, 380)), 2)


def brood_call(r):
    calls = throat(r, 1.1, 130, 74, 9, (260, 620, 1400)) * swell(1.1, 0.35)
    young = mix(*[at(throat(r, 0.16, r.uniform(420, 640), 300, 27, (900, 1900)) * env(0.16, 0.01, 4), offset, 1.1)
                  for offset in (0.35, 0.48, 0.58, 0.72, 0.8)])
    return reverb(drive(mix(1.2 * calls, 0.4 * young), 1.8), 0.7, 0.25, 1500, 8)


def root_creak(r):
    x = t(1.0)
    stick = osc(glide(16, 42, 1.0, -1.4), "saw")
    wood = bp(np.sign(stick - 0.6) * (0.6 + nz(r, 1.0)), 180, 1300)
    return mix(wood * (0.6 + 0.4 * np.sin(2 * np.pi * 3 * x)), 0.6 * rumble(r, 1.0)) * swell(1.0, 0.85)


def root_spear(r):
    hits = [at(mix(thud(44, 0.16, 180), 0.7 * bp(nz(r, 0.05), 500, 2600) * env(0.05, 0.0005, 7)), offset, 0.8)
            for offset in (0.0, 0.06, 0.12, 0.18, 0.24)]
    return reverb(drive(mix(*hits, 0.8 * crackle(r, 0.6, 26, 2100, 0.8)), 2), 0.4, 0.18, 1500, 10)


def spore_wave(r):
    return reverb(mix(1.1 * whoosh(r, 1.0, 180, 1300, 0.15), 0.4 * whoosh(r, 1.0, 1800, 4200, 0.25), thud(40, 0.4)), 0.6, 0.25, 1800, 11)


def sand_rumble(r):
    grit = bp(nz(r, 1.2), 1400, 3600) * (0.4 + 0.6 * lp(nz(r, 1.2), 14) / 0.03).clip(0, 1)
    return mix(rumble(r, 1.2, 130), 0.35 * grit) * swell(1.2, 0.85)


def sand_blast(r):
    spray = bp(nz(r, 0.9), 700, 3400) * env(0.9, 0.004, 5)
    return reverb(drive(mix(thud(27, 0.7, 95), 0.8 * spray, 0.9 * lp(nz(r, 0.5), 600) * env(0.5, 0.002, 5)), 2.4), 0.6, 0.2, 1300, 12)


def sand_wave(r):
    return mix(whoosh(r, 1.3, 400, 2600, 0.2), 0.9 * rumble(r, 1.3, 200) * swell(1.3, 0.2))


def glass_shot(r):
    ring = bells((1830, 2710, 3390, 4120), 0.4, 8)
    return mix(0.5 * ring, whoosh(r, 0.25, 900, 4400, 0.15), 0.8 * thud(70, 0.12, 240))


def glass_rain(r):
    pieces = [at(bells((r.uniform(1500, 2600), r.uniform(2800, 4300)), 0.22, 9) * r.uniform(0.3, 0.9), r.uniform(0, 0.55), 0.9)
              for _ in range(13)]
    return reverb(mix(0.5 * mix(*pieces), 0.9 * crackle(r, 0.7, 30, 4200, 1.2), 0.7 * thud(50, 0.3)), 0.5, 0.2, 3400, 13)


def warden_growl(r):
    deep = throat(r, 1.1, 62, 44, 19, (150, 380, 850))
    clicks = crackle(r, 1.1, 24, 2600, 0.8)
    return drive(mix(1.5 * deep, 0.5 * clicks) * swell(1.1, 0.6), 2.2)


def chitin_swing(r):
    blade = bells((610, 930, 1490), 0.4, 8)
    return drive(mix(1.2 * whoosh(r, 0.45, 220, 2400, 0.35), at(0.3 * blade, 0.12, 0.55), at(0.8 * thud(42, 0.3), 0.14, 0.55)), 1.7)


def bone_volley(r):
    cracks = [at(mix(bp(nz(r, 0.04), 900, 3400) * env(0.04, 0.0004, 7), 0.8 * sweep(520, 190, 0.05) * env(0.05, 0.0006, 7)),
                 offset, 0.75) * r.uniform(0.6, 1) for offset in (0.0, 0.05, 0.09, 0.13, 0.18, 0.22, 0.27)]
    return reverb(drive(mix(*cracks, 0.8 * thud(48, 0.3)), 2), 0.35, 0.18, 2100, 14)


def chitin_slam(r):
    plate = (tone(96, 0.5) + 0.7 * tone(171, 0.5) + 0.4 * tone(288, 0.5)) * env(0.5, 0.001, 7)
    return reverb(drive(mix(thud(25, 0.8, 100), 0.8 * plate, 0.8 * crackle(r, 0.5, 24, 1900)), 2.5), 0.7, 0.24, 1200, 15)


def hair_lash(r):
    crack = hp(nz(r, 0.018), 1300) * env(0.018, 0.0002, 6)
    return reverb(mix(whoosh(r, 0.26, 500, 3600, 0.75), at(1.3 * crack, 0.19, 0.4), at(0.6 * thud(70, 0.14), 0.19, 0.4)), 0.4, 0.22, 2600, 16)


def ghost_grab(r):
    choir = sum(form(osc(np.full(int(SR * 0.7), base) * (1 + 0.01 * np.sin(2 * np.pi * 6 * t(0.7) + base)), "saw"), (560, 1250))
                for base in (174, 185, 208))
    return reverb(mix(0.7 * choir * env(0.7, 0.03, 4), whoosh(r, 0.5, 300, 2100, 0.3)), 0.9, 0.38, 2000, 17)


def whisper(r):
    x = t(1.3)
    words = np.clip(np.sin(2 * np.pi * 3.7 * x) + 0.6 * np.sin(2 * np.pi * 5.9 * x + 1), 0, 1.6)
    voices = form(nz(r, 1.3), (650, 1500, 2700)) * words + 0.6 * form(nz(r, 1.3), (480, 1900)) * np.roll(words, 5200)
    return reverb(voices * swell(1.3, 0.55), 1.0, 0.45, 2800, 18)


def memory_fade(r):
    reverse = bells((392, 587, 831, 1175), 0.8, 4)[::-1]
    return reverb(mix(0.6 * reverse, 0.7 * whoosh(r, 0.8, 300, 1900, 0.85)), 0.7, 0.35, 2400, 19)


def memory_fall(r):
    drops = [at(bells((freq, freq * 1.51), 0.3, 7), offset, 0.95) for freq, offset in ((880, 0), (659, 0.08), (784, 0.17), (494, 0.27))]
    return reverb(mix(0.5 * mix(*drops), 0.8 * thud(46, 0.35), 0.5 * whoosh(r, 0.4, 500, 2500, 0.1)), 0.8, 0.35, 2300, 20)


def flesh_slam(r):
    slap = lp(nz(r, 0.16), 1000) * env(0.16, 0.001, 7)
    return reverb(drive(mix(1.1 * thud(30, 0.5, 105), 1.1 * slap, 0.7 * bubbles(r, 0.6, 12, 90, 240)), 2.3), 0.45, 0.2, 1100, 21)


def blood_spit(r):
    gush = bp(nz(r, 0.35), 180, 1500) * env(0.35, 0.006, 5)
    return drive(mix(gush, 0.9 * sweep(260, 70, 0.25) * env(0.25, 0.002, 5), 0.7 * bubbles(r, 0.4, 9, 110, 300)), 2)


def vein_lash(r):
    snap = bp(nz(r, 0.05), 400, 2200) * env(0.05, 0.0005, 6)
    return reverb(drive(mix(1.2 * whoosh(r, 0.5, 120, 1300, 0.4), at(snap, 0.2, 0.7), at(1.1 * thud(33, 0.4), 0.2, 0.7),
                            at(0.6 * bubbles(r, 0.4, 8, 100, 260), 0.22, 0.7)), 2), 0.5, 0.2, 1300, 22)


def heartbeat(_):
    first, second = thud(32, 0.28, 72), thud(30, 0.3, 60)
    return reverb(drive(mix(1.2 * first, at(0.85 * second, 0.24, 0.7)), 1.8), 0.5, 0.2, 700, 23)


STRIKE_SOUNDS = {
    "AcidCharge": (acid_charge, 0.45), "AcidSpit": (acid_spit, 0.7), "AcidSplash": (acid_splash, 0.6),
    "GroundCrack": (ground_crack, 0.6), "Eruption": (eruption, 0.9), "SporeHiss": (spore_hiss, 0.45),
    "SporeBurst": (spore_burst, 0.7), "ShellGrind": (shell_grind, 0.5), "ShellSlam": (shell_slam, 0.85),
    "StalkerHiss": (stalker_hiss, 0.55), "StalkerSlash": (stalker_slash, 0.8), "HollowWail": (hollow_wail, 0.6),
    "HollowGrasp": (hollow_grasp, 0.75), "FleshTear": (flesh_tear, 0.6), "MimicBite": (mimic_bite, 0.85),
    "BroodCall": (brood_call, 0.85), "RootCreak": (root_creak, 0.65), "RootSpear": (root_spear, 0.9),
    "SporeWave": (spore_wave, 0.8), "SandRumble": (sand_rumble, 0.65), "SandBlast": (sand_blast, 0.95),
    "SandWave": (sand_wave, 0.8), "GlassShot": (glass_shot, 0.75), "GlassRain": (glass_rain, 0.75),
    "WardenGrowl": (warden_growl, 0.7), "ChitinSwing": (chitin_swing, 0.9), "BoneVolley": (bone_volley, 0.85),
    "ChitinSlam": (chitin_slam, 1.0), "HairLash": (hair_lash, 0.85), "GhostGrab": (ghost_grab, 0.8),
    "Whisper": (whisper, 0.6), "MemoryFade": (memory_fade, 0.65), "MemoryFall": (memory_fall, 0.75),
    "FleshSlam": (flesh_slam, 0.95), "BloodSpit": (blood_spit, 0.8), "VeinLash": (vein_lash, 0.95),
    "Heartbeat": (heartbeat, 0.9),
}


def file_name(sound):
    return "strike_" + "".join("_" + letter.lower() if letter.isupper() else letter for letter in sound).lstrip("_")


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join("Assets", "Audio", "SFX")
    os.makedirs(out, exist_ok=True)
    for index, (sound, (make, _)) in enumerate(STRIKE_SOUNDS.items()):
        data = render(file_name(sound), make(R(2000 + index)))
        wavfile.write(os.path.join(out, file_name(sound) + ".wav"), SR, data)
        print(f"{file_name(sound)}.wav  {len(data) / SR:.2f}s")
