# La Vallée des lanternes

Le prototype de la rive est dans UnityProject/. Voir [P02](specs/P02.md) pour la compilation, le ponton et les sauvegardes. Historique des essais du [compteur](specs/P00.md) et des [déplacements](specs/P01.md).

1. Ouvrir le dossier qui contient AGENTS.md dans VS Code et Codex.
2. Lire SPEC.md, notamment le contrat et la recette.
3. Avec Python 3.9 ou plus récent, exécuter `python tools/check.py` à la racine. Sous Windows, `py -3 tools/check.py` convient également.
4. Lancer `python tools/check_p00.py` et `python tools/catalog.py --check`. Après modification de balance.json, régénérer avec `python tools/catalog.py` avant de compiler.
5. Conserver les données sources dans content/. Mettre à jour les tests et la spécification à chaque changement de règle.

Le rapport initial porte exclusivement sur les jeux de données fournis. P01 à P07 restent à faire.

