# La Vallée des lanternes

Le prototype P00 est dans UnityProject/. La recette Android reste à faire sur profil de test.

1. Ouvrir le dossier qui contient AGENTS.md dans VS Code et Codex.
2. Lire SPEC.md, notamment le contrat et la recette.
3. Avec Python 3.9 ou plus récent, exécuter `python tools/check.py` à la racine. Sous Windows, `py -3 tools/check.py` convient également.
4. Lancer `python tools/check_p00.py`, puis suivre [la fiche P00](specs/P00.md) pour Unity et Android.
5. Conserver les données sources dans content/. Mettre à jour les tests et la spécification à chaque changement de règle.

Le rapport initial porte exclusivement sur les jeux de données fournis. P01 à P07 restent à faire.
