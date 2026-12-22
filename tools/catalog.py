"""Génère le catalogue C# depuis la source unique du projet."""
from pathlib import Path
import hashlib
import json
import sys

root = Path(__file__).resolve().parents[1]
source = (root / "content/balance.json").read_text("utf-8-sig")


def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"Identifiant dupliqué : {key}")
        result[key] = value
    return result


data = json.loads(source, object_pairs_hook=unique)
limit = data["limit"]
if data["resources"] != ["bois", "pierre", "fibre"] or type(limit) != int or limit != 99:
    raise ValueError("Ressources ou plafond invalides")


def vector(values, minimum=0):
    if len(values) != 3 or any(type(x) != int or not minimum <= x <= limit for x in values):
        raise ValueError(f"Vecteur invalide : {values}")
    return "new int[] { " + ", ".join(map(str, values)) + " }"


required = {"B01", "B02", "B03", "B04", "B05", "B06", "U01", "U02", "U03"}
if set(data["buildings"]) != required:
    raise ValueError("Référence de bâtiment absente ou inconnue")
rows = []
for key, item in data["buildings"].items():
    gate = item["gate"]
    if type(gate) != int or gate not in range(4):
        raise ValueError(key)
    rows.append(f'            ["{key}"] = ({gate}, {vector(item["cost"])}),')

text = """// Produit par tools/catalog.py. Modifier content/balance.json.
using System.Collections.Generic;

namespace Valley.Domain
{
    public static class Catalog
    {
""" + f'''        public const string SourceHash = "{hashlib.sha256(source.encode()).hexdigest()}";
        public const int Limit = {limit};
        public static int[] Initial => {vector(data["initial"])};
        public static readonly int[] Yield = {vector(data["yield"], 1)};
''' + """        public static readonly string[] Resources = { "bois", "pierre", "fibre" };
        public static readonly Dictionary<string,(int gate,int[] cost)> Buildings =
            new Dictionary<string,(int,int[])>
        {
""" + "\n".join(rows) + """
        };
    }
}
"""
dest = root / "UnityProject/Assets/Game/Domain/Catalog.cs"
if "--check" in sys.argv:
    if not dest.exists() or dest.read_text("utf-8") != text:
        raise ValueError("Catalogue à régénérer avec python tools/catalog.py")
else:
    dest.write_text(text, encoding="utf-8")
print("Catalogue OK - 9 ouvrages, 3 ressources.")
