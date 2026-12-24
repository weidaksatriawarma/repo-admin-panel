"""Build the Thunderstore zip: run `python thunderstore/package.py` from the project folder."""
import json
import pathlib
import subprocess
import zipfile

here = pathlib.Path(__file__).resolve().parent
root = here.parent
manifest = json.loads((here / "manifest.json").read_text(encoding="utf-8"))

subprocess.run(["dotnet", "build", str(root), "-c", "Release", "-nologo", "-v", "q"], check=True)

files = {
    "manifest.json": here / "manifest.json",
    "README.md": here / "README.md",
    "icon.png": here / "icon.png",
    "CHANGELOG.md": root / "CHANGELOG.md",
    "MyFirstMod.dll": root / "bin/Release/netstandard2.1/MyFirstMod.dll",
}
(root / "dist").mkdir(exist_ok=True)
target = root / "dist" / f"{manifest['name']}-{manifest['version_number']}.zip"
with zipfile.ZipFile(target, "w", zipfile.ZIP_DEFLATED) as archive:
    for name, path in files.items():
        archive.write(path, name)
print(target)
