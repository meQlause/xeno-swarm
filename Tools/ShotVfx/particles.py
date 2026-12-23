"""Turns a short layer description into a full Unity ParticleSystem and its renderer."""
import copy
import math

CELLS = 16
RED, GREEN, BLUE, ALPHA = range(4)


def curve_points(points):
    keys = []
    for index, (time, value) in enumerate(points):
        before = points[index - 1] if index else None
        after = points[index + 1] if index + 1 < len(points) else None
        into = (value - before[1]) / (time - before[0]) if before else 0.0
        out = (after[1] - value) / (after[0] - time) if after else 0.0
        keys.append({
            "serializedVersion": 3, "time": float(time), "value": float(value),
            "inSlope": float(into if before else out), "outSlope": float(out if after else into),
            "tangentMode": 0, "weightedMode": 0, "inWeight": "0.33333334", "outWeight": "0.33333334",
        })
    return keys


def set_range(target, value):
    low, high = value if isinstance(value, tuple) else (value, value)
    target["minMaxState"] = 0 if low == high else 3
    target["scalar"] = float(high)
    target["minScalar"] = float(low)
    target["maxCurve"]["m_Curve"] = []


def set_curve(target, points, scale=1.0):
    target["minMaxState"] = 1
    target["scalar"] = float(scale)
    target["minScalar"] = float(scale)
    target["maxCurve"]["m_Curve"] = curve_points(points)


def rgba(values):
    return {"r": float(values[RED]), "g": float(values[GREEN]), "b": float(values[BLUE]),
            "a": float(values[ALPHA] if len(values) > 3 else 1)}


def set_gradient(gradient, colors, alphas):
    for slot in range(8):
        color = colors[slot][1] if slot < len(colors) else (0, 0, 0)
        alpha = alphas[slot][1] if slot < len(alphas) else 0
        gradient[f"key{slot}"] = rgba((*color, alpha))
        gradient[f"ctime{slot}"] = round(colors[slot][0] * 65535) if slot < len(colors) else 0
        gradient[f"atime{slot}"] = round(alphas[slot][0] * 65535) if slot < len(alphas) else 0
    gradient["m_NumColorKeys"] = len(colors)
    gradient["m_NumAlphaKeys"] = len(alphas)


def set_start(system, layer):
    initial = system["InitialModule"]
    set_range(initial["startLifetime"], layer["life"])
    set_range(initial["startSpeed"], layer.get("speed", 0))
    set_range(initial["startSize"], layer["size"])
    set_range(initial["gravityModifier"], layer.get("gravity", 0))
    turn = layer.get("turn", (-180, 180))
    set_range(initial["startRotation"], tuple(math.radians(angle) for angle in turn))
    low, high = layer.get("tint", ((1, 1, 1), (1, 1, 1)))
    color = initial["startColor"]
    color["minMaxState"] = 0 if low == high else 2
    color["minColor"], color["maxColor"] = rgba(low), rgba(high)
    initial["maxNumParticles"] = layer["cap"]


def set_emission(system, layer):
    module = system["EmissionModule"]
    set_range(module["rateOverTime"], layer.get("rate", 0))
    bursts = []
    if "burst" in layer:
        count = copy.deepcopy(module["rateOverTime"])
        set_range(count, layer["burst"])
        bursts.append({"serializedVersion": 2, "time": 0, "countCurve": count, "cycleCount": 1,
                       "repeatInterval": "0.01", "probability": 1})
    module["m_BurstCount"] = len(bursts)
    module["m_Bursts"] = bursts


def set_shape(system, layer):
    module = system["ShapeModule"]
    kind, amount, radius = layer.get("shape", ("none", 0, 0))
    module["enabled"] = int(kind != "none")
    module["type"] = {"none": 4, "sphere": 0, "cone": 4, "circle": 10}[kind]
    module["angle"] = float(amount)
    module["radius"]["value"] = float(max(radius, 0.0001))
    module["radiusThickness"] = layer.get("thickness", 1)
    module["m_Rotation"] = {"x": layer.get("shape_pitch", 0), "y": 0, "z": 0}


def set_over_life(system, layer):
    size = system["SizeModule"]
    size["enabled"] = 1
    set_curve(size["curve"], layer.get("grow", [(0, 1), (1, 1)]))
    color = system["ColorModule"]
    color["enabled"] = 1
    color["gradient"]["minMaxState"] = 1
    set_gradient(color["gradient"]["maxGradient"], layer["colors"], layer["alphas"])
    spin = system["RotationModule"]
    spin["enabled"] = int("spin" in layer)
    if "spin" in layer:
        set_range(spin["curve"], tuple(math.radians(speed) for speed in layer["spin"]))
    drag = system["ClampVelocityModule"]
    drag["enabled"] = int("drag" in layer)
    if "drag" in layer:
        set_range(drag["drag"], layer["drag"])
        set_range(drag["magnitude"], 1000)
        drag["multiplyDragByParticleSize"] = 0
        drag["multiplyDragByParticleVelocity"] = 1


def set_sheet(system, layer):
    module = system["UVModule"]
    cells = layer.get("cells")
    module["enabled"] = int(cells is not None)
    if cells is None:
        return
    first, last = cells
    module["tilesX"] = module["tilesY"] = 4
    set_range(module["frameOverTime"], 0)
    edge = 0.5 if first == last else 0.02
    set_range(module["startFrame"], ((first + edge) / CELLS, (last + 1 - edge) / CELLS))


def build_system(template, owner, layer):
    system = copy.deepcopy(template)
    system["m_GameObject"] = {"fileID": owner}
    system["lengthInSec"] = float(layer.get("length", 0.3))
    system["looping"] = int(layer.get("loops", False))
    system["playOnAwake"] = int(layer.get("awake", True))
    system["moveWithTransform"] = int(layer.get("world", True))
    system["scalingMode"] = 0
    for setup in (set_start, set_emission, set_shape, set_over_life, set_sheet):
        setup(system, layer)
    return system


def build_renderer(template, owner, layer, material):
    renderer = copy.deepcopy(template)
    renderer["m_GameObject"] = {"fileID": owner}
    renderer["m_Materials"] = [material]
    renderer["m_RenderMode"] = {"billboard": 0, "stretch": 1, "flat": 2}[layer.get("mode", "billboard")]
    renderer["m_LengthScale"] = float(layer.get("stretch", 2))
    renderer["m_VelocityScale"] = float(layer.get("smear", 0))
    renderer["m_SortingFudge"] = float(layer.get("order", 0))
    renderer["m_MaxParticleSize"] = 1
    return renderer
