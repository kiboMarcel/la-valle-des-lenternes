# La Vallée des lanternes — spécification d'évolution 0.7+
**Date :** 24 décembre 2026  
**Base auditée :** archive la-valle-des-lenternes-master_1.zip, bundleVersion 0.6.9, Unity 6000.3.31f1.  
**Statut :** proposition à approuver ; aucun changement de code ni de règle appliqué.  
**Documents de référence :** SPEC.md, SPEC-CORRECTIFS.md, specs/C01.md–C06.md, specs/P00.md–P07.md.  
**Référence d'expérience :** vidéo fournie « Last Asylum Plague - Walkthrough Gameplay Part 1 - Tutorial (Android)_cut.mp4 », durée 6 min 41 s. Retenir des principes généraux d'ergonomie, de profondeur et de mise en scène. Conserver un monde, un HUD, des personnages, un récit, des cartes et des assets originaux.

## 1. Diagnostic vérifiable

### 1.1 Observations de la vidéo (horodatages approximatifs)

| Position | Observation visible | Principe applicable à la Vallée |
|---|---|---|
| 00:00 | Vue oblique rapprochée, murs, mobilier, objectif court, commande tactile affichée | Caméra immersive, prises visuelles claires, information concise |
| 00:37–01:14 | Cadrage d'une rencontre, retour de progression visible | Mettre en scène les étapes importantes sans éloigner durablement du jeu |
| 01:51 | Séquence d'activité distincte avec interface dédiée | Alterner exploration et activités courtes ; garder les trois mini-jeux propres au projet |
| 02:28 | Habitants circulant parmi les objets, repères d'action dans le monde | Donner une fonction visuelle et des occupations aux PNJ |
| 03:05, 04:19 | Dialogue court, personnage identifié, décor encore visible | Dialogue contextualisé et faculté de reprendre aussitôt |
| 03:42 | Déplacement à l'intérieur, repère d'interaction près du personnage | Donner priorité aux interactions de proximité |
| 04:56 | Matériaux transportés, indication de livraison dans le monde | Rendre tangible la collecte et le travail via animation et feedback |
| 05:33–06:10 | Vue d'ensemble, bâtiments identifiés, changement d'apparence après évolution | Différencier gestion/exploration et montrer concrètement la restauration |

Ces observations reposent sur des images échantillonnées, pas sur une mesure image par image : aucune conclusion sur FPS, latence, précision des entrées, moteur, architecture ou bande-son du jeu de référence.

### 1.2 État de la Vallée

| Sujet | Preuve dans l'archive | Diagnostic |
|---|---|---|
| Version et plateforme | UnityProject/ProjectSettings/ProjectSettings.asset ; ProjectVersion.txt | Projet Android portrait Unity 6, 0.6.9 |
| Monde | Presentation/ShoreArt.cs (MaskableGraphic, OnPopulateMesh, projection et atlas), VillageArt.cs, VillageSprites.cs ; ShoreView.Setup | Le décor est généré dans un Canvas, avec pseudo-profondeur et silhouettes ; absence d'une scène de jeu volumétrique éclairée |
| Caméra | ShoreView : Center, Scale, Bound, Project, Drag, Zoom, Mode | Le centrage et le zoom existent (0,75–1,6), mais les deux modes partagent un cadrage logique ; caméra de présentation à dissocier des coordonnées de jeu |
| Contrôle | WorldInput.cs : EnhancedTouch, état gestuel, Steer ; Domain/Steering.cs | Glissement maintenu, zone morte, annulation, pincement et pan déjà implantés. Garder ces garanties |
| Interface | ShoreView.Setup, PortraitUI.cs, ChapterSheets.cs, VillagePanel.cs | HUD construit en uGUI ; ergonomie sûre et fiches déjà présentes. Présentation monolithique à alléger et modulariser |
| Personnages | VillageSprites.cs et art/P06/WALK01.png ; C05 | Poses animées et occupations locales déjà amorcées ; augmenter leur expressivité, lisibilité et variété |
| Progression | GameSession.cs, Domain/Economy.cs, Chapters.cs, LifeCommands.cs, VillageLife.cs | Économie, sauvegarde et récit réutilisables ; l'écart est surtout la visibilité de leurs effets |
| Activités | FishingRing.cs, PuzzlePanel.cs, Domain/Fishing.cs et Puzzle.cs | Trois activités déjà développées avec aides et délégation. Les contextualiser dans le décor |
| Sauvegardes | FileStore.cs, GameSession, C06 | Garder la version de profil v4 et les identifiants des données ; preuves d'import/export et mise à jour sur copie isolée |

Captures examinées : specs/preuves/P03/Guide069.png, P06/RiverB68.png et Mountain68.png, C05/Pixel066/Roof2.png, P05/Village.png, C04/GrandCarte.png. On voit des îlots à bords géométriques dans une étendue unie, des arbres récurrents, des sprites de petite taille et de grands panneaux. Certains habillages sont plus détaillés (bâtiments, eau, lanternes). Les captures appartiennent à plusieurs étapes et ne constituent pas une vidéo de la 0.6.9 en jeu.

Vérifications exécutées sur le ZIP extrait : python3 tools/check.py ; python3 tools/check_p00.py ; python3 tools/catalog.py --check. Trois contrôles réussis, notamment 9 ouvrages, 3 ressources et les tests de connectivité. Unity et un téléphone ne sont pas disponibles dans l'environnement de cet audit : aucun build, test Unity ni parcours Android nouveau ne sont attestés.

Les preuves du dépôt montrent des résultats encourageants mais anciens : T25 partiel (démarrage interactif médian 4,727 s en 0.6.6 ; fluidité 0.6.7 avec deux ruptures de collecte ; latence tactile non mesurée), T26 réussi sur copie isolée 0.6.7, T27 réussi sur copie isolée 0.6.7→0.6.8, T28 non exécuté. Les preuves de C04 laissent également les essais multi-écrans et la découverte par un nouveau joueur à terminer. Ne pas déclarer P07 clos sur cette base.

## 2. Contrat produit

- Android exclusivement, portrait, jouable en mode avion, sans compte, sans serveur, sans publicité ni monétisation.
- Identité : Japon féodal imaginaire, vallée des lanternes, Nao, Tom, Mina, Sora, Yui ; palette estampe, ambiance sereine, cycles existants.
- Deux modes du même monde : Incarnation pour manipuler et explorer ; Village pour organiser à distance. Toutes les étapes essentielles restent réalisables avec les aides/délégation prévues.
- Objectif : des sessions de 3 à 15 minutes agréables même sans progression. Aucun décompte punitif, obligation quotidienne, combat imposé, attente artificielle ou récolte obligatoire répétitive.
- Conservation stricte des règles de ressources, quêtes, déblocages, coût/rendement, sauvegarde et récompenses de SPEC.md. Aucun changement de ces règles sans décision écrite, mise à jour des tests et approbation.
- Les ajouts visuels ne bloquent jamais une action métier, ne créent pas une seconde autorité de progression et ne font pas dépendre le jeu d'un service IA en exécution.

### Décision d'architecture proposée

Conserver la jouabilité isométrique 2.5D, mais expérimenter un **rendu 3D stylisé orthographique** du monde. Un choix de technologie, pas une obligation de transformer la partie en jeu d'action 3D. Les maisons, lanternes, objets, relief et personnages pourront avoir un volume réel. Le monde logique reste la grille actuelle. Le style original sera celui d'une petite maquette japonaise de bois, pierre et papier, aux teintes naturelles, éclairage doux, détails artisanaux. Pas de reproduction des bâtiments, interface, géographie, personnages, animations, sons ou niveaux du jeu montré.

Alternative si la tranche 3D ne satisfait pas les critères : rester en 2.5D à sprites, avec cartes en couches, sprites d'ombre, décor plus dense, plans de profondeur, effets de lumière localisés et cadrage distinct. Ne pas engager la migration globale avant comparaison sur Android. En particulier, la recommandation de C05 d'éviter une migration URP/Tilemap non justifiée est maintenue comme garde-fou : aucun changement de pipeline sans preuve.

## 3. Exigences et lots

Nouveaux lots V00–V06. Ils complètent les C/P existants. Les tests EV-Txx sont additionnels. Aucun lot au-delà de V01 ne doit commencer sans les critères de sortie de V01 et la validation du joueur.

### V00 — Geler la base et préparer la comparaison (P0)

EV01. Créer une branche dédiée (ex. evolution/immersion), étiqueter la référence 0.6.9 si elle correspond bien au commit, maintenir la build stable. Ajouter ce document à la racine et les fiches specs/V00.md…V06.md avec exigences, tests, état et preuves. Utiliser un profil Android de test isolé, versionCode croissant, signature de test constante. Aucun secret ni dossier Library/ temporaire dans Git. Ne pas désinstaller le jeu personnel.

EV02. Capturer la version stable sur le même téléphone : 5 démarrages, 10 min de déplacement/pluie dans un village complet, PSS, trace sans trou ; 20 touches filmées par une autre caméra. Créer 4 profils de test : neuf, L1, L2, L3/jeu libre. Rassembler captures jour/nuit, affichage 100/150 %, parcours début de partie, délégué et manuel. Continuer P07 pour les essais manquants. Préparer des exports v4 anonymes (pas de profil personnel).

EV-T01 : les trois scripts Python, EditMode puis PlayMode passent ou le défaut préexistant est isolé et consigné. Chaque export v4 se relit et les invariants métier sont comparés.
EV-T02 : référence mesurée et vidéo de 60–90 s en Incarnation/Village, traces et conditions conservées. Bilan des contrôles P07 manquants, pas de faux statut vert.
Sortie : référence réversible et état de recette documenté.

### V01 — Tranche verticale en 3D (P0, décision majeure)

EV03. Prototyper **une seule portion de la Rive** comprenant le chemin du départ, Tom, une lanterne, Mina, le ponton, de l'eau, quelques arbres et un petit atelier/auvent original. Le niveau doit rester généré depuis les données du jeu et respecter les positions, ancres et accès actuels. À ce stade aucun besoin de produire la totalité des zones.

EV04. Introduire une abstraction de rendu dans Presentation (nom proposé IWorldRenderer et IWorldProjection ; préciser l'API après lecture des tests). Adapter l'ancien ShoreArt et ajouter un World3DRenderer pour la tranche. Sélection locale/développement au démarrage. Une seule GameSession et une seule logique Shore/Steering. Les rendus consomment des instantanés de lecture et présentent la position, la progression, les cibles, le moment de la journée. Le renderer ne peut ni créditer un stock ni déclencher une quête de sa propre initiative. Eviter de remplacer les assemblages Domain/Application ou de dupliquer la grille.

EV05. Mapping continu (x,y) logique vers (x,0,y) monde, unité de case constante. Caméra orthographique à azimut fixe proche de 45°, inclinaison de départ ~30° (à ajuster pour reproduire la projection de la grille 2:1 et le sens des axes, sans copie de cadrage de référence). Faire des tests sur cases de contrôle, quatre directions, diagonales, zones et bords. Les rayons tap-to-interact doivent respecter les zones sûres, le HUD prioritaire et les empreintes logiques, pas la silhouette d'un toit. Raycaster vers plan du sol ou cible explicitement mappée à l'ID logique ; si cible masquée, repère contextuel. Conserver le test de portée et les règles de visibilité d'origine.

EV06. Séparer Canvas HUD en ScreenSpaceOverlay de la scène 3D ; supprimer seulement dans le mode 3D le fond opaque du champ Z1 qui masquerait la caméra. Décor et UI dans couches appropriées ; caméra monde n'interagit pas avec les boutons. Lumière directionnelle douce, ambiances jour/nuit/pluie à partir de l'horloge existante, ombre de contact sous personnages mais pas d'éblouissement. Appliquer les changements de décor de façon déterministe. Commencer avec une lumière principale et des emissifs ; limiter transparence et ombres temps réel aux éléments essentiels. Désactiver particules/suppléments hors champ. Garder une qualité basse réglable pour le prototype. Si pipeline différent requis, faire un test séparé documenté et verrouiller les packages après accord.

EV07. Explore : caméra rapprochée suit Nao avec marge de sécurité. Cadrage initial testable : ~7 à 10 cases visibles verticalement sur écran portrait au niveau de zoom de référence, Nao dans les 45–60 % de la hauteur de la zone utile ; ajuster au test. Village : cadrage élargi de ~14 à 20 cases dans la zone utile, permettant de comparer bâtiments. Transition 0,45–0,75 s, aucune rotation libre ; option mouvement réduit (transition instantanée ou très courte). Pincement et recentrage fonctionnent dans chaque mode. Ne pas exposer de zone verrouillée via zoom. Le champ visuel et les vitesses doivent être recalibrés sur plusieurs formats sans modifier la vitesse métier ni les collisions. Conserver zoom v4 dans son intervalle valide, normaliser les perspectives par mode ; migration de données seulement si une nécessité future est approuvée.

EV08. Toits : occlusion testée autour des bâtiments ; si nécessaire, retirer/fondre seulement les portions visuelles qui masquent Nao et la zone d'action. Pour prototype d'intérieur, utiliser une mise en scène de l'atelier depuis son entrée accessible actuelle. Aucun nouveau déplacement dans une footprint bloquée sans spécification de carte, connectivité et sauvegarde. Le reste du bâtiment retrouve son état visuel au départ.

EV-T03 : même profil et mêmes commandes en 2.5D et 3D → mêmes états, positions, identifiants, stocks et récompenses ; vérification des grilles et des cibles à trois niveaux de zoom et aux quatre orientations touchées.
EV-T04 : 20 glissements multidirectionnels et 10 changements de mode ; relâchements, annulations, pinch, HUD, Android Retour. Aucune interaction déclenchée par erreur, aucune marche persistante, aucun saut hors zone ou cible cachée indispensable. Comparaison devant trois angles d'obstacle.
EV-T05 : deux modes, jour et nuit, toit et ponton avant/après, même cadrage sur deux rendus. Livrer screenshots, clip 60 s et mesures du prototype; aucune dépendance web.
EV-T06 : mesures Android §8 ; écart de performance expliqué à contenu égal. PSS et frame-time conformes sur tranche. Évaluation joueur : profondeur, lisibilité, agrément, fluidité perçue. Le prototype partiel ne suffit pas pour déclarer la carte complète conforme.
Sortie : décision explicite A = 3D, B = 2.5D améliorée, C = retravailler. Validation humaine avant production massive.

### V02 — Contrôle et caméra de production (P0, après décision V01)

EV09. Réutiliser WorldInput et Steering ; le doigt posé hors HUD prend possession du geste. Glisser-maintenir dirige Nao dans le sens choisi, sans toucher une cible de destination. Un seul doigt propriétaire. Retour à la zone morte ou relâchement arrête à la prochaine mise à jour ; aucune simulation de mouvement pendant suspension, fiche, dialogue ou mini-jeu. Distinguer tap d'interaction et glissement passé au-delà du seuil. Un second doigt annule la marche et peut zoomer ; exiger tous les doigts relâchés avant redémarrage après annulation. En Village, glissement déplace la caméra, jamais Nao.

EV10. Conserver seuils 10/45/65 dp et vitesses de SPEC.md jusqu'à mesure et accord. Ajouter une aide subtile au geste (anneau directionnel translucide à l'emplacement initial du doigt, uniquement pendant glissement, option désactivée par défaut ou selon validation). Aucun joystick permanent. Option accessibilité conservant contrôle actuel ; pas de zone de jeu capturant les boutons.

EV11. CameraRig séparé du geste et du rendu ; lissage frame-rate independent. Zoom/pan prévisibles, recentrage sur Nao ou repère d'objectif, suivi suspendu lors d'une inspection, reprise sans téléportation. Un déplacement de caméra n'est jamais sauvegardé comme position de Nao. Les boutons +/− restent possibles avec un doigt.

EV-T07 : tests unitaires projections, zone morte, collision, caméra bornée ; PlayMode scénario mouvement, tap, bascule, modal et interruption ; Android répéter T03/T04 plus gestes courts/longs, bords du HUD et doigts croisés. T25 latence documentée. Matrice 16:9, 19,5:9, 20:9.
Sortie : interaction de base au moins aussi fiable que C01–C03.

### V03 — Interface compacte et mise en scène (P0)

EV12. Repenser l'interface autour d'un HUD original : compteur des 3 ressources (icônes explicites + nombres), pause, objectif actif repliable, barre inférieure Village/Incarner, Carnet, Sac, menu Carte. Réutiliser les fonctionnalités de C04. Style papier sombre semi-opaque, bois patiné, accents ambre. Une seule action principale contextuelle. Objectif en 1–2 lignes avec progression si utile. Aucun badge décoratif. Contraste lisible nuit/pluie. Cibles tactiles ≥48 dp conseillées, tenir compte de la zone sûre. Ne pas réduire texte ou boutons pour gagner de l'espace au mode 150 % : défilement ou repli. Éviter les fonds opaques sur toute la largeur quand une carte de contenu courte suffit. Hors fiche, en 100 %, viser ≥65 % de hauteur sûre dégagée pour le monde ; mesurer par capture et zones réservées, non par transparence théorique. En mode 150 %, privilégier accessibilité ; consigner surface mesurée.

EV13. Interactions dans le paysage : pictogramme action/intervention posé à proximité de la cible, marque de quête distincte et immobile ou pulsation discrète. Sélection d'une cible à portée → fiche courte ou action explicitement confirmée, pas d'action économique automatique au glissement. Pas de menus doublons. Fiches ≤55 % hauteur sûre, scroll et bouton disponible. Pour action hors portée : indication « Approchez-vous », flèche ou accès Guide, sans déplacement forcé. Village garde l'accès délégué. Récompense validée : petit +quantité, animation courte vers stock et son existant si activé.

EV14. Dialogues en cartouche bas avec illustration originale du personnage (facultative si disponible), nom, une ou deux phrases courtes, actions lisibles. Priorité à l'objectif et au décor. Le joueur avance lui-même. Pause monde conformément aux règles MON01. Prévisualisations de construction et choix narratifs déjà existants, avec caméra proche et bouton de validation.

EV-T08 : capture des formats et 100/150 %, encoche et barre système, objectifs longs, stock 0 et 99, textes multi-lignes. Aucun chevauchement, action obligatoire hors écran, capture accidentelle des gestes. Voice-over Android non présumé supporté ; décrire les limites.
EV-T09 : test première partie par une personne n'ayant pas lu la spec : rejoindre L1 ≤5 min sans explication extérieure ; enregistrer hésitations, erreurs, taps inutiles et avis ; mesurer de nouveau après correction. Délégation et manuel comparés.
Sortie : approbation du joueur sur deux maquettes distinctes (monde et fiche), preuves Android.

### V04 — Monde vivant et restauration visible (P1)

EV15. Une fois la tranche approuvée, produire les zones une par une (Rive, Bambous, Col) depuis content/map.json et le catalogue : conserver 3 zones, gates et anchors, coordonnées Nao, Tom, Mina, Sora, Yui, B01–B03 et parcelles. Laisser les volumes lointains purement décoratifs ; ne pas ouvrir une voie bloquée par un décor. Les bords de carte deviennent rivière, forêt, falaise ou brume douce selon les régions, sans grande surface unie artificielle aux angles habituels. Varier les arbres, alignements, feuillages, rochers, fossés, berges et chemins avec une graine fixe. Garder sols lisibles et collisions cohérentes ; éviter objets décoratifs ressemblant à une cible.

EV16. Palette originale : bois chaud et lanternes ambre, rive bleu-vert, bambous mousse, col indigo. Construire atlas/materials groupés ; modèles de départ : terrain et raccords, eau, 3–5 variations végétales par zone prises dans un kit commun, pierre, lanternes, B01/B02/B03 et ouvrages de parcelles dans TOUS leurs états de catalogue. Les bâtiments partagent une charte et restent identifiables en niveaux de gris. Nao et habitants : silhouettes distinctes, idle, marche, course si appropriée, petit geste d'interaction ; utiliser animations réutilisables. Tom marche et s'assoit. PNJ non bloquants, itinéraires décoratifs bornés près des emplacements de quête. Déclencher présentation de travail (Mina examine des planches, Sora manipule des brins, Yui examine une stèle) selon états et phase du jour ; garantir la cible d'interaction logique. Aucun débit de ressources tiré de l'animation.

EV17. Collecte tangible : à la commande déjà valide, montrer un geste et un objet de bois/pierre/fibre, puis un feedback de +n correspondant exactement au delta métier. En mode Village illustrer une délégation (PNJ travaille brièvement près de la cible) sans retard fonctionnel. Les animations sont annulables par ouverture fiche ou suspension ; reprendre l'état enregistré, pas recréditer. Prévoir variation et durée courte 0,3–0,9 s. La notion d'inventaire physique de transport et la nécessité de faire des allers-retours restent hors périmètre initial ; si un transport décoratif est montré, pas de nouvelle règle ni simulateur séparé.

EV18. Restaurations : preview avant confirmation, état cassé, état restauré ou amélioré après transaction validée, feedback visuel satisfaisant de 1–2 s, caméra optionnelle et particules limitées. Chaque état doit être reconnaissable immédiatement sans dépendre de la couleur. Aucun double clic ou double animation ne duplique une transaction ; respecter Pending/Locked et les contrôles GameSession. Le saut d'animation ne doit jamais annuler une progression validée. Pas de délais de chantier imposés.

EV19. Vie et météo : utiliser MON01/MON02 pour horaires, événements, pluie, nuit, propositions optionnelles. Le village semble vivant par 3 à 5 actions secondaires simples dans les zones visibles (feuilles, eau, lanternes, PNJ, Tom) et par la présence d'objets liés aux tâches. Limiter fréquences, nombre de particules et rayons des lumières. Contemplation sans HUD ni geste de déplacement fonctionne toujours. Conserver ambiances et réglages existants ; remplacer seulement si nécessaire et avec assets autorisés.

EV-T10 : 240/492/744 cas de connectivité à revalider, selon tools/check.py ; 24 approches de toits et des entrées B01–03. Vérifier nuit, pluie, réglage qualité basse, obstacles, zones verrouillées, aucune cible hors portée visuelle.
EV-T11 : états de tous les bâtiments avant/après, approbation du joueur. Comparer snapshots v4 avant/juste après/interruption/réouverture et effets. Un résultat exactement une fois.
EV-T12 : session 10 min avec village complet animé, absence de boucle intrusive, mêmes stocks et horloge qu'en rendu ancien pour même suite de commandes ; 30 min de stabilité complète selon §8.
Sortie : trois régions cohérentes, progression lisible, budgets tenus.

### V05 — Variété et activités intégrées (P1)

EV20. Réutiliser G01 pêche au ponton, G02 tresse/carillon à l'atelier et G03 miroirs au pavillon tels que définis dans SPEC.md. Les rendre plus incarnés : cadrage ou transition douce vers lieu, action proposée depuis une cible du monde, décor identifiable pendant le panneau, feedback de réussite visible, retour au même endroit et même mode. UI dédiée si nécessaire pour une lisibilité confortable. Les durées visées restent 20–40 s, 30–60 s, 30–90 s respectivement. Mode calme et aides/délégation inchangés ; pas de rapidité obligatoire, ni nouvelle ressource. Aucune activité lancée automatiquement. Ne jamais exiger de son.

EV21. Proposer d'abord plus de variété via événements E01–E08 : exemple fanion suspendu, lumière éphémère avec lucioles, cerf-volant visible, banc de Tom. Ce sont des enrichissements de présentation des événements existants. Les variantes reviennent selon MON02 et n'interrompent pas. Après les 3 chapitres, conserver décoration et revisite libre. Une future activité originale (ex. assembler un motif de lanternes sans limite de temps) pourra être spécifiée séparément après validation de la V1 ; aucun nouveau mini-jeu obligatoire ou changement du catalogue pour ce lot.

EV-T13 : les trois activités terminables avec aide, délégation, son coupé et arrêt forcé avant/après récompense. Vérifier un seul souvenir par succès admissible, maintien de l'objectif et reprise. Tous les événements existants jouables dans leur phase, refus accepté, aucune proposition invasive.
Sortie : expérience variée sans accroître le grind, parcours manuel et délégué reproductibles.

### V06 — Recette, optimisation et livraison (P0 pour release)

EV22. Refaire T01–T28 + EV-T01–T15 sur le build final. Couvrir scénario vierge puis Q01–Q03, générique, monde libre, export, réimport et mise à jour sur profil isolé. Contrôles §8. Prouver l'identité et signature de livraison sans divulgation de clé ; augmenter versionCode. Si un fichier de sauvegarde ne se relit pas, garder l'ancienne version et stopper la release ; réparer sur copie. Par défaut ne pas rétrograder l'APK personnel.

EV23. Séparer preuves déclarées/observées/mesurées, rapporter toutes les anomalies, profiler en cas de seuil manqué, consigner réglages graphiques. Prioriser réduction de particules, ombres, complexité et géométrie hors champ ; ne pas supprimer une fonction d'accessibilité ni changer critères sans accord. Guide installation avec package de test, APK final signé par l'utilisateur, checksum, changelog, vérification mode avion. Ne pas joindre de fichier de clé, token, secret, sauvegarde privée, ni publier le jeu.

EV-T14 : test de mise à jour 0.6.9→nouvelle version via profil de test v4, import/export neuf et avancé, 3 arrêts forcés, 20 reprises, contrôles d'intégrité.
EV-T15 : T28 sur Android, deux modes, trois chapitres, mode avion, aucune anomalie bloquante, dossier de preuve complet et validation visuelle du joueur.
Sortie : APK reproductible et installable ; état de P07 réconcilié avec nouvelles preuves.

## 4. Architecture cible proposée

UnityProject/Assets/Game/Presentation demeure la couche Unity. Domain/Application/Infrastructure et leurs IDs restent stables.
- WorldPresentation : mapping, render adapters, construction scène et lecture d'état.
- CameraRig : caméra et commandes de présentation.
- WorldInput : garde états gestuels existants, produit choix directionnels ou interactions.
- Hud/ : composants de ressources, objectif, barre de mode, fiche et accessibilité. Réutiliser uGUI et Input System.
- WorldFeedback : animations visuelles et sons après résultats de commande ; aucune écriture métier.
- Resources ou références sérialisées : importer les nouveaux prefabs et matériaux via catalogue versionné, vérifier ID et .meta.
- Scenes Boot/World préservées ; pas de nouvelle GameSession, pas de serveur.
- EditMode : invariants de données/mapping ; PlayMode : interaction/rendu et non-régression. Tests de build réels séparés.

Découplage conseillé avant V02 : extraire adaptateur depuis ShoreView/partials progressivement ; garder tests et interfaces publics existants tant que non migrés. Éviter l'équivalent d'un second ShoreView complet. Ne pas créer plusieurs EventSystem dans World. SaveFile v4 n'encode aucun objet Unity. Les instantanés de présentation ne font pas foi pour les transactions.

## 5. Stratégie de fabrication avec IA

L'IA accélère la fabrication hors ligne. L'utilisateur approuve les choix artistiques et teste sur Android. Aucun service de génération requis en cours de partie.

| Besoin | Processus proposé | Livrable et contrôle |
|---|---|---|
| Spécifications et backlog | ChatGPT, puis Codex sur le dépôt | Exigences, tests avant modifications, preuve avant clôture |
| Direction visuelle | Générateur d'images pour planches originales : Nao, bois, sanctuaire, rivière, lumière | Une bible visuelle validée avant production ; aucune image de la référence comme texture |
| Modèles 3D éventuels | Générateur de modèles 3D autorisé par l'utilisateur, nettoyage Blender, import Unity | Fichier source + prefab, UV, pivot sol, échelle constante, texture et licence ; contrôle topologie |
| Animations | Outils d'animation et d'assets originaux, rig commun si compatible | Idle/walk/run/interact ; transitions, ancrage pieds, animation sur place |
| Décor et carte | Codex crée outils d'assemblage Unity déterministes depuis content/map.json ; placements artistiques revus | Prefabs, raccords, contrôles de traversabilité ; pas de carte copiée |
| HUD | Maquette originale approuvée, Codex code uGUI | Composants réutilisables, images d'icônes et labels localisés |
| Audio | Conserver assets existants autorisés ; pour une future demande de création, utiliser le générateur audio approprié | Boucles/effets, réglages séparés, test réel ; aucun son repris du jeu de référence |
| QA | Codex, tests existants et scripts de mesure | Rapports automatisés + vérification humaine et appareil |

Budget de départ à **mesurer**, pas norme absolue : meshes statiques réutilisés, 1 matériau partagé par famille, textures atlas 1024–2048 si nécessaire, LOD/culling selon gain réel, priorité aux silhouettes. Suivre draw calls, triangles, GPU, main thread, GC, PSS et temps de chargement. Si la 3D excède le budget, réaliser variante simplifiée à contenu égal avant d'augmenter le scope.

Prompt générique de planche originale : « Diorama stylisé d'une vallée japonaise féodale imaginaire, vue orthographique oblique, petite maison de bois patiné, lanterne en papier ambre, ponton de pierre et bois au bord d'une rivière, couleurs mousse et indigo, lumière douce, silhouettes lisibles en portrait mobile, design original, pas de texte, proportion et palette cohérentes. » Décliner chaque asset isolément avec rotos/angles ou référence **propre** approuvée. Pour 3D, fixer unités, axes, origin et materials dans le guide d'import.

Manifeste assets : ID, famille, version, source, consigne, outil, date, droits, fichier brut, fichier final, orientation/pivot, taille, validation. Aucun achat ou abonnement présumé. Les outils externes sont à sélectionner et vérifier au moment de l'usage.

## 6. Priorités et dépendances

| Lot | Dépendance | Impact | Gate de décision |
|---|---|---|---|
| V00 | 0.6.9 | Sécurité et baseline | Preuves et backup |
| V01 | V00 | Prouver le saut visuel | Joueur valide 3D ou 2.5D |
| V02 | V01 | Contrôle et caméra | Android sans régression |
| V03 | V02 | Compréhension et confort | Interface validée |
| V04 | V03 | Monde riche et expressif | Comparaison avant/après sur appareil |
| V05 | V03,V04 | Diversifier sans complexifier | 3 activités + événements |
| V06 | V02–V05 | Release personnelle | Recette finale |

Pas d'estimation calendaire ferme avant la tranche. Le coût est dominé par production d'assets, adaptation rendu et validation Android, même si l'IA écrit rapidement du code. Un petit prototype qui satisfait le joueur vaut davantage que trois zones générées d'un coup.

## 7. Parcours de référence pour la tranche

Depuis profil neuf valide : monde visible, objectif court → glisser pour se rapprocher de Tom → toucher Tom et lire/fermer, voir repère L1 → rejoindre une ressource et observer feedback de collecte → voir le ponton à sa position existante → basculer Village, découvrir le champ large, confier une collecte selon règles réelles → revenir à Nao. Ensuite ouvrir un profil de test L1 distinct : ponton restauré, passage à G01 et retour, ambiance nuit puis contemplation. Les profils avancés servent à évaluer B02/B03/événements quand les lots seront ouverts. Une animation ou mise en scène n'est jamais une récompense nouvelle. 

## 8. Qualité et protocole de preuve

Reprendre EXACTEMENT les seuils existants de SPEC §12/C05 : démarrage interactif médian ≤5 s (5 démarrages), 95 % frames ≤34 ms sur 10 min (pluie, village complet et déplacements), retour visuel ≤150 ms sur au moins 19/20 touches filmées, PSS ≤450 Mo et écart résiduel ≤30 Mo entre 2e et 20e reprise, 30 min sans clôture imprévue, au moins 10 suspensions/reprises (20 pour mémoire) et 3 arrêts forcés sur profil isolé. Portrait 16:9, 19,5:9, 20:9 avec encoche, 100/150 %. L1 ≤5 min sans aide extérieure pour un nouveau joueur.

- Pixel 6 référencé dans les preuves ; utiliser aussi le téléphone personnel si différent, sans toucher au profil personnel. Consigner mode avion, température approximative si possible, résolution, version, qualité, alimentation et conditions.
- Comparaison à contenu, profil, caméra et gestes comparables ; ne pas comparer FPS de la seule petite tranche à l'intégralité du monde. Ne pas confondre intervalles SurfaceFlinger, frame-time CPU/GPU et latence tactile. Trace lacunaire = partielle.
- Scripts : python tools/check.py, python tools/check_p00.py, python tools/catalog.py --check. Unity EditMode/PlayMode. Réutiliser tools/startup_c05.ps1, tools/profile_c05.ps1, tools/stability_c05.ps1 après vérification de leur compatibilité. Recueillir mesures pour 0.6.9 puis prototype puis build final.
- Pour la latence : filmer écran ET doigt, 20 essais, sans interpolation, nombre d'intervalles vidéo / cadence. Une simple capture d'écran ne suffit pas.
- Preuves dans specs/preuves/Vxx/ : journal tests, captures portrait réelles, vidéo courte ou chemin, rapport des conditions et statut (réussi/échoué/bloqué/partiel/non exécuté). Régression sur C01–C06, P00–P07 ; aucun test ancien ne valide automatiquement la nouvelle version.
- Tests utilisateurs qualitatifs : 5 min de découverte, noter si l'utilisateur comprend la prochaine action, contrôle naturel, confort du cadrage et des textes, envie de continuer. Recueillir un avis sur chaque mode, pluie/nuit, deux activités et restauration. Un résultat subjectif reste un avis, pas une mesure de FPS.

## 9. Definition of Done commune

- [ ] Exigences du lot lues, écarts depuis la base expliqués.
- [ ] Tests écrits avant changement quand faisable, preuve du défaut initial ou raison si non applicable.
- [ ] Build, contrôles et tests exécutés, résultats réels archivés.
- [ ] Profil de test compatible, transactions et progression identiques.
- [ ] Appareil et captures validés si requis, preuves associées à version exacte.
- [ ] Assets documentés, originaux/autorisés ; aucune dépendance réseau nouvelle.
- [ ] Consigner état et prochain lot ; ne pas anticiper la totalité du projet.
- [ ] Dernier commit stable récupérable ; aucun secret.
- [ ] Approbation du joueur aux gates V01/V03/V04/V06.

## 10. Consigne à donner à Codex

> Lis AGENTS.md, SPEC.md, SPEC-CORRECTIFS.md, les fiches C01–C06 et P07, puis SPEC-EVOLUTION-VISUELLE.md. Nous travaillons en spec-driven. Vérifie la version effective du dépôt et l'écart avec la 0.6.9 auditée. Ne touche pas à la sauvegarde personnelle ni aux règles métier. Sur une branche dédiée, commence uniquement V00 : écris la fiche et les tests, établis la baseline et l'état de P07, prépare des profils isolés et indique les obstacles. Une fois V00 satisfait, réalise exclusivement V01 : prototype comparatif d'une seule portion originale de la Rive, avec un rendu 3D stylisé orthographique facultatif, le rendu actuel disponible, GameSession unique, contrôles et données préservés. Les images de référence servent à comprendre l'expérience, pas à reproduire des assets ou une interface précise. Exécute les vérifications possibles et indique explicitement les tests non exécutés. Livre les preuves, captures et mesures, et attends ma validation de la direction avant V02 et toute migration globale. Ne crée aucun nouveau chapitre, mini-jeu ou économie à cette étape.

**Fin de document.** Décision encore ouverte : choix effectif du rendu, qualité artistique et réglages de caméra après test sur téléphone. L'audit ne certifie ni le build 0.6.9 ni les performances du futur rendu.
