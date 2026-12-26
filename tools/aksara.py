"""Draws the Balinese words of balinese.txt in aksara Bali, one PNG per line, into aksara/.

The game cannot arrange this script (stacked consonants, vowels written before their letter),
so the words are drawn here with HarfBuzz and shipped as pictures.

Needs: pip install uharfbuzz freetype-py, and the Noto Sans Balinese font (SIL OFL).
Run from the project folder: python tools/aksara.py path/to/NotoSansBalinese.ttf
"""
import re
import sys
from pathlib import Path

import freetype
import uharfbuzz as hb
from PIL import Image, ImageChops

root = Path(__file__).resolve().parent.parent
font_path = sys.argv[1]

# The Latin spelling writes both e sounds alike. These words have a taling (é); every other e is a pepet.
TALING = {
    "ragane": "ragané", "kenken": "kénkén", "kabare": "kabaré", "uugange": "uugangé", "tiange": "tiangé",
    "dinane": "dinané", "yeh": "yéh", "mael": "maél", "meja": "méja", "meka": "méka", "langse": "langsé",
    "jendela": "jendéla", "tembok": "témbok", "ember": "émbér", "koper": "kopér",
}

CONSONANTS = {
    "ng": "\u1b17", "ny": "\u1b1c", "h": "\u1b33", "n": "\u1b26", "c": "\u1b18", "r": "\u1b2d", "k": "\u1b13",
    "d": "\u1b24", "t": "\u1b22", "s": "\u1b32", "w": "\u1b2f", "l": "\u1b2e", "m": "\u1b2b", "g": "\u1b15",
    "b": "\u1b29", "p": "\u1b27", "j": "\u1b1a", "y": "\u1b2c", "f": "\u1b27", "v": "\u1b2f",
}
VOWELS = {"a": "", "i": "\u1b36", "u": "\u1b38", "é": "\u1b3e", "o": "\u1b40", "e": "\u1b42"}
FINALS = {"ng": "\u1b02", "r": "\u1b03", "h": "\u1b04"}
HA, ADEG, RA_REPA, LA_LENGA, GUWUNG_PEPET = "\u1b33", "\u1b44", "\u1b0b", "\u1b0d", "\u1b3a"
CARIK, CARIK_KALIH = "\u1b5e", "\u1b5f"


def clause(text):
    """One run of words, written without spaces so that the consonants stack as they should."""
    words = [TALING.get(w, w) for w in re.findall(r"[a-zé]+", text.lower())]
    tokens = []
    for word in words:
        parts = re.findall(r"ng|ny|.", word)
        previous = ""
        for part in parts:
            # "sia", "dua": a glide is written between the two vowels.
            if part in VOWELS and previous in ("i", "u") and part not in ("i", "u"):
                tokens.append("y" if previous == "i" else "w")
            tokens.append(part)
            previous = part
        tokens.append(" ")
    out, i = [], 0
    letters = [t for t in tokens if t != " "]
    starts, at_start = [], True
    for t in tokens:
        if t == " ":
            at_start = True
        else:
            starts.append(at_start)
            at_start = False
    while i < len(letters):
        t = letters[i]
        following = letters[i + 1] if i + 1 < len(letters) else ""
        if t in VOWELS:
            out.append(HA + VOWELS[t])
            i += 1
        elif t in ("r", "l") and following == "e":
            out.append(RA_REPA if t == "r" else LA_LENGA)
            i += 2
        elif following in VOWELS:
            out.append(CONSONANTS[t] + VOWELS[following])
            i += 2
        elif following == "r" and i + 2 < len(letters) and letters[i + 2] == "e":
            out.append(CONSONANTS[t] + GUWUNG_PEPET)
            i += 3
        elif t in FINALS and out and not starts[i]:
            out.append(FINALS[t])
            i += 1
        else:
            out.append(CONSONANTS[t] + ADEG)
            i += 1
    return "".join(out)


def aksara(latin):
    result = ""
    for text, mark in re.findall(r"([^,.!?]+)([,.!?]?)", latin):
        result += clause(text)
        result += CARIK if mark == "," else CARIK_KALIH if mark else ""
    return result


SIZE = 44
data = Path(font_path).read_bytes()
shaper = hb.Font(hb.Face(data))
face = freetype.Face(font_path)
face.set_pixel_sizes(0, SIZE)
units = SIZE / shaper.face.upem
# The same height and baseline for every word, with room for marks above and stacks below.
HEIGHT, BASE = int(SIZE * 2.1), int(SIZE * 1.15)


def draw(text):
    buffer = hb.Buffer()
    buffer.add_str(text)
    buffer.guess_segment_properties()
    hb.shape(shaper, buffer)
    width = int(sum(p.x_advance for p in buffer.glyph_positions) * units) + SIZE * 2
    mask = Image.new("L", (width, HEIGHT))
    x = SIZE
    for info, position in zip(buffer.glyph_infos, buffer.glyph_positions):
        face.load_glyph(info.codepoint, freetype.FT_LOAD_RENDER)
        glyph = face.glyph
        bitmap = glyph.bitmap
        if bitmap.width and bitmap.rows:
            picture = Image.frombytes("L", (bitmap.width, bitmap.rows), bytes(bitmap.buffer), "raw", "L", bitmap.pitch)
            layer = Image.new("L", mask.size)
            layer.paste(picture, (int(x + position.x_offset * units) + glyph.bitmap_left,
                                  int(BASE - position.y_offset * units) - glyph.bitmap_top))
            mask = ImageChops.lighter(mask, layer)
        x += position.x_advance * units
    box = mask.getbbox()
    mask = mask.crop((max(box[0] - 2, 0), 0, box[2] + 2, HEIGHT))
    out = Image.new("RGBA", mask.size, (255, 255, 255, 0))
    out.putalpha(mask)
    return out


target = root / "aksara"
target.mkdir(exist_ok=True)
for old in target.glob("*.png"):
    old.unlink()
lines = [l for l in (root / "balinese.txt").read_text(encoding="utf-8").splitlines() if "\t" in l]
for number, line in enumerate(lines):
    draw(aksara(line.split("\t")[1])).save(target / f"{number}.png", optimize=True)
print(f"{len(lines)} pictures drawn")
