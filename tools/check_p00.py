"""Contrôle statique P00. Aucun lancement de Unity ou du téléphone."""
import json
import re
from pathlib import Path

project = Path(__file__).resolve().parents[1] / "UnityProject"
assets = project / "Assets"
settings = project / "ProjectSettings"
guids = {}


def read(path):
    return path.read_text(encoding="utf-8-sig")


for path in assets.rglob("*"):
    if path.suffix == ".meta":
        assert path.with_suffix("").exists(), path
        continue
    meta = read(Path(str(path) + ".meta"))
    guid = re.search(r"^guid: ([a-f0-9]{32})$", meta, re.M)[1]
    assert guid not in guids, path
    guids[guid] = path

build = read(settings / "EditorBuildSettings.asset")
scenes = re.findall(r"enabled: 1\s+path: (.+)\s+guid: (\w+)", build)
assert [path for path, _ in scenes] == [
    "Assets/Game/Scenes/Boot.unity", "Assets/Game/Scenes/World.unity"
]
for path, guid in scenes:
    assert guids[guid] == project / path
    script = re.search(r"m_Script: .*guid: (\w+)", read(project / path))[1]
    assert guids[script] == assets / "Game/Bootstrap/Startup.cs"

assemblies = [json.loads(read(p)) for p in assets.rglob("*.asmdef")]
names = {entry["name"] for entry in assemblies}
assert len(names) == len(assemblies) == 7
for entry in assemblies:
    assert set(entry["references"]) <= names | {"Unity.InputSystem", "UnityEngine.UI"}
packages = json.loads(read(project / "Packages/manifest.json"))["dependencies"]
assert {"com.unity.inputsystem", "com.unity.ugui", "com.unity.test-framework"} <= packages.keys()
player = read(settings / "ProjectSettings.asset")
# Valeur sérialisée par Unity 6000.3 après affectation de UIOrientation.Portrait.
for value in ["defaultScreenOrientation: 0", "AndroidTargetArchitectures: 2",
              "com.koffi.valleelanternes", "activeInputHandler: 1"]:
    assert value in player, value
print(f"P00 OK (statique) - {len(guids)} GUID, 7 assemblages, Boot puis World, portrait ARM64.")
