"""Low-poly meshes for enemy strikes, one metre tall with the base at the origin; light is baked into vertex colours."""
import numpy as np

SUN = np.array([0.35, 0.85, 0.4]) / np.linalg.norm([0.35, 0.85, 0.4])


def mixed(low, high, share):
    return np.array(low) + (np.array(high) - np.array(low)) * share


def tube(path, radii, sides, twist=0.0, squash=1.0):
    path, rings = np.array(path, float), []
    for index, center in enumerate(path):
        ahead = path[min(index + 1, len(path) - 1)] - path[max(index - 1, 0)]
        ahead = ahead / np.linalg.norm(ahead)
        side = np.cross(ahead, [0.0, 0.0, 1.0])
        side = side / np.linalg.norm(side)
        depth = np.cross(side, ahead)
        angles = 2 * np.pi * np.arange(sides) / sides + twist * index
        rings.append([center + radii[index] * (np.cos(a) * side + squash * np.sin(a) * depth) for a in angles])
    faces = []
    for ring in range(len(path) - 1):
        for step in range(sides):
            ahead = (step + 1) % sides
            low, high = rings[ring], rings[ring + 1]
            faces += [(low[step], high[step], high[ahead]), (low[step], high[ahead], low[ahead])]
    return faces


def cone(base, tip, radius, sides=4):
    base, tip = np.array(base, float), np.array(tip, float)
    return tube([base, base + (tip - base) * 0.5, tip], [radius, radius * 0.62, 0.002], sides)


def painted(faces, low, high, bright=1.0, tip=None):
    """Outward winding, flat normals, and a colour that runs from the base to the tip."""
    points = np.array(faces, float)
    normals = np.cross(points[:, 1] - points[:, 0], points[:, 2] - points[:, 0])
    size = np.linalg.norm(normals, axis=1)
    points, normals = points[size > 1e-9], normals[size > 1e-9] / size[size > 1e-9][:, None]
    top = max(points[..., 1].max(), 1e-6)
    colors = np.zeros(points.shape)
    for face in range(len(points)):
        light = 0.42 + 0.58 * max(float(normals[face] @ SUN), 0) + 0.12 * normals[face][1]
        for corner in range(3):
            share = np.clip(points[face][corner][1] / top, 0, 1)
            shade = mixed(low, high, share)
            if tip is not None and share > 0.72:
                shade = mixed(shade, tip, (share - 0.72) / 0.28)
            colors[face][corner] = np.clip(shade * light * bright, 0, 1)
    return points, np.repeat(normals[:, None], 3, axis=1), colors


def joined(*parts):
    return tuple(np.concatenate(group) for group in zip(*parts))


def curve(height, bend, steps, sway=0.0, seed=0):
    rng = np.random.default_rng(seed)
    path = []
    for step in range(steps):
        share = step / (steps - 1)
        path.append((bend * share ** 2 + sway * rng.uniform(-1, 1) * share, height * share, sway * rng.uniform(-1, 1) * share))
    return path


def root_spike():
    parts = [painted(tube(curve(1, 0.16, 7, 0.035, 3), [0.17, 0.15, 0.125, 0.1, 0.075, 0.045, 0.004], 7, 0.35),
                     (0.16, 0.08, 0.06), (0.5, 0.27, 0.14), tip=(1, 0.8, 0.35))]
    for angle, height, reach in ((0.4, 0.62, 0.2), (2.4, 0.45, 0.24), (4.3, 0.7, 0.17)):
        side = np.array([np.cos(angle), 0, np.sin(angle)])
        start = np.array([0.03, height * 0.6, 0]) + side * 0.06
        parts.append(painted(cone(start, start + side * reach + [0, 0.16, 0], 0.045), (0.3, 0.15, 0.08), (0.75, 0.5, 0.25)))
    for angle in np.linspace(0, 2 * np.pi, 6)[:-1]:
        side = np.array([np.cos(angle), 0, np.sin(angle)])
        parts.append(painted(cone(side * 0.06 + [0, 0.1, 0], side * 0.34 + [0, 0.0, 0], 0.07), (0.13, 0.08, 0.06), (0.28, 0.16, 0.1)))
    return joined(*parts)


def flesh_root():
    spine = curve(1, 0.34, 9, 0.03, 9)
    parts = [painted(tube(spine, [0.24, 0.225, 0.2, 0.18, 0.15, 0.12, 0.09, 0.05, 0.004], 8, 0.2),
                     (0.17, 0.02, 0.05), (0.55, 0.07, 0.12), tip=(0.78, 1, 0.25))]
    for index in (2, 3, 4, 5, 6):
        side = np.array([np.cos(index * 1.9), 0.35, np.sin(index * 1.9)])
        parts.append(painted(cone(np.array(spine[index]) + side * 0.08, np.array(spine[index]) + side * 0.27, 0.05),
                             (0.08, 0.05, 0.08), (0.2, 0.15, 0.2)))
    return joined(*parts)


def bone_spike():
    parts = []
    for angle, height, lean in ((0.3, 1.0, 0.18), (2.5, 0.66, 0.34), (4.4, 0.5, 0.4)):
        side = np.array([np.cos(angle), 0, np.sin(angle)])
        path = [side * (0.05 + lean * share ** 1.6) + [0, height * share, 0] for share in np.linspace(0, 1, 6)]
        parts.append(painted(tube(path, np.array([0.13, 0.12, 0.095, 0.07, 0.04, 0.003]) * (0.6 + 0.4 * height), 5, 0, 0.7),
                             (0.1, 0.1, 0.13), (0.62, 0.58, 0.52), tip=(1, 0.96, 0.85)))
    return joined(*parts)


def glass_shard():
    parts = []
    for angle, height, lean, radius in ((0, 1, 0.08, 0.15), (2.0, 0.62, 0.3, 0.1), (3.9, 0.48, 0.34, 0.09), (5.2, 0.34, 0.3, 0.07)):
        side = np.array([np.cos(angle), 0, np.sin(angle)])
        path = [side * 0.03, side * (0.03 + lean * 0.68) + [0, height * 0.7, 0], side * (0.03 + lean) + [0, height, 0]]
        parts.append(painted(tube(path, [radius * 0.72, radius, 0.002], 5), (0.55, 0.36, 0.24), (0.7, 0.93, 0.86), 1.05,
                             tip=(1, 1, 0.96)))
    return joined(*parts)


def flying_shard():
    path = [(0, 0, -0.5), (0.01, 0, -0.1), (0, 0, 0.5)]
    body = np.array(tube([(x, z + 0.5, y) for x, y, z in path], [0.004, 0.15, 0.004], 5))
    points, normals, colors = painted(body, (0.75, 0.5, 0.35), (0.75, 1, 0.92), 1.1)
    turn = np.array([[1, 0, 0], [0, 0, 1], [0, -1, 0]])
    return (points - [0, 0.5, 0]) @ turn, normals @ turn, colors


def rock():
    faces = []
    for lat in range(4):
        for lon in range(6):
            corners = []
            for a, b in ((lat, lon), (lat + 1, lon), (lat + 1, lon + 1), (lat, lon + 1)):
                bump = 0.38 + 0.13 * np.sin(a * 2.3 + (b % 6) * 4.1)
                polar, turn = np.pi * a / 4, 2 * np.pi * (b % 6) / 6
                corners.append((bump * np.sin(polar) * np.cos(turn), bump * np.cos(polar) + 0.4, bump * np.sin(polar) * np.sin(turn)))
            faces += [(corners[0], corners[2], corners[1]), (corners[0], corners[3], corners[2])]
    return painted(faces, (0.62, 0.56, 0.52), (0.95, 0.9, 0.85))


def jaws():
    parts = []
    for sign in (-1, 1):
        for index in range(7):
            angle = np.pi * (index + 0.5) / 7
            root = np.array([np.cos(angle) * 0.5, 0.5 + sign * 0.42, np.sin(angle) * 0.42])
            length = 0.3 + 0.12 * (index % 2)
            parts.append(painted(cone(root, root - [0, sign * length, 0], 0.07), (0.95, 0.85, 0.8), (1, 0.93, 0.88), 1.1))
        rim = [(np.cos(a) * 0.53, 0.5 + sign * 0.45, np.sin(a) * 0.45) for a in np.linspace(0.02, np.pi - 0.02, 9)]
        parts.append(painted(tube(rim, [0.05] * 9, 5), (0.4, 0.03, 0.22), (0.7, 0.06, 0.4)))
    return joined(*parts)


def swoosh(half, bands):
    """Arcs along the rim of a unit circle. The fourth colour channel is alpha: clear at the inner edge and the tail."""
    points, colors, steps, up = [], [], 20, np.array([0.0, 1.0, 0.0])
    for outer, wide_share in bands:
        for step in range(steps):
            pair = []
            for share in (step / steps, (step + 1) / steps):
                angle = np.radians(half * (2 * share - 1))
                wide = wide_share * np.sin(np.pi * min(share * 1.02, 1)) ** 0.7
                rim = np.array([np.sin(angle), 0.12 * np.cos(angle * 1.2), np.cos(angle)])
                body = share ** 1.4
                pair.append([(rim * [part, 1, part], (tone, tone, tone, alpha * body)) for part, tone, alpha in (
                    (outer - wide, 0.35, 0.0), (outer - wide * 0.3, 0.8, 0.75), (outer, 1.25, 1.0))])
            for near in (0, 1):
                quad = (pair[0][near], pair[0][near + 1], pair[1][near + 1], pair[1][near])
                for corners in ((0, 1, 2), (0, 2, 3)):
                    points.append([quad[corner][0] for corner in corners])
                    colors.append([quad[corner][1] for corner in corners])
    return np.array(points), np.tile(up, (len(points), 3, 1)), np.array(colors)


def slash():
    return swoosh(75, ((1.0, 0.34),))


def sweep():
    return swoosh(45, ((1.0, 0.13), (0.84, 0.11), (0.69, 0.1)))


def strand():
    """A whip that lies along +Z: waving strands that meet at the tip, bright in the middle and clear at the edges."""
    points, colors, steps = [], [], 26
    for ribbon in range(5):
        for step in range(steps):
            pair = []
            for share in (step / steps, (step + 1) / steps):
                side = (ribbon - 2) * 0.014 * (1 - share)
                sway = np.sin(share * 7 + ribbon * 1.7) * 0.05 * (1 - share) * (0.4 + share) + side
                lift = 0.03 + 0.05 * np.sin(np.pi * share) + ribbon * 0.004
                half = (0.02 if ribbon == 2 else 0.012) * (1 - share) ** 0.6 + 0.001
                pair.append([((sway + half * part, lift, share), (tone, tone, tone, alpha)) for part, tone, alpha in (
                    (-1, 0.2, 0.0), (0, 1.1 if ribbon % 2 == 0 else 0.5, 1.0), (1, 0.2, 0.0))])
            for near in (0, 1):
                quad = (pair[0][near], pair[1][near], pair[1][near + 1], pair[0][near + 1])
                for corners in ((0, 1, 2), (0, 2, 3)):
                    points.append([quad[corner][0] for corner in corners])
                    colors.append([quad[corner][1] for corner in corners])
    return np.array(points), np.tile([0.0, 1.0, 0.0], (len(points), 3, 1)), np.array(colors)


MESHES = {
    "Strike_RootSpike": root_spike, "Strike_FleshRoot": flesh_root, "Strike_BoneSpike": bone_spike,
    "Strike_GlassShard": glass_shard, "Strike_FlyingShard": flying_shard, "Strike_Rock": rock, "Strike_Jaws": jaws,
    "Strike_Slash": slash, "Strike_Sweep": sweep, "Strike_Strand": strand,
}
