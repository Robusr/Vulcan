"""Assemble capability-group GIFs from SwVerify screenshots.

Usage:
    python tools/build_feature_gifs.py --captures <dir> --out docs/assets
"""

import argparse
import os

from PIL import Image, ImageDraw, ImageFont

FONT_CANDIDATES = [
    r"C:\Windows\Fonts\msyh.ttc",
    r"C:\Windows\Fonts\segoeui.ttf",
    r"C:\Windows\Fonts\arial.ttf",
]

WIDTH = 960
BAR_HEIGHT = 52
TITLE_HEIGHT = 40

GROUPS = [
    (
        "feature-basic",
        "1 · Core modeling",
        [
            ("cylinder", "Cylinder — native extrude"),
            ("plate-4holes", "Mounting plate — four through holes"),
            ("extrude-midplane", "Mid-plane extrude"),
            ("extrude-two-sided", "Two-sided extrude"),
            ("cut-midplane", "Mid-plane cut"),
            ("cut-through-next", "Through-next cut"),
            ("cut-two-sided", "Two-sided blind cut"),
            ("slot-cut", "Slot cut"),
            ("polygon", "Polygon boss"),
            ("revolve", "Revolved boss"),
            ("ellipse", "Elliptical profile"),
            ("sweep-line", "Sweep along a line"),
            ("blind-cut", "Blind cut"),
            ("counterbore", "Counterbore"),
            ("countersink", "Countersink"),
            ("hole-array", "Hole array"),
        ],
    ),
    (
        "feature-edit-rollback",
        "2 · Edit, verify, roll back",
        [
            ("RunParametricEdit", "Edit a driving dimension"),
            ("RunFeatureEdit", "Change a hole diameter"),
            ("offset-extrude", "Offset datum plane extrude"),
            ("offset-cut", "Offset datum plane cut"),
            ("RunOffsetRollback", "Roll back an offset run"),
            ("RunRuntimeVerification", "Runtime geometry verification"),
            ("RunRollback", "One-step rollback"),
        ],
    ),
    (
        "feature-freeform-holes",
        "3 · Freeform and standard holes",
        [
            ("freeform-sketch", "Freeform polyline sketch + seed extrude"),
            ("RunStandardHole", "ISO 273 clearance and tap-drill holes"),
        ],
    ),
    (
        "feature-configurations",
        "4 · Configurations and part families",
        [
            ("RunConfigurations", "Dimension-driven configurations L80 / W40 / H12"),
        ],
    ),
    (
        "feature-drawing-sheetmetal",
        "5 · Drawing and sheet metal",
        [
            ("drawing-note", "Drawing annotation"),
            ("drawing-view", "Localized standard drawing view"),
            ("base-flange", "Sheet metal base flange"),
        ],
    ),
    (
        "feature-finishing-assembly",
        "6 · Finishing and assembly",
        [
            ("fillet-axis-z", "Selective fillet"),
            ("chamfer-circular", "Circular-edge chamfer"),
            ("assembly-insert", "Assembly component insert"),
        ],
    ),
]


def load_font(size):
    for path in FONT_CANDIDATES:
        if os.path.exists(path):
            try:
                return ImageFont.truetype(path, size)
            except OSError:
                continue
    return ImageFont.load_default()


def build_frame(path, caption, group_title, font, small_font):
    img = Image.open(path).convert("RGB")
    img = img.resize((WIDTH, max(1, int(img.height * WIDTH / img.width))), Image.LANCZOS)
    canvas = Image.new("RGB", (WIDTH, TITLE_HEIGHT + img.height + BAR_HEIGHT), (20, 20, 24))
    canvas.paste(img, (0, TITLE_HEIGHT))
    draw = ImageDraw.Draw(canvas)
    draw.rectangle([0, 0, WIDTH, TITLE_HEIGHT], fill=(10, 10, 12))
    draw.text((18, 10), group_title, font=small_font, fill=(245, 245, 247))
    draw.rectangle(
        [0, TITLE_HEIGHT + img.height, WIDTH, TITLE_HEIGHT + img.height + BAR_HEIGHT],
        fill=(15, 23, 42),
    )
    draw.rectangle(
        [0, TITLE_HEIGHT + img.height, WIDTH, TITLE_HEIGHT + img.height + 2],
        fill=(225, 29, 46),
    )
    draw.text(
        (18, TITLE_HEIGHT + img.height + 15),
        caption,
        font=font,
        fill=(248, 250, 252),
    )
    return canvas


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--captures", required=True)
    parser.add_argument("--out", default="docs/assets")
    parser.add_argument("--duration", type=int, default=1700)
    args = parser.parse_args()

    os.makedirs(args.out, exist_ok=True)
    font = load_font(20)
    small_font = load_font(16)
    for slug, title, frames in GROUPS:
        images = []
        for name, caption in frames:
            path = os.path.join(args.captures, name + ".png")
            if not os.path.exists(path):
                print("skip missing", path)
                continue
            images.append(build_frame(path, caption, title, font, small_font))
        if not images:
            continue
        out_path = os.path.join(args.out, slug + ".gif")
        images[0].save(
            out_path,
            save_all=True,
            append_images=images[1:],
            duration=args.duration,
            loop=1,
            optimize=True,
            disposal=2,
        )
        print("wrote", out_path, os.path.getsize(out_path), "bytes", len(images), "frames")


if __name__ == "__main__":
    main()
