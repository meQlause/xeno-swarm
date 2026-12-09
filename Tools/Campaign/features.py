def feature(key, kind, position, *, asset="", requires=(), prompt="", message="", size=(1, 1, 1), trail=(), speed=1,
            damage=0, yaw=0):
    def vector(point):
        return {"x": point[0], "y": 0, "z": point[1]}

    return {
        "key": key, "kind": kind, "position": vector(position), "modelName": asset,
        "requires": list(requires), "prompt": prompt, "message": message, "trail": [vector(point) for point in trail],
        "size": dict(zip("xyz", size)), "speed": speed, "damage": damage, "yaw": yaw,
    }


def canyon(layout):
    elements = {item["id"]: item for item in layout["puzzles"][0]["elements"]}
    bridge = elements["BR1"]
    yield feature("PC1", "pickup", elements["PC1"]["pos"], asset="Power_Cell", message="Power cell 1 of 2 found.")
    yield feature("PC2", "pickup", elements["PC2"]["pos"], asset="Power_Cell", message="Power cell 2 of 2 found.")
    yield feature("PY1", "device", elements["PY1"]["pos"], asset="Power_Pylon", requires=("PC1", "PC2"),
                  prompt="Find two power cells to restore the bridge.", message="Bridge power restored. Hold the rim.")
    yield feature("BR1", "bridge", bridge["polyline"][0], requires=("PY1", "E10"), trail=bridge["polyline"],
                  size=(bridge["widthM"], 0.6, 1), prompt="Clear the power-up encounter to extend the bridge.",
                  message="Bridge extended.")


def marsh(layout):
    beacon = layout["puzzles"][0]["elements"][0]
    yield feature("RB1", "device", beacon["pos"], asset="Research_Beacon", message="Beacon online. Defend the pier.")
    for body in layout["waterBodies"]:
        if "radii" not in body:
            continue
        wide, long = body["radii"]
        yield feature(body["id"], "water_ellipse", body["centre"], size=(wide * 2, 0.8, long * 2),
                      speed=layout["toxicWater"]["speedMultiplier"], damage=layout["toxicWater"]["damagePerSecond"],
                      yaw=body.get("rotationDeg", 0))
    for bridge in layout["boardwalks"]:
        points = bridge["polyline"]
        yield feature(bridge["id"], "bridge", points[0], trail=points, size=(bridge["widthM"], 1.15, 1),
                      requires=("RB1", "E9") if bridge["id"] == "BW4" else (), message="The pier has risen.")
    ring = next(item for item in layout["puzzles"][2]["elements"] if item["type"] == "wedding_ring")
    yield feature("RG1", "pickup", ring["pos"], asset="Wedding_Ring", message="Lyra's wedding ring.")


def desert(layout):
    chase = layout["chase"]
    start = chase["route"]["legs"][0]["sRange"][0]
    end = chase["route"]["legs"][-1]["sRange"][-1]
    yield feature("ChaseStart", "chase_start", point_at(layout, start), trail=(chase["eruption"]["pos"],),
                  asset="DuneLeviathan", message="Leviathan! Keep moving.")
    yield feature("ChaseFinish", "chase_finish", point_at(layout, end), requires=("ChaseStart",),
                  message="The ruins offer cover. Make your stand.")


def hive(layout):
    for door in layout["hive"]["doors"]:
        nodes = door["nodes"]
        for node in nodes:
            yield feature(node["id"], "target", node["pos"], asset="Hive_Heart_Node",
                          prompt="Shoot the glowing heart to open the flesh door.", message="A heart has stopped.")
        span = 24 if "24 m" in door["size"] else 12
        yield feature(door["id"], "gate", door["pos"], asset="Hive_Flesh_Door_Large",
                      requires=[node["id"] for node in nodes], size=(span, 7, 2), yaw=heading_at(layout, door["pathS"]),
                      prompt="Destroy the linked heart nodes.", message="Flesh door opened.")


def ice(layout):
    for key, search, fallback in (("BLUE", "Guard hut", [517, 385]), ("RED", "Holds the RED", [575, 478]),
                                  ("GREEN", "GREEN keycard", [360, 750])):
        room = next((room for room in layout["rooms"] if search in room.get("note", "")), None)
        yield feature(key, "pickup", room["centre"] if room else fallback, asset="Keycard_Pickup",
                      message=f"{key.title()} keycard acquired.")

    for door in layout["doors"]:
        requirement = door.get("requires", "")
        if requirement not in ("BLUE keycard", "RED keycard", "GREEN keycard"):
            continue
        key = requirement.split()[0]
        yield feature(door["id"], "gate", door["pos"], asset="Door_Keycard_Locked", requires=(key,),
                      size=(8, 4, 1), yaw=heading_near(layout, door["pos"]),
                      prompt=f"{key.title()} keycard required.", message="Access granted.")


def lab(layout):
    for body in layout["waterZones"]:
        wide, long = body["size"]
        yield feature(body["id"], "water_box", body["centre"], size=(wide, body["depthM"], long),
                      speed=body["speedFactor"])
    pump_room = next(room for room in layout["rooms"] if "pump" in room["name"].casefold())
    center = pump_room["centre"]
    for index, (offset_x, offset_z) in enumerate(((-18, -12), (14, -9), (4, 21)), start=1):
        yield feature(f"V{index}", "device", [center[0] + offset_x, center[1] + offset_z],
                      asset="Valve_Wheel", message=f"Flood valve {index} of 3 opened.")
    gate = next(door for door in layout["doors"] if door["kind"] == "valve")
    yield feature(gate["id"], "gate", gate["pos"], asset="Blast_Door_Large", requires=("V1", "V2", "V3"),
                  size=(16, 5, 2), yaw=heading_near(layout, gate["pos"]), prompt="Open all three flood valves.",
                  message="Flood gate unlocked.")


def finale(layout):
    stand = next(encounter for encounter in layout["encounters"] if encounter.get("waves"))
    yield feature("reactor", "device", [6, -4], asset="Reactor_Burn_Console",
                  message="Reactor overload begun. Defend the wreck.")
    yield feature("membrane", "gate", [-76, 2], asset="Hive_Membrane_Wall",
                  requires=(stand["id"],), size=(22, 8, 2), yaw=90,
                  prompt="Hold the reactor until the membrane burns.", message="Sink Mouth open. Descend.")
    positions = layout["reveal"]["positions"]
    for name, key in (("Lyra_NPC", "lyraKneel"), ("Kai_Body_Seated", "podCentre"),
                      ("Rescue_Rover", "roverPark"), ("Cockpit_Pod_Wreck", "podDoor")):
        pos = positions[key]
        yield feature(name, "reveal", [pos[0] + 470, pos[1]], requires=("E14",), asset=name)


def segments(layout):
    import math

    points = layout["mainPath"]["polyline"]
    along = 0
    for first, second in zip(points, points[1:]):
        dx, dz = second[0] - first[0], second[1] - first[1]
        span = math.hypot(dx, dz)
        if span > 0:
            yield along, span, first, dx, dz
            along += span


def point_at(layout, distance):
    items = tuple(segments(layout))
    distance *= (items[-1][0] + items[-1][1]) / layout["mainPath"]["lengthM"]
    along, span, start, dx, dz = next((item for item in items if item[0] + item[1] >= distance), items[-1])
    ratio = (distance - along) / span
    return [start[0] + ratio * dx, start[1] + ratio * dz]


def heading_at(layout, distance):
    return heading_near(layout, point_at(layout, distance))


def heading_near(layout, position):
    import math

    def projected_distance(segment):
        _, span, start, dx, dz = segment
        x, z = position[0] - start[0], position[1] - start[1]
        ratio = min(1, max(0, (x * dx + z * dz) / (span * span)))
        return math.hypot(x - ratio * dx, z - ratio * dz)

    _, _, _, dx, dz = min(segments(layout), key=projected_distance)
    return math.degrees(math.atan2(dx, dz))


CHAPTER_FEATURES = (canyon, marsh, desert, hive, ice, lab, finale)
