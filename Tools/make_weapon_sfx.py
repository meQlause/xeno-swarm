"""Synthesizes procedural CC0 weapon fire & reload SFX as 44.1kHz 16-bit mono WAVs.
Usage: python Tools/make_weapon_sfx.py [output_dir]"""
import os
import sys
import numpy as np
from scipy.io import wavfile

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from make_sfx import (
    SR, t, R, nz, env, glide, osc, sweep, tone,
    lp, hp, bp, mix, at, drive, reverb, grain, shelf_cut, render,
)


def pistol_shot(seed, pitch_scale):
    r = R(seed)
    d = 0.14
    crack = hp(nz(r, 0.014), 1900 * pitch_scale) * env(0.014, 0.0002, 7)
    punch = sweep(240 * pitch_scale, 58, 0.09, "sine", 5.5) * env(0.09, 0.0006, 8)
    snap = lp(sweep(1150 * pitch_scale, 210, 0.06, "saw", 6.5), 3400) * env(0.06, 0.0004, 8)
    bolt = at(0.35 * bp(nz(r, 0.025), 1400, 3800) * env(0.025, 0.0004, 9), 0.015, d)
    tail = at(0.22 * lp(nz(r, 0.08), 1800) * env(0.08, 0.001, 7), 0.01, d)
    x = drive(mix(0.85 * crack, 0.95 * punch, 0.55 * snap, bolt, tail), 2.1)
    return shelf_cut(reverb(x, 0.14, 0.12, 1800, seed + 10)[:int(SR * d)], 4200, 0.5)


def minigun_shot(seed, pitch_scale):
    r = R(seed)
    d = 0.085
    thump = sweep(190 * pitch_scale, 52, 0.065, "sine", 6.0) * env(0.065, 0.0004, 9)
    bark = lp(sweep(680 * pitch_scale, 130, 0.055, "square", 5.5), 2400) * env(0.055, 0.0004, 9)
    burst = bp(nz(r, 0.04), 600, 2900) * env(0.04, 0.0003, 9)
    clack = at(0.35 * bp(nz(r, 0.018), 1600, 3600) * env(0.018, 0.0003, 10), 0.008, d)
    x = drive(mix(0.95 * thump, 0.55 * bark, 0.7 * burst, clack), 2.2)
    return x[:int(SR * d)]


def arcgun_shot(seed, pitch_scale):
    r = R(seed)
    d = 0.22
    x = t(d)
    fm = np.sin(2 * np.pi * (42 * pitch_scale) * x) * 320
    zap_f = glide(1700 * pitch_scale, 190, d, 5.0) + fm
    zap = lp(osc(zap_f, "saw"), 4200) * env(d, 0.0005, 6.5)
    sparks = bp(nz(r, d), 1500, 4600) * (r.random(len(x)) > 0.88) * env(d, 0.0005, 5.5)
    pop = hp(nz(r, 0.012), 1600) * env(0.012, 0.0002, 6)
    sub = sweep(150 * pitch_scale, 48, 0.11, "sine", 5.0) * env(0.11, 0.0008, 7)
    crackle = mix(*[at(0.55 * grain(r, 0.007, 4000, 1.1, 6), off, d)
                    for off in (0.015, 0.042, 0.078, 0.115)])
    y = drive(mix(0.65 * zap, 0.9 * sparks, 0.65 * pop, 0.7 * sub, crackle), 1.9)
    return reverb(y, 0.22, 0.18, 2600, seed + 10)[:int(SR * d)]


def rifle_shot(seed, pitch_scale):
    r = R(seed)
    d = 0.16
    crack = hp(nz(r, 0.012), 1500 * pitch_scale) * env(0.012, 0.0002, 7)
    bark = bp(nz(r, 0.06), 420, 2600) * env(0.06, 0.0004, 8)
    punch = sweep(210 * pitch_scale, 50, 0.1, "sine", 6) * env(0.1, 0.0006, 7)
    bolt = at(0.3 * bp(nz(r, 0.02), 1500, 3600) * env(0.02, 0.0004, 9), 0.03, d)
    y = drive(mix(0.7 * crack, 0.8 * bark, punch, bolt), 2.4)
    return reverb(y, 0.16, 0.14, 1700, seed + 10)[:int(SR * d)]


def launcher_shot():
    r = R(1460)
    d = 0.42
    thoomp = sweep(150, 38, 0.26, "sine", 4.5) * env(0.26, 0.002, 5)
    hollow = bp(nz(r, 0.12), 160, 620) * env(0.12, 0.002, 6)
    clack = 0.5 * bp(nz(r, 0.016), 900, 2800) * env(0.016, 0.0003, 9)
    hum = 0.35 * sweep(320, 760, 0.3, "sine", -1.5) * env(0.3, 0.03, 4.5)
    y = drive(mix(thoomp, 0.9 * hollow, clack, at(hum, 0.05, d)), 1.9)
    return reverb(y, 0.3, 0.2, 1500, 1461)[:int(SR * d)]


def railgun_shot():
    r = R(1470)
    d = 0.62
    x = t(d)
    snap = hp(nz(r, 0.018), 1200) * env(0.018, 0.0002, 6)
    slam = sweep(130, 28, 0.36, "sine", 4) * env(0.36, 0.001, 5)
    coil = lp(osc(glide(2600, 130, d, 7) * (1 + 0.05 * np.sin(2 * np.pi * 57 * x)), "saw"), 3800) * env(d, 0.0005, 7)
    crackle = mix(*[at(0.6 * grain(r, 0.009, 4200, 1.0, 6), off, d) for off in (0.05, 0.09, 0.15, 0.21, 0.3, 0.41)])
    y = drive(mix(0.9 * snap, slam, 0.7 * coil, crackle), 2.3)
    return reverb(y, 0.5, 0.26, 2400, 1471)[:int(SR * d)]


def flamer_shot(seed):
    r = R(seed)
    d = 0.36
    x = t(d)
    swell = np.minimum(1, x / 0.05) * np.minimum(1, (d - x) / 0.16)
    flutter = 1 + 0.35 * lp(nz(r, d), 26) / 0.04
    roar = bp(nz(r, d), 90, 720) * np.clip(flutter, 0.3, 2)
    rush = 0.5 * bp(nz(r, d), 700, 2600)
    pops = lp(nz(r, d) * (r.random(len(x)) > 0.996), 2400) * 2.2
    return drive(mix(1.5 * roar, rush, pops) * swell, 1.8)


def cryo_shot():
    r = R(1410)
    d = 0.25
    x = t(d)
    hiss = bp(nz(r, d), 1400, 4600) * env(d, 0.003, 4.5)
    jet = bp(nz(r, d), 550, 1600) * np.minimum(1, x / 0.015) * np.exp(-5.0 * x / d)
    shimmer = sum(
        a * (tone(f, 0.18) + 0.5 * tone(f * 1.007, 0.18)) * env(0.18, 0.002, k)
        for f, a, k in ((2180, 0.24, 7), (2940, 0.18, 9), (3720, 0.12, 11))
    )
    frost = bp(nz(r, d), 2200, 4800) * (r.random(len(x)) > 0.93) * env(d, 0.001, 5.0)
    thump = sweep(140, 55, 0.08, "sine", 4.5) * env(0.08, 0.001, 8)
    y = drive(mix(0.85 * hiss, 0.5 * jet, shimmer, 0.75 * frost, 0.45 * thump), 1.4)
    return reverb(y, 0.24, 0.2, 3200, 1411)[:int(SR * d)]


def saw_shot():
    r = R(1420)
    d = 0.30
    x = t(d)
    spin_f = glide(420, 880, 0.12, 2.0)
    spin_f = np.concatenate([spin_f, glide(880, 620, d - 0.12, 1.5)])[:len(x)]
    blade = (osc(spin_f, "saw") + 0.5 * osc(spin_f * 1.49, "square")) * (0.7 + 0.3 * np.sin(2 * np.pi * 38 * x))
    blade = bp(blade, 450, 3800) * env(d, 0.003, 4.0)
    zing = (tone(1480, d) + 0.45 * tone(2210, d)) * env(d, 0.002, 6.5)
    launch = mix(
        0.85 * sweep(165, 52, 0.12, "sine", 4.5) * env(0.12, 0.001, 7),
        0.55 * bp(nz(r, 0.04), 800, 2800) * env(0.04, 0.0005, 8),
    )
    y = drive(mix(0.75 * blade, 0.35 * zing, launch), 1.8)
    return reverb(y, 0.22, 0.16, 2200, 1421)[:int(SR * d)]


def mine_shot():
    r = R(1430)
    d = 0.28
    thump = sweep(175, 52, 0.12, "sine", 4.2) * env(0.12, 0.001, 6.5)
    puff = bp(nz(r, 0.09), 260, 1200) * env(0.09, 0.001, 7.5)
    arm_click = bp(nz(r, 0.016), 1300, 3800) * env(0.016, 0.0003, 9)
    arm_tone = 0.38 * tone(880, 0.055) * env(0.055, 0.001, 8)
    y = drive(mix(0.95 * thump, 0.55 * puff, at(arm_click, 0.09, d), at(arm_tone, 0.13, d)), 1.7)
    return reverb(y, 0.18, 0.14, 1600, 1431)[:int(SR * d)]


def drone_shot():
    r = R(1440)
    d = 0.34
    x = t(d)
    servo = lp(osc(glide(220, 560, 0.16, 1.8), "saw") + 0.4 * osc(glide(440, 1120, 0.16, 1.8), "sine"), 2200)
    servo = servo * np.minimum(1, x[:len(servo)] / 0.015) * np.exp(-3.5 * x[:len(servo)] / 0.16)
    pop = mix(0.6 * sweep(190, 85, 0.06, "sine", 4) * env(0.06, 0.001, 8),
              0.4 * bp(nz(r, 0.025), 900, 2800) * env(0.025, 0.0004, 8))
    chime = mix(
        at(0.42 * tone(660, 0.09) * env(0.09, 0.003, 6), 0.14, d),
        at(0.45 * tone(990, 0.14) * env(0.14, 0.003, 6), 0.20, d),
    )
    y = drive(mix(pop, at(0.55 * servo, 0.02, d), chime), 1.4)
    return reverb(y, 0.25, 0.2, 2400, 1441)[:int(SR * d)]


def blackhole_shot():
    r = R(1450)
    d = 0.48
    x = t(d)
    warp_f = 92 * np.exp(-5.0 * x) + 28 + 26 * (x / d) ** 2
    sub = osc(warp_f, "sine") * np.minimum(1, x / 0.012) * np.exp(-2.8 * x / d)
    whoosh_env = np.sin(np.pi * np.minimum(1, x / 0.35)) ** 1.6 * np.exp(-2.2 * np.maximum(0, x - 0.18) / d)
    whoosh = bp(nz(r, d), 140, 1100) * whoosh_env
    eerie = lp(osc(glide(185, 62, d, 2.2), "saw") + 0.7 * osc(glide(189, 64, d, 2.2), "saw"), 750)
    eerie = eerie * whoosh_env
    snap = at(0.6 * sweep(120, 32, 0.18, "sine", 4.5) * env(0.18, 0.002, 5.5), 0.16, d)
    y = drive(mix(0.95 * sub, 0.65 * whoosh, 0.45 * eerie, snap), 2.1)
    return reverb(y, 0.45, 0.26, 1500, 1451)[:int(SR * d)]


def reload_mag():
    r = R(1501)
    d = 0.56
    eject = mix(0.65 * bp(nz(r, 0.022), 1100, 3600) * env(0.022, 0.0003, 9),
                0.35 * sweep(340, 160, 0.035, "sine", 4) * env(0.035, 0.001, 8))
    insert = mix(0.75 * sweep(185, 68, 0.065, "sine", 4.5) * env(0.065, 0.001, 8),
                 0.6 * bp(nz(r, 0.03), 800, 2600) * env(0.03, 0.0004, 8))
    rack_pull = mix(0.65 * bp(nz(r, 0.035), 1400, 4000) * env(0.035, 0.0004, 8),
                    0.4 * tone(540, 0.03) * env(0.03, 0.0005, 9))
    rack_snap = mix(0.8 * bp(nz(r, 0.025), 1600, 4400) * env(0.025, 0.0003, 9),
                    0.55 * sweep(280, 110, 0.045, "sine", 5) * env(0.045, 0.0005, 8))
    y = drive(mix(eject, at(insert, 0.16, d), at(rack_pull, 0.34, d), at(rack_snap, 0.43, d)), 1.6)
    return reverb(y, 0.16, 0.12, 1800, 1502)[:int(SR * d)]


def reload_shell():
    r = R(1511)
    d = 0.78
    parts = []
    for off, f0 in ((0.02, 260), (0.17, 275), (0.32, 290)):
        shell = mix(0.65 * sweep(f0, 95, 0.045, "sine", 4.5) * env(0.045, 0.0006, 8),
                    0.55 * bp(nz(r, 0.02), 1200, 3600) * env(0.02, 0.0003, 9))
        parts.append(at(shell, off, d))
    chk1 = mix(0.75 * bp(nz(r, 0.04), 900, 3200) * env(0.04, 0.0004, 8),
               0.6 * sweep(210, 85, 0.06, "sine", 4) * env(0.06, 0.001, 7))
    chk2 = mix(0.85 * bp(nz(r, 0.035), 1100, 3800) * env(0.035, 0.0004, 8),
               0.7 * sweep(250, 95, 0.055, "sine", 4.5) * env(0.055, 0.001, 8))
    parts.extend([at(chk1, 0.50, d), at(chk2, 0.62, d)])
    return reverb(drive(mix(*parts), 1.8), 0.18, 0.14, 1700, 1512)[:int(SR * d)]


def reload_canister():
    r = R(1521)
    d = 0.72
    bleed = 0.75 * bp(nz(r, 0.22), 1200, 4200) * env(0.22, 0.005, 5.5)
    seat = mix(0.8 * sweep(150, 52, 0.09, "sine", 4) * env(0.09, 0.001, 7),
               0.55 * bp(nz(r, 0.03), 700, 2400) * env(0.03, 0.0005, 8))
    twist = mix(0.65 * bp(nz(r, 0.04), 1400, 3800) * env(0.04, 0.0005, 8),
                0.45 * tone(420, 0.05) * env(0.05, 0.001, 8))
    seal = 0.55 * bp(nz(r, 0.16), 1600, 4400) * env(0.16, 0.004, 7.0)
    y = drive(mix(bleed, at(seat, 0.20, d), at(twist, 0.38, d), at(seal, 0.46, d)), 1.6)
    return reverb(y, 0.2, 0.15, 2200, 1522)[:int(SR * d)]


def reload_heavy():
    r = R(1531)
    d = 0.82
    unclamp = mix(0.7 * bp(nz(r, 0.04), 500, 2200) * env(0.04, 0.0005, 7),
                  0.65 * sweep(160, 62, 0.09, "sine", 4) * env(0.09, 0.001, 6))
    drum = mix(0.95 * sweep(125, 36, 0.16, "sine", 4) * env(0.16, 0.001, 5.5),
               0.5 * lp(nz(r, 0.08), 800) * env(0.08, 0.001, 7),
               0.4 * tone(145, 0.14) * env(0.14, 0.002, 7))
    slam1 = mix(0.8 * bp(nz(r, 0.035), 700, 2800) * env(0.035, 0.0004, 8),
                0.7 * sweep(180, 65, 0.08, "sine", 4.5) * env(0.08, 0.001, 7))
    slam2 = mix(0.85 * bp(nz(r, 0.03), 900, 3200) * env(0.03, 0.0004, 8),
                0.75 * sweep(210, 75, 0.07, "sine", 5) * env(0.07, 0.001, 8))
    y = drive(mix(unclamp, at(drum, 0.20, d), at(slam1, 0.48, d), at(slam2, 0.62, d)), 2.0)
    return reverb(y, 0.24, 0.16, 1500, 1532)[:int(SR * d)]


def reload_tech():
    r = R(1541)
    d = 0.76
    power_dn = 0.55 * sweep(820, 180, 0.18, "sine", 2.5) * env(0.18, 0.003, 4.5)
    click = 0.6 * bp(nz(r, 0.02), 1400, 3800) * env(0.02, 0.0003, 9)
    cx = t(0.28)
    charge = 0.48 * osc(glide(240, 1080, 0.28, -2.0), "sine") * np.minimum(1, cx / 0.03) * np.exp(-1.5 * cx / 0.28)
    beep = mix(
        0.5 * tone(880, 0.06) * env(0.06, 0.002, 7),
        at(0.55 * tone(1320, 0.11) * env(0.11, 0.002, 6), 0.07, 0.20),
    )
    y = drive(mix(power_dn, at(click, 0.20, d), at(charge, 0.26, d), at(beep, 0.55, d)), 1.4)
    return reverb(y, 0.22, 0.16, 2400, 1542)[:int(SR * d)]


WEAPON_SOUNDS = {
    "pistol_shot_01": lambda: pistol_shot(1401, 1.0),
    "pistol_shot_02": lambda: pistol_shot(1402, 0.94),
    "minigun_shot_01": lambda: minigun_shot(1403, 1.0),
    "minigun_shot_02": lambda: minigun_shot(1404, 0.92),
    "rifle_shot_01": lambda: rifle_shot(1480, 1.0),
    "rifle_shot_02": lambda: rifle_shot(1481, 0.93),
    "launcher_shot_01": launcher_shot,
    "railgun_shot_01": railgun_shot,
    "flamer_shot_01": lambda: flamer_shot(1490),
    "flamer_shot_02": lambda: flamer_shot(1491),
    "arcgun_shot_01": lambda: arcgun_shot(1405, 1.0),
    "arcgun_shot_02": lambda: arcgun_shot(1406, 0.93),
    "cryo_shot_01": cryo_shot,
    "saw_shot_01": saw_shot,
    "mine_shot_01": mine_shot,
    "drone_shot_01": drone_shot,
    "blackhole_shot_01": blackhole_shot,
    "reload_mag": reload_mag,
    "reload_shell": reload_shell,
    "reload_canister": reload_canister,
    "reload_heavy": reload_heavy,
    "reload_tech": reload_tech,
}


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join("Assets", "Audio", "SFX")
    os.makedirs(out, exist_ok=True)
    for name, fn in WEAPON_SOUNDS.items():
        data = render(name, fn())
        assert len(data) > 0 and np.abs(data.astype(int)).max() <= 32767, name
        wavfile.write(os.path.join(out, name + ".wav"), SR, data)
        print(f"{name}.wav  {len(data) / SR:.2f}s")
