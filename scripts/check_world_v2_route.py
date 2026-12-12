"""Geometry of the World V2 review-save crossing. Does not change or call the server."""
import json
import math
import os

HOME = (130.360468, 116.383166)
WOOD = (107.0, 115.0)
NEAR = (139.0, 115.0)
DECK_ALONG = 0.48
HALF_L = 2.7
HALF_W = 1.15


def sub(a, b):
    return (a[0] - b[0], a[1] - b[1])


def add(a, b):
    return (a[0] + b[0], a[1] + b[1])


def mul(a, s):
    return (a[0] * s, a[1] * s)


def dot(a, b):
    return a[0] * b[0] + a[1] * b[1]


def length(v):
    return math.hypot(v[0], v[1])


def main():
    delta = sub(WOOD, HOME)
    span = length(delta)
    direction = (delta[0] / span, delta[1] / span)
    perp = (-direction[1], direction[0])
    center = add(HOME, mul(delta, DECK_ALONG))

    def along(point):
        return dot(sub(point, center), direction)

    def across(point):
        return dot(sub(point, center), perp)

    def inside(point, end_inset, side_inset):
        return abs(along(point)) <= HALF_L - end_inset and abs(across(point)) <= HALF_W - side_inset

    assert span > 20, span
    assert abs(along(center)) < 1e-6
    assert inside(center, 0.35, 0.25)
    entered = add(center, mul(direction, -(HALF_L - 0.5)))
    exited = add(center, mul(direction, HALF_L - 0.5))
    assert inside(entered, 0.35, 0.25)
    assert inside(exited, 0.35, 0.25)
    assert along(entered) < -1.6 and along(exited) > 1.6
    corner = add(center, add(mul(direction, HALF_L), mul(perp, HALF_W)))
    assert not inside(corner, 0.35, 0.25), "a corner touch must fail the inset test"
    # The straight server segment passes through the short ends, not a corner.
    home_side = add(center, mul(direction, -HALF_L))
    wood_side = add(center, mul(direction, HALF_L))
    assert abs(across(home_side)) < 1e-6 and abs(across(wood_side)) < 1e-6
    near = length(sub(NEAR, HOME))
    assert near < 10, near
    check_channel(direction, perp, center)
    check_road_winding(direction, perp)
    write_layout(direction, perp, center, span)
    print("world v2 route geometry ok", round(span, 3), "near", round(near, 3))


# Mirrors WorldV2Channel. SmoothStep(from, to, worldDistance) was wrong: Unity treats the
# third argument as a 0..1 blend, so the old north bank jumped to the clamp.
BOW_AMP = 1.6
BOW_FREQ = 0.18
FALLS_LIP = -5.6
FALLS_POOL = -3.4
UPSTREAM = 0.82
POOL = 0.0
WATER_REACH = 2.05
SHORE = 2.55
BANK_OUTER = 4.20
BED = 0.48
EDGE_CLEAR = 0.18
DECK_BOTTOM = 0.06
ROAD_INNER = 3.42
CHUNK_ORIGIN = (90.0, 84.0)
CHUNK_SIZE = 64.0


def smooth(t):
    t = max(0.0, min(1.0, t))
    return t * t * (3.0 - 2.0 * t)


def lerp(a, b, t):
    return a + (b - a) * t


def invlerp(a, b, v):
    if abs(b - a) < 1e-8:
        return 0.0
    t = (v - a) / (b - a)
    return max(0.0, min(1.0, t))


def surface(across):
    if across <= FALLS_LIP:
        return UPSTREAM
    if across >= FALLS_POOL:
        return POOL
    return lerp(UPSTREAM, POOL, smooth(invlerp(FALLS_LIP, FALLS_POOL, across)))


def bank_lip(across):
    if across <= FALLS_LIP:
        return UPSTREAM + 0.12
    if across >= FALLS_POOL + 0.8:
        return POOL + 0.10
    return lerp(UPSTREAM + 0.12, POOL + 0.10, smooth(invlerp(FALLS_LIP, FALLS_POOL + 0.8, across)))


def analytical_height(abs_d, across):
    """Channel profile without meadow noise. Matches the water-reach branch in WorldV2Channel."""
    if abs_d <= WATER_REACH:
        u = abs_d / WATER_REACH
        depth = lerp(BED, EDGE_CLEAR, u * u)
        return surface(across) - depth
    if abs_d <= SHORE:
        return lerp(surface(across) - EDGE_CLEAR, bank_lip(across), smooth(invlerp(WATER_REACH, SHORE, abs_d)))
    meadow = 0.08
    if abs_d >= BANK_OUTER:
        height = meadow
    else:
        height = lerp(bank_lip(across), meadow, smooth(invlerp(SHORE, BANK_OUTER, abs_d)))
    if across < FALLS_LIP and abs_d > SHORE:
        height += smooth(invlerp(FALLS_LIP, FALLS_LIP - 8.0, across)) * 0.28
    return height


def river_point(center, direction, perp, across, offset):
    bow = math.sin(across * BOW_FREQ) * BOW_AMP
    return add(center, add(mul(perp, across), mul(direction, bow + offset)))


def check_channel(direction, perp, center):
    assert surface(0.0) < DECK_BOTTOM
    assert surface(-8.0) == UPSTREAM
    assert surface(8.0) == POOL
    mid = surface(-5.0)
    assert 0.55 < mid < 0.75, mid
    worst = 99.0
    for s_i in range(-36, 33):
        across = s_i * 0.5
        for d_i in range(-19, 20):
            offset = d_i * 0.1
            bed = analytical_height(abs(offset), across)
            gap = surface(across) - bed
            worst = min(worst, gap)
            assert gap >= 0.12, (across, offset, gap)
    bow = math.sin(1.85 * BOW_FREQ) * BOW_AMP
    assert ROAD_INNER - bow > SHORE
    shore = analytical_height(SHORE + 0.2, 0.0)
    assert shore > surface(0.0)
    assert worst >= 0.12
    check_road_winding(direction, perp)


def road_facing(direction, perp, corrected):
    """Same corner order as WorldV2World.AddRoadSpan. Y is the Unity cross product."""

    def world(along, side):
        return (direction[0] * along + perp[0] * side, direction[1] * along + perp[1] * side)

    upward = 0
    total = 0
    for side0, side1 in ((-1.0, -0.4), (-0.4, 0.4), (0.4, 1.0)):
        a0 = world(0.0, side0)
        a1 = world(0.0, side1)
        b0 = world(1.0, side0)
        b1 = world(1.0, side1)
        if corrected:
            corners = ((a0, a1, b0), (a1, b1, b0))
        else:
            corners = ((a0, b0, a1), (a1, b0, b1))
        for v0, v1, v2 in corners:
            ab = (v1[0] - v0[0], v1[1] - v0[1])
            ac = (v2[0] - v0[0], v2[1] - v0[1])
            ny = ab[1] * ac[0] - ab[0] * ac[1]
            total += 1
            if ny > 0.0:
                upward += 1
    return upward, total


def check_road_winding(direction, perp):
    samples = [direction, (1.0, 0.0), (0.0, 1.0), (-0.6, 0.8)]
    for raw in samples:
        scale = length(raw)
        aimed = (raw[0] / scale, raw[1] / scale)
        across = (-aimed[1], aimed[0])
        up, total = road_facing(aimed, across, True)
        old, _ = road_facing(aimed, across, False)
        assert total == 6 and up == 6, (aimed, up, total)
        assert old == 0, (aimed, old)
    # The river still uses the old index order. Its axes are swapped, so that order faces up.
    river = perp[1] * direction[0] - perp[0] * direction[1]
    assert river > 0.9, river


def write_layout(direction, perp, center, span):
    folder = os.path.join(os.path.dirname(__file__), "..", "docs", "world-v2", "layout")
    folder = os.path.normpath(folder)
    os.makedirs(folder, exist_ok=True)
    river = []
    for i in range(41):
        across = -20.0 + i * (38.0 / 40.0)
        point = river_point(center, direction, perp, across, 0.0)
        river.append({
            "across": round(across, 3),
            "x": round(point[0], 3),
            "z": round(point[1], 3),
            "surface": round(surface(across), 3),
            "bed": round(analytical_height(0.0, across), 3),
        })
    road = []
    for i in range(25):
        along = -span * 0.48 + i * (span / 24.0)
        if abs(along) < ROAD_INNER:
            continue
        point = add(center, mul(direction, along))
        road.append({"along": round(along, 3), "x": round(point[0], 3), "z": round(point[1], 3)})
    corners = [
        add(center, add(mul(direction, sign_along * HALF_L), mul(perp, sign_across * HALF_W)))
        for sign_along, sign_across in ((-1, -1), (1, -1), (1, 1), (-1, 1))
    ]
    payload = {
        "kind": "analytical valley layout",
        "noise": "Meadow undulation is omitted. River, road, and footprints are the art contract.",
        "chunk": {"origin": list(CHUNK_ORIGIN), "size": CHUNK_SIZE},
        "home": list(HOME),
        "mill": list(WOOD),
        "nearWoodReserved": {"id": "frontier-144-112-wood", "at": list(NEAR), "radius": 2.6},
        "bridge": {
            "center": [round(center[0], 3), round(center[1], 3)],
            "length": HALF_L * 2,
            "width": HALF_W * 2,
            "deckBottom": DECK_BOTTOM,
            "deckTop": 0.16,
            "corners": [[round(c[0], 3), round(c[1], 3)] for c in corners],
            "image": {
                "file": "WorldV2_StoneBridge_EW_Deck.png",
                "pixels": [2052, 874],
                "pixelsPerUnit": 380,
                "pivot": "center",
                "imageRight": "near parapet, world perp, camera side",
                "imageTop": "mill end, world dir",
            },
        },
        "waterfall": {"across": round((FALLS_LIP + FALLS_POOL) * 0.5, 3), "lip": FALLS_LIP, "pool": FALLS_POOL},
        "reserved": {
            "roadHalfWidth": 3.05,
            "channelShore": SHORE,
            "citadelRadius": 4.8,
            "millRadius": 3.6,
        },
        "riverCenterline": river,
        "roadCenterline": road,
    }
    json_path = os.path.join(folder, "valley-layout.json")
    with open(json_path, "w", encoding="utf-8", newline="\n") as handle:
        json.dump(payload, handle, indent=2)
        handle.write("\n")
    try:
        from PIL import Image, ImageDraw
    except ImportError:
        print("valley layout json written; PIL missing so the png was not refreshed")
        return
    image = Image.new("RGB", (1024, 1024), (34, 48, 28))
    draw = ImageDraw.Draw(image)
    ox, oz = CHUNK_ORIGIN
    scale = 1024.0 / CHUNK_SIZE

    def px(point):
        return ((point[0] - ox) * scale, 1024.0 - (point[1] - oz) * scale)

    for iz in range(64):
        for ix in range(64):
            wx = ox + (ix + 0.5)
            wz = oz + (iz + 0.5)
            delta = sub((wx, wz), center)
            along = dot(delta, direction)
            across = dot(delta, perp)
            bow = math.sin(across * BOW_FREQ) * BOW_AMP
            bed = analytical_height(abs(along - bow), across)
            tone = max(0.0, min(1.0, (bed + 0.5) / 1.4))
            color = (int(40 + tone * 90), int(70 + tone * 80), int(36 + (1.0 - tone) * 40))
            x0 = int(ix * scale)
            y0 = int(1024 - (iz + 1) * scale)
            draw.rectangle([x0, y0, int((ix + 1) * scale), int(1024 - iz * scale)], fill=color)
    draw.line([px(HOME), px(WOOD)], fill=(176, 122, 64), width=4)
    river_px = [px((sample["x"], sample["z"])) for sample in river]
    draw.line(river_px, fill=(48, 150, 156), width=6)
    box = [px(corner) for corner in corners]
    draw.polygon(box, outline=(230, 220, 200))
    def ring(point, radius, color):
        cx, cy = px(point)
        r = radius * scale
        draw.ellipse([cx - r, cy - r, cx + r, cy + r], outline=color)

    ring(HOME, 4.8, (240, 220, 170))
    ring(WOOD, 3.6, (196, 140, 80))
    ring(NEAR, 2.6, (180, 120, 70))
    falls = river_point(center, direction, perp, (FALLS_LIP + FALLS_POOL) * 0.5, 0.0)
    fx, fy = px(falls)
    draw.ellipse([fx - 8, fy - 8, fx + 8, fy + 8], outline=(220, 240, 255), width=2)
    draw.rectangle([2, 2, 1021, 1021], outline=(210, 210, 190))
    image.save(os.path.join(folder, "valley-layout.png"))


if __name__ == "__main__":
    main()
