"""Geometry of the World V2 review-save crossing. Does not change or call the server."""
import math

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
    print("world v2 route geometry ok", round(span, 3), "near", round(near, 3))


if __name__ == "__main__":
    main()
