"""EMP-T01. Contrôles de la référence historique, sans dépendance externe."""
from hashlib import sha256
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
REF = ROOT / "specs/preuves/E00"


def check(condition, message):
    if not condition:
        raise SystemExit(message)


def read(path):
    return json.loads(path.read_text(encoding="utf-8"))


def main():
    frozen = read(REF / "reference.json")
    for name, digest in frozen["catalogues"].items():
        # Les fins de ligne Windows ne changent pas le sens du catalogue.
        data = read(ROOT / "content" / name)
        canonical = json.dumps(data, sort_keys=True, separators=(",", ":"))
        check(sha256(canonical.encode()).hexdigest() == digest, "Contrat modifié : " + name)

    profiles = {}
    for name, digest in frozen["profils"].items():
        path = REF / "profils" / name
        check(sha256(path.read_bytes()).hexdigest() == digest, "Profil modifié : " + name)
        p = profiles[path.stem] = read(path)
        check(len(p["stock"]) == 3 and all(0 <= n <= 99 for n in p["stock"]), name)
        expected = int(path.stem[1:]) if path.stem.startswith("v") else 4
        check(p["schemaVersion"] == expected, name)

    for name in ("neuf", "L1", "L2", "L3"):
        check(profiles[name] == read(REF.parent / "V00/profils" / (name + ".json")), name)
    check(profiles["L3-fin2"]["ending"] == 2 and profiles["L3"]["ending"] == 1, "Fins")
    check(profiles["L3"]["life"]["plots"] == [4, 5, 6], "Parcelles")
    check(profiles["peche"]["fishing"], "Pêche")
    for n in (2, 3):
        check(profiles[f"enigme{n}"]["activePuzzle"] == n, "Énigme")
    settings = profiles["reglages"]
    check(settings["calm"] and settings["village"] and settings["zoom"] == 1.5, "Réglages")
    print(f"EMP-T01 : {len(profiles)} profils et {len(frozen['catalogues'])} catalogues inchangés.")


if __name__ == "__main__":
    main()
