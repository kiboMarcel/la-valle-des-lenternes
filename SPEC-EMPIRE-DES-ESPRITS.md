# La Vallée des lanternes — L'Empire des esprits
## Spécification fonctionnelle et technique · nouvelle direction Isekai / RPG / gestion

**Statut :** direction générale approuvée ; valeurs d'équilibrage, noms nouveaux, écrans et paliers proposés, à valider par lots.
**Base auditée :** archive la-valle-des-lenternes-evolution-immersion.zip, version 0.7.6, Unity 6, Android portrait.
**Méthode :** Spec-Driven Development, branche dédiée, lots E00–E06.
**Documents associés :** SPEC.md, SPEC-CORRECTIFS.md, SPEC-EVOLUTION-VISUELLE.md, fiches P00–P07, C01–C06 et V00–V06.

## 1. Vision

Nao, un voyageur transporté dans un univers japonais fantastique, part de presque rien. Il possède un pouvoir spirituel extraordinaire, le Sceau de la Genèse. Il rallume les lanternes, restaure les lieux, révèle les talents des habitants et construit progressivement un empire paisible.

La puissance du personnage, le développement du territoire et la découverte du monde doivent avancer ensemble. Le joueur voit des conséquences concrètes : bâtiments restaurés, habitants qui arrivent, productions qui deviennent possibles, nouvelles routes et pouvoirs. Le jeu récompense les objectifs que le joueur choisit librement.

| Pilier | Promesse |
|---|---|
| RPG | Des capacités effectivement puissantes, nouvelles interactions et découvertes |
| Gestion | Un territoire qui se développe visiblement et des bâtiments utiles |
| Vie du village | Des habitants nommés, des métiers et des histoires |
| Aventure | Des régions, sanctuaires, alliances et mystères |
| Confort | Des commandes simples, aides, délégation, reprise facile et contemplation |

Répartition indicative : gestion 30 %, aventure/exploration 25 %, simulation de vie 20 %, activités 15 %, décoration/contemplation 10 %. Ce ne sont pas des quotas de temps.

**Contraintes conservées :** Android portrait, mode avion, solo, français, Unity/C#, aucun compte, serveur, publicité, achat intégré ou monnaie réelle. Aucune échéance quotidienne, perte de ressources pendant l'absence, faim punitive, guerre obligatoire ou obligation de rapidité. L'empire s'agrandit par fondation et alliance volontaire. Les dangers fantastiques, comme la brume et les passages assoupis, se résolvent par exploration, coopération, protection ou énigmes. Un joueur peut déléguer les activités sans sanction narrative. Tous les assets et textes sont originaux ou autorisés ; aucune reproduction d'un anime, jeu ou interface commerciale.

**Hors périmètre :** multijoueur, conquête militaire, simulation exhaustive, arbre de compétences gigantesque, toutes les régions produites en une fois. Le prototype vise d'abord le plaisir d'une boucle de jeu limitée.

## 2. Univers et récit

### 2.1 Prologue

Nao découvre une ancienne lanterne qui lui montre un monde inconnu. Il la touche et se retrouve dans une vallée déserte, vêtu comme un voyageur local. Tom le conduit à un abri. Un petit coffre contient les matériaux de départ. Le scénario explique ainsi le stock historique (6 bois, 3 pierres, 0 fibre) sans modifier le tutoriel.

Une inscription apparaît :
> « Ce monde ne s'est pas éteint. Il a oublié comment grandir. À celui qui sait voir ce qui pourrait être, nous confions la Genèse. »

Nao réalise qu'il peut révéler le potentiel caché de tout ce qu'il analyse. Il répare un ponton en un instant, puis aide les habitants. Les constructions demandent des matériaux mais le héros les transforme extraordinairement vite. L'histoire se dévoile par dialogues courts, scènes et résultats visibles.

### 2.2 Mystère central

Les anciennes cités ont coupé leurs lanternes de la trame spirituelle pour conserver leur puissance. Les routes et sanctuaires se sont assoupis. Nao découvre que la Genèse permet de reconstruire ces connexions. À mesure qu'il restaure la vallée, des communautés voisines viennent lui proposer des alliances. Le choix final concerne l'organisation du réseau de lanternes : une trame commune ou une constellation de territoires autonomes coopératifs. Les deux conclusions permettent le jeu libre et la même progression fonctionnelle.

### 2.3 Personnages

| ID stable proposé | Nom | Fonction / talent | Rencontre |
|---|---|---|---|
| NPC_NAO | Nao | Genèse, exploration, direction du territoire | Prologue |
| NPC_TOM | Tom | Guide et compagnon ; signale les découvertes | Départ |
| NPC_MINA | Mina | Charpentière, potentiel du bois | Rive |
| NPC_SORA | Sora | Artisan du bambou et du vent | L1 |
| NPC_YUI | Yui | Gardienne, mémoire des routes | L2 |
| NPC_HAKU | Haku | Renard-esprit, guide des passages | L1 |
| NPC_AKI | Aki (proposé) | Cultivatrice | L1 + habitation disponible |
| NPC_HANA | Hana (proposé) | Cuisinière | Cuisine disponible |
| NPC_REN | Ren (proposé) | Protecteur des chemins | Alliance ultérieure |

Les trois nouveaux noms et leurs portraits sont à valider dans le lot concerné. Aucun talent distribué par tirage payant ou rareté aléatoire : Analyse révèle des traits définis au catalogue. Un habitant peut travailler, participer à un dialogue ou être laissé libre. Les personnages historiques restent rencontrables sans obligation de recrutement.

### 2.4 Structure des actes

| Acte | Objectif narratif | Évolution visible | Gate de progression proposé |
|---|---|---|---|
| I — Les lanternes oubliées | Rallumer les trois lanternes déjà développées | Ponton, atelier et pavillon restaurés, fête | L3 et choix de fin historique |
| II — Le fondateur | Accueillir Aki, créer le premier quartier | Nouvelles maisons, ferme, cuisine et habitants actifs | 3 habitants affectables (y compris les personnages historiques si leur rôle le permet), une chaîne et 3 commandes uniques |
| III — Le seigneur de la vallée | Ouvrir un marché et restaurer un portail | Artisans, marché, second quartier | 2 chaînes, marché, portail relié, quête de la route |
| IV — Le souverain | Étendre les alliances et relier de nouvelles régions | Routes, échanges et territoires distincts | 2 territoires alliés, 2 contrats uniques |
| V — L'empereur des esprits | Réunir la trame des lanternes, comprendre la Genèse | Fête des territoires et réseau de portails | Fin de l'arc principal, expansion libre |

Les quêtes Q01–Q03, les souvenirs, les deux choix de fin et la fête sont préservés. Leur conclusion devient la fin de l'acte I. Le joueur peut commencer le nouveau quartier après L1 s'il le souhaite ; il n'est pas contraint de le faire avant L3. L'acte II narratif s'achève après L3 et le gate du tableau. Les actes III–V sont une feuille de route, pas du contenu déjà livré. Si une partie ancienne a terminé l'histoire, reprendre directement depuis le prochain objectif sans rejouer d'achat ou attribuer deux fois un souvenir.

## 3. Boucle de gameplay

**Action courte (30 s–3 min visées) :** observer un objectif ou choisir une activité → se déplacer ou sélectionner → analyser, collecter, construire, fabriquer ou dialoguer → voir le résultat dans la scène → choisir librement la suite.

**Session (5–15 min indicatives) :** une découverte, un chantier, une quête, une chaîne de production ou quelques minutes de contemplation. L'interface propose un objectif compréhensible, jamais un décompte. À la reprise, afficher le prochain jalon et les commandes disponibles.

**Progression à long terme :** accueillir des habitants → dévoiler leurs talents → ouvrir des professions → produire et échanger → construire → développer le territoire → ouvrir une région → découvrir un pouvoir ou un secret.

### Deux modes de jeu existants à conserver

- Incarner : glisser-maintenir déplace Nao, relâcher arrête ; toucher une cible proche déclenche sa fiche. Les pouvoirs restent des actions contextuelles. Anneau facultatif, aucun joystick permanent.
- Village : déplacement de caméra, sélection à distance, construction, délégation et gestion. Le déplacement de la caméra ne déplace jamais Nao.
- Le changement de mode conserve la position, les stocks, le territoire et la progression. Tout voyage vers un autre territoire en incarnation exige une confirmation. Les deux modes utilisent une seule GameSession.

## 4. Progression RPG : le Sceau de la Genèse

### 4.1 Capacités

| ID | Capacité | Déblocage prototype | Effet vérifiable |
|---|---|---|---|
| POW_ANALYZE | Analyse absolue | Examiner L1 | Fiche du potentiel, coûts, effets, prérequis des objets et talents des habitants ; ponton comme première démonstration |
| POW_GENESIS | Genèse | Réparer B01 | Transformer instantanément une structure avec les ressources déjà nécessaires ; animation courte, visible et annulable |
| POW_EVOLVE | Évolution | L2 et rencontre de Sora | Débloquer une variante ou une recette supérieure définie par le catalogue ; effet montré avant confirmation |
| POW_GATE | Porte dimensionnelle | Quête de l'acte III | Voyager vers des portails reliés de territoires déjà ouverts ; position sûre et transaction unique |
| POW_DOMAIN | Domaine souverain | Première alliance de l'acte IV | Zone d'influence visuelle et bonus de production déterministe plafonné sur territoire choisi |

Pas de jauge d'énergie imposant une attente réelle. La puissance s'exprime d'abord par les actions et la transformation du monde, non par des statistiques abstraites. Les prérequis restent explicites ; les pouvoirs ne créent pas de matériaux illimités ni ne contournent les verrous narratifs. Ne jamais débiter deux fois la Genèse en interrompant l'animation. Toutes les transitions magiques respectent le mode calme.

### 4.2 Niveau personnel

Registre de jalons uniques : première construction d'un type, nouveau personnage, découverte, première recette, quête majeure, lanterne. Chaque jalon attribue une valeur d'expérience définie par le catalogue une seule fois. Proposition pour prototype : 10 XP par jalon ordinaire, 25 par quête majeure, 40 par lanterne ; niveau = 1 + quotient entier de XP / 100. Pas de farm répétitif d'XP. Le niveau n'est pas le verrou unique des pouvoirs ; ceux-ci demandent des faits d'histoire clairs. Le joueur peut connaître les prochains déblocages.

Les progrès sont regroupés dans trois familles : Sceau (pouvoirs), Artisanat (recettes, plans et variantes) et Influence (communautés, alliances). Pas de points de compétence à distribuer avant validation du système simple.

### 4.3 Développement collectif

Paliers Refuge → Village → Bourg → Cité → Empire. Chacun dépend d'une quête, d'habitants et de structures effectivement disponibles. Les conditions sont affichées. Les paliers sont acquis, indépendants du réarrangement volontaire de bâtiments ; ne pas retirer des pouvoirs ou fonctionnalités si le joueur change une décoration. Valeurs précises à fixer à E03/E04 après prototype. L'acte narratif et le niveau territorial sont distingués dans les données et l'interface.

## 5. Habitants et économie

### 5.1 Recrutement et métiers

Un habitant a un ID stable, un territoire, une aptitude définie, une affectation facultative et des étapes d'histoire. Une habitation fonctionnelle accueille 2 nouveaux habitants (valeur proposée). Les habitants historiques sont déjà présents et ne nécessitent aucun logement supplémentaire. Les résidents n'ont aucun besoin punitif ; impossible de les perdre pour absence. Les interactions de dialogue demeurent accessibles même lorsque les PNJ animent des activités.

Prototype Aki : après L1, une rencontre non expirante présente une cultivatrice ; construire une habitation, inviter Aki, construire ferme, lui affecter la production. La ferme reste utilisable manuellement avant affectation. La demande reste disponible dans le carnet.

### 5.2 Ressources et recettes

Conserver les trois ressources historiques (bois, pierre, fibre), coûts des plans B01–B06/U01–U03, stock et plafond existants. Ne pas allonger le tableau de stock v4 par simple ajout d'indices. Pour les nouveaux produits E, catalogue à ID stable et inventaire sérialisable séparé ; plafond de départ 99 par type/territoire. Toutes les recettes sont équilibrables. Les sources renouvelables ne sont jamais épuisées définitivement et aucune ressource narrative unique ne peut être consommée comme entrée d'une recette.

| ID produit | Production | Quantités proposées |
|---|---|---|
| RES_RICE | Ferme | 1 récolte → 3 riz |
| RES_MEAL | Cuisine | 2 riz → 1 repas |
| RES_PLANK | Menuiserie | 3 bois → 2 planches |
| RES_LANTERN | Atelier artisanal | 2 fibres + 1 planche → 1 lanterne décorative |

E03 n'implémente que riz/repas ; menuiserie et lanternes relèvent d'E04 si la première chaîne est approuvée.

### 5.3 Bâtiments

| ID plan | Fonction | Coût proposé bois/pierre/fibre |
|---|---|---|
| EMP_HOUSE | 2 places pour habitants | 4 / 2 / 2 |
| EMP_FARM | Récolte de riz | 3 / 1 / 2 |
| EMP_KITCHEN | Préparer les repas | 4 / 3 / 2 |
| EMP_WORKSHOP | Planches | 5 / 3 / 2 |
| EMP_MARKET | Demandes d'échange | 6 / 3 / 4 |
| EMP_GATENODE | Portail | À spécifier en E05 |

Nouvelles instances identifiées séparément des IDs de plan, ancres, empreintes, territoire. Préserver les trois parcelles de la Rive ; créer un petit quartier distinct (8 × 8 cases comme hypothèse de test) avec nouvelles parcelles. Définir positions exactes dans E03 et vérifier passage et portée de chaque cible avant la production artistique. Pas de deuxième économie concurrente : coûts et soldes validés par GameSession.

### 5.4 Production et commerce

- Manuel : choisir quantité, vérifier entrées et plafond, confirmer recette ; résultat immédiat et visible.
- Délégué : confier la tâche à un habitant assigné et confirmer un lot de 1 à 5 recettes. Afficher les quantités exactes, refuser sans consommation si le lot est indisponible. Un produit nécessaire à l'histoire reste accessible sans recrutement supplémentaire.
- Automatique (E04, à valider après essai manuel/délégué) : un cycle toutes les 60 secondes de jeu actif à titre d'hypothèse ; arrêter si manque ou stock plein. Aucun cycle hors application, dialogue, pause ou suspension. Aucune consommation sans sortie, bouton arrêt visible ; pas de corvée obligatoire ni stock perdu. Valider l'intérêt du système avant de coder la boucle.
- Marché : demandes déterministes avec entrée, sortie et récompense confirmées, par exemple livrer 2 repas contre une petite quantité de fibres et une vignette. Aucune loterie ou monnaie réelle. Récompense unique par ID d'ordre ; si demandes répétables, ID de livraison unique.
- Les ressources historiques restent attachées à la vallée d'origine ; avant E05, aucun transfert implicite. Pour le multi-territoire, préciser le stockage et les échanges dans le lot et afficher le territoire sélectionné. Aucun inventaire global ambigu.

### 5.5 Parcours de référence E03

Après première lanterne, le stock témoin est 2 bois, 1 pierre, 0 fibre. Le joueur peut poursuivre les anciennes quêtes. S'il choisit le quartier : réunir le nécessaire (collecte legacy et ligne de coût) → maison → inviter Aki → ferme → récolter 3 riz → cuisine → produire un repas (reste 1 riz) → livrer une première commande déterministe (1 repas contre 2 fibres et une vignette, valeurs proposées) → découvrir une vignette du quartier. Les nouveaux achats ne bloquent jamais l'ancienne progression, grâce aux ressources renouvelables et commandes groupées.

## 6. Interface, carte et activités

HUD V03 préservé : ressources, objectif repliable, heure, pause, Village/Incarner, Carnet, Sac. Ajouter Sceau et Territoire dans Carnet ou Village+, actions contextuelles quand pertinent. Éviter d'augmenter le nombre de boutons permanents avant validation sur écran. Une vue Sceau indique pouvoirs, niveau et prochain jalon. Une vue Territoire indique palier, habitants/logements, affectations, bâtiments, recettes et commandes. Un seul objectif épinglé, autres quêtes visibles dans Carnet. Retour Android, safe area, 100–150 %, taille des cibles et mode calme conservés.

Rive/Bambous/Col : coordonnées, accès, lieux et objets historiques inchangés. Extension par petites cartes, une unité de grille stable et scène 3D orthographique originale adaptée au portrait. Éviter de charger toutes les régions simultanément. La 3D actuelle est encore limitée à la Rive. Nouvelles régions proposées : quartier des rizières, Route du vent, puis Vallée des neiges/Côte des brumes. Ces deux dernières sont des idées de contenu, pas une obligation d'E05.

Conserver les trois mini-jeux actuels (pêche, tressage, miroirs) et leur délégation. Cuisine E03 = sélectionner recette et confirmer. E04 peut proposer une activité facultative de cuisine (reproduire trois étapes affichées sans durée limite) et d'artisanat (assembler un motif de planches). Un échec corrige seulement l'étape, aide ou délégation possible, aucun consommable perdu, aucune attribution double du produit ou d'XP. Des événements et festivals récompensent la découverte, pas la connexion quotidienne. Réutiliser les vignettes et le mode contemplation existants.

## 7. Architecture et sauvegarde

### 7.1 État constaté dans la 0.7.6

- Domain/Economy.cs : Profile v4 avec tableau stock de longueur 3, cap 99, validité stricte et Copy() de stock + VillageLife. Economy.Apply et Missing valident ressources, prérequis, IDs B/U et parcelles.
- Application/GameSession.cs et partials Chapters.cs/LifeCommands.cs : autorité de progression, transactions, révisions, verrou et sauvegarde en attente.
- Infrastructure/FileStore.cs : validation JSON canonique stricte, migrations 1–3 vers 4, courant/temporaire/secours, export/import et protection des versions futures.
- Domain/Shore.cs et VillageLife.cs : trois zones, trois parcelles historiques, connectivité et horloge.
- Presentation : ShoreView et partials, WorldInput, CameraRig, RivePreview, World3DRenderer. Rendu 3D conditionnel de la Rive, 2.5D ailleurs.
- Catalogue historique content/balance.json, map.json, mirrors.json. Les preuves V04 indiquent 31 EditMode et 24 PlayMode réussis sur 0.7.6, sans recette finale complète. Maintenir P/C/V ouverts lorsque des tests restent à exécuter.

Cette analyse concerne l'archive 0.7.6 ; Unity et Android n'ont pas été exécutés pour cette nouvelle spécification.

### 7.2 Extension proposée

Domain : classes simples C# EmpireState, CitizenState, TerritoryState, BuildingInstance, RecipeDefinition, AchievementLedger, PowerDefinition, sans dépendance à Unity. Catalogue E distinct sous content/empire/ avec validation des IDs, coûts, recettes, emplacement et graphe de quêtes. Aucun doublon éditable des données historiques.

Application : commandes et services sous une seule GameSession, notamment Analyze, Recruit, AssignJob, Build, Produce, DeliverOrder, Unlock, Travel. Chaque commande durable comporte un identifiant, la révision attendue et une validation de prérequis. Résultats lisibles et état accepté unique. Les rendus, UI et animations ne modifient pas les stocks ou XP.

Infrastructure : v5 proposé pour persister nouveaux objets. DTO v4 strict conservé pour l'ancienne représentation ; ne pas valider les anciens JSON avec la représentation canonique du nouveau Profile. Prendre en compte scan, sauvegarde atomique, protection des versions futures, export/import et révisions. Copy() profonde des nouvelles structures mutables. N'écrire aucun objet Unity dans l'état. Position logique par territoire, cellule sûre et ordre de transition validé.

Presentation : réutiliser CameraRig, WorldInput, Steering et HUD. Vue Sceau, citoyens, parcelles et territoire séparées de la logique métier. Les meshes et effets consomment un instantané du domaine ; une animation ne constitue jamais une transaction. Un seul EventSystem et une seule GameSession.

### 7.3 Migration v4 → v5

1. Fixtures anonymes : partie neuve, L1, L2, L3 dans les deux fins, bâtiments optionnels, réglages, activités interrompues ; conserver les fixtures v1–v3.
2. Analyser le schéma et valider les bytes selon contrat historique avant initialisation. Une version future verrouille le chargement ; ne jamais écraser par une partie neuve.
3. Initialiser EmpireState : zéro produit E, aucun nouveau citoyen ni nouveau bâtiment. Préserver ancien stock, position, heure, modes, souvenirs, records, choix, parcelles et progression.
4. Déduire powers Analyze, Genesis, Evolve et jalons d'XP des faits historiques validés (examined, dock, l2/sora) selon catalogue. Déterministe et idempotent, aucun crédit de ressources.
5. Garder export v4 original intact, sauvegarde v5 atomique, nouvelle révision cohérente, relecture stricte. Tester interruption à chaque étape et reprise sans doublon.
6. Tester import/export, ancienne copie de secours, corruption, échec disque simulé ; aucune intervention sur profil personnel. Retour vers APK ancienne uniquement avec copie v4 conservée, jamais présumer que l'ancienne APK lit v5.
7. Si E01 ne présente que du texte et des effets, ne pas migrer avant E02.

## 8. Lots de développement

### E00 — Baseline et sécurité
Lire AGENTS.md, specs existantes, vérifier version effective et écarts. Créer branche evolution/empire, référence réversible 0.7.6 si le commit correspond. Ajouter ce document et fiches E00–E06 avec tests, états, preuves. Documenter conflits de vision : fin actuelle devient acte I, nouveaux systèmes en E ; conserver contrats C et seuils qualité. Suspendre l'expansion graphique non nécessaire à la tranche, sans déclarer V04–V06 terminés ni supprimer leurs tests. 
Exécuter contrôles Python, tests Unity possibles, ancien parcours manuel et délégué et export/import sur profil de test isolé. Distinguer preuves historiques, nouvelles mesures, tests bloqués. 
**Gate :** référence récupérable, fixtures v4, liste des risques et version testable.

### E01 — Prologue et premier arc Isekai
Ajouter prologue très court passable, révélation du Sceau, dialogues et mise en scène originale. Présenter potentiel du ponton et restauration Genèse avec animation existante ; conserver les coûts exacts. Préserver Q01–Q03 et leurs deux fins. Ajouter conclusion d'acte I et perspective de quartier ; si E03 non livré, annoncer la fin du prototype au lieu d'un bouton sans contenu. Pas de carte massive ou économie nouvelle.
**Gate :** en première partie, le joueur comprend Nao, sa capacité et son objectif ; L1 ≤5 min visées sans compte à rebours, plaisir de la première restauration évalué.

### E02 — Sceau et niveau RPG
Tests de migration avant modification de Profile/FileStore. Implémenter le registre de jalons, la fiche Sceau, Analyse, Genèse, Évolution simple. Montrer une prochaine capacité claire, aucune répétition nécessaire. Vérifier les anciens profils et les récompenses uniques. Portail/Domaine reportés.
**Gate :** progression et pouvoirs cohérents après relance/import, aucun changement aux transactions historiques.

### E03 — Premier quartier habité (tranche verticale)
Définir et tester petite grille du quartier, maison, ferme, cuisine, Aki, recrutement et affectation, recette simple, première demande et évolution visuelle. Aucun second territoire complet. Mettre en scène une production sans compliquer les gestes. Une vidéo Android doit montrer le parcours complet depuis construction jusqu'à la première livraison.
**Gate :** la boucle pouvoir → construction → habitant → production → progression est validée par le joueur. Pas de production massive avant cette validation.

### E04 — Économie et métiers
Menuiserie, marché, deuxième chaîne, commandes, spécialisation, nouvelle activité artisanale facultative ; choisir entre délégation par lot et production automatique après comparaison sur téléphone. Réduire ambitions si la gestion devient trop complexe. Ajouter une amélioration utile à chaque nouvel ouvrage retenu.
**Gate :** deux chaînes réellement utiles, pas de répétition inutile, production bornée, profils complets repris sans perte.

### E05 — Territoires et alliances
Une première région supplémentaire, carte de gestion multi-territoire, voyage sûr entre régions, portail et Domaine, demande d'alliance. La seconde région seulement après validation. Préciser transferts de stock, position par région, culling et budget mémoire.
**Gate :** mode avion, deux territoires, voyage dans les deux sens, commandes à distance sans déplacement de Nao, aucune duplication ou perte de ressources, validation visuelle.

### E06 — Arc avancé, jeu libre et recette
Étendre le contenu approuvé jusqu'à une résolution narrative et jeu libre. Actes IV/V reportables si les lots précédents nécessitent une recette ; ne livrer comme jouable que ce qui l'est réellement. Refaire tests historiques et E, APK signée par utilisateur, mise à jour test isolée, version croissante, guide de build et preuve Android.
**Gate :** version réellement reproductible, contenu annoncé terminable, sauvegarde compatible, critères qualité et validation joueur.

## 9. Recette et critères d'acceptation

| Test | Lot | Critère vérifiable |
|---|---|---|
| EMP-T01 | E00 | Contrôles historiques, fixtures et baseline ; exclusions documentées |
| EMP-T02 | E01 | Nouveau joueur identifie objectif et pouvoir, L1 ≤5 min visées ; intro passable |
| EMP-T03 | E01/E02 | Q01–Q03 manuel et délégué, coûts, souvenirs, choix et fête conservés |
| EMP-T04 | E02 | Fixtures v1–v4 validées, v5 idempotente, versions futures verrouillées, sauvegardes corrompues non écrasées |
| EMP-T05 | E02 | XP et pouvoirs attribués une seule fois, relance n'altère aucun acquis |
| EMP-T06 | E03 | Capacité logement et invitations uniques, Aki joignable, affectation valide |
| EMP-T07 | E03 | Construction sur parcelle valide, connectivité, annulation sans débit, double confirmation sans effet |
| EMP-T08 | E03/E04 | 3 riz produits, 1 repas pour 2 riz ; plafond, manque et lot 1–5 testés |
| EMP-T09 | E03/E04 | Android avant/après visuel, 100/150 %, jour/nuit, gestes et HUD sans conflit |
| EMP-T10 | E04 | Si automatisation retenue, cycles suspendus hors jeu, entrées/sorties atomiques |
| EMP-T11 | E05 | Voyage et reprise sur deux territoires, inventaires non ambigus, camera Village sans déplacement Nao |
| EMP-T12 | E05 | Bonus plafonné non cumulable, alliances et échanges uniques, aucune duplication |
| EMP-T13 | E06 | Jeu hors ligne manuel/délégué, jeu libre, export/import, 3 arrêts forcés et mise à jour isolée |
| EMP-T14 | Chaque gate | Critères Android historiques : démarrage médian ≤5 s sur 5 lancements, ≥95 % images ≤34 ms sur 10 min, ≤150 ms sur 19/20 touches filmées, PSS ≤450 Mo et écart ≤30 Mo repris 2/20, 30 min stables |
| EMP-T15 | E03/E06 | Test humain : compréhension du prochain jalon, utilité du Sceau, effet de la construction, facilité de reprendre, variété perçue |

Exécuter Python check.py, check_p00.py, catalog.py --check et validations E avant build. Tests EditMode/PlayMode, puis Android sur Pixel 6 référencé et téléphone personnel si différent (copie de test). Formats 16:9, 19,5:9, 20:9 portrait, zone sûre, 100/150 %. Latence = film doigt et écran ; rapport SurfaceFlinger distinct des temps CPU/GPU. Mesures de la petite tranche non extrapolables au monde entier. Les essais non exécutés ou partiels restent documentés. Archiver version, conditions, commandes, captures, logs et rapport dans specs/preuves/Exx. Refaire les essais P07/V04–V06 pertinents ; ne pas les considérer verts sur la foi de preuves anciennes.

## 10. Production assistée par IA

- ChatGPT : bible narrative, dialogues, variantes de quêtes, revue specs et tests. Identifiants de contenu stables. Textes courts et accessibles.
- Images originales : planche direction artistique Nao, Tom, Mina, Aki, maison, ferme, cuisine, sentier et lanterne. Valider sur portrait avant production ; aucun asset repris d'un jeu ou anime.
- Modèles 3D : génération originale selon outils choisis, nettoyage Blender (échelle, axes, UV, pivot, rig, topologie), import Unity en prefab. Réutiliser palette, shaders, atlas et matériaux cohérents de la Rive.
- Codex : outil d'assemblage des cartes depuis données, validations des accès, UI, code C# et automatisation tests. Ne pas laisser la production visuelle dégrader domaine/sauvegarde.
- Audio : conserver ressources originales autorisées, nouvelles ambiances et effets originaux via outil audio adapté. Aucun service IA pendant le jeu.
- Manifeste assets avec ID, origine, consigne, outil, date, droits, fichier source/final, taille, pivot et validation. Ne pas acheter de ressources ni souscrire à des services sans choix séparé.

## 11. Consigne à transmettre à Codex

> Lis AGENTS.md, SPEC.md, SPEC-CORRECTIFS.md, SPEC-EVOLUTION-VISUELLE.md puis SPEC-EMPIRE-DES-ESPRITS.md. La nouvelle direction isekai/RPG/reconstruction est approuvée. Vérifie la version effective et l'état des lots V ouverts. Travaille en spec-driven sur une branche dédiée. Commence uniquement E00 : sécuriser la référence, auditer le code et la persistance, créer des fixtures anonymes, définir les régressions et les fiches de lot, enregistrer les preuves. Ne touche ni au profil personnel ni aux coûts historiques. Après E00 et validation, construire E01, puis E02, puis E03 afin de prouver la première boucle « pouvoir → construction → habitant → production → progression ». Conserver les trois lanternes comme premier arc, les deux modes de contrôle et une GameSession unique. Consigner chaque différence de règle et migration. Les autres régions, l'économie avancée et les pouvoirs tardifs attendent l'approbation de la tranche Android. Aucun test non exécuté ne doit être marqué réussi. Attends ma validation à chaque gate avant le lot suivant.

## 12. Definition of Done et décisions ouvertes

- [ ] Exigences et tests écrits avant changements lorsque possible.
- [ ] Régression du domaine et sauvegardes, migration testée sur copies.
- [ ] Preuves réelles et risques documentés ; code versionné et build reproductible.
- [ ] Expérience sur téléphone approuvée à chaque gate.
- [ ] Assets originaux/autorisés, aucun secret dans dépôt.
- [ ] Lot suivant non lancé avant validation.

À décider au moment utile : design du Sceau, nouveau prologue, coûts et cadence des productions, taille/placements du quartier, production automatique ou par lots, portée de la première région d'expansion. La direction générale est validée ; ces valeurs sont des propositions. Aucun changement de code n'a été effectué par ce document. Le chantier est conséquent, sa durée et ses performances ne peuvent être engagées avant E03.

