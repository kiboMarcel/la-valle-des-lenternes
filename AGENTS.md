# La Vallée des lanternes

Lire SPEC.md, puis la fiche du lot actif sous specs/. Se conformer aux décisions explicites du joueur. Modifier les exigences et tests avant de changer une règle de jeu. Garder les fiches et les preuves à jour. Commencer par P00, sans générer les chapitres suivants.

- Langue des livrables et de l'interface : français. Identifiants C# en anglais. Conserver les IDs des données.
- Concevoir pour Android portrait et le mode avion. Tester les deux modes de contrôle et la délégation.
- Utiliser Python 3.9+ pour lancer `python tools/check.py` depuis la racine. Ce contrôle ne remplace ni les tests Unity ni les essais Android.
- Utiliser un projet Unity dans UnityProject/. Versionner Assets avec les .meta, Packages et ProjectSettings. Exclure caches, sorties, signatures et secrets.
- Distinguer constat, résultat de test et hypothèse. Marquer un test bloqué si le matériel manque et indiquer comment le reproduire.
- Ne pas écraser le profil personnel lors des essais d'erreur ou d'import. Utiliser des copies de test.
