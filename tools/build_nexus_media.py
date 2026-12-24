#!/usr/bin/env python3
"""Build the Wandering Horde Sandbox Nexus media set with Pillow and DejaVu fonts.

Run: python3 tools/build_nexus_media.py
Header only: NEXUS_HEADER_ONLY=1 python3 tools/build_nexus_media.py
Adapted from FarmSense/tools/build_nexus_media.py (same EVZ palette, typography,
orange frames and soft card shadows). Source screenshots are only cropped and
scaled, never retouched.
"""
import os
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "media" / "nexus"
SOURCES = ROOT / "_publish" / "media" / "quellen"

FONT_BOLD = os.environ.get("NEXUS_FONT_BOLD", "/usr/share/fonts/TTF/DejaVuSansCondensed-Bold.ttf")
FONT_REGULAR = os.environ.get("NEXUS_FONT_REGULAR", "/usr/share/fonts/TTF/DejaVuSans.ttf")
WHITE = (244, 246, 244, 255)
MUTED = (177, 184, 180, 255)
ORANGE = (232, 137, 42, 255)
GREEN = (36, 225, 67, 255)
DARK = (10, 14, 14, 255)

SLUG = "wanderinghordesandbox"
FILES = [
    f"{SLUG}-thumbnail-1920x1080.jpg",
    f"{SLUG}-header-1300x372.jpg",
    f"{SLUG}-gallery-01-1920x1080.jpg",
    f"{SLUG}-gallery-02-1920x1080.jpg",
    f"{SLUG}-gallery-03-1920x1080.jpg",
]


def font(size: int, bold: bool = False) -> ImageFont.FreeTypeFont:
    path = FONT_BOLD if bold else FONT_REGULAR
    if not Path(path).is_file():
        candidates = [
            "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf" if bold
            else "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
            "/usr/share/fonts/TTF/DejaVuSans.ttf",
        ]
        path = next((p for p in candidates if Path(p).is_file()), "")
        if not path:
            raise SystemExit(
                "FEHLER: Schriftart nicht gefunden. "
                "Per NEXUS_FONT_BOLD / NEXUS_FONT_REGULAR uebergeben oder DejaVu installieren."
            )
    return ImageFont.truetype(path, size)


def cover(img: Image.Image, size: tuple[int, int]) -> Image.Image:
    iw, ih = img.size
    tw, th = size
    scale = max(tw / iw, th / ih)
    resized = img.resize((round(iw * scale), round(ih * scale)), Image.Resampling.LANCZOS)
    left = (resized.width - tw) // 2
    top = (resized.height - th) // 2
    return resized.crop((left, top, left + tw, top + th))


def contain(img: Image.Image, size: tuple[int, int]) -> Image.Image:
    iw, ih = img.size
    tw, th = size
    scale = min(tw / iw, th / ih)
    return img.resize((max(1, round(iw * scale)), max(1, round(ih * scale))), Image.Resampling.LANCZOS)


def background(img: Image.Image, size: tuple[int, int]) -> Image.Image:
    bg = cover(img, size).filter(ImageFilter.GaussianBlur(30)).convert("RGBA")
    bg.alpha_composite(Image.new("RGBA", size, (4, 8, 8, 218)))
    draw = ImageDraw.Draw(bg, "RGBA")
    for y in range(size[1]):
        alpha = round(40 + 90 * y / max(size[1] - 1, 1))
        draw.line((0, y, size[0], y), fill=(0, 0, 0, alpha))
    draw.polygon([(0, 0), (size[0] * 0.68, 0), (size[0] * 0.40, size[1]), (0, size[1])],
                 fill=(5, 9, 9, 90))
    return bg


def paste_card(canvas: Image.Image, img: Image.Image, xy: tuple[int, int], max_size: tuple[int, int],
               accent=ORANGE, border: int = 3, shadow: int = 22) -> tuple[int, int, int, int]:
    card = contain(img.convert("RGBA"), max_size)
    x, y = xy
    shadow_img = Image.new("RGBA", (card.width + shadow * 2, card.height + shadow * 2), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow_img, "RGBA")
    sd.rounded_rectangle((shadow, shadow, shadow + card.width, shadow + card.height),
                         radius=8, fill=(0, 0, 0, 205))
    shadow_img = shadow_img.filter(ImageFilter.GaussianBlur(shadow // 2))
    canvas.alpha_composite(shadow_img, (x - shadow, y - shadow))
    frame = Image.new("RGBA", (card.width + border * 2, card.height + border * 2), accent)
    frame.alpha_composite(card, (border, border))
    canvas.alpha_composite(frame, (x - border, y - border))
    return x, y, card.width, card.height


def save(canvas: Image.Image, filename: str) -> None:
    path = OUT / filename
    canvas.convert("RGB").save(path, quality=94, optimize=True, progressive=True)
    if path.stat().st_size >= 8 * 1024 * 1024:
        raise SystemExit(f"File exceeds Nexus size limit: {path}")


def text(draw, xy, label, size, fill=WHITE, bold=False):
    label.encode("ascii")
    draw.text(xy, label, font=font(size, bold), fill=fill, anchor="lt")


def chip(draw, xy, label, size=22, accent=ORANGE):
    label.encode("ascii")
    x, y = xy
    width = round(draw.textlength(label, font=font(size, True))) + 42
    height = size + 24
    draw.rounded_rectangle((x, y, x + width, y + height), radius=16,
                           fill=(15, 20, 20, 245), outline=accent, width=2)
    text(draw, (x + 21, y + 12), label, size, bold=True)
    return width, height


def chip_width(draw, label, size=26):
    return round(draw.textlength(label, font=font(size, True))) + 42


def wrap(draw, label, size, max_width):
    """Split a caption into lines that fit max_width at the given font size."""
    label.encode("ascii")
    words = label.split()
    lines, current = [], ""
    for word in words:
        trial = (current + " " + word).strip()
        if draw.textlength(trial, font=font(size)) <= max_width or not current:
            current = trial
        else:
            lines.append(current)
            current = word
    if current:
        lines.append(current)
    return lines


def edge_rules(draw, width, height):
    draw.rectangle((0, 0, width - 1, 7), fill=ORANGE)
    draw.rectangle((0, height - 8, width - 1, height - 1), fill=ORANGE)


def on_dark(img: Image.Image, colour=(10, 14, 16)) -> Image.Image:
    """Composite a screenshot with transparency onto the EVZ charcoal."""
    base = Image.new("RGBA", img.size, colour + (255,))
    base.alpha_composite(img.convert("RGBA"))
    return base.convert("RGB")


def build_thumbnail(menu: Image.Image, horde: Image.Image):
    canvas = background(horde, (1920, 1080))
    draw = ImageDraw.Draw(canvas, "RGBA")
    edge_rules(draw, *canvas.size)

    title = "WANDERING HORDE SANDBOX"
    text(draw, (104, 74), title, 96, bold=True)
    end = 104 + round(draw.textlength(title, font=font(96, True)))
    draw.rounded_rectangle((end + 22, 104, end + 108, 126), radius=10, fill=ORANGE)
    text(draw, (110, 198), "ON / OFF - SIZE - STRENGTH - FREQUENCY", 40, ORANGE, True)
    text(draw, (110, 252),
         "Four sandbox options for wandering hordes, right next to the Blood Moon settings", 27, MUTED)

    labels = ["7 DAYS TO DIE V3.5", "VANILLA DEFAULTS MARKED"]
    widths = [chip_width(draw, label, 20) for label in labels]
    cx = 1810 - sum(widths) - 14
    for label, width in zip(labels, widths):
        chip(draw, (cx, 196), label, 20, GREEN if label.endswith("V3.5") else ORANGE)
        cx += width + 14

    draw.line((110, 320, 1810, 320), fill=ORANGE, width=2)

    # Left: the vanilla World tab with the four new options. Right: the horde in game.
    _, _, _, h1 = paste_card(canvas, menu, (80, 344), (860, 500), border=3, shadow=24)
    _, _, _, h2 = paste_card(canvas, horde, (988, 344), (860, 500), border=3, shadow=24)
    text(draw, (80, 344 + h1 + 24), "THE FOUR OPTIONS IN THE WORLD TAB", 30, WHITE, True)
    text(draw, (988, 344 + h2 + 24), "A HORDE AT 750 % IN GAME", 30, WHITE, True)

    chips = ["ON / OFF", "100 - 1000 % SIZE", "5 STRENGTH LEVELS", "50 - 400 % FREQUENCY"]
    widths = [chip_width(draw, label, 26) for label in chips]
    fx = (1920 - (sum(widths) + 16 * (len(chips) - 1))) // 2
    for idx, label in enumerate(chips):
        chip(draw, (fx + sum(widths[:idx]) + 16 * idx, 946), label, 26)
    save(canvas, FILES[0])


def left_brand(canvas: Image.Image):
    """Keep the entire lockup above the Nexus title and buttons at y=250."""
    scale = 3
    block = Image.new("RGBA", (442 * scale, 176 * scale))
    draw = ImageDraw.Draw(block)

    def line(label, x, y, width, height, colour=WHITE):
        # Fit the visible ink, so the two title lines share a precise left edge.
        face = font(2 * height * scale, True)
        mask = face.getmask(label, mode="L")
        ink = Image.frombytes("L", mask.size, bytes(mask))
        ink = ink.crop(ink.getbbox()).resize((width * scale, height * scale), Image.Resampling.LANCZOS)
        block.paste(colour, (x * scale, y * scale), ink)

    draw.rectangle((32 * scale, 14 * scale, 39 * scale, 172 * scale), fill=ORANGE)
    line("WANDERING", 60, 14, 250, 35)
    for x in (318, 336, 354):
        draw.polygon([((x + dx) * scale, (14 + dy) * scale)
                      for dx, dy in [(12, 0), (24, 0), (12, 35), (0, 35)]], fill=ORANGE)
    line("HORDE SANDBOX", 60, 57, 330, 35)
    line("FOUR SANDBOX OPTIONS", 60, 106, 290, 17, ORANGE)

    draw.rounded_rectangle((60 * scale, 136 * scale, 416 * scale, 170 * scale),
                           radius=11 * scale, fill=DARK, outline=ORANGE, width=5)
    option_font = font(14 * scale, True)
    for x, label in [(100, "ON/OFF"), (166, "SIZE"), (243, "STRENGTH"), (353, "FREQUENCY")]:
        draw.text((x * scale, 158 * scale), label, font=option_font, fill=WHITE, anchor="ms")
    for x in (139, 193, 295):
        draw.ellipse(((x - 2) * scale, 153 * scale, (x + 2) * scale, 157 * scale), fill=ORANGE)
    canvas.alpha_composite(block.resize((442, 176), Image.Resampling.LANCZOS))


def build_header(horde: Image.Image):
    size = (1300, 372)
    # A soft pool of warm light behind the card fades to charcoal on the left.
    glow = Image.radial_gradient("L").resize((1400, 740)).crop((0, 285, 1300, 657))
    canvas = Image.composite(Image.new("RGBA", size, (8, 11, 12)),
                             Image.new("RGBA", size, (43, 42, 38)), glow)
    draw = ImageDraw.Draw(canvas, "RGBA")
    draw.rectangle((0, 0, 1299, 4), fill=ORANGE)
    # Fade the lower rule in beyond the Nexus overlay.
    bottom = Image.linear_gradient("L").rotate(90).resize((300, 5))
    canvas.paste(ORANGE, (442, 367), bottom)
    draw.rectangle((742, 367, 1299, 371), fill=ORANGE)
    left_brand(canvas)
    # Keep the front rank and the axe in frame, clear of the quest text.
    crop = cover(horde.crop((48, 82, 1298, 574)), (812, 306))
    paste_card(canvas, crop, (455, 33), crop.size, border=3, shadow=28)
    save(canvas, FILES[1])


def build_gallery(menu: Image.Image, horde: Image.Image):
    # 01: the four options as the menu shows them.
    canvas = background(menu, (1920, 1080))
    draw = ImageDraw.Draw(canvas, "RGBA")
    edge_rules(draw, *canvas.size)
    text(draw, (110, 80), "FOUR OPTIONS IN THE WORLD TAB", 72, bold=True)
    draw.rectangle((112, 172, 560, 177), fill=ORANGE)
    text(draw, (112, 208),
         "Right before the Blood Moon settings - every vanilla value is marked as default", 30, MUTED)
    paste_card(canvas, menu, (238, 288), (1444, 668), border=3, shadow=30)
    chip(draw, (1500, 232), "GERMAN UI", size=20)
    text(draw, (238, 1018), "The menu screenshot was taken with the German interface language.",
         24, MUTED)
    save(canvas, FILES[2])

    # 02: the horde itself.
    canvas = background(horde, (1920, 1080))
    draw = ImageDraw.Draw(canvas, "RGBA")
    edge_rules(draw, *canvas.size)
    text(draw, (110, 80), "A WANDERING HORDE AT 750 %", 72, bold=True)
    draw.rectangle((112, 172, 560, 177), fill=ORANGE)
    text(draw, (112, 208),
         "Vanilla puts 2 to 11 zombies in a wandering horde - this one is set to 750 percent",
         29, MUTED)
    paste_card(canvas, horde, (159, 288), (1602, 668), border=3, shadow=30)
    text(draw, (159, 1018),
         "Zombie outfits in this screenshot come from the separate mod Colorful Vanilla Zombies.",
         24, MUTED)
    save(canvas, FILES[3])

    # 03: card left, legend column right (no callouts drawn onto the screenshot).
    canvas = background(menu, (1920, 1080))
    draw = ImageDraw.Draw(canvas, "RGBA")
    edge_rules(draw, *canvas.size)
    text(draw, (110, 80), "WHAT THE FOUR OPTIONS DO", 72, bold=True)
    draw.rectangle((112, 172, 560, 177), fill=ORANGE)
    text(draw, (112, 208), "Values in the menu, defaults and what they change in play", 30, MUTED)
    paste_card(canvas, menu, (110, 296), (1020, 660), border=4, shadow=30)
    legend = [
        ("Wandering hordes", "On or off. The console command to spawn a horde by hand still works."),
        ("Size", "100 to 1000 percent. 100 percent is vanilla: 2 to 11 zombies per horde."),
        ("Strength", "Light to Extreme. Higher levels mix in feral, radiated and elite zombies as your game stage grows."),
        ("Frequency", "50 to 400 percent. 100 percent is vanilla, about every 12 to 24 hours."),
    ]
    tx, ty = 1190, 320
    for head, note in legend:
        draw.rectangle((tx, ty + 10, tx + 14, ty + 24), fill=ORANGE)
        text(draw, (tx + 38, ty), head, 34, WHITE, True)
        ty += 52
        for line in wrap(draw, note, 24, 1920 - tx - 38 - 70):
            text(draw, (tx + 38, ty), line, 24, MUTED)
            ty += 34
        ty += 34
    save(canvas, FILES[4])


def build_contact_sheet():
    sheet = Image.new("RGBA", (1540, 1520), (18, 22, 22, 255))
    draw = ImageDraw.Draw(sheet)
    edge_rules(draw, *sheet.size)
    positions = [(30, 45), (790, 45), (30, 500), (790, 500), (410, 1030)]
    for name, (x, y) in zip(FILES, positions):
        with Image.open(OUT / name) as image:
            thumb = contain(image.convert("RGBA"), (720, 405))
        text(draw, (x, y), name, 18, bold=True)
        sheet.alpha_composite(thumb, (x, y + 34))
    save(sheet, f"{SLUG}-nexus-media-preview.jpg")


def main():
    horde = Image.open(SOURCES / "horde.png").convert("RGB")
    OUT.mkdir(parents=True, exist_ok=True)
    build_header(horde)
    names = [FILES[1]]
    if os.environ.get("NEXUS_HEADER_ONLY") != "1":
        menu = on_dark(Image.open(SOURCES / "sandbox-menue-ausschnitt.png"))
        build_thumbnail(menu, horde)
        build_gallery(menu, horde)
        build_contact_sheet()
        names = FILES + [f"{SLUG}-nexus-media-preview.jpg"]
    for name in names:
        path = OUT / name
        with Image.open(path) as image:
            print(f"{name}: {image.width}x{image.height}, {path.stat().st_size:,} bytes")


if __name__ == "__main__":
    main()
