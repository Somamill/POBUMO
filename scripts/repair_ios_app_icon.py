"""Repair Unity's generated iOS AppIcon catalog; never modify signed output."""
import argparse
import json
import struct
import zlib
from pathlib import Path

PNG_NAME = "POBUMO-1024.png"
ANY = {"filename": PNG_NAME, "idiom": "universal", "platform": "ios", "size": "1024x1024"}


def validate_icon(data):
    if data[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("Expected PNG")
    pos = 8
    seen = []
    while pos + 12 <= len(data):
        length = struct.unpack_from(">I", data, pos)[0]
        end = pos + 12 + length
        if end > len(data):
            raise ValueError("Truncated PNG")
        kind, payload = data[pos+4:pos+8], data[pos+8:end-4]
        if zlib.crc32(kind + payload) != struct.unpack_from(">I", data, end-4)[0]:
            raise ValueError("Invalid PNG CRC")
        if not seen:
            if kind != b"IHDR" or length != 13:
                raise ValueError("Missing PNG header")
            width, height, depth, color, *_ = struct.unpack(">IIBBBBB", payload)
            if (width, height, depth, color) != (1024, 1024, 8, 2):
                raise ValueError("Expected opaque 1024x1024 RGB PNG")
        if kind == b"tRNS":
            raise ValueError("Icon must be opaque")
        seen.append(kind)
        pos = end
        if kind == b"IEND":
            break
    if pos != len(data) or not seen or seen[-1] != b"IEND" or b"IDAT" not in seen:
        raise ValueError("Incomplete PNG")


def any_slot(image):
    return (
        image.get("size") == "1024x1024"
        and image.get("idiom") in ("universal", "ios-marketing")
        and image.get("platform", "ios") == "ios"
        and not image.get("appearances")
        and image.get("scale", "1x") == "1x"
    )


def repair(export, source, check=False):
    catalog = export / "Unity-iPhone/Images.xcassets/AppIcon.appiconset"
    contents = catalog / "Contents.json"
    if not contents.is_file() or contents.is_symlink() or catalog.is_symlink():
        raise ValueError("Expected generated Unity-iPhone AppIcon catalog")
    data = source.read_bytes()
    validate_icon(data)
    document = json.loads(contents.read_text())
    images = document["images"]
    if not isinstance(images, list) or not all(isinstance(i, dict) for i in images):
        raise ValueError("Unexpected icon catalog")
    matching = [i for i in images if any_slot(i)]
    output = catalog / PNG_NAME
    if output.is_symlink():
        raise ValueError("Unexpected symlink at destination")
    valid = matching == [ANY] and output.is_file() and output.read_bytes() == data
    if check:
        if not valid:
            raise ValueError("Missing original 1024px Any Appearance icon")
        return
    if not valid:
        # Preserve all non-Any-Appearance slots and unrelated metadata exactly.
        document["images"] = [i for i in images if not any_slot(i)] + [ANY]
        output.write_bytes(data)
        temp = contents.with_suffix(".json.tmp")
        if temp.exists() or temp.is_symlink():
            raise ValueError("Unexpected existing temp catalog file")
        temp.write_text(json.dumps(document, indent=2) + "\n")
        temp.replace(contents)
    repair(export, source, check=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("export", type=Path)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    source = Path(__file__).resolve().parents[1] / "Unity/Assets/POBUMO/Branding/AppIcon.png"
    repair(args.export.resolve(), source, args.check)
    print("POBUMO iOS AppIcon: verified opaque 1024px Any Appearance slot")


if __name__ == "__main__":
    main()
