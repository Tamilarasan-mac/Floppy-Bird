#!/usr/bin/env python3
"""
Floppy Bird - procedural sprite generator
=========================================
Generates every PNG sprite used by the game so the repository is 100% self
contained (no third-party art with unclear licensing).

Usage:
    python3 Tools/generate_sprites.py

Requires: Pillow + numpy  (pip install pillow numpy)
Output:   Assets/Sprites/** and Assets/UI/**
"""

import math
import os
import random

import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))


# ---------------------------------------------------------------------------
# Small helpers
# ---------------------------------------------------------------------------
def out_path(rel):
    path = os.path.join(ROOT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    return path


def hexc(value, alpha=255):
    value = value.lstrip("#")
    return (int(value[0:2], 16), int(value[2:4], 16), int(value[4:6], 16), alpha)


def mix(c1, c2, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(round(c1[i] + (c2[i] - c1[i]) * t)) for i in range(len(c1)))


def clamp01(v):
    return max(0.0, min(1.0, v))


def ellipse_points(cx, cy, rx, ry, angle_deg=0.0, n=40):
    """Points of a (rotated) ellipse polygon. Angles follow image coords (y down)."""
    a = math.radians(angle_deg)
    ca, sa = math.cos(a), math.sin(a)
    pts = []
    for i in range(n):
        t = 2.0 * math.pi * i / n
        x = rx * math.cos(t)
        y = ry * math.sin(t)
        pts.append((cx + x * ca - y * sa, cy + x * sa + y * ca))
    return pts


class Canvas:
    """RGBA drawing surface that renders at `ss`x and downsamples for anti-aliasing."""

    def __init__(self, w, h, ss=4):
        self.w, self.h, self.ss = w, h, ss
        self.img = Image.new("RGBA", (w * ss, h * ss), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.img)

    def _s(self, v):
        return int(round(v * self.ss))

    def ellipse(self, cx, cy, rx, ry, fill=None, outline=None, width=0.0):
        box = [self._s(cx - rx), self._s(cy - ry), self._s(cx + rx), self._s(cy + ry)]
        self.d.ellipse(box, fill=fill, outline=outline, width=max(1, self._s(width)) if outline else 0)

    def poly(self, pts, fill=None, outline=None, width=0.0):
        p = [(self._s(x), self._s(y)) for x, y in pts]
        self.d.polygon(p, fill=fill)
        if outline:
            w = max(1, self._s(width))
            self.d.line(p + [p[0]], fill=outline, width=w, joint="curve")

    def rrect(self, x0, y0, x1, y1, r, fill=None, outline=None, width=0.0):
        self.d.rounded_rectangle(
            [self._s(x0), self._s(y0), self._s(x1), self._s(y1)],
            radius=self._s(r),
            fill=fill,
            outline=outline,
            width=max(1, self._s(width)) if outline else 0,
        )

    def line(self, pts, fill, width):
        p = [(self._s(x), self._s(y)) for x, y in pts]
        w = max(1, self._s(width))
        self.d.line(p, fill=fill, width=w, joint="curve")
        r = w / 2.0
        for x, y in p:  # round caps
            self.d.ellipse([x - r, y - r, x + r, y + r], fill=fill)

    def arc(self, cx, cy, r, a0, a1, fill, width):
        self.d.arc(
            [self._s(cx - r), self._s(cy - r), self._s(cx + r), self._s(cy + r)],
            a0, a1, fill=fill, width=max(1, self._s(width)),
        )

    def finish(self):
        return self.img.resize((self.w, self.h), Image.LANCZOS)

    def save(self, rel):
        self.finish().save(out_path(rel))


# ---------------------------------------------------------------------------
# Bird (3 wing frames: up / mid / down)
# ---------------------------------------------------------------------------
def draw_bird(wing_angle):
    c = Canvas(96, 72, ss=4)
    OUT = hexc("#4A2E0A")
    YELLOW = hexc("#FFD43B")
    YELLOW_DARK = hexc("#F2B01E")
    CREAM = hexc("#FFF3D0")
    CREAM_LINE = hexc("#E6BE62")
    BELLY = hexc("#FFE98A")
    BEAK = hexc("#FF9F1C")
    BEAK_DARK = hexc("#E8730C")
    WHITE = hexc("#FFFFFF")
    BLACK = hexc("#1B1B1B")

    # Tail feathers (drawn first, behind the body)
    for cx, cy, ang, col in [(18, 28, -35, YELLOW_DARK), (13, 35, -12, YELLOW), (15, 44, 14, YELLOW_DARK)]:
        c.poly(ellipse_points(cx, cy, 13, 6.5, ang), fill=col, outline=OUT, width=3.0)

    # Body: outline ellipse, then fill, then belly patch
    c.ellipse(50, 38, 30, 26, fill=OUT)
    c.ellipse(50, 38, 27, 23, fill=YELLOW)
    c.ellipse(45, 47, 17, 10.5, fill=BELLY)

    # Eye
    c.ellipse(66, 33, 9.5, 10.5, fill=OUT)
    c.ellipse(66, 33, 7.6, 8.6, fill=WHITE)
    c.ellipse(69.2, 34.2, 4.1, 4.1, fill=BLACK)
    c.ellipse(67.6, 32.4, 1.4, 1.4, fill=WHITE)

    # Beak (upper + lower mandible)
    c.poly([(72, 33), (94, 37.5), (73, 43)], fill=BEAK, outline=OUT, width=3.0)
    c.poly([(73, 42), (89, 44.5), (73, 50)], fill=BEAK_DARK, outline=OUT, width=3.0)

    # Wing
    c.poly(ellipse_points(36, 38, 15, 9, wing_angle), fill=CREAM, outline=OUT, width=3.2)
    a = math.radians(wing_angle)

    def wp(du, dv):
        return (36 + du * math.cos(a) - dv * math.sin(a), 38 + du * math.sin(a) + dv * math.cos(a))

    c.line([wp(-6, -1.6), wp(2, -2.6)], fill=CREAM_LINE, width=2.0)
    c.line([wp(-5, 2.6), wp(3, 1.8)], fill=CREAM_LINE, width=2.0)
    return c.finish()


def make_bird():
    frames = {"up": -58.0, "mid": -14.0, "down": 30.0}
    for name, angle in frames.items():
        img = draw_bird(angle)
        img.save(out_path(f"Assets/Sprites/Bird/bird_{name}.png"))


# ---------------------------------------------------------------------------
# Pipes (tileable body + rounded cap)
# ---------------------------------------------------------------------------
def pipe_rgb(nx, highlight_center=-0.38, highlight_width=0.22):
    """Horizontal cylinder shading across a pipe. nx runs from -1 (left) to 1 (right)."""
    base = np.array(hexc("#74BF2E")[:3], dtype=float)
    light = np.array(hexc("#B7E86B")[:3], dtype=float)
    edge_light = np.array(hexc("#8ED44A")[:3], dtype=float)
    shade = np.array(hexc("#4F9A22")[:3], dtype=float)
    col = base.copy()
    h = np.exp(-((nx - highlight_center) / highlight_width) ** 2)
    col = col * (1 - 0.85 * h[..., None]) + light * (0.85 * h[..., None])
    left = np.clip((-0.78 - nx) / 0.22, 0, 1) * 0.9
    col = col * (1 - left[..., None]) + edge_light * left[..., None]
    t = np.clip((nx - 0.2) / 0.8, 0, 1) ** 1.4 * 0.95
    col = col * (1 - t[..., None]) + shade * t[..., None]
    return col


def make_pipe_body():
    w = h = 32
    x = (np.arange(w) + 0.5) / w
    nx = (x - 0.5) * 2.0
    col = pipe_rgb(nx)  # (32, 3)
    row = np.zeros((1, w, 4), dtype=np.uint8)
    row[0, :, :3] = np.clip(col, 0, 255).astype(np.uint8)
    row[0, :, 3] = 255
    rim = np.array(hexc("#2F6A17")[:3], dtype=np.uint8)
    row[0, 0, :3] = rim
    row[0, -1, :3] = rim
    arr = np.repeat(row, h, axis=0)  # vertically uniform -> perfectly seamless when tiled
    Image.fromarray(arr, "RGBA").save(out_path("Assets/Sprites/Pipes/pipe_body.png"))


def make_pipe_cap():
    w, h, ss = 48, 20, 4
    W, H = w * ss, h * ss

    def mask_of(inset, radius):
        im = Image.new("L", (W, H), 0)
        ImageDraw.Draw(im).rounded_rectangle(
            [inset * ss, inset * ss, W - inset * ss, H - inset * ss], radius=radius * ss, fill=255
        )
        return np.array(im) > 127

    mask = mask_of(0.8, 4.6)
    inner = mask_of(2.6, 3.2)

    xs = (np.arange(W) + 0.5) / ss
    ys = (np.arange(H) + 0.5) / ss
    X, Y = np.meshgrid(xs, ys)
    nx = (X - w / 2.0) / (w / 2.0)
    col = pipe_rgb(nx, highlight_center=-0.42, highlight_width=0.15)

    # Bevel: bright top lip, darker underside
    v = (Y - 2.4) / (h - 4.8)
    bevel = np.clip((0.30 - v) / 0.30, 0, 1) * 0.38
    col = col + (255 - col) * bevel[..., None] * np.array([0.9, 0.95, 0.6])[None, None, :]
    dark = np.clip((v - 0.66) / 0.34, 0, 1) * 0.42
    col = col * (1 - dark[..., None])

    arr = np.zeros((H, W, 4), dtype=np.uint8)
    arr[..., :3] = np.clip(col, 0, 255).astype(np.uint8)
    arr[..., 3] = np.where(mask, 255, 0)
    arr[mask & ~inner, :3] = np.array(hexc("#2F6A17")[:3], dtype=np.uint8)
    Image.fromarray(arr, "RGBA").resize((w, h), Image.LANCZOS).save(
        out_path("Assets/Sprites/Pipes/pipe_cap.png")
    )


# ---------------------------------------------------------------------------
# Background layers
# ---------------------------------------------------------------------------
def make_sky():
    w, h = 16, 512
    stops = [(0.0, "#2E97D4"), (0.45, "#5AC0E6"), (0.80, "#A7E5F2"), (1.0, "#D8F6F0")]
    arr = np.zeros((h, w, 4), dtype=np.uint8)
    arr[..., 3] = 255
    for y in range(h):
        t = y / (h - 1)
        col = hexc(stops[-1][1])
        for i in range(len(stops) - 1):
            t0, c0 = stops[i]
            t1, c1 = stops[i + 1]
            if t0 <= t <= t1:
                col = mix(hexc(c0), hexc(c1), (t - t0) / (t1 - t0))
                break
        arr[y, :, :3] = col[:3]
    Image.fromarray(arr, "RGBA").save(out_path("Assets/Sprites/Background/sky_gradient.png"))


def make_clouds():
    w, h = 1536, 320
    c = Canvas(w, h, ss=2)
    WHITE = (255, 255, 255, 242)
    SHADE = (203, 231, 244, 228)
    specs = [
        (180, 118, 1.25), (560, 205, 0.90), (900, 92, 1.50),
        (1275, 225, 1.00), (1460, 70, 0.80), (360, 262, 0.72), (760, 252, 0.68),
    ]
    puffs = [(-1.00, 0.18, 0.42, 0.30), (-0.55, -0.05, 0.50, 0.40), (-0.05, -0.22, 0.55, 0.48),
             (0.45, -0.08, 0.50, 0.40), (0.95, 0.12, 0.42, 0.30), (1.25, 0.22, 0.28, 0.22)]
    for cx, cy, s in specs:
        base = 105.0 * s
        for dx in (-w, 0, w):  # periodic copies keep the layer tileable
            for px, py, prx, pry in puffs:
                c.ellipse(cx + dx + px * base, cy + py * base + 11 * s, prx * base, pry * base, fill=SHADE)
            for px, py, prx, pry in puffs:
                c.ellipse(cx + dx + px * base, cy + py * base, prx * base, pry * base, fill=WHITE)
    c.save("Assets/Sprites/Background/clouds.png")


def make_city():
    w, h = 1536, 240
    c = Canvas(w, h, ss=2)
    rng = random.Random(21)
    cols = [hexc("#8AD3CC"), hexc("#7ECAC4"), hexc("#93D8D2")]
    win_col = hexc("#BDEDE8", 215)

    # --- Generate the skyline first (so periodic copies are identical) ---
    buildings = []
    x, bi = 0, 0
    while x < w - 30:
        bw = min(rng.randint(64, 124), w - x)
        bh = rng.randint(86, 200)
        top = 214 - bh
        wins = []
        wy = top + 14
        while wy + 12 <= 200:
            wx = x + 12
            while wx + 9 <= x + bw - 10:
                if rng.random() < 0.8:
                    wins.append((wx, wy))
                wx += 19
            wy += 24
        buildings.append(dict(x=x, w=bw, top=top, col=cols[bi % len(cols)], wins=wins,
                              antenna=(bi % 5 == 2), tank=(bi % 4 == 1 and bh > 120)))
        x += bw + rng.randint(0, 10)
        bi += 1

    for dx in (-w, 0, w):
        for b in buildings:
            bx = b["x"] + dx
            c.rrect(bx, b["top"], bx + b["w"], 216, 5, fill=b["col"])
            if b["tank"]:
                c.rrect(bx + b["w"] * 0.36, b["top"] - 15, bx + b["w"] * 0.52, b["top"] + 3, 4, fill=b["col"])
            if b["antenna"]:
                c.line([(bx + b["w"] * 0.5, b["top"] + 2), (bx + b["w"] * 0.5, b["top"] - 24)],
                       fill=b["col"], width=3.2)
            for wx, wy in b["wins"]:
                c.rrect(wx + dx, wy, wx + dx + 9, wy + 12, 1.5, fill=win_col)

    # Base green strip the buildings stand on
    c.rrect(0, 212, w, h, 0, fill=hexc("#6DBB8F"))

    # Bushes along the horizon (periodic)
    bush_rng = random.Random(5)
    bushes = []
    bx = 0.0
    while bx < w:
        bushes.append((bx, 214 + bush_rng.uniform(-4, 2), bush_rng.uniform(22, 34)))
        bx += bush_rng.uniform(34, 52)
    for dx in (-w, 0, w):
        for cx, cy, r in bushes:
            c.ellipse(cx + dx, cy, r * 1.15, r, fill=hexc("#63B488"))
    # A few round trees
    for tx, tr in [(210, 30), (640, 26), (1030, 32), (1395, 27)]:
        for dx in (-w, 0, w):
            c.rrect(tx + dx - 4, 196, tx + dx + 4, 226, 2, fill=hexc("#4E9E78"))
            c.ellipse(tx + dx, 190, tr, tr * 0.92, fill=hexc("#58AD7F"))
            c.ellipse(tx + dx - tr * 0.3, 183, tr * 0.45, tr * 0.4, fill=hexc("#6FC294"))
    # Lower base again so everything merges cleanly into the grass
    c.rrect(0, 222, w, h, 0, fill=hexc("#5FAE86"))
    c.save("Assets/Sprites/Background/city.png")


def make_ground():
    w, h = 1536, 130
    c = Canvas(w, h, ss=2)

    # Dirt base
    c.rrect(0, 0, w, h, 0, fill=hexc("#E3BF86"))
    # Diagonal stripes, period 48 -> divides 1536 evenly (tileable)
    for dx in (-w, 0, w):
        for x0 in range(-64, w + 64, 48):
            c.poly([(x0 + dx, 26), (x0 + 18 + dx, 26), (x0 + 60 + dx, h), (x0 + 42 + dx, h)], fill=hexc("#D2A96A"))
    # Pebbles / dots (periodic copies)
    for i in range(54):
        cx = (i * 29 + (i * 37) % 23) % w
        cy = 42 + (i * 53) % 76
        r = 2.2 + (i % 3) * 0.8
        for dx in (-w, 0, w):
            c.ellipse(cx + dx, cy, r, r * 0.85, fill=hexc("#C79F63"))

    # Grass fringe shadow then grass (32 px period -> divides 1536)
    for x in range(0, w, 32):
        c.poly([(x, 22), (x + 16, 35), (x + 32, 22)], fill=hexc("#4E9A1F"))
    for x in range(0, w, 32):
        c.poly([(x, 18), (x + 16, 30), (x + 32, 18)], fill=hexc("#7CCB3A"))
    c.rrect(0, 0, w, 19, 0, fill=hexc("#7CCB3A"))
    c.rrect(0, 2, w, 6.5, 0, fill=hexc("#A6E35C"))
    c.rrect(0, 15.5, w, 19, 0, fill=hexc("#63B32B"))
    for x in range(12, w, 96):
        c.line([(x, 12), (x + 4, 6), (x + 8, 12)], fill=hexc("#4E9A1F"), width=2.2)
    c.save("Assets/Sprites/Background/ground.png")


# ---------------------------------------------------------------------------
# FX
# ---------------------------------------------------------------------------
def make_particle():
    c = Canvas(32, 32, ss=4)
    white = (255, 255, 255, 255)
    pts = [(16, 1), (19.6, 12.4), (31, 16), (19.6, 19.6), (16, 31), (12.4, 19.6), (1, 16), (12.4, 12.4)]
    c.poly(pts, fill=white)
    c.ellipse(16, 16, 7.5, 7.5, fill=(255, 255, 255, 190))
    c.save("Assets/Sprites/FX/particle_spark.png")


# ---------------------------------------------------------------------------
# UI sprites
# ---------------------------------------------------------------------------
def make_ui_shapes():
    # --- Rounded rectangle (used as a 9-sliced button / card background) ---
    w = h = 128
    ss = 4
    mask = Image.new("L", (w * ss, h * ss), 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, w * ss - 1, h * ss - 1], radius=36 * ss, fill=255)
    alpha = np.array(mask.resize((w, h), Image.LANCZOS), dtype=float) / 255.0
    ys = np.linspace(0.0, 1.0, h)[:, None]
    val = 255.0 - 22.0 * ys  # subtle top-to-bottom shading so tints keep a soft gradient
    arr = np.zeros((h, w, 4), dtype=np.uint8)
    arr[..., 0] = arr[..., 1] = arr[..., 2] = np.clip(val, 0, 255).astype(np.uint8)
    arr[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    Image.fromarray(arr, "RGBA").save(out_path("Assets/UI/ui_round.png"))

    # --- Circle (round icon buttons) ---
    mask = Image.new("L", (w * ss, h * ss), 0)
    ImageDraw.Draw(mask).ellipse([0, 0, w * ss - 1, h * ss - 1], fill=255)
    alpha = np.array(mask.resize((w, h), Image.LANCZOS), dtype=float) / 255.0
    val = 255.0 - 18.0 * ys
    arr = np.zeros((h, w, 4), dtype=np.uint8)
    arr[..., 0] = arr[..., 1] = arr[..., 2] = np.clip(val, 0, 255).astype(np.uint8)
    arr[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    Image.fromarray(arr, "RGBA").save(out_path("Assets/UI/ui_circle.png"))


def make_icons():
    W = (255, 255, 255, 255)

    # Pause icon (two rounded bars)
    c = Canvas(64, 64, ss=4)
    c.rrect(18, 13, 28, 51, 4, fill=W)
    c.rrect(36, 13, 46, 51, 4, fill=W)
    c.save("Assets/UI/icon_pause.png")

    def speaker(c):
        c.poly([(7, 24), (19, 24), (35, 11), (35, 53), (19, 40), (7, 40)], fill=W)
        c.rrect(5, 23, 12, 41, 3, fill=W)

    # Sound ON: speaker + two sound arcs
    c = Canvas(64, 64, ss=4)
    speaker(c)
    c.arc(35, 32, 11, -48, 48, fill=W, width=4.5)
    c.arc(35, 32, 19, -48, 48, fill=W, width=4.5)
    c.save("Assets/UI/icon_sound_on.png")

    # Sound OFF: speaker + X
    c = Canvas(64, 64, ss=4)
    speaker(c)
    c.line([(42, 24), (56, 40)], fill=W, width=5.0)
    c.line([(56, 24), (42, 40)], fill=W, width=5.0)
    c.save("Assets/UI/icon_sound_off.png")

    def music_note(c):
        c.poly(ellipse_points(18, 49, 9.5, 7.2, -22), fill=W)
        c.poly(ellipse_points(44, 44, 9.5, 7.2, -22), fill=W)
        c.line([(26, 46), (26, 15)], fill=W, width=5.0)
        c.line([(52, 41), (52, 10)], fill=W, width=5.0)
        c.poly([(23.5, 12), (54.5, 7), (54.5, 15), (23.5, 20)], fill=W)

    # Music ON
    c = Canvas(64, 64, ss=4)
    music_note(c)
    c.save("Assets/UI/icon_music_on.png")

    # Music OFF: smaller note + X in the corner
    c = Canvas(64, 64, ss=4)
    c.poly(ellipse_points(15, 51, 8, 6, -22), fill=W)
    c.poly(ellipse_points(37, 47, 8, 6, -22), fill=W)
    c.line([(22, 48), (22, 21)], fill=W, width=4.5)
    c.line([(44, 44), (44, 17)], fill=W, width=4.5)
    c.poly([(19.7, 18.5), (46.3, 14.5), (46.3, 21.5), (19.7, 25.5)], fill=W)
    c.line([(46, 8), (58, 22)], fill=hexc("#FF6B4A"), width=6.0)
    c.line([(58, 8), (46, 22)], fill=hexc("#FF6B4A"), width=6.0)
    c.save("Assets/UI/icon_music_off.png")


def main():
    make_bird()
    make_pipe_body()
    make_pipe_cap()
    make_sky()
    make_clouds()
    make_city()
    make_ground()
    make_particle()
    make_ui_shapes()
    make_icons()
    print("Sprites written to Assets/Sprites and Assets/UI")


if __name__ == "__main__":
    main()
