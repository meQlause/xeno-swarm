"""The look of every element: each effect is a list of particle layers, sizes in metres and times in seconds."""

FLAMES, ELECTRIC = (0, 3), (4, 7)
SNOWFLAKE, SHARD, ICE_BURST, FROST = (8, 8), (9, 9), (10, 10), (11, 11)
PRONGS, SWIRL, SMOKE, GLOW = (12, 12), (13, 13), (14, 14), (15, 15)

HOLD = [(0, 1), (0.6, 1), (1, 0)]
FADE = [(0, 1), (1, 0)]
RISE_FADE = [(0, 0), (0.18, 1), (1, 0)]
FLASH = [(0, 0.6), (0.25, 1), (1, 0.5)]
SHRINK = [(0, 1), (1, 0)]
SWELL = [(0, 0.35), (1, 1)]

FIRE = [(0, (1, 0.92, 0.55)), (0.25, (1, 0.62, 0.14)), (0.65, (1, 0.24, 0.03)), (1, (0.45, 0.05, 0.01))]
FLAME_BODY = [(0, (1, 0.7, 0.2)), (0.4, (1, 0.34, 0.05)), (1, (0.5, 0.08, 0.02))]
EMBER = [(0, (1, 0.75, 0.3)), (1, (1, 0.2, 0.02))]
SOOT = [(0, (0.2, 0.16, 0.14)), (1, (0.09, 0.08, 0.08))]
ICE = [(0, (1, 1, 1)), (1, (0.5, 0.85, 1))]
MIST = [(0, (0.92, 0.98, 1)), (1, (0.6, 0.84, 0.98))]
VIOLET = [(0, (1, 0.97, 1)), (0.3, (0.8, 0.66, 1)), (1, (0.42, 0.2, 1))]
GUN = [(0, (1, 0.97, 0.85)), (0.4, (1, 0.8, 0.35)), (1, (1, 0.4, 0.08))]
DUST = [(0, (0.6, 0.54, 0.47)), (1, (0.42, 0.38, 0.34))]
VOID = [(0, (0.95, 0.7, 1)), (0.4, (0.62, 0.2, 1)), (1, (0.2, 0.03, 0.6))]
DARK = [(0, (0.03, 0, 0.07)), (1, (0.08, 0, 0.16))]
PLASMA = [(0, (0.9, 1, 1)), (0.35, (0.25, 0.92, 1)), (1, (0.05, 0.35, 1))]
VOLT = [(0, (0.92, 1, 0.92)), (0.35, (0.35, 1, 0.5)), (1, (0.05, 0.6, 0.3))]


def layer(name, material, **values):
    return {"name": name, "material": material, "alphas": FADE, **values}


def pop(name, colors, size, cells=GLOW, life=0.09, count=1):
    return layer(name, "sheet_add", life=life, size=size, burst=count, cap=max(2, count * 2), cells=cells,
                 colors=colors, alphas=HOLD, grow=FLASH)


def sparks(name, colors, count, speed, size, life, angle, **extra):
    values = {"gravity": 1.6, "stretch": 2.4, "smear": 0.05, **extra}
    return layer(name, "spark", life=life, speed=speed, size=size, burst=count, cap=count[1] * 2, turn=(0, 0),
                 shape=("cone", angle, 0.03), colors=colors, alphas=HOLD, mode="stretch", **values)


STREAMS = {
    "VFX_Stream_Fire": [
        layer("Smoke", "sheet_alpha", life=(0.5, 0.7), speed=(8, 10), size=(0.7, 1.1), rate=12, cap=12, cells=SMOKE,
              shape=("cone", 9, 0.05), colors=SOOT, alphas=[(0, 0), (0.45, 0), (0.7, 0.34), (1, 0)],
              grow=SWELL, spin=(-60, 60), gravity=-0.25, order=3),
        layer("Body", "sheet_alpha", life=(0.4, 0.5), speed=(10.5, 13), size=(1.2, 1.8), rate=58, cap=34, cells=FLAMES,
              shape=("cone", 11, 0.05), colors=FLAME_BODY, alphas=[(0, 0.9), (0.6, 0.75), (1, 0)],
              grow=[(0, 0.3), (0.35, 0.65), (1, 1)], spin=(-220, 220), gravity=-0.15, order=1),
        layer("Core", "sheet_add", life=(0.28, 0.42), speed=(10.5, 13), size=(0.85, 1.25), rate=50, cap=26, cells=FLAMES,
              shape=("cone", 8, 0.03), colors=FIRE, alphas=[(0, 1), (0.5, 0.8), (1, 0)],
              grow=[(0, 0.32), (0.4, 0.75), (1, 1)], spin=(-260, 260), gravity=-0.1),
        layer("Heat", "sheet_add", life=(0.3, 0.42), speed=(10.5, 13), size=(1.3, 1.9), rate=26, cap=14, cells=GLOW,
              shape=("cone", 7, 0.03), colors=FLAME_BODY, alphas=[(0, 0.4), (0.6, 0.28), (1, 0)],
              grow=[(0, 0.4), (1, 1)], gravity=-0.1, order=2),
        layer("Embers", "spark", life=(0.45, 0.8), speed=(7, 13), size=(0.05, 0.1), rate=22, cap=24, turn=(0, 0),
              shape=("cone", 17, 0.05), colors=EMBER, alphas=HOLD, mode="stretch", stretch=1.8, smear=0.03,
              gravity=-0.3, order=-1),
    ],
    "VFX_Stream_Frost": [
        layer("Mist", "sheet_alpha", life=(0.45, 0.58), speed=(11.5, 14), size=(1.3, 2.0), rate=40, cap=28, cells=FROST,
              shape=("cone", 13, 0.05), colors=MIST, alphas=[(0, 0.75), (0.55, 0.5), (1, 0)],
              grow=[(0, 0.24), (0.4, 0.65), (1, 1)], spin=(-70, 70), order=2),
        layer("Jet", "sheet_add", life=(0.16, 0.26), speed=(13, 16), size=(0.55, 0.9), rate=44, cap=16, cells=FROST,
              shape=("cone", 4, 0.02), colors=ICE, alphas=[(0, 0.7), (1, 0)], grow=SWELL, spin=(-90, 90)),
        layer("Flakes", "sheet_alpha", life=(0.45, 0.6), speed=(9, 14), size=(0.2, 0.34), rate=26, cap=22,
              cells=SNOWFLAKE, shape=("cone", 18, 0.05), colors=ICE, alphas=[(0, 0), (0.15, 1), (0.75, 1), (1, 0)],
              spin=(-240, 240), order=-1),
        layer("Shards", "sheet_alpha", life=(0.35, 0.46), speed=(14, 17), size=(0.14, 0.22), rate=20, cap=14,
              cells=SHARD, turn=(90, 90), shape=("cone", 12, 0.05), colors=ICE, alphas=HOLD, mode="stretch",
              stretch=2.2, order=-2),
    ],
}

MUZZLES = {
    "VFX_Muzzle_Kinetic": [
        pop("Prongs", GUN, (0.8, 1.05), PRONGS, 0.06),
        pop("Glow", GUN, (0.9, 1.1), GLOW, 0.07),
        sparks("Sparks", GUN, (3, 5), (8, 15), (0.05, 0.08), (0.08, 0.16), 14),
    ],
    "VFX_Muzzle_Shotgun": [
        pop("Prongs", GUN, (1.5, 1.9), PRONGS, 0.08, 2),
        pop("Glow", GUN, (1.7, 2.1), GLOW, 0.1),
        sparks("Embers", EMBER, (12, 18), (6, 18), (0.06, 0.12), (0.14, 0.32), 24),
        layer("Smoke", "sheet_alpha", life=(0.35, 0.6), speed=(1.5, 5), size=(0.5, 0.95), burst=(3, 5), cap=10,
              cells=SMOKE, shape=("cone", 18, 0.05), colors=DUST, alphas=[(0, 0.45), (1, 0)], grow=SWELL,
              spin=(-40, 40), drag=4, order=2),
    ],
    "VFX_Muzzle_Fire": [
        pop("Lick", FIRE, (0.55, 0.8), FLAMES, 0.12, 2),
        pop("Glow", FIRE, (0.7, 0.9), GLOW, 0.1),
    ],
    "VFX_Muzzle_Frost": [
        pop("Glow", ICE, (0.5, 0.7), GLOW, 0.1),
        pop("Burst", ICE, (0.35, 0.5), ICE_BURST, 0.09),
    ],
    "VFX_Muzzle_Shock": [
        pop("Arcs", VIOLET, (1.1, 1.7), ELECTRIC, 0.13, 3),
        pop("Glow", VIOLET, (1.3, 1.6), GLOW, 0.12),
        sparks("Sparks", VIOLET, (4, 7), (4, 10), (0.05, 0.08), (0.12, 0.26), 40),
    ],
    "VFX_Muzzle_Void": [
        layer("Swirl", "sheet_add", life=0.28, size=(1.4, 1.7), burst=2, cap=4, cells=SWIRL, colors=VOID, alphas=HOLD,
              grow=[(0, 1), (1, 0.15)], spin=(500, 700)),
        pop("Glow", VOID, (1.0, 1.2), GLOW, 0.16),
    ],
}

HITS = {
    "VFX_Hit_Kinetic": [
        pop("Flash", GUN, (0.45, 0.65), PRONGS, 0.06),
        sparks("Sparks", GUN, (6, 9), (4, 11), (0.05, 0.09), (0.14, 0.32), 48),
        layer("Dust", "sheet_alpha", life=(0.25, 0.4), speed=(0.6, 2), size=(0.35, 0.6), burst=(1, 2), cap=4,
              cells=SMOKE, shape=("cone", 30, 0.05), colors=DUST, alphas=[(0, 0.45), (1, 0)], grow=SWELL, order=2),
    ],
    "VFX_Hit_Fire": [
        layer("Flames", "sheet_add", life=(0.24, 0.4), speed=(0.6, 1.8), size=(0.6, 1.0), burst=(3, 4), cap=8,
              cells=FLAMES, turn=(-25, 25), shape=("sphere", 0, 0.28), colors=FIRE, alphas=HOLD,
              grow=[(0, 0.5), (0.4, 1), (1, 0.5)], gravity=-0.6),
        sparks("Embers", EMBER, (3, 5), (1.5, 5), (0.05, 0.09), (0.3, 0.55), 60, gravity=-0.4, stretch=1.6),
    ],
    "VFX_Hit_Frost": [
        layer("Shards", "sheet_alpha", life=(0.25, 0.42), speed=(3, 7), size=(0.13, 0.24), burst=(5, 7), cap=14,
              cells=SHARD, turn=(90, 90), shape=("cone", 65, 0.12), colors=ICE, alphas=HOLD, mode="stretch",
              stretch=1.9, gravity=1.4, order=-1),
        layer("Puff", "sheet_alpha", life=(0.35, 0.5), speed=(0.3, 1.2), size=(0.7, 1.1), burst=2, cap=6, cells=FROST,
              shape=("sphere", 0, 0.15), colors=MIST, alphas=[(0, 0.7), (1, 0)], grow=SWELL, spin=(-40, 40), order=2),
        pop("Crystal", ICE, (0.55, 0.8), ICE_BURST, 0.16),
    ],
    "VFX_Hit_Shock": [
        layer("Arcs", "sheet_add", life=(0.1, 0.24), size=(0.8, 1.5), burst=(3, 4), cap=8, cells=ELECTRIC,
              shape=("sphere", 0, 0.2), colors=VIOLET, alphas=HOLD, grow=FLASH, spin=(-500, 500)),
        pop("Glow", VIOLET, (1.0, 1.4), GLOW, 0.14),
        sparks("Sparks", VIOLET, (7, 10), (4, 9), (0.05, 0.09), (0.18, 0.4), 70),
    ],
    "VFX_Hit_Volt": [
        pop("Glow", VOLT, (0.6, 0.85), GLOW, 0.12),
        sparks("Sparks", VOLT, (5, 8), (3, 8), (0.05, 0.08), (0.12, 0.28), 55),
        layer("Ring", "ring", life=0.18, size=0.75, burst=1, cap=2, colors=VOLT, alphas=FADE, grow=SWELL),
    ],
}

BLASTS = {
    "VFX_Blast_Plasma": [
        pop("Flash", PLASMA, (3, 3.4), GLOW, 0.14),
        layer("Ring", "ring", life=0.34, size=7, burst=1, cap=2, colors=PLASMA, alphas=[(0, 0.7), (1, 0)], mode="flat",
              grow=[(0, 0.1), (0.4, 0.75), (1, 1)]),
        layer("Fireball", "sheet_add", life=(0.28, 0.5), speed=(2, 6), size=(1.3, 2.1), burst=(9, 12), cap=16,
              cells=FLAMES, shape=("sphere", 0, 0.5), colors=PLASMA, alphas=HOLD, grow=[(0, 0.4), (0.3, 1), (1, 0.6)],
              spin=(-160, 160), drag=5),
        sparks("Drops", PLASMA, (14, 20), (6, 15), (0.09, 0.16), (0.3, 0.6), 80, shape_pitch=-90),
        layer("Haze", "sheet_alpha", life=(0.6, 0.9), speed=(0.5, 2), size=(1.6, 2.6), burst=(3, 4), cap=6, cells=SMOKE,
              shape=("sphere", 0, 0.8), colors=[(0, (0.3, 0.5, 0.62)), (1, (0.12, 0.17, 0.25))],
              alphas=[(0, 0.5), (1, 0)], grow=SWELL, order=3),
    ],
    "VFX_Blast_Void": [
        layer("Collapse", "sheet_add", life=0.3, size=5.5, burst=1, cap=2, cells=SWIRL, colors=VOID, alphas=[(0, 0.3), (1, 1)],
              mode="flat", grow=[(0, 1), (1, 0.05)], spin=(500, 800)),
        layer("Core", "sheet_alpha", life=0.34, size=2.4, burst=1, cap=2, cells=GLOW, colors=DARK,
              alphas=[(0, 1), (0.8, 1), (1, 0)], grow=[(0, 0.6), (0.5, 1), (1, 0)], order=-2),
        layer("Ring", "ring", life=0.42, size=7, burst=1, cap=2, colors=VOID, alphas=[(0, 0), (0.4, 0), (0.45, 1), (1, 0)],
              mode="flat", grow=[(0, 0.02), (0.4, 0.05), (1, 1)]),
        sparks("Streaks", VOID, (16, 22), (6, 13), (0.08, 0.14), (0.3, 0.55), 80, gravity=0, shape_pitch=-90),
    ],
}

BODIES = {
    "Body_SawBlade": [
        layer("Sparks", "spark", life=(0.12, 0.28), speed=(3, 7), size=(0.05, 0.09), rate=46, cap=20, turn=(0, 0),
              shape=("circle", 0, 0.3), shape_pitch=90, colors=GUN, alphas=HOLD, mode="stretch", stretch=2.2,
              smear=0.04, gravity=1, loops=True, length=1),
        layer("Edge", "ring", life=0.12, size=0.82, rate=16, cap=4, colors=GUN, alphas=[(0, 0), (0.5, 0.45), (1, 0)],
              mode="flat", loops=True, length=1, world=False),
    ],
    "Body_Mine": [
        layer("Blink", "sheet_add", life=0.22, size=1.0, rate=2, cap=2, cells=GLOW,
              colors=[(0, (1, 0.35, 0.25)), (1, (1, 0.05, 0.02))], alphas=RISE_FADE, loops=True, length=1, world=False,
              lift=0.22),
        layer("Scan", "ring", life=0.5, size=1.7, rate=2, cap=2, colors=[(0, (1, 0.2, 0.12)), (1, (1, 0.05, 0.02))],
              alphas=[(0, 0.6), (1, 0)], mode="flat", grow=[(0, 0.2), (1, 1)], loops=True, length=1, world=False,
              lift=0.06),
    ],
    "Body_BlackHole": [
        layer("Swirl", "sheet_add", life=0.7, size=2.1, rate=5, cap=6, cells=SWIRL, colors=VOID,
              alphas=[(0, 0), (0.3, 1), (0.7, 1), (1, 0)], mode="flat", grow=[(0, 1), (1, 0.45)], spin=(420, 560),
              loops=True, length=1, world=False),
        layer("Horizon", "sheet_alpha", life=0.4, size=0.95, rate=8, cap=5, cells=GLOW, colors=DARK,
              alphas=[(0, 0), (0.3, 1), (0.7, 1), (1, 0)], loops=True, length=1, world=False, order=-3),
        layer("Pull", "spark", life=(0.3, 0.45), speed=(-3.2, -2.4), size=(0.05, 0.09), rate=24, cap=14, turn=(0, 0),
              shape=("sphere", 0, 1.15), thickness=0, colors=VOID, alphas=RISE_FADE, mode="stretch", stretch=2.6,
              loops=True, length=1, world=False),
    ],
    "Body_Drone": [
        layer("Thrust", "sheet_add", life=(0.14, 0.22), speed=(1.4, 2.2), size=(0.22, 0.32), rate=26, cap=8, cells=GLOW,
              shape=("cone", 8, 0.05), shape_pitch=90, colors=VOLT, alphas=FADE, grow=SHRINK, loops=True, length=1),
    ],
}
