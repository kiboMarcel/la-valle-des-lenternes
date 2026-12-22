# La Vallée des lanternes

La première quête est dans UnityProject/. Voir [P03](specs/P03.md) pour la compilation et les essais. Les fiches [P02](specs/P02.md), [P01](specs/P01.md) et [P00](specs/P00.md) conservent les résultats des lots précédents.

1. Ouvrir le dossier qui contient AGENTS.md dans VS Code et Codex.
2. Lire SPEC.md, notamment le contrat et la recette.
3. Avec Python 3.9 ou plus récent, exécuter `python tools/check.py` à la racine. Sous Windows, `py -3 tools/check.py` convient également.
4. Lancer `python tools/check_p00.py` et `python tools/catalog.py --check`. Après modification de balance.json, régénérer avec `python tools/catalog.py` avant de compiler.
5. Conserver les données sources dans content/. Mettre à jour les tests et la spécification à chaque changement de règle.

Le rapport initial porte exclusivement sur les jeux de données fournis. P01 à P07 restent à faire.

