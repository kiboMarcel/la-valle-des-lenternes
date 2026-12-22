# Correctifs 0.6.1 — La Vallée des lanternes
Audit statique du ZIP master fourni le 22 décembre 2026. Ce kit ne contient aucun changement de code. Copier les fiches dans specs/ et conserver les anciennes preuves. Ordre : C01, C02, C03, C04, C05, C06. C02 et C03 doivent être intégrés avant livraison de C01 au joueur. Les valeurs nouvelles sont des propositions de conception à valider par essai, non des mesures.

## Consigne Codex
Lire AGENTS.md, SPEC.md, P01 à P07 et les fiches C01–C06. Mettre à jour les exigences UX02, UX03, UX04 et §05 ainsi que les tests historiques concernés avant de coder. Conserver les IDs, l'économie, les chapitres, les assets et les sauvegardes. Ne pas réécrire le moteur ni changer de pipeline graphique sans preuve de nécessité. Pour chaque lot : état initial, tests rouges reproductibles, implémentation minimale, tests verts, preuve Android ou statut bloqué, commit séparé. Ne jamais déclarer un test réussi sans exécution. Utiliser un profil isolé. Exécuter python tools/check.py et les suites Unity EditMode et PlayMode. Ne pas publier ni écraser le profil personnel. Les preuves historiques P06 ne valent pas validation du nouveau build.

## Audit et traçabilité
| ID | Constat statique | Lot |
|---|---|---|
| A01 | ShoreView.Begin/Move/Drag/Visit/Advance : glissement réservé au Village, trajet automatique en incarnation, conforme à l'ancienne UX02 mais plus au besoin | C01 |
| A02 | Shore.Plan filtre Inside, Blocked et Connected ; le mouvement libre doit préserver ces invariants | C01 |
| A03 | ShoreView.Move traite les lucioles avant le contrôle blocked/OverHud ; risque d'action derrière HUD | C02 |
| A04 | Update utilise les deux premiers contacts sans identité persistante ; risque lors des transitions multitouch | C02 |
| A05 | VillageSprites.AnimateActor/DrawNao et VillagePanel.PassTime dépendent de Map.Path.Count ; migration indispensable | C03 |
| A06 | ShoreView.Mode recale Actor sur Map.Position ; SaveLocation stocke la case entière ; risque de saut avec position continue | C03 |
| A07 | Guide recentre sur la cible sans déplacement ; suivi immédiat par Advance ; besoin de distinguer aperçu et suivi | C03 |
| A08 | Fit ne tient compte que des marges verticales ; Box utilise des tailles fixes ; risque de rognage sur certains formats | C04 |
| A09 | Pause expose Increment/Compteur et Prototype 06 ; traces de prototype | C04 |
| A10 | ShoreArt.OnPopulateMesh reconstruit le décor sur invalidation ; coût à mesurer, pas de lenteur démontrée | C05 |
| A11 | FileStore.Parse exige JSON canonique exact ; import reformatté refusé ; choix de contrat à clarifier | C06 |
| A12 | P06 T21/T22 non exécutés, T24 partiel ; P07 T25–T28 non exécutés | C05/C06 |

Contrôle exécuté ici : python tools/check.py réussi (économie, carte, miroirs). Unity et Android non exécutés ici. Les 23 EditMode et 9 PlayMode sont rapportés dans P06, pas réexécutés. Aucun bug de performance ou de perte de données n'est affirmé sans reproduction.
# C01 — Déplacement directionnel invisible (P01.1)
Priorité bloquante. Remplace UX02 et complète §05. En mode Incarner, toucher le terrain ne donne plus de destination. Un tap sur un objet proche ouvre son interaction ; une cible éloignée affiche une indication de proximité, sans marche automatique. En mode Village conserver les commandes distantes et le pan. Aucun joystick visible en permanence.

## Exigences
- C01-R01 : origine au point de contact hors HUD, vecteur courant moins origine ; direction écran à 360°, maintien du décalage = mouvement continu même sans nouvel événement tactile. Retour dans zone morte = arrêt. Relâchement = arrêt immédiat.
- C01-R02 : zone morte initiale 10 dp, rayon de saturation 65 dp, course à partir de 45 dp. Vitesse progressive de 0 à 2 cases/s en marche puis jusqu'à 4 cases/s en course ; paramètres centralisés, ajustables après essai. Normaliser la direction dans l'espace projeté pour éviter accélération diagonale ; convertir par inverse de la projection isométrique, documenter l'unité de vitesse (128 unités projetées/s pour 2 cases de référence, 256 max). Zoom sans effet sur vitesse monde. Fallback DPI déterministe et borné si DPI absent ou aberrant.
- C01-R03 : position continue unique de simulation ; case logique dérivée et dernière position sûre. Projection X=64(x-y), Y=-32(x+y). Pas de téléportation ni passage en diagonale à travers un angle bloqué. Sous-pas ou balayage, vérifier toutes les frontières traversées, y compris Connected. Rayon de collision initial 0,18 case à ajuster ; glissement le long des obstacles si valide. Les bâtiments et parcelles suivent les règles actuelles ; ne pas inventer de nouvelles emprises sans validation. Conserver les passages (15,8)→(16,8) et (24,15)→(24,16), les déblocages et les limites de carte.
- C01-R04 : interaction à portée selon règle orthogonale existante et approche des bâtiments (Visit) ; centraliser les points d'accès, ne pas déclencher par simple traversée. Conserver Tom, récoltes, parcelles, PNJ, rubans, statues et quêtes. Indication « Approchez-vous » et objectif visible si hors portée ; aucun changement d'état à distance en incarnation. Le mode Village conserve la délégation.
- C01-R05 : extraire calcul du vecteur et validation de déplacement en classes testables sans UI. Réutiliser les règles Shore, garder Plan pour tests de connectivité ou aide non motrice. Adapter les tests qui appellent Visit/Advance pour simuler le nouveau contrat ; ne pas supprimer les assertions de progression.

## Recette
| ID | Niveau | Action / attendu |
|---|---|---|
| C01-T01 | Edit | 8 directions, zone morte, saturation, vitesses et zoom : direction correcte, vitesse bornée |
| C01-T02 | Play | Maintenir doigt immobile décalé 2 s : déplacement continu ; revenir au centre puis relâcher : arrêt sans inertie |
| C01-T03 | Edit/Play | Obstacles, angles, bords, grands dt, deux frontières fermées puis ouvertes : aucune traversée illégale |
| C01-T04 | Play | Tap sol immobile, tap proche ouvre une seule fiche, tap distant ne modifie pas la quête |
| C01-T05 | Android | 20 gestes à une main, changement de direction sans lever le doigt, marche/course ; réponse selon §12 |
| C01-T06 | Play/Android | Rejouer Q01–Q03 avec déplacement manuel puis avec délégation ; progression intacte |
# C02 — Arbitrage tactile et cycle de vie
Prérequis C01. Remplace/complète UX03. Fichiers ShoreView.cs, ShoreEconomy.cs, panels et tests.

Machine d'états explicite : Idle, WorldPending, WorldMove, VillagePan, HudOwned, Pinch, SuppressedUntilAllReleased. Un identifiant de contact propriétaire ; un contact né sur HUD ne devient jamais geste monde. Une fois le seuil franchi, aucun tap à la levée même si retour à l'origine. Deux contacts annulent immédiatement mouvement et tap ; zoom seulement si les deux sont nés hors HUD et aucun panneau modal. Après pincement, attendre que tous les doigts soient levés avant nouveau geste. Ne pas traiter la souris émulée en parallèle du tactile. Les lucioles doivent passer par le même arbitrage avant tout effet de jeu. La contemplation consomme le toucher de sortie. Annuler l'entrée sur ouverture de fiche, pause, perte de focus, changement de mode, suspension, désactivation et annulation système ; aucun mouvement fantôme à la reprise. Les mini-jeux conservent leurs règles propres et la confirmation de sortie. Aucun changement des commandes validées.

| ID | Niveau | Action / attendu |
|---|---|---|
| C02-T01 | Play | HUD→monde et monde→HUD, glissement puis retour : aucun tap parasite |
| C02-T02 | Play | Pincement, troisième doigt, retrait dans les deux ordres : arrêt immédiat, aucun tap à la levée |
| C02-T03 | Play | Toucher sur HUD superposé aux lucioles : aucune activation |
| C02-T04 | Play/Android | Suspendre, perdre focus, ouvrir pause, changer mode pendant geste : aucun mouvement à la reprise |
| C02-T05 | Play | Sortie contemplation et mini-jeux : aucun ordre monde ; confirmation conservée |
| C02-T06 | Android | Retour système et zoom avec boutons : comportement UX03/UX06 intact |
# C03 — Caméra, animation et sauvegarde de position
Prérequis C01/C02. ShoreView, ShoreEconomy, ShoreArt, VillageSprites, VillagePanel, GameSession. Ne pas changer le schéma 4 par défaut.

- Caméra en incarnation : suivi doux de la position réelle, amortissement initial 0,12 s, sans oscillation ; clamp calculé selon viewport et zone accessible. En Village : pan libre borné, Nao reste immobile. Recentrer revient à Nao ; Guide affiche aperçu temporaire de cible et indication directionnelle, retour au suivi au premier geste de marche. Aucun déplacement implicite. Zoom 0,75–1,6 conservé.
- Animation : état Idle/Walk/Run fondé sur déplacement réellement effectué et direction projetée, pas Map.Path.Count. Garder dernière orientation au repos. Utiliser planche NAO01 existante, accélérer cadence en course sans prétendre disposer d'une animation de course distincte. Préserver ancrage aux pieds, ordre de profondeur et transparence des toits. Adapter PassTime/AnimateLife à l'état réel sans modifier économie ni cadence de simulation.
- Sauvegarde : conserver position continue en RAM lors des changements de mode et ouverture de fiche. Checkpoint sur arrêt, changement de case après délai (initial 3 s si déplacement prolongé), suspension et sortie. Persister dernière case sûre dans schéma existant ; reprise au centre de cette case acceptée après redémarrage seulement. Pas d'écriture par frame. Dédupliquer checkpoints inchangés. Préserver sauvegarde atomique, Pending et récupération ; ne pas masquer les erreurs. Si précision subcase persistante souhaitée ultérieurement, lot de migration séparé.

| ID | Niveau | Action / attendu |
|---|---|---|
| C03-T01 | Play | Pan Village, Incarner, Guide, zoom : aucun saut de Nao, suivi correct |
| C03-T02 | Play | Marcher, courir, heurter mur, relâcher : poses cohérentes avec vitesse réelle |
| C03-T03 | Play/Android | Passer derrière les trois ouvrages dans les deux sens : avatar visible, profondeur correcte |
| C03-T04 | Edit/Play | Checkpoints répétés, pause et arrêt forcé : reprise case sûre, aucun changement de stock |
| C03-T05 | Play | Comparer cadence de simulation et événements avant/après à temps égal |
| C03-T06 | Android | Mise à jour depuis 0.6.1 sur copie du profil : progression, zoom et mode conservés |
# C04 — Ergonomie portrait et finition interface
Prérequis C01–C03. Complète UX04/UX05. Conserver style estampe REF01 et assets P06. Aucun redesign intégral imposé.

- HUD : ressources et pause en haut ; objectif compact repliable, toujours accessible ; barre basse Village/Incarner, Carnet, Sac. Déplacer Guide, Recentrer et zoom vers une zone basse compacte ou menu accessible à une main, sans supprimer les fonctions. Proposer une maquette avant intégration. Aucun bouton obligatoire derrière encoche ou barre système.
- Safe area : utiliser xMin/xMax et yMin/yMax, recalcul lors de changement réel de résolution/zone sûre. Layout adaptatif, éviter tailles fixes incompatibles avec viewport. Fiches max 55 % hauteur utile, défilement interne, action principale et fermeture fixes. Dialogues longs et choix multiples lisibles. Cibles >=48 dp, texte courant 16 sp de référence, réglage 100–150 %, contraste cible 4,5:1.
- Retirer compteur et libellés Prototype du build personnel ; conserver test de stockage en scène de test ou compilation développement. Afficher version réelle. Écran pause : reprise, réglages, contemplation, sauvegarde. Aide contextuelle facultative : premier geste guidé, rappel si immobile, désactivation persistante. Aucun tutoriel bloquant ; objectif suivant visible sans bouton aide.
- Sons, musique, vibrations indépendants ; aucune consigne exclusivement sonore. Respecter réglages existants et compléter seulement les écarts. Ne pas ajouter de dépendance réseau.

| ID | Niveau | Action / attendu |
|---|---|---|
| C04-T01 | Play/Android | 16:9, 19,5:9, 20:9, encoche latérale simulée, texte 100/150 % : aucun contrôle coupé |
| C04-T02 | Android | Partie neuve jusqu'à L1 sans explication extérieure, objectif SPEC §12 ≤5 min |
| C04-T03 | Play | Dialogue final et fiche longue : défilement, choix, fermeture accessibles |
| C04-T04 | Android | Son coupé, aides actives, trois mini-jeux et contemplation : T21 réussi |
| C04-T05 | Play | Build personnel sans compteur ; pause, export et reprise fonctionnels |
# C05 — Rendu, immersion et performance
Prérequis C01–C04. Finalisation P06/P07. Risque de coût du maillage ShoreArt.OnPopulateMesh à mesurer, pas un défaut de FPS confirmé.

1. Profiler sur Pixel 6 (déjà cité dans P06) et téléphone personnel si différent. Capturer CPU main thread, UI rebuild, GC allocations, mémoire PSS, GPU si disponible, temps de frame et démarrage. Scénario identique avant/après, village complet, déplacement et pluie si disponible. Mesurer avant toute optimisation.
2. Si nécessaire, séparer décor statique et éléments dynamiques, limiter invalidations et géométrie hors champ, réutiliser buffers de raycast et maillage ; préserver profondeur et transparence. Pas de migration vers Tilemap/URP sans justification mesurée. Éviter allocations récurrentes du nouveau contrôleur.
3. Terminer les sols et raccords, animations secondaires et ambiance sonore mentionnés dans P06. Utiliser assets existants comme référence ; aucune régénération massive. Animations ambiantes discrètes, boucles audio sans coupure, réglages indépendants. Mode contemplation sans HUD ni déplacement.
4. Critères existants §12 : démarrage médian ≤5 s sur 5 lancements, 95 % frames ≤34 ms sur 10 min, retour visuel ≤150 ms sur 19/20 touches, PSS ≤450 Mo et écart résiduel ≤30 Mo entre retours 2 et 20. Ne pas changer ces seuils sans mesure et accord.

Tests C05-T01 : profilage avant/après et T25 ; C05-T02 : T24 complet sur trois zones, raccords, toits et silhouettes ; C05-T03 : T21 son coupé et contemplation ; C05-T04 : 30 min et 10 reprises sans fermeture inattendue (T26). Tous sur Android sauf contrôles de rendu automatisables. Archiver captures et traces, version, modèle et conditions.
# C06 — Robustesse et livraison Android
Prérequis C01–C05. Complète P07. FileStore.cs : Parse compare JSON canonique exact, donc espaces ou ordre différent peuvent entraîner refus ; ne pas assouplir silencieusement la validation. Vérifier contrat SPEC avant modification. Par défaut conserver format strict et expliquer que seul export original non modifié est accepté ; si import tolérant validé, ajouter validation explicite de présence/types/champs et migrations, sans accepter profil incomplet. Tester erreurs IO et récupération des candidats Current/Temp/Backup, y compris interruption pendant écriture et fichier de version future. Préserver refus des révisions incohérentes et archivage avant import. Ne jamais utiliser profil personnel pour injection de panne.

Recette : C06-T01 Edit — export/import canonique, JSON vide, tronqué, reformatté, champs absents, version future ; refus expliqué ou acceptation selon contrat validé. C06-T02 Edit/Play — interruption d'écriture et erreur de stockage : récupération ou message explicite, pas de double récompense. C06-T03 Android — T23 après refonte, export après L2, import profil isolé, stock intact. C06-T04 Android — T27 mise à jour signée même application et même clé, sans désinstallation, profil préservé. C06-T05 Android — T28 Q01–Q03 en mode avion, générique, reprise libre et export. C06-T06 Android — T26 3 arrêts forcés sur profil isolé, aucun achat confirmé perdu ni récompense doublée.

Livraison : APK ARM64 signé localement, version incrémentée, changelog, procédure installation/mise à jour, preuve des tests et liste des limites restantes. Ne pas inclure keystore ni secrets dans Git. Aucune publication externe. Clôturer P07 seulement lorsque les critères existants et nouveaux sont satisfaits ou écarts explicitement acceptés par le joueur.
