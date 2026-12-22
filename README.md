# La Vallée des lanternes

Le prototype des trois chapitres et du village est dans UnityProject/. Voir [P05](specs/P05.md) pour les essais et [P04](specs/P04.md) pour les chapitres.

Touche « Village + » à côté de l’heure pour ouvrir les parcelles, les améliorations et les souvenirs. Une journée dure 24 minutes de jeu actif. La pause et le temps passé hors du jeu ne font pas avancer l’horloge.

1. Ouvrir le dossier qui contient AGENTS.md dans VS Code et Codex.
2. Lire SPEC.md, notamment le contrat et la recette.
3. Avec Python 3.9 ou plus récent, exécuter `python tools/check.py` à la racine. Sous Windows, `py -3 tools/check.py` convient également.
4. Lancer `python tools/check_p00.py` et `python tools/catalog.py --check`. Après modification de balance.json, régénérer avec `python tools/catalog.py` avant de compiler.
5. Conserver les données sources dans content/. Mettre à jour les tests et la spécification à chaque changement de règle.

Le rapport initial porte exclusivement sur les jeux de données fournis. Les fiches sous specs/ suivent les essais du jeu.

