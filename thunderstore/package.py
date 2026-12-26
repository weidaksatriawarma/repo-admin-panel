"""Build the Thunderstore zip: run `python thunderstore/package.py` from the project folder."""
import json
import pathlib
import re
import struct
import subprocess
import zipfile

here = pathlib.Path(__file__).resolve().parent
root = here.parent
manifest = json.loads((here / "manifest.json").read_text(encoding="utf-8"))


def check(ok, why):
    if not ok:
        raise SystemExit("Package check failed: " + why)


# Catch what Thunderstore would reject, and versions that have drifted apart.
version = manifest["version_number"]
info = (root / "MyFirstMod/MyPluginInfo.cs").read_text(encoding="utf-8-sig")
assembly = (root / "Properties/AssemblyInfo.cs").read_text(encoding="utf-8-sig")
changelog = (root / "CHANGELOG.md").read_text(encoding="utf-8-sig")
check(f'PLUGIN_VERSION = "{version}"' in info, "MyPluginInfo version differs from the manifest")
check(f'AssemblyVersion("{version}.0")' in assembly, "AssemblyInfo version differs from the manifest")
check(f"## {version}" in changelog, "CHANGELOG has no entry for this version")
check(re.fullmatch(r"[A-Za-z0-9_]+", manifest["name"]), "name may only use letters, numbers and _")
check(len(manifest["description"]) <= 250, "description is over 250 characters")
header = (here / "icon.png").read_bytes()[:24]
check(header[1:4] == b"PNG" and struct.unpack(">II", header[16:24]) == (256, 256), "icon.png must be a 256x256 PNG")

subprocess.run(["dotnet", "build", str(root), "-c", "Package", "-nologo", "-v", "q"], check=True)

files = {
    "manifest.json": here / "manifest.json",
    "README.md": here / "README.md",
    "icon.png": here / "icon.png",
    "CHANGELOG.md": root / "CHANGELOG.md",
    "THIRD_PARTY_NOTICES.md": root / "THIRD_PARTY_NOTICES.md",
    "MyFirstMod.dll": root / "bin/Package/netstandard2.1/MyFirstMod.dll",
}
(root / "dist").mkdir(exist_ok=True)
target = root / "dist" / f"{manifest['name']}-{manifest['version_number']}.zip"
with zipfile.ZipFile(target, "w", zipfile.ZIP_DEFLATED) as archive:
    for name, path in files.items():
        archive.write(path, name)
print(target)
