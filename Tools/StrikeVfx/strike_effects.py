"""The look of every enemy attack. A layer is one particle system: n particles per stamp, r per second while it flows."""
SPLAT, SPLAT_WIDE, DROP, MOTE = (0, 0), (1, 1), (2, 2), (3, 3)
SPORES, DUST = (4, 5), (6, 7)
ARC, SCRATCH, INK, CRACK = (8, 8), (9, 9), (10, 10), (11, 11)
HAND, SHARD, CRACK_B, GLOW = (12, 12), (13, 13), (14, 14), (15, 15)
SPLATS = (0, 1)

HOLD = [(0, 1), (0.6, 1), (1, 0)]
FADE = [(0, 1), (1, 0)]
SOFT = [(0, 0), (0.18, 1), (0.6, 0.8), (1, 0)]
SOLID = [(0, 1), (1, 1)]
STAIN = [(0, 0), (0.06, 0.95), (0.7, 0.85), (1, 0)]
SWELL = [(0, 0.35), (1, 1)]
BLOOM = [(0, 0.15), (0.2, 0.85), (1, 1)]
FLASH = [(0, 0.6), (0.25, 1), (1, 0.4)]
SHRINK = [(0, 1), (1, 0)]
STAND = [(0, 0), (0.1, 1.12), (0.18, 1), (0.72, 1), (1, 0)]
INTO = [(0, 0.2), (0.7, 1), (1, 0.1)]

ACID = [(0, (0.97, 1, 0.5)), (0.35, (0.66, 0.95, 0.12)), (1, (0.22, 0.5, 0.04))]
ACID_WET = [(0, (0.62, 0.88, 0.14)), (1, (0.24, 0.42, 0.06))]
BONE = [(0, (1, 0.97, 0.88)), (0.5, (0.95, 0.82, 0.66)), (1, (0.6, 0.42, 0.36))]
SPARKLE = [(0, (1, 0.9, 0.6)), (1, (1, 0.45, 0.12))]
DIRT = [(0, (0.46, 0.36, 0.28)), (1, (0.3, 0.24, 0.2))]
SANDY = [(0, (0.86, 0.7, 0.48)), (1, (0.62, 0.49, 0.34))]
SUNLIT = [(0, (1, 0.9, 0.68)), (0.5, (0.93, 0.76, 0.52)), (1, (0.7, 0.55, 0.38))]
SPORE = [(0, (1, 0.84, 0.36)), (0.4, (0.86, 0.58, 0.15)), (1, (0.42, 0.27, 0.09))]
SPORE_HOT = [(0, (1, 0.95, 0.6)), (1, (1, 0.6, 0.1))]
SPORE_HAZE = [(0, (0.8, 0.66, 0.26)), (1, (0.46, 0.4, 0.16))]
MOULD = [(0, (0.3, 0.26, 0.08)), (1, (0.16, 0.13, 0.05))]
CRIMSON = [(0, (1, 0.55, 0.4)), (0.35, (0.95, 0.1, 0.1)), (1, (0.35, 0.01, 0.04))]
BLOOD = [(0, (0.62, 0.03, 0.06)), (1, (0.24, 0.01, 0.03))]
GORE = [(0, (0.17, 0.015, 0.025)), (1, (0.1, 0.01, 0.015))]
ROSY = [(0, (1, 0.82, 0.86)), (1, (0.85, 0.42, 0.55))]
MAGENTA = [(0, (1, 0.7, 0.95)), (0.35, (0.95, 0.16, 0.7)), (1, (0.35, 0.01, 0.25))]
INKY = [(0, (0.07, 0.05, 0.08)), (1, (0.03, 0.02, 0.04))]
PALE = [(0, (1, 0.98, 0.92)), (0.5, (0.86, 0.8, 0.76)), (1, (0.5, 0.42, 0.44))]
GLASSY = [(0, (1, 1, 0.96)), (0.5, (0.72, 1, 0.9)), (1, (0.9, 0.6, 0.4))]
EMBERS = [(0, (1, 0.6, 0.25)), (1, (0.9, 0.12, 0.02))]
SCORCH = [(0, (0.09, 0.06, 0.05)), (1, (0.13, 0.1, 0.09))]
PLAIN = [(0, (1, 1, 1)), (1, (1, 1, 1))]


def layer(name, material, **values):
    return {"name": name, "material": material, "alphas": FADE, "loops": True, "length": 1, **values}


def puff(name, colors, n, size, life, speed, **extra):
    values = {"cells": DUST, "alphas": [(0, 0.8), (0.4, 0.55), (1, 0)], "grow": SWELL, "spin": (-40, 40), "drag": 2.5,
              "shape": ("cone", 55, 0.4), "shape_pitch": -90, "order": 2, **extra}
    return layer(name, "alpha", n=n, size=size, life=life, speed=speed, colors=colors, **values)


def glow(name, colors, size, life=0.16, n=1, **extra):
    return layer(name, "add", n=n, size=size, life=life, colors=colors, **{"cells": GLOW, "alphas": HOLD, "grow": FLASH,
                                                                          "lift": 0.4, **extra})


def bits(name, colors, n, speed, size, life, **extra):
    values = {"gravity": 1.8, "stretch": 2.2, "smear": 0.04, "shape": ("cone", 50, 0.2), "shape_pitch": -90,
              "alphas": HOLD, "turn": (0, 0), **extra}
    return layer(name, "spark", n=n, speed=speed, size=size, life=life, colors=colors, mode="stretch", **values)


def drops(name, colors, n, speed, size, life, **extra):
    values = {"cells": DROP, "gravity": 2, "stretch": 1.5, "smear": 0.02, "shape": ("cone", 55, 0.2), "shape_pitch": -90,
              "alphas": HOLD, "turn": (180, 180), "order": -1, **extra}
    return layer(name, "alpha", n=n, speed=speed, size=size, life=life, colors=colors, mode="stretch", **values)


def stain(name, colors, size, life, cells, material="alpha", n=1, **extra):
    return layer(name, material, n=n, size=size, life=life, colors=colors, **{"cells": cells, "alphas": STAIN, "grow": [
        (0, 0.55), (0.05, 1), (1, 1.04)], "mode": "flat", "lift": 0.05, "order": 6, **extra})


def solid(name, mesh, n, size, life, **extra):
    values = {"colors": PLAIN, "alphas": SOLID, "grow": STAND, "mode": "mesh", "mesh": mesh, "lean": 9, **extra}
    return layer(name, "solid", n=n, size=size, life=life, **values)


def debris(name, colors, n, speed, size, life, **extra):
    values = {"gravity": 2.4, "grow": [(0, 1), (0.8, 1), (1, 0)], "lean": 180, "spin": (-420, 420), "colors": colors,
              "shape": ("cone", 48, 0.3), "shape_pitch": -90, **extra}
    return solid(name, "Strike_Rock", n, size, life, speed=speed, **values)


def slash(name, colors, size, life=0.17, **extra):
    values = {"mesh": "Strike_Slash", "mode": "mesh", "grow": [(0, 0.62), (0.4, 1), (1, 1.12)], "alphas": [
        (0, 1), (0.45, 0.9), (1, 0)], "turns": True, **extra}
    return layer(name, "ribbon", n=1, size=size, life=life, colors=colors, **values)


def front(name, colors, size, life=0.35, **extra):
    return layer(name, "ring", size=size, life=life, colors=colors, **{"n": 1, "mode": "flat", "alphas": [(0, 0.9), (1, 0)],
                                                                           "grow": BLOOM, "lift": 0.08, "turn": (0, 0),
                                                                           **extra})


def pulled(name, colors, r, size, radius, life=(0.3, 0.45), **extra):
    values = {"speed": (-radius / 0.42, -radius / 0.5), "shape": ("sphere", 0, radius), "thickness": 0, "alphas": SOFT,
              "gravity": 0, **extra}
    return layer(name, "spark", r=r, size=size, life=life, colors=colors, mode="stretch", stretch=2.6, turn=(0, 0),
                 **values)


ALIENS = {
    "Strike_Claw_Gather": [glow("Glint", BONE, (0.4, 0.55), 0.3, lift=0, alphas=SOFT)],
    "Strike_Claw_Hit": [
        slash("Swipe", BONE, 1.35),
        bits("Chips", SPARKLE, 4, (3, 7), (0.05, 0.08), (0.12, 0.24), shape=("cone", 40, 0.1), shape_pitch=0),
    ],
    "Strike_Acid_Gather": [
        layer("Swell", "add", n=1, size=(0.8, 1), life=0.42, colors=ACID, cells=GLOW, alphas=SOFT, grow=[(0, 0.2), (1, 1)]),
        drops("Drool", ACID_WET, 0, (0.2, 0.8), (0.12, 0.2), (0.3, 0.45), r=16, shape=("sphere", 0, 0.15)),
    ],
    "Strike_Acid_Shot": [
        glow("Flash", ACID, (1, 1.3), 0.12, lift=0),
        drops("Spray", ACID_WET, 9, (5, 11), (0.14, 0.26), (0.18, 0.34), shape=("cone", 20, 0.08), shape_pitch=0),
        layer("Mist", "alpha", n=2, size=(0.6, 0.9), life=(0.25, 0.4), speed=(1.5, 3.5), colors=ACID_WET, cells=DUST,
              shape=("cone", 14, 0.05), alphas=[(0, 0.6), (1, 0)], grow=SWELL),
    ],
    "Strike_Acid_Splash": [
        layer("Burst", "alpha", n=1, size=(1.5, 1.9), life=0.2, colors=ACID_WET, cells=SPLATS, alphas=HOLD, grow=BLOOM,
              lift=0.3),
        glow("Flash", ACID, (1.5, 1.9), 0.14),
        drops("Drops", ACID_WET, 10, (3, 7), (0.14, 0.26), (0.3, 0.55)),
        stain("Puddle", ACID_WET, (1.5, 2), 2.6, SPLATS),
        bits("Fizz", ACID, 6, (0.4, 1.4), (0.05, 0.09), (0.5, 1), gravity=-0.2, stretch=1.2, lift=0.1),
    ],
    "Strike_Burrow_Gather": [
        stain("Cracks", [(0, (1, 0.62, 0.3)), (1, (0.95, 0.25, 0.08))], (3, 3.4), 1.5, CRACK, "add", alphas=[
            (0, 0), (0.7, 0.75), (1, 1)], grow=[(0, 0.35), (1, 1)]),
        puff("Leak", DIRT, 0, (0.6, 1), (0.4, 0.7), (0.6, 1.6), r=9, shape=("cone", 40, 1)),
        debris("Hop", DIRT, 0, (1.2, 2.6), (0.12, 0.2), (0.3, 0.5), r=14, shape=("cone", 25, 1.1)),
    ],
    "Strike_Burrow_Erupt": [
        debris("Rocks", DIRT, 13, (5, 10), (0.25, 0.55), (0.6, 0.95)),
        puff("Column", DIRT, 6, (1.5, 2.4), (0.5, 0.85), (2, 6), shape=("cone", 22, 0.5)),
        puff("Skirt", DIRT, 6, (1.1, 1.8), (0.4, 0.7), (3, 5), shape=("circle", 0, 0.5), shape_pitch=90),
        stain("Hole", SCORCH, (3, 3.4), 3.2, CRACK_B),
        front("Shock", SANDY, 5.4, 0.28, alphas=[(0, 0.5), (1, 0)]),
    ],
    "Strike_Spore_Gather": [
        glow("Core", SPORE_HOT, (1.1, 1.4), 0.4, lift=0, alphas=SOFT, grow=[(0, 0.3), (0.5, 1), (0.7, 0.7), (1, 1.2)]),
        pulled("Pull", SPORE_HOT, 26, (0.06, 0.1), 1.1),
    ],
    "Strike_Spore_Burst": [
        glow("Flash", SPORE_HOT, (2.6, 3), 0.14, lift=0.6),
        layer("Cloud", "alpha", n=6, size=(1.4, 2.2), life=(0.6, 1), speed=(2, 4.5), colors=SPORE, cells=SPORES, drag=4,
              shape=("sphere", 0, 0.3), alphas=[(0, 0.95), (0.5, 0.6), (1, 0)], grow=SWELL, spin=(-60, 60), lift=0.6),
        layer("Motes", "add", n=14, size=(0.12, 0.24), life=(0.6, 1.2), speed=(3, 7), colors=SPORE_HOT, cells=MOTE, drag=3,
              shape=("sphere", 0, 0.2), alphas=HOLD, gravity=0.12, lift=0.6),
    ],
    "Strike_Shell_Gather": [
        puff("Scrape", DIRT, 2, (0.7, 1.1), (0.3, 0.5), (1, 2), r=10, shape=("cone", 60, 0.7)),
        glow("Slits", ACID, (1.1, 1.4), 0.4, lift=0.7, alphas=[(0, 0), (0.4, 0.5), (1, 0)]),
    ],
    "Strike_Shell_Slam": [
        front("Shock", BONE, 4.6, 0.3),
        stain("Cracks", SCORCH, (2.6, 3), 2.8, CRACK),
        debris("Rocks", DIRT, 8, (3, 6.5), (0.18, 0.36), (0.4, 0.7), shape=("cone", 60, 0.5)),
        puff("Skirt", SANDY, 8, (0.9, 1.5), (0.35, 0.6), (4, 6.5), shape=("circle", 0, 0.4), shape_pitch=90),
    ],
    "Strike_Stalker_Gather": [
        glow("Eyes", CRIMSON, (0.55, 0.7), 0.4, lift=0, alphas=SOFT),
        layer("Shade", "alpha", n=2, r=14, size=(0.7, 1.1), life=(0.3, 0.5), speed=(0.2, 0.8), colors=INKY, cells=DUST,
              shape=("sphere", 0, 0.5), alphas=[(0, 0), (0.3, 0.6), (1, 0)], grow=SWELL),
    ],
    "Strike_Stalker_Wake": [
        layer("Shade", "alpha", r=52, size=(0.8, 1.2), life=(0.22, 0.36), colors=INKY, cells=DUST, order=3,
              shape=("sphere", 0, 0.25), alphas=[(0, 0.8), (1, 0)], grow=SHRINK),
        layer("Streak", "spark", r=60, size=(0.05, 0.09), life=(0.16, 0.26), speed=(-6, -3), colors=CRIMSON, turn=(0, 0),
              shape=("cone", 12, 0.45), alphas=HOLD, mode="stretch", stretch=4),
    ],
    "Strike_Stalker_Slash": [
        slash("Left", CRIMSON, 1.5, 0.2, tilt=24),
        slash("Right", BONE, 1.25, 0.24, tilt=-28),
        layer("Scratch", "add", n=1, size=(1.2, 1.4), life=0.2, colors=CRIMSON, cells=SCRATCH, alphas=HOLD, grow=FLASH,
              turn=(-25, 25)),
        drops("Blood", BLOOD, 7, (3, 7), (0.1, 0.18), (0.25, 0.45), shape=("cone", 35, 0.1), shape_pitch=-15),
    ],
    "Strike_Hollow_Gather": [
        front("Call", PALE, 2.6, 0.42, mode="billboard", r=5, alphas=[(0, 0), (0.3, 0.5), (1, 0)], lift=0),
        layer("Breath", "alpha", r=12, size=(0.5, 0.9), life=(0.4, 0.6), speed=(0.3, 1), colors=PALE, cells=DUST,
              shape=("cone", 25, 0.1), alphas=[(0, 0), (0.3, 0.4), (1, 0)], grow=SWELL),
    ],
    "Strike_Hollow_Grasp": [
        layer("Hands", "alpha", n=3, size=(0.9, 1.25), life=(0.35, 0.5), speed=(0.4, 1.4), colors=PALE, cells=HAND,
              turn=(-55, 55), shape=("sphere", 0, 0.45), alphas=[(0, 0), (0.15, 1), (0.6, 0.8), (1, 0)], grow=BLOOM, order=-2),
        layer("Ink", "alpha", n=1, size=(1.5, 1.8), life=0.4, colors=INKY, cells=INK, alphas=HOLD, grow=BLOOM),
        layer("Wisps", "alpha", n=5, size=(0.4, 0.7), life=(0.4, 0.7), speed=(0.6, 2), colors=INKY, cells=DUST,
              shape=("sphere", 0, 0.3), alphas=[(0, 0.7), (1, 0)], grow=SHRINK, gravity=-0.15),
    ],
    "Strike_Mimic_Gather": [
        layer("Tear", "add", n=1, size=(1.3, 1.6), life=0.7, colors=MAGENTA, cells=CRACK, alphas=[(0, 0), (0.6, 0.9), (1, 0)],
              grow=[(0, 0.3), (1, 1)]),
        drops("Flesh", [(0, (0.6, 0.05, 0.36)), (1, (0.22, 0.01, 0.14))], 3, (1, 3), (0.1, 0.2), (0.3, 0.5), r=12,
              shape=("sphere", 0, 0.3)),
    ],
    "Strike_Mimic_Wake": [
        layer("Ghost", "add", r=34, size=(0.7, 1), life=(0.16, 0.26), colors=MAGENTA, cells=GLOW, shape=("sphere", 0, 0.3),
              alphas=[(0, 0.5), (1, 0)], grow=SHRINK),
        layer("Rags", "alpha", r=30, size=(0.12, 0.24), life=(0.3, 0.5), speed=(0.5, 2), gravity=0.8, cells=SHARD,
              colors=[(0, (0.55, 0.5, 0.48)), (1, (0.2, 0.05, 0.14))], shape=("sphere", 0, 0.4), alphas=HOLD, spin=(-300, 300)),
    ],
    "Strike_Mimic_Bite": [
        layer("Jaws", "solid", n=1, size=1.5, life=0.3, colors=PLAIN, alphas=SOLID, mode="mesh", mesh="Strike_Jaws",
              turns=True, grow=[(0, 0.5), (0.25, 1.15), (0.5, 0.8), (0.8, 0.85), (1, 0)], lift=-0.6),
        layer("Gore", "alpha", n=1, size=(1.4, 1.7), life=0.24, colors=BLOOD, cells=SPLATS, alphas=HOLD, grow=BLOOM),
        glow("Flash", MAGENTA, (1.6, 2), 0.14, lift=0),
        drops("Drops", BLOOD, 9, (3, 7), (0.1, 0.2), (0.3, 0.5)),
    ],
}

TITAN = {
    "Strike_Titan_Gather": [
        pulled("Pull", ACID, 40, (0.07, 0.12), 3.2, shape_pitch=0),
        puff("Rumble", DIRT, 0, (1.2, 2), (0.4, 0.7), (0.8, 2), r=16, shape=("cone", 60, 2.6)),
    ],
    "Strike_Titan_Stomp": [
        debris("Rocks", DIRT, 1, (5, 10), (0.25, 0.6), (0.6, 1)),
        puff("Dust", DIRT, 2, (1.8, 2.9), (0.5, 0.9), (2.5, 6)),
        stain("Cracks", SCORCH, (2, 3), 2.6, CRACK),
        stain("Seep", ACID, (2, 3), 0.8, CRACK, "add", n=0.5, alphas=[(0, 0.7), (0.3, 0.4), (1, 0)]),
        drops("Bile", ACID_WET, 2, (4, 8), (0.16, 0.3), (0.4, 0.7)),
    ],
    "Strike_Titan_Spit": [
        glow("Flash", ACID, (2.6, 3), 0.16, lift=0),
        drops("Spray", ACID_WET, 18, (7, 15), (0.22, 0.42), (0.25, 0.45), shape=("cone", 26, 0.2), shape_pitch=0),
        layer("Mist", "alpha", n=4, size=(1.2, 1.8), life=(0.35, 0.55), speed=(2, 6), colors=ACID_WET, cells=DUST,
              shape=("cone", 18, 0.1), alphas=[(0, 0.6), (1, 0)], grow=SWELL),
    ],
    "Strike_Brood_Call": [
        front("Call", ACID, 9, 0.6),
        layer("Sacs", "alpha", n=7, size=(1.2, 1.9), life=(0.4, 0.6), colors=ACID_WET, cells=SPLATS, alphas=HOLD, grow=BLOOM,
              shape=("circle", 0, 3.6), shape_pitch=90, mode="flat", order=5),
        drops("Burst", ACID_WET, 22, (4, 9), (0.16, 0.3), (0.4, 0.7), shape=("cone", 40, 3)),
        puff("Dust", DIRT, 8, (1.4, 2.2), (0.5, 0.8), (1.5, 4), shape=("cone", 50, 3.4)),
    ],
}

MYCO = {
    "Strike_Myco_Gather": [
        pulled("Pull", SPORE_HOT, 60, (0.08, 0.14), 4.5),
        layer("Haze", "alpha", r=9, size=(1.6, 2.6), life=(0.7, 1.1), speed=(0.4, 1.2), colors=SPORE, cells=SPORES,
              shape=("sphere", 0, 2.6), alphas=[(0, 0), (0.3, 0.6), (1, 0)], grow=SWELL),
    ],
    "Strike_Root_Tell": [
        debris("Hop", DIRT, 0, (1.4, 3), (0.14, 0.26), (0.3, 0.5), r=70, shape=("cone", 25, 0.5)),
        puff("Leak", DIRT, 0, (0.7, 1.1), (0.35, 0.6), (0.6, 1.6), r=34),
    ],
    "Strike_Root_Spear": [
        solid("Roots", "Strike_RootSpike", 1, (1.8, 2.9), (0.7, 0.95), lean=14),
        debris("Clods", DIRT, 2, (3, 6), (0.16, 0.34), (0.4, 0.7)),
        puff("Dust", DIRT, 1, (1.1, 1.8), (0.4, 0.7), (1, 3)),
        stain("Hole", SCORCH, (1.6, 2.2), 2.4, CRACK_B),
    ],
    "Strike_Spore_Call": [
        front("Call", SPORE_HOT, 11, 0.6),
        layer("Cloud", "alpha", n=18, size=(1.8, 3), life=(0.7, 1.1), speed=(2, 5), colors=SPORE, cells=SPORES, drag=3,
              shape=("circle", 0, 3.6), shape_pitch=90, alphas=[(0, 0.9), (0.5, 0.6), (1, 0)], grow=SWELL, spin=(-50, 50), lift=0.5),
        layer("Motes", "add", n=30, size=(0.18, 0.34), life=(0.6, 1.2), speed=(3, 8), colors=SPORE_HOT, cells=MOTE, drag=2,
              shape=("cone", 45, 3), shape_pitch=-90, alphas=HOLD, lift=1.5),
    ],
    "Strike_Spore_Wave": [
        layer("Wall", "alpha", n=1, size=(1.5, 2.3), life=(0.4, 0.6), speed=(1, 2.4), colors=SPORE, cells=SPORES,
              shape=("cone", 20, 0.3), alphas=[(0, 0.95), (0.5, 0.55), (1, 0)], grow=SWELL, spin=(-50, 50), lift=0.6),
        layer("Motes", "add", n=1, size=(0.18, 0.34), life=(0.35, 0.6), speed=(1, 4), colors=SPORE_HOT, cells=MOTE,
              shape=("cone", 50, 0.5), shape_pitch=-60, alphas=HOLD, lift=0.3),
    ],
    "Strike_Spore_Rain_Tell": [
        layer("Fall", "alpha", r=34, size=(0.4, 0.65), life=0.5, speed=14, colors=SPORE_HOT, cells=MOTE,
              shape=("cone", 2, 1.8), shape_pitch=90, alphas=SOLID, lift=7),
    ],
    "Strike_Spore_Rain": [
        layer("Cloud", "alpha", n=1, size=(1.8, 2.8), life=(0.7, 1.1), speed=(0.8, 2), colors=SPORE, cells=SPORES,
              shape=("cone", 60, 0.5), shape_pitch=-90, alphas=[(0, 0.9), (0.5, 0.6), (1, 0)], grow=SWELL, lift=0.5),
        layer("Motes", "add", n=3, size=(0.14, 0.28), life=(0.5, 0.9), speed=(2, 5), colors=SPORE_HOT, cells=MOTE,
              shape=("cone", 50, 0.3), shape_pitch=-90, gravity=0.6, alphas=HOLD),
        stain("Mould", SPORE, (1.8, 2.7), 3, INK, alphas=[(0, 0), (0.05, 0.55), (0.7, 0.45), (1, 0)]),
    ],
}

DUNE = {
    "Strike_Dune_Gather": [
        puff("Rumble", SANDY, 0, (1.5, 2.4), (0.5, 0.8), (1, 3), r=26, shape=("cone", 60, 3.2)),
        debris("Hop", SANDY, 0, (2, 4), (0.18, 0.34), (0.35, 0.6), r=20, shape=("cone", 25, 3)),
    ],
    "Strike_Dune_Tell": [
        puff("Trickle", SANDY, 0, (0.9, 1.5), (0.4, 0.7), (0.8, 2), r=46),
        debris("Hop", SANDY, 0, (1.4, 3), (0.14, 0.26), (0.3, 0.5), r=40, shape=("cone", 25, 0.6)),
    ],
    "Strike_Dune_Wake": [
        puff("Plume", SUNLIT, 0, (2.6, 4), (0.6, 1), (2, 6), r=62, shape=("cone", 40, 2.2)),
        debris("Rocks", SANDY, 0, (4, 9), (0.25, 0.55), (0.5, 0.9), r=34, shape=("cone", 45, 2)),
        solid("Glass", "Strike_GlassShard", 0, (1, 2), (0.8, 1.2), r=16, lean=24, shape=("circle", 0, 2.6), shape_pitch=90),
        stain("Furrow", [(0, (0.34, 0.25, 0.17)), (1, (0.42, 0.32, 0.22))], (3.4, 4.4), 3, DUST, r=14, n=0),
    ],
    "Strike_Dune_Slam": [
        debris("Rocks", SANDY, 2, (5, 10), (0.25, 0.55), (0.6, 1)),
        puff("Blast", SUNLIT, 1, (2.3, 3.6), (0.5, 0.9), (2.5, 6)),
        solid("Glass", "Strike_GlassShard", 0.5, (0.7, 1.5), (0.8, 1.2), lean=26),
        stain("Crater", SCORCH, (2, 3), 2.8, CRACK),
    ],
    "Strike_Glass_Volley": [
        glow("Flash", GLASSY, (2.4, 3), 0.15, lift=0),
        bits("Glitter", GLASSY, 22, (8, 18), (0.08, 0.15), (0.2, 0.4), shape=("cone", 24, 0.3), shape_pitch=0, gravity=0.6),
        puff("Breath", SANDY, 5, (1.2, 2), (0.3, 0.5), (3, 7), shape=("cone", 20, 0.3), shape_pitch=0),
    ],
    "Strike_Glass_Break": [
        glow("Flash", GLASSY, (1.2, 1.6), 0.12),
        layer("Shards", "alpha", n=8, size=(0.16, 0.34), life=(0.35, 0.6), speed=(3, 7), gravity=1.6, colors=GLASSY,
              cells=SHARD, shape=("cone", 60, 0.1), shape_pitch=-90, alphas=HOLD, spin=(-500, 500)),
        solid("Stuck", "Strike_GlassShard", 1, (0.6, 0.9), 1.4, lean=20),
    ],
    "Strike_Glass_Rain_Tell": [
        layer("Glitter", "spark", r=60, size=(0.07, 0.12), life=(0.3, 0.45), speed=16, colors=GLASSY, turn=(0, 0),
              shape=("cone", 2, 1.6), shape_pitch=90, alphas=HOLD, mode="stretch", stretch=6, lift=6),
    ],
    "Strike_Glass_Rain": [
        solid("Glass", "Strike_GlassShard", 1, (1.2, 2.3), (0.9, 1.3), lean=22, grow=[(0, 1.25), (0.06, 1), (0.75, 1), (1, 0)]),
        bits("Glitter", GLASSY, 4, (3, 8), (0.06, 0.12), (0.25, 0.5)),
        puff("Dust", SANDY, 1, (1, 1.6), (0.3, 0.55), (1, 3)),
        stain("Cracks", [(0, (1, 0.98, 0.9)), (1, (0.7, 0.9, 0.85))], (1.4, 2), 1.6, CRACK, alphas=[(0, 0.8), (0.5, 0.5), (1, 0)]),
    ],
    "Strike_Sand_Call": [
        front("Call", SANDY, 12, 0.6),
        puff("Blast", SUNLIT, 16, (2.4, 3.6), (0.6, 1), (3, 7), shape=("circle", 0, 3), shape_pitch=90),
        debris("Rocks", SANDY, 18, (5, 10), (0.25, 0.55), (0.6, 1), shape=("cone", 40, 3)),
        solid("Glass", "Strike_GlassShard", 7, (0.8, 1.6), (0.8, 1.2), lean=26, shape=("circle", 0, 4), shape_pitch=90),
    ],
    "Strike_Sand_Wave": [
        puff("Wall", SUNLIT, 1, (2.2, 3.4), (0.45, 0.75), (1.5, 4), shape=("cone", 30, 0.4), shape_pitch=-60, alphas=[
            (0, 0.95), (0.5, 0.7), (1, 0)], lift=0.4),
        debris("Rocks", SANDY, 1, (2.5, 5), (0.16, 0.32), (0.35, 0.6), shape=("cone", 30, 0.4), shape_pitch=-60),
    ],
}

WARDEN = {
    "Strike_Warden_Gather": [
        pulled("Pull", CRIMSON, 44, (0.08, 0.14), 3),
        glow("Core", CRIMSON, (2, 2.6), 0.35, r=6, lift=0, alphas=[(0, 0), (0.5, 0.5), (1, 0)]),
    ],
    "Strike_Warden_Sweep": [
        bits("Sparks", SPARKLE, 1, (4, 9), (0.07, 0.13), (0.2, 0.4), shape=("cone", 40, 0.3), shape_pitch=-30),
        puff("Dust", DIRT, 1, (1.2, 2), (0.35, 0.6), (2, 5), shape=("cone", 40, 0.4), shape_pitch=-25),
        stain("Groove", SCORCH, (1.4, 2), 1.8, CRACK_B, n=0.5),
    ],
    "Strike_Warden_Claw": [
        slash("Claws", BONE, 15.5, 0.3, mesh="Strike_Sweep", lift=0.7),
        slash("Rage", CRIMSON, 14.4, 0.4, mesh="Strike_Sweep", lift=0.5),
        bits("Sparks", SPARKLE, 26, (12, 24), (0.08, 0.16), (0.25, 0.45), shape=("cone", 40, 1.5), shape_pitch=0, lift=0.8,
             gravity=0.6),
    ],
    "Strike_Bone_Volley": [
        solid("Spines", "Strike_BoneSpike", 1, (1.6, 2.7), (0.6, 0.85), lean=16),
        bits("Sparks", SPARKLE, 2, (4, 8), (0.06, 0.11), (0.2, 0.4)),
        puff("Dust", DIRT, 1, (0.9, 1.5), (0.3, 0.55), (1, 3)),
        stain("Hole", SCORCH, (1.3, 1.9), 2.2, CRACK_B),
    ],
    "Strike_Chitin_Slam": [
        debris("Rocks", DIRT, 2, (4, 9), (0.25, 0.5), (0.5, 0.9)),
        puff("Blast", DIRT, 1, (1.6, 2.6), (0.4, 0.8), (2, 5)),
        solid("Spines", "Strike_BoneSpike", 0.5, (0.9, 1.7), (0.6, 0.9), lean=20),
        stain("Cracks", SCORCH, (2, 2.8), 2.6, CRACK),
        stain("Heat", EMBERS, (2, 2.8), 0.3, CRACK, "add", n=0.35, alphas=[(0, 0.6), (1, 0)]),
    ],
    "Strike_Hive_Call": [
        front("Call", BONE, 11, 0.6),
        solid("Spines", "Strike_BoneSpike", 14, (1.1, 2), (0.7, 1), lean=18, shape=("circle", 0, 4.2), shape_pitch=90),
        puff("Dust", DIRT, 12, (1.6, 2.6), (0.5, 0.9), (2, 5), shape=("circle", 0, 3.4), shape_pitch=90),
        bits("Sparks", CRIMSON, 18, (5, 11), (0.08, 0.15), (0.3, 0.55), shape=("cone", 45, 3)),
    ],
    "Strike_Rock_Fall_Tell": [
        debris("Fall", DIRT, 0, 15, (0.35, 0.8), 0.5, r=40, shape=("cone", 2, 2.4), shape_pitch=90, gravity=0,
               grow=SOLID, lift=7.5),
        puff("Trickle", DIRT, 0, (0.7, 1.2), (0.3, 0.5), (0.5, 1.4), r=16),
    ],
    "Strike_Warden_Wake": [
        puff("Plume", DIRT, 0, (2.2, 3.6), (0.6, 1), (1.5, 5), r=60, shape=("cone", 45, 1.8)),
        debris("Rocks", DIRT, 0, (4, 8), (0.2, 0.45), (0.4, 0.8), r=30, shape=("cone", 45, 1.4)),
        layer("Fury", "spark", r=70, size=(0.09, 0.16), life=(0.2, 0.35), speed=(-9, -4), colors=CRIMSON, turn=(0, 0), lift=2,
              shape=("cone", 22, 1.6), alphas=HOLD, mode="stretch", stretch=4),
        stain("Gouge", SCORCH, (2, 2.8), 2.6, CRACK_B, r=12, n=0),
    ],
}

MEMORY = {
    "Strike_Memory_Gather": [
        layer("Thoughts", "alpha", r=16, size=(0.35, 0.65), life=(0.5, 0.8), speed=(-3.4, -2.2), colors=PALE, cells=SHARD,
              shape=("sphere", 0, 2.4), thickness=0, alphas=SOFT, spin=(-160, 160)),
        layer("Shade", "alpha", r=12, size=(1, 1.7), life=(0.5, 0.8), speed=(0.2, 0.8), colors=INKY, cells=DUST, order=3,
              shape=("sphere", 0, 1.2), alphas=[(0, 0), (0.3, 0.55), (1, 0)], grow=SWELL),
    ],
    "Strike_Hair_Lash": [
        layer("Ink", "alpha", n=1, size=(1.7, 2.5), life=(0.4, 0.6), colors=INKY, cells=INK, alphas=[(0, 0.8), (1, 0)], grow=BLOOM,
              lift=0.4),
        layer("Pieces", "alpha", n=2, size=(0.25, 0.5), life=(0.35, 0.6), speed=(2, 5), gravity=1, colors=PALE, cells=SHARD,
              shape=("cone", 50, 0.3), shape_pitch=-90, alphas=HOLD, spin=(-400, 400)),
        stain("Mark", INKY, (1.8, 2.6), 2.4, INK, alphas=[(0, 0), (0.06, 0.75), (0.6, 0.6), (1, 0)]),
    ],
    "Strike_Hair_Whip": [
        slash("Shade", INKY, 16.4, 0.42, mesh="Strike_Strand", grow=[(0, 0.25), (0.3, 1), (1, 1)], lift=0.5),
        slash("Hair", PALE, 16, 0.36, mesh="Strike_Strand", grow=[(0, 0.2), (0.3, 1), (1, 1)], lift=0.9),
    ],
    "Strike_Ghost_Grab": [
        layer("Hands", "alpha", n=1, size=(1.4, 2.1), life=(0.45, 0.7), speed=(0.6, 2), colors=PALE, cells=HAND, turn=(-35, 35),
              alphas=[(0, 0), (0.15, 1), (0.6, 0.8), (1, 0)], grow=BLOOM, lift=0.9, order=-2,
              shape=("cone", 20, 0.2), shape_pitch=-90),
        layer("Shade", "alpha", n=1, size=(1.2, 1.8), life=(0.5, 0.7), speed=(0.5, 1.6), colors=INKY, cells=DUST, order=3,
              shape=("sphere", 0, 0.3), alphas=[(0, 0.75), (1, 0)], grow=SWELL),
    ],
    "Strike_Whisper_Wave": [
        layer("Veil", "alpha", n=1, size=(1.1, 1.8), life=(0.3, 0.5), speed=(0.5, 1.5), colors=PALE, cells=DUST,
              shape=("cone", 25, 0.3), alphas=[(0, 0.7), (1, 0)], grow=SWELL, lift=0.6),
        layer("Pieces", "alpha", n=0.6, size=(0.3, 0.55), life=(0.3, 0.5), speed=(1, 2.5), colors=PALE, cells=SHARD,
              shape=("cone", 40, 0.3), shape_pitch=-50, alphas=HOLD, spin=(-240, 240), lift=0.7),
    ],
    "Strike_Memory_Fall_Tell": [
        layer("Fall", "alpha", r=36, size=(0.4, 0.8), life=0.55, speed=12, colors=PALE, cells=SHARD,
              shape=("cone", 2, 1.8), shape_pitch=90, alphas=[(0, 0), (0.2, 1), (1, 1)], spin=(-200, 200), lift=6.6),
    ],
    "Strike_Memory_Fall": [
        layer("Pieces", "alpha", n=4, size=(0.35, 0.75), life=(0.45, 0.8), speed=(2.5, 6), gravity=1.4, colors=PALE, cells=SHARD,
              shape=("cone", 55, 0.3), shape_pitch=-90, alphas=HOLD, spin=(-400, 400)),
        layer("Ink", "alpha", n=0.6, size=(1.4, 2.1), life=(0.35, 0.55), colors=INKY, cells=INK, alphas=[(0, 0.7), (1, 0)],
              grow=BLOOM, lift=0.3),
        front("Ring", PALE, (2.4, 3.2), 0.35, n=0.3),
        stain("Mark", INKY, (1.8, 2.6), 2.6, INK, n=0.6, alphas=[(0, 0), (0.06, 0.65), (0.6, 0.5), (1, 0)]),
    ],
    "Strike_Memory_Brood": [
        layer("Smoke", "alpha", n=16, size=(1.8, 3), life=(0.6, 1), speed=(1, 3), colors=INKY, cells=DUST, order=2,
              shape=("circle", 0, 3.4), shape_pitch=90, alphas=[(0, 0.8), (1, 0)], grow=SWELL),
        layer("Hands", "alpha", n=9, size=(1.4, 2.2), life=(0.6, 0.9), speed=(0.1, 0.4), colors=PALE, cells=HAND,
              shape=("circle", 0, 3.6), shape_pitch=90, turn=(-25, 25), alphas=[(0, 0), (0.2, 1), (0.6, 0.8), (1, 0)],
              grow=BLOOM, lift=0.9, order=-2),
        front("Call", PALE, 10, 0.6),
    ],
    "Strike_Memory_Step": [
        front("Ring", PALE, (3, 4.4), 0.4, n=0.4),
        layer("Smoke", "alpha", n=2, size=(1.7, 2.7), life=(0.5, 0.8), speed=(1, 3), colors=INKY, cells=DUST, order=2,
              shape=("cone", 40, 0.4), shape_pitch=-90, alphas=[(0, 0.85), (1, 0)], grow=SWELL),
        layer("Pieces", "alpha", n=3, size=(0.35, 0.7), life=(0.5, 0.8), speed=(2, 6), gravity=0.4, colors=PALE, cells=SHARD,
              shape=("cone", 50, 0.4), shape_pitch=-90, alphas=HOLD, spin=(-300, 300)),
    ],
}

HEART = {
    "Strike_Heart_Gather": [
        pulled("Pull", CRIMSON, 56, (0.09, 0.16), 5),
        glow("Beat", CRIMSON, (4.5, 5.5), 0.45, r=2.4, lift=0, alphas=[(0, 0), (0.3, 0.55), (1, 0)]),
    ],
    "Strike_Flesh_Tell": [
        debris("Hop", DIRT, 0, (1.4, 3), (0.14, 0.26), (0.3, 0.5), r=60, shape=("cone", 25, 0.5)),
        drops("Seep", BLOOD, 0, (1, 2.4), (0.14, 0.24), (0.3, 0.5), r=40),
    ],
    "Strike_Flesh_Slam": [
        solid("Roots", "Strike_FleshRoot", 1, (1.6, 2.5), (0.6, 0.85), lean=22),
        drops("Blood", BLOOD, 3, (3, 7), (0.16, 0.3), (0.35, 0.6)),
        puff("Dust", DIRT, 1, (1.2, 2), (0.35, 0.6), (1.5, 4)),
        stain("Pool", GORE, (1.9, 2.7), 2.4, INK),
    ],
    "Strike_Blood_Volley": [
        glow("Flash", CRIMSON, (3, 3.6), 0.16, lift=0),
        drops("Spray", BLOOD, 24, (6, 13), (0.22, 0.42), (0.3, 0.5), shape=("cone", 50, 0.6), shape_pitch=-20),
    ],
    "Strike_Blood_Splash": [
        layer("Burst", "alpha", n=1, size=(1.6, 2.1), life=0.22, colors=BLOOD, cells=SPLATS, alphas=HOLD, grow=BLOOM, lift=0.3),
        glow("Flash", CRIMSON, (1.4, 1.8), 0.14),
        drops("Drops", BLOOD, 11, (3, 7), (0.14, 0.26), (0.3, 0.55)),
        stain("Pool", GORE, (1.5, 2.1), 2.6, SPLATS),
    ],
    "Strike_Vein_Lash": [
        solid("Roots", "Strike_FleshRoot", 1, (2, 3), (0.5, 0.75), lean=34),
        puff("Dust", DIRT, 1, (1.2, 2), (0.35, 0.6), (1.5, 4)),
        stain("Pool", GORE, (1.8, 2.5), 2, INK),
    ],
    "Strike_Vein_Whip": [
        slash("Vein", CRIMSON, 34, 0.42, mesh="Strike_Strand", grow=[(0, 0.25), (0.35, 1), (1, 1)], lift=0.8),
    ],
    "Strike_Heart_Call": [
        front("Call", ROSY, 12, 0.6),
        drops("Burst", BLOOD, 30, (4, 9), (0.2, 0.38), (0.4, 0.7), shape=("cone", 40, 4)),
        layer("Sacs", "alpha", n=9, size=(1.4, 2.2), life=(0.5, 0.8), colors=BLOOD, cells=SPLATS, alphas=HOLD, grow=BLOOM,
              shape=("circle", 0, 4.4), shape_pitch=90, mode="flat", order=5),
        puff("Mist", BLOOD, 10, (1.6, 2.6), (0.5, 0.8), (1.5, 4), shape=("cone", 50, 4)),
    ],
    "Strike_Heart_Wave": [
        layer("Mist", "alpha", n=1, size=(1.4, 2.2), life=(0.3, 0.5), speed=(1, 3), colors=BLOOD, cells=DUST,
              shape=("cone", 25, 0.3), alphas=[(0, 0.85), (1, 0)], grow=SWELL, lift=0.5),
        bits("Drops", CRIMSON, 2, (2, 6), (0.09, 0.16), (0.25, 0.45), shape=("cone", 40, 0.3), shape_pitch=-60),
    ],
}

GROUPS = (ALIENS, TITAN, MYCO, DUNE, WARDEN, MEMORY, HEART)
EFFECTS = {name: layers for group in GROUPS for name, layers in group.items()}

GLOBS = {
    "Glob_Acid": {"splash": "Strike_Acid_Splash", "sound": "AcidSplash", "model": "acid", "scale": 1.5, "trail": [
        layer("Trail", "alpha", r=46, size=(0.4, 0.6), life=(0.2, 0.34), colors=ACID_WET, cells=DROP, alphas=[(0, 0.8), (1, 0)],
              grow=SHRINK, awake=True),
        layer("Halo", "add", r=14, size=(1.2, 1.5), life=0.16, colors=ACID, cells=GLOW, alphas=[(0, 0.45), (1, 0)], world=False),
    ]},
    "Glob_Glass": {"splash": "Strike_Glass_Break", "sound": "GlassRain", "model": "Strike_FlyingShard", "scale": 1.7, "trail": [
        layer("Trail", "spark", r=60, size=(0.07, 0.12), life=(0.2, 0.36), speed=(0.2, 1), colors=GLASSY, turn=(0, 0),
              shape=("sphere", 0, 0.25), alphas=HOLD, mode="stretch", stretch=2),
        layer("Halo", "add", r=14, size=(1, 1.3), life=0.16, colors=GLASSY, cells=GLOW, alphas=[(0, 0.3), (1, 0)], world=False),
    ]},
    "Glob_Blood": {"splash": "Strike_Blood_Splash", "sound": "AcidSplash", "model": "blob", "scale": 1, "trail": [
        layer("Core", "alpha", r=30, size=(1.5, 1.8), life=0.12, colors=BLOOD, cells=MOTE, alphas=SOLID, world=False,
              spin=(-500, 500)),
        layer("Trail", "alpha", r=46, size=(0.4, 0.65), life=(0.25, 0.4), colors=BLOOD, cells=DROP, alphas=[(0, 0.9), (1, 0)],
              grow=SHRINK, gravity=0.3),
        layer("Halo", "add", r=14, size=(1.3, 1.6), life=0.16, colors=CRIMSON, cells=GLOW, alphas=[(0, 0.4), (1, 0)], world=False),
    ]},
}

LINGER = [(0, 0), (0.08, 1), (0.7, 0.85), (1, 0)]


def lingering(alpha):
    return [(time, share * alpha) for time, share in LINGER]


CLOUDS = {
    "SporeCloud": [
        stain("Mould", MOULD, 4.6, 4, INK, alphas=lingering(0.8), grow=[(0, 0.4), (0.08, 1), (1, 1.02)]),
        front("Edge", SPORE_HOT, 4.5, 4, alphas=lingering(0.13), grow=[(0, 0.4), (0.08, 1), (1, 1)]),
        layer("Haze", "alpha", n=12, size=(1.7, 2.5), life=(3.2, 4), speed=(0.05, 0.2), colors=SPORE_HAZE, cells=SPORES,
              shape=("circle", 0, 1.3), shape_pitch=90, alphas=lingering(0.5), grow=SWELL, spin=(-14, 14), lift=0.45),
        layer("Motes", "add", r=9, size=(0.07, 0.13), life=(0.7, 1.2), speed=(0.1, 0.4), colors=SPORE_HOT, cells=MOTE,
              shape=("circle", 0, 1.8), shape_pitch=90, alphas=SOFT, gravity=-0.03, lift=0.25, length=2.8),
    ],
}
