# La Vallée des lanternes

**Spécification produit et technique · révision 1.0 · 21 décembre 2026**  
Projet interne `ValleeLanternes` · Android personnel · solo · français · statut initial **à développer**

> La nuit où les lanternes se sont éteintes, les esprits ont cessé de retrouver leur chemin. Depuis, chaque maison du village garde une place vide à table.

## 01 — Contrat du projet

**Choix du joueur.** Japon féodal imaginaire, samouraïs et esprits, vue isométrique 2.5D détaillée, portrait à une main. Deux façons d'agir sur le même village. Le joueur donne des ordres depuis les hauteurs ou descend dans la rue pour incarner son samouraï. Le jeu doit être apaisant, facile à reprendre et assez varié pour donner envie de rester.

**Décisions de conception révisables.** Unity 6 LTS et C#, décors 2D en couches, APK ARM64 local, français, sans compte ni réseau. Les noms, le scénario, les quantités et les objectifs de performance sont des propositions initiales. L'univers est fictif et ne prétend pas reconstituer une période historique. Le jeu ne reprend ni le scénario, ni les interfaces, ni les ressources graphiques d'un jeu existant.

**Promesse mesurable.** En cinq minutes, un nouveau joueur doit pouvoir guider son personnage, donner un ordre, pêcher ou déléguer, puis voir la première lanterne éclairer la rive. En revenant deux semaines plus tard, il retrouve exactement son village et un objectif compréhensible. Aucune série quotidienne, faim punitive, mort permanente, publicité, monnaie payante ou échéance réelle.

**Livraison.** La première démo jouable couvre la rive. La V1 couvre trois chapitres et un épilogue rejouable en mode libre. Toute extension attend la validation de cette boucle. Le livrable final inclut le projet reproductible, les sources des contenus, un APK testé sur le téléphone cible, les instructions de réinstallation et le rapport de recette.

### Lecture rapide

| Pour décider… | Lire |
|---|---|
| Ce que le joueur fait et pourquoi | 02 à 05 |
| Comment construire le village et ses activités | 06 à 09 |
| Comment représenter et sauvegarder le monde | 10 à 12 |
| Dans quel ordre développer et vérifier | 13 à 16 |

## 02 — La première partie, geste par geste

La caméra suit une feuille sur la rivière. Un chat brun et blanc nommé Tom s'arrête devant une lanterne éteinte. Une silhouette de renard apparaît dans son reflet. Le joueur peut toucher l'écran pour passer cette introduction.

| Temps visé | Intention et geste | Réaction du jeu |
|---|---|---|
| 0–20 s | Repérer la lanterne près de Tom | Avec les aides, l’étape 1/5, le halo et la flèche indiquent la cible. Marcher à portée ou passer en mode Village pour agir à distance. |
| 20–50 s | Examiner la lanterne | Mina peut tresser une mèche avec une écaille lumineuse. Le guide propose de montrer le ponton. |
| 50–95 s | Toucher « Village », puis le ponton et « Réparer » | L'aperçu montre 4 bois et 2 pierres. Un seul accord suffit. Mina remplace les planches. |
| 95–145 s | Choisir « Pêcher » ou « Confier à Mina » | Une écaille lumineuse apparaît dans le filet. Elle est inscrite au journal comme souvenir permanent. |
| 145–210 s | Rejoindre Mina en mode Incarner ou lui parler depuis Village, puis choisir une réponse | Elle dépose la mèche dans la lanterne. L'action « Allumer » devient disponible. |
| 210–270 s | Allumer | La lumière révèle une rangée de pas sur l'eau. Le renard retrouve la rive. Sauvegarde puis ouverture du chemin des bambous. |

Les temps sont des repères de test. Le jeu n'affiche jamais ce chronomètre. Une action effectuée en avance valide l'objectif correspondant. « Carte » puis « Guide » montre la cible. Avant L1, le bouton d’aide propose le mode Village si la cible est trop loin, sinon il ouvre la fiche de l’étape en cours. Les achats, la délégation et les réponses restent explicites.

## 03 — Personnages et récit

Le personnage jouable, **Nao**, est un samouraï qui rentre au village avec un sabre ébréché et un carnet de noms illisibles. Son ancien devoir consistait à retenir les esprits derrière une porte. Il découvre progressivement que les lanternes indiquaient aussi le chemin du retour aux humains.

| Personnage | Fonction jouable | Ce qu'il cache ou cherche | Évolution visible |
|---|---|---|---|
| Mina, charpentière | Répare, bâtit et délègue la pêche | Elle a démonté le vieux pont pour sauver les maisons pendant la crue | Elle remet en place une poutre gravée de son nom |
| Sora, vannier | Guide la bambouseraie et tresse les mèches | Il entend encore le chant de sa sœur dans les bambous | Il ouvre un atelier de carillons |
| Yui, gardienne | Explique les traces et assiste le dernier rituel | Elle a éteint le sommet pour protéger les voyageurs d'une crue | Elle quitte sa tour et rejoint le village |
| Haku, esprit-renard | Indique les passages cachés | Il attend le retour de son compagnon humain | Ses empreintes deviennent des fleurs |
| Tom, chat | Sert de guide discret en cas d'hésitation | Il collectionne les rubans perdus | Les rubans décorent son panier |

### Quêtes principales

| ID | Déclencheur et objectifs persistants | Résolution unique |
|---|---|---|
| Q01 · Le reflet | Nouvelle partie. Examiner la lanterne de la rive, restaurer le ponton B01, terminer la pêche G01 ou son équivalent délégué, parler à Mina, allumer L1 | Ouvrir Z2, faire apparaître Sora, révéler le premier nom du carnet |
| Q02 · Le bruit du vent | L1 allumée. Rencontrer Sora en Z2, restaurer B02, réussir ou déléguer G02, suspendre le carillon à L2 | Ouvrir Z3, révéler le souvenir de la crue, faire apparaître Yui et activer la pluie légère |
| Q03 · La porte ouverte | L2 allumée. Lire la stèle de Z3, restaurer B03, résoudre ou déléguer G03, parler à Yui, choisir la destination de la lumière | Allumer L3, enregistrer la fin et débloquer la fête ainsi que le jeu libre |

Les objectifs cumulatifs se lisent depuis l'état du monde. La dernière interaction de chaque quête reste explicite. Une lanterne allumée ne se désactive jamais. Le premier résultat de chaque activité donne son souvenir même en mode assisté. Les souvenirs ne se dépensent pas.

**Scène de la rive.** Mina dit « J'ai gardé une planche de chaque maison. Écoute comme elles sonnent différemment. » Le joueur peut demander « Et celle qui ne sonne plus ? » ou répondre « On en fera un pont. » Dans le premier cas, Mina montre une gravure. Dans le second, elle pose la main sur le bois. Les deux branches rendent la commande « Allumer » disponible. Fermer le dialogue avant la réponse permet de le reprendre.

**Dénouement.** « Éclairer la rivière » fait défiler des lanternes sur l'eau. « Éclairer la montagne » fait refleurir les cerisiers du col. Prévisualisation et confirmation avant enregistrement. La fête est accessible dans les deux cas. Après le générique, une commande au sanctuaire permet d'alterner les deux décors sans changer le choix inscrit au carnet.

### Contenu facultatif de la V1

| ID | Condition | Action sans limite de temps | Récompense unique |
|---|---|---|---|
| S01 | L1 | Retrouver les trois rubans de Tom aux points R de la carte | Panier décoré |
| S02 | L1 | Examiner la poutre du ponton puis parler à Mina | Motif de ponton |
| S03 | L2 | Visiter la clairière de nuit, avec changement d'heure gratuit | Air de flûte |
| S04 | L2 | Photographier mentalement les deux statues en les examinant | Croquis dans le carnet |
| S05 | L3 | Rejoindre Haku à la rivière et au col | Traces fleuries |
| S06 | L3 | Réunir les trois habitants à la place via « Inviter » | Fête rejouable dans le menu des souvenirs |

Les personnages nécessaires restent accessibles depuis leur fiche, même en activité. Leurs routines visuelles ne bloquent aucun dialogue.

## 04 — Contrôles, interface et confort

**UX01 · Village.** Glisser sur le sol déplace la caméra. Toucher un bâtiment ouvre sa fiche. Toucher une parcelle vide montre les constructions admissibles. Un appui sur « Incarner » ferme la fiche et recentre sur Nao. La simulation possède une seule position pour Nao.

**UX02 · Incarnation.** Glisser puis maintenir le doigt hors interface pour marcher ou courir dans la direction du décalage. Relâcher ou revenir au centre arrête Nao immédiatement. Aucun joystick permanent. Toucher le sol ne déplace pas Nao. Toucher une cible à portée interagit, sinon indiquer le verrou ou « Approchez-vous » avec l’objectif. Village conserve les actions à distance. Voir C01 et C03.

**UX03 · Arbitrage.** Une interaction appartient à l'interface ou au monde, jamais aux deux. Déplacement du doigt supérieur à 10 dp = glissement, qui annule le toucher. Un contact garde son propriétaire. Deux doigts nés hors interface et hors fiche = zoom de 0,75 à 1,6, sans commande à la levée. Des boutons +/− offrent le même contrôle à un doigt. Après pincement, attendre la levée de tous les contacts. Annuler le geste lors de la perte de focus, de la suspension ou de l’ouverture d’une fiche. Sur changement de mode, annuler le geste, conserver la position atteinte et les commandes déjà validées. Pendant un mini-jeu, proposer de le quitter avant le changement.

**UX04 · Composition portrait.** Maquette de référence 1080 × 1920. Adapter les quatre marges à la zone sûre. Le menu Carte compact validé par le joueur ouvre Guide, Recentrer et zoom au-dessus de la barre basse. En haut, résumé des ressources et pause avec reprise, réglages, contemplation et sauvegarde. Au centre, monde visible et bulle d'objectif repliable. En bas, barre « Village / Incarner », « Carnet », « Sac ». Une fiche remonte depuis le bas et occupe au plus 55 % de la hauteur, avec défilement interne et bouton principal toujours accessible. Les actions du haut ont un équivalent via le menu du bas. Retour Android ferme la couche supérieure, puis ouvre la pause depuis le monde.

**UX05 · Lisibilité.** Cibles d'au moins 48 dp, texte courant de référence 16 sp, réglage de taille jusqu'à 150 %, contraste visé 4,5:1, pictogramme accompagné d'un libellé. Prévoir vibrations, musique et bruitages indépendants, sous-titres, suppression des secousses, réduction des particules et aide automatique. Une information sonore ou colorée possède toujours un équivalent visuel ou textuel.

**UX06 · Contemplation.** Masquer le HUD via la pause. Conserver les animations ambiantes, bloquer les ordres et les interactions du monde. Un toucher rend l'interface sans déplacer Nao. Retour Android produit le même résultat.

## 05 — Carte et déplacements

Une seule grille logique entière. Origine au coin supérieur du losange projeté, x vers la droite et le bas, y vers la gauche et le bas. Une tuile de référence mesure 128 × 64 pixels. Projection locale en pixels avant transformation de caméra, X = 64(x − y), Y = −32(x + y). Utiliser la conversion inverse du Grid Unity ou une fonction équivalente testée. Trier les personnages par la base des pieds. Les toitures s'estompent quand elles masquent Nao.

| Zone | Bornes inclusives | Repères fixes (x,y) |
|---|---|---|
| Z1 · Rive | x 0–15, y 0–15 | Nao (6,8), Tom (7,8), Mina (9,8), L1 (8,8), B01 (12,8), place (6,6), R1 (3,5) |
| Z2 · Bambous | x 16–31, y 0–15 | Sora (18,8), B02 (22,7), L2 (26,8), clairière (24,4), R2 (20,5), statue (29,6) |
| Z3 · Col | x 16–31, y 16–31 | Yui (24,19), stèle (24,21), B03 (26,24), L3 (24,27), R3 (20,22), statue (28,25) |

R3 devient accessible après L2. Laisser S01 ouverte jusque-là et afficher « Le dernier ruban est au col ». Passage Z1–Z2 entre (15,8) et (16,8), Z2–Z3 entre (24,15) et (24,16). Les autres bords entre régions sont fermés. Le quadrant x < 16 et y ≥ 16 est hors carte. Aucun chargement destructif à la frontière.

Le prototype commence avec toutes les cases intérieures praticables sauf les empreintes des bâtiments et les obstacles explicitement peints. Les bâtiments fixes occupent 2 × 2 cases depuis leur ancre vers les coordonnées croissantes. Garde d'accès au sud, en (x,y+2). Les décors d'eau restent hors du chemin accessible. Déplacement continu en coordonnées de grille avec collisions de rayon 0,18 case et passages orthogonaux contrôlés. A* reste réservé aux contrôles de connectivité. Seuils initiaux de 10, 45 et 65 dp pour la zone morte, la course et la saturation. Vitesse projetée indépendante du zoom de 0 à 128 puis 256 unités par seconde. Conserver la position continue en mémoire et la dernière case sûre en sauvegarde v4. Voir C01–C03. Les PNJ sont traversables. Avant de valider une parcelle, vérifier par parcours en largeur l'accès aux points de quête, entrées, gisements et passages ouverts depuis la place. Refuser toute construction qui isolerait Nao ou une cible. Tester aussi chaque carte livrée avec tous les bâtiments présents.

## 06 — Économie et construction

**ECO01.** Stock initial de 6 bois, 3 pierres et 0 fibre. Plafond de 99 par ressource. Les objets d'histoire et cosmétiques ont leur propre collection sans plafond. Aucun coût d'entretien. Les entiers négatifs, les dépassements et les identifiants absents sont invalides.

| Source permanente de Z1 | Point | Récolte par ordre | Accès |
|---|---|---|---|
| Bois flotté | (4,9) | 3 bois | Dès le départ |
| Pierres de rive | (5,11) | 2 pierres | Dès le départ |
| Roseaux | (10,11) | 2 fibres | Dès le départ |

Toucher puis « Ramasser » à portée ou « Confier » depuis le village. L'ordre est immédiat, l'animation dure au plus 1,5 s et peut être passée. Autoriser « Réunir le nécessaire » sur une fiche déficitaire. Afficher le nombre de récoltes par type, calculé par arrondi supérieur du manque divisé par le rendement. Après confirmation, exécuter le lot en une transaction. Ne jamais consommer ni construire automatiquement après cette collecte. À saturation, afficher la quantité réellement ajoutée ou désactiver l'ordre si elle est nulle.

**ECO02.** Les coûts sont exprimés en bois / pierre / fibre. Les trois restaurations principales restent aux coordonnées imposées. Une amélioration s'applique au même bâtiment.

| ID | Ouvrage | Disponible | Coût | Effet |
|---|---|---|---|---|
| B01 | Ponton | Départ | 4 / 2 / 0 | Débloque la pêche |
| B02 | Atelier des vents | L1 | 6 / 2 / 4 | Débloque le tressage |
| B03 | Pavillon du col | L2 | 8 / 5 / 4 | Débloque les miroirs |
| B04 | Jardin | L1 | 3 / 1 / 2 | Choix entre iris et fougères, gratuit ensuite |
| B05 | Maison de thé | L1 | 5 / 3 / 2 | Regroupe les habitants pour les dialogues |
| B06 | Kiosque | L2 | 6 / 2 / 3 | Sélection des pistes découvertes |
| U01 | Ponton niveau 2 | B01 et L1 | 3 / 2 / 2 | Filets colorés et motif de flotteur |
| U02 | Atelier niveau 2 | B02 et L2 | 4 / 2 / 3 | Nouveau motif de carillon |
| U03 | Pavillon niveau 2 | B03 et L3 | 5 / 3 / 4 | Ciel étoilé en contemplation |

Parcelles libres de Z1 aux ancres (2,2), (7,2) et (11,2), chacune utilisable une fois par B04, B05 ou B06. Déplacement gratuit entre parcelles libres. Si les trois sont prises, proposer un échange atomique. Un exemplaire de chaque ouvrage. Aucun démontage obligatoire.

**ECO03.** Afficher coût, stock actuel, effet et emplacement fantôme avant confirmation. Revalider prérequis, solde, accès et unicité au moment de la commande. Annulation sans effet. Une confirmation répétée ne débite qu'une fois. La vue se met à jour après validation de l'état. En cas d'échec d'écriture, afficher « Sauvegarde en attente » avec nouvelle tentative et bloquer les achats suivants jusqu'à résolution.

**Parcours témoin sans extras.** Après B01, il reste 2/1/0. Deux récoltes de bois, une de pierre et deux de fibres permettent B02 avec un solde de 2/1/0. Deux récoltes de chaque type permettent B03 avec un solde de 0/0/0. Les trois activités accordent des souvenirs sans rendement économique obligatoire. La commande groupée limite ce parcours à deux demandes d'approvisionnement.

## 07 — Mini-jeux et délégation

**ACT01.** Chaque fiche indique le souvenir attendu et propose « Jouer », « Confier » et « Retour ». Même progression narrative dans les deux modes. La délégation est immédiate avec une courte scène facultative. Aucun consommable, pénalité, temps de recharge ou limite d'essais. Le joueur peut quitter avant résolution, reprendre depuis le début ou déléguer. À la résolution, enregistrer l'identifiant unique du souvenir et la progression avant l'animation. Rejouer propose une variante de présentation et le meilleur résultat personnel, sans doublon.

### G01 · Le reflet argenté — 20 à 40 secondes visées

Mina tient la ligne. Un anneau se resserre autour du flotteur sur 4 secondes en boucle. Toucher n'importe où dans la surface de jeu quand les deux contours se superposent, entre 2 et 3,5 secondes incluses. Deux touches réussies sur deux cycles distincts terminent l'activité. Une seule tentative acceptée par cycle. Un échec conserve les succès. Après deux échecs, proposer de figer l'anneau dans la zone. En mode calme, il s'y arrête dès le premier cycle. Le reflet et le texte « Maintenant » remplacent le signal sonore en mode muet. Souvenir M1, écaille lumineuse.

### G02 · Le carillon de bambou — 30 à 60 secondes visées

Sora montre cinq brins marqués par des formes. Reproduire l'ordre feuille, lune, vague, lune, feuille en touchant trois boutons toujours visibles. Seule l'étape incorrecte est à refaire. Toucher « Montrer » souligne le prochain symbole. La variante rejouable choisit cinq formes avec une graine conservée jusqu'à la sortie. Aucune obligation de mémoriser ou d'entendre les notes. Souvenir M2, carillon tressé.

### G03 · Les miroirs du col — 30 à 90 secondes visées

Trois miroirs disposés sur une grille 3 × 3, coordonnées à partir de zéro, y vers le bas. Le rayon entre par la gauche en (0,2). Les miroirs sont en (0,2), (0,0), (2,0). Un toucher bascule entre / et antislash. La cible est sous (2,2). État initial antislash, antislash, /. Solution /, /, antislash. Le rayon va vers le haut, la droite puis le bas. Recalcul à chaque changement, arrêter au bord ou si le couple case/direction se répète. « Indice » montre le premier miroir incorrect. « Guider » le corrige. Souvenir M3, fragment de ciel.

**Rythme.** Après chaque chapitre, laisser le joueur explorer, décorer ou avancer. Ne jamais ouvrir un autre mini-jeu automatiquement. Pour varier après la fin, proposer une activité différente de la dernière dans le carnet, désactivable.

## 08 — Un village vivant

**MON01.** Une journée dure 24 minutes de jeu actif, soit une heure fictive par minute, départ à 8 h. Matin 6–11 h, jour 11–17 h, soir 17–20 h, nuit 20–6 h. La pause, les mini-jeux, les dialogues et l'arrière-plan suspendent l'horloge. L'absence ne simule aucun coût ni gain. Le menu permet d'aller librement à une phase sans déclencher en rafale les événements intermédiaires.

**MON02.** Après L1, toutes les quatre minutes de monde actif, filtrer les événements dont les conditions sont satisfaites. Exclure les deux derniers identifiants, tirer uniformément parmi les autres avec une graine enregistrée. Si aucun n'est disponible, attendre le prochain contrôle. Un seul événement proposé à la fois, sous forme d'icône discrète. Il reste jusqu'à acceptation ou refus. Aucune interruption, aucun contenu essentiel. Si une scène change entre-temps, rejouer sa lumière localement.

| ID | Condition | Interaction et résultat visuel |
|---|---|---|
| E01 | Matin | Suivre Tom jusqu'à un banc ensoleillé |
| E02 | Jour | Choisir le motif d'un cerf-volant que Mina essaye |
| E03 | Soir | Suspendre un fanion sur la place |
| E04 | Nuit | Toucher trois lucioles pour former une constellation |
| E05 | L2 | Écouter Sora jouer une mélodie au carillon |
| E06 | L2 | Abriter un renard sous un auvent durant une averse |
| E07 | L3 | Choisir une couleur pour la procession de la rivière |
| E08 | L3 | Observer une étoile filante avec Yui |

Prévoir une variante visuelle pour chaque événement rejoué. La première participation ajoute une vignette au carnet. Les interactions de suivi possèdent « Me montrer » qui recentre sans déplacer Nao. Tout refus remet l'événement dans la réserve après deux autres propositions.

## 09 — Direction artistique, son et fabrication par IA

**Intention.** Un paysage d'estampe qui reste lisible sur un écran étroit. Silhouettes franches, bois patiné, papier translucide, pierres humides, ombres douces vers le bas droit. La rive est bleu-vert, les bambous vert mousse, le col indigo. Les lanternes ambrées guident le regard. Réserver le blanc crème au texte et aux reflets importants.

| Usage | Couleur de départ |
|---|---|
| Fond de carte nocturne | #172638 |
| Panneau sombre | #16232D |
| Texte clair | #FFF3D5 |
| Action disponible | #FFC66A avec texte sombre |
| Végétation | #527864 |
| Tuiles des toits | #465676 |

**Lot minimal pour le prototype.** Une tuile d'herbe, un bord de rivière, un ponton en deux états, une lanterne éteinte et allumée, trois silhouettes Nao/Mina/Tom, un flotteur, un anneau et une icône par ressource. Les formes temporaires sont admises jusqu'à la preuve de jouabilité. Remplacer avant la recette artistique.

**Lot V1.** Trois ensembles de sol avec raccords, six bâtiments avec états prévus, trois variantes améliorées, cinq personnages secondaires et Nao. Pour Nao, marche sur quatre directions de grille à six images par direction, repos à quatre images, ancrage commun aux pieds. PNJ avec repos et marche simplifiés. Trois ambiances régionales, une piste de fête, boucles de pluie et rivière, effets de pas, bois, collecte, validation, erreur douce et carillon. Arrêt des sons à la perte de focus. Fondu de 1,5 s entre ambiances. Aucun dialogue ne dépend du doublage.

**Procédure de production.**

1. Créer une planche de référence approuvée visuellement avec Nao, une lanterne, une maison et une tuile. Conserver palette, proportions et angle pour les demandes suivantes.
2. Utiliser ChatGPT pour les textes et variantes, un générateur d'images pour les éléments isolés, un outil audio pour les sons et Codex pour les importateurs, tests et outils de scène. Ne pas solliciter de service IA pendant une partie.
3. Générer les éléments séparément. Assemblage des cartes et boutons dans Unity. Vérifier transparence, coutures sur grille 5 × 5, cohérence des pieds, lisibilité à 100 % sur téléphone et absence de scintillement sur un cycle complet.
4. Conserver pour chaque ressource son ID stable, outil, source ou consigne, date, conditions d'utilisation, fichier brut, fichier intégré, pivot et état de validation. Ne pas versionner de secret. Les sources lourdes restent hors du dossier Assets.
5. Tester deux captures de même cadrage, avant et après restauration. Le bâtiment restauré doit rester identifiable sans surbrillance et en niveaux de gris.

**Exemple de consigne pour le ponton.** « Crée un ponton de pêche en bois patiné, Japon féodal imaginaire. Vue orthographique isométrique 2:1, emprise au sol de deux cases sur deux, poteaux attachés de cordes, petit fanion crème, éclairage diffus depuis le haut gauche. Fond transparent, objet entier avec marges, sans texte, sans personnage, sans décor autour. Respecte la planche de référence. » Produire l'état cassé par modification de cette même base pour éviter un saut de perspective.

**Exemple de consigne sonore.** « Rive calme au crépuscule, eau peu profonde, vent irrégulier dans les roseaux, un carillon de bambou très éloigné, sans voix ni percussion forte. Boucle de 30 secondes avec transition discrète. » Vérifier le raccord au casque, puis sur haut-parleur de téléphone.

## 10 — Architecture C# et contrat de données

**TEC01.** Créer un projet Unity 2D avec une version Unity 6 LTS disponible et compatible avec le téléphone. Inscrire le numéro exact de l'éditeur, les modules Android, les paquets verrouillés, l'identifiant d'application et les paramètres du build dans le dépôt dès P00. Identifiant proposé `com.koffi.valleelanternes`. Conserver cette identité et la même signature entre mises à jour. Choisir le niveau Android minimum après identification du téléphone. Rendu 2D avec Tilemap, sprites en profondeur, caméra orthographique et éclairages limités. Interface uGUI et Input System. Éviter les dépendances externes tant que le besoin n'est pas démontré.

| Dossier sous Assets/Game | Rôle | Dépendances admises |
|---|---|---|
| Domain | Économie, grille, quêtes, activités, temps et invariants | C# pur |
| Application | Exécuter les commandes, créer les vues de lecture, définir les interfaces | Domain |
| Infrastructure | JSON, fichiers, conversion de catalogues, horloge locale | Application, Domain |
| Presentation | Scènes, entrées, caméras, animation, HUD, audio | Application, Domain, Unity |
| Bootstrap | Construire les dépendances et ouvrir le monde | Toutes les couches |
| Tests | EditMode pour les règles et PlayMode pour les interactions | Assemblages testés |

Une définition d'assemblage par couche. Aucun objet Unity dans les sauvegardes. Scène Boot pour valider le catalogue, charger le profil et initialiser les services. Scène World pour les trois zones, activées progressivement. Mini-jeux sous forme de panneaux isolés chargés à la demande. Une seule autorité pour l'état de partie, aucun gestionnaire global concurrent.

**Contrats minimaux à traduire en C#.**

- GameSession.Execute(command) valide l'état courant et retourne un résultat explicite avec statut, code d'erreur, révision et événements. Exemples de commandes Build, GatherMissing, MoveTo, SwitchMode, FinishActivity, ResolveDialogue et LightLantern.
- Une commande économique contient un ID unique, la révision attendue et les identifiants ciblés. Une commande obsolète retourne « Actualiser » sans mutation. L'unicité du bâtiment, du souvenir et de la lanterne protège aussi après redémarrage.
- ISaveStore.Load et Save reçoivent des données sérialisables. IClock fournit le temps de jeu injecté. IRandomSource fournit un tirage reproductible. IPathfinder retourne un trajet ou une raison d'inaccessibilité.
- Une activité reçoit un contexte avec son ID et un identifiant de tentative. Elle rend Completed, Delegated ou Cancelled. Le domaine vérifie que la tentative est active et les prérequis présents avant de créditer le résultat. Une animation n'attribue rien.
- Les événements BuildingRestored, MemoryFound, LanternLit et ZoneOpened sont émis après application de la commande. Les abonnements sont libérés à la fermeture de la vue. Reconstituer les vues depuis l'état à chaque chargement.

**Données de conception.** Dans le kit, `content/balance.json` porte les coûts et rendements, `content/map.json` les coordonnées et `content/mirrors.json` le premier casse-tête. Ce sont des données de départ à importer, pas une sauvegarde Unity. Ordre des vecteurs égal à celui de resources. Les clés JSON dynamiques nécessitent un lecteur compatible ou une conversion en listes lors de l'import. Maintenir un seul catalogue éditable, générer les représentations Unity, vérifier les références à l'import et arrêter le build sur ID en double, coût invalide ou référence absente.

**Textes.** Chaque réplique, objectif et libellé a une clé stable, par exemple dialogue.q01.mina.question. Pour une branche, conserver ID, interlocuteur, clé de texte, conditions, choix, effets et prochain ID. Valider qu'une sortie existe et que les deux réponses conduisent à l'objectif suivant. Un lecteur de données simple suffit pour les trois chapitres.

## 11 — Sauvegarde et interruptions Android

**SAV01.** Un profil local, fichier courant, temporaire et secours dans le répertoire persistant de l'application. Enregistrer au minimum les champs ci-dessous. Les zones ouvertes sont dérivées des lanternes, les objectifs des faits persistés.

| Groupe | Champs logiques |
|---|---|
| Enveloppe | schemaVersion, contentVersion, revision, date UTC informative |
| Monde | position valide, mode, zoom, heure simulée, graine, prochain contrôle, historique et offre en cours |
| Village | stock, bâtiments, niveaux, parcelles, décor sélectionné |
| Récit | faits de dialogue, souvenirs, lanternes, choix final, étapes secondaires, vignettes |
| Préférences | taille de texte, volumes, assistance, vibrations, mouvement réduit |

**SAV02.** Écrire après chaque transaction durable, changement de réglage ou de mode, à la fin d'un trajet et à la mise en arrière-plan. Pour l’horloge, enregistrer toutes les 15 secondes actives. En mouvement prolongé, vérifier toutes les 3 secondes si la case sûre a changé, sans répéter une écriture inchangée. Sérialiser les écritures. Écrire le temporaire, fermer, relire et valider les invariants puis remplacer le courant avec sauvegarde de la dernière copie valide. Ne jamais remplacer le secours par un fichier invalide. Une révision ancienne ne peut écraser la suivante.

**SAV03.** Au lancement, lire les candidats valides de version comprise et choisir la plus haute révision. En cas d'égalité préférer le courant. Prévenir d'une récupération. Si les fichiers présents sont tous illisibles, les conserver et proposer réessai ou nouvelle partie avec confirmation explicite et archivage. Si une version plus récente du schéma est détectée, interdire toute réécriture et indiquer qu'il faut une version compatible. Prévoir les migrations successives sur copie avec test d'un ancien profil dès la première évolution.

**SAV04.** Une activité interrompue avant résolution revient à sa fiche sans récompense. Une activité résolue reprend avec son souvenir, même si l'animation n'était pas terminée. Si la position chargée est devenue invalide, replacer Nao sur la place ou la première case accessible. Une nouvelle partie volontaire nécessite une seconde confirmation. Prévoir export et import manuels par sélecteur de fichier avant diffusion personnelle finale. Valider l'import avant remplacement et conserver le profil précédent.

## 12 — Critères de qualité sur appareil

Objectifs provisoires à mesurer sur le téléphone cible, encore à identifier. Noter modèle, version Android, mémoire disponible, résolution, fréquence d'écran, build et conditions de mesure. Tester en mode avion et sur un build de livraison. Ne jamais déduire les résultats du téléphone depuis l'éditeur.

| Indicateur | Cible et protocole |
|---|---|
| Démarrage | Sur 5 lancements à froid, médiane ≤ 5 s du lancement à la première interaction disponible |
| Fluidité | Sur 10 min de jeu avec pluie, village complet et déplacements, 95 % des images en ≤ 34 ms, hors chargement |
| Entrée | Retour visuel en ≤ 150 ms sur au moins 19 des 20 touches filmées |
| Mémoire | Cible initiale de 450 Mo PSS maximum, écart résiduel ≤ 30 Mo entre le 2e et le 20e retour d'activité après stabilisation |
| Stabilité | 30 min sans fermeture inattendue, 10 suspensions et reprises, 3 arrêts forcés sur profil de test |
| Ergonomie | 16:9, 19,5:9 et 20:9 en portrait avec encoche simulée, texte à 100 et 150 %, aucun bouton indispensable masqué |
| Autonomie du joueur | Partie neuve jusqu'à L1 en ≤ 5 min sans explication extérieure, puis reprise après interruption avec prochaine action visible |

Si la fluidité échoue, réduire les particules, lumières et animations hors champ, puis répéter à contenu égal. Conserver la netteté des textes et les cibles tactiles. Si une cible doit changer, consigner la mesure et la décision dans la spécification.

## 13 — Travail piloté par la spécification

**Ordre des décisions.** Une décision explicite du joueur modifie le contrat. Mettre à jour cette spécification avant le code concerné. Les fichiers de données implémentent les tableaux. Toute divergence suspend la tâche concernée jusqu'à correction et nouveau contrôle. Les propositions futures ne sont pas des obligations de V1.

**Cycle d'une tâche.**

1. Lire les exigences et cas de recette du lot. Créer une fiche dans specs/Pxx avec but, exclusions, scénario observable, dépendances et données touchées.
2. Écrire le test qui expose le manque ou le protocole manuel si le résultat est visuel. Conserver le résultat initial.
3. Implémenter le plus petit changement jouable, sans ajouter d'autre système. Mettre à jour les données et migrations nécessaires.
4. Relancer les tests du lot et les régressions antérieures. Rejouer le scénario sur téléphone quand il concerne l'ergonomie, le stockage ou la plateforme.
5. Reporter résultat, appareil, version, preuve et défauts dans la fiche. Enregistrer un changement cohérent dans Git. Distinguer « implémenté », « vérifié sur PC » et « accepté sur Android ».

Pour chaque changement de règle, écrire une entrée datée avec ancienne valeur, nouvelle valeur, raison, exigences, tests et impact sur les sauvegardes. Ne jamais cocher un test non exécuté. Une preuve manquante reste en attente. On peut avancer sur les tâches indépendantes.

### Lots de réalisation et dépendances

| Lot | Prérequis | Travail à faire dans l'ordre | Sortie vérifiable | Tests |
|---|---|---|---|---|
| P00 | Aucun | Inventorier l'environnement, fixer les versions, créer dépôt et assemblages, lancer Boot et World avec bouton de test et compteur persistant | APK portrait ouvrable hors ligne, compteur conservé | T01–T02 |
| P01 | P00 | Grille Z1, tap, glissement maintenu, suivi, changement de mode, fiches et retour | Nao interagit à portée de Tom, l'ordre suivant ne traverse pas le HUD | T03–T05 |
| P02 | P01 | Catalogue, stocks, transactions, sauvegarde robuste, ponton, collecte groupée | Réparer une fois puis relancer, ponton présent et solde exact | T06–T09 |
| P03 | P02 | G01, délégation, dialogue Mina, L1, journal, chemin Z2 | Première partie complète chronométrée avec formes temporaires | T10–T12 |
| P04 | P03 | Z2, Z3, B02, B03, Sora, Yui, G02, G03, fins | Terminer sur deux profils avec des choix différents | T13–T16 |
| P05 | P04 | B04–B06, U01–U03, quêtes secondaires, horloge, événements, fête | Village libre habité, aucune dépense bloquante | T17–T20 |
| P06 | P05 | Intégrer graphismes et sons définitifs, contemplation, aides, export et import | Expérience complète avec sauvegarde transférable | T21–T24 |
| P07 | P06 | Recette, profilage, corrections, build signé et essai de mise à jour | V1 installable et documentée | T25–T28 |

**Point de décision après P03.** Faire deux parties neuves, une manuelle et une déléguée. Noter les moments d'hésitation, le nombre de touches inutiles et l'envie de poursuivre. Si le premier allumage dépasse cinq minutes ou que la différence entre les modes est obscure, corriger ce parcours avant de produire les autres régions.

## 14 — Recette fonctionnelle et technique

Pour chaque test, enregistrer la version, l'état initial, les résultats obtenus et une preuve. D = règles C# en EditMode, V = scène PlayMode, A = téléphone Android réel. Une combinaison demande les deux niveaux.

| ID | Niveau | Préparation et action | Résultat exigé |
|---|---|---|---|
| T01 | A | Installer sur profil vierge, mode avion, lancer, tourner le téléphone | Menu français lisible en portrait, aucune connexion requise |
| T02 | A | Incrémenter le compteur P00, fermer et relancer | Même valeur. Remplacer ensuite le compteur par la révision du profil de test |
| T03 | V+A | Toucher Tom à portée, maintenir un glissement puis changer deux fois de mode | Un seul Nao, arrêt immédiat et position continue conservée |
| T04 | V+A | Glisser, pincer, toucher le HUD au-dessus du ponton, puis Retour | Aucun achat ni trajet parasite, seule la fiche se ferme |
| T05 | D+V | Viser Z2 avant L1 puis marcher contre un obstacle | Verrou indiqué et dernière position sûre conservée |
| T06 | D | Sur stock neuf, annuler puis envoyer deux fois la même réparation B01 | Annulation sans débit, un ponton, solde 2/1/0 |
| T07 | D | Solde nul, demander B02 après L1, puis réunir le nécessaire. Récolter du bois à 98 | Refus sans débit, lot de 6/2/4, dernier ajout limité à 1 |
| T08 | D+A | Restaurer B01, relancer puis corrompre le courant sur copie de test | Première reprise exacte, récupération du meilleur fichier valide signalée |
| T09 | D | Simuler disque plein, schéma futur puis deux fichiers illisibles | Alerte, aucune réécriture destructive, profil récupérable ou archivable |
| T10 | D+V | Tester G01 à 1,99 s, 2 s et 3,5 s sur cycles distincts, puis double toucher | Premier essai rejeté, deux succès, un seul M1 |
| T11 | A | Comparer Q01 par glissement maintenu et par délégation depuis deux profils neufs | L1 et Z2 identiques, temps et difficultés notés |
| T12 | A | Quitter G01 avant validation puis interrompre après crédit | Aucune récompense avant, exactement une après, poursuite possible |
| T13 | D+V | G02, se tromper au troisième brin, activer l'aide puis terminer | Deux premiers conservés, M2 unique, L2 accessible après interaction |
| T14 | D+V | G03, tester les huit orientations puis trois aides depuis l'état initial | Une seule configuration gagnante, M3 une fois |
| T15 | D+A | Finir en déléguant les trois activités, puis refaire en déplacement directionnel sur un autre profil | Deux choix finaux possibles, carnet et jeu libre accessibles en mode avion |
| T16 | D+V | Interrompre le dialogue final avant choix, reprendre et confirmer deux fois | Pas de choix implicite, une seule fin enregistrée, décor modifiable |
| T17 | D | Acheter les extras dès disponibilité, puis reconstituer le stock et finir | Tous les ouvrages accessibles, aucun solde négatif |
| T18 | D+V | Remplir puis échanger les parcelles, tester les passages et points d'intérêt | Aucun chevauchement ni point utile isolé, aucun nouveau débit |
| T19 | D+V | Simuler 24 min actives, une pause et 14 jours d'absence | Même heure après le cycle, l'absence ne change ni stock ni horloge |
| T20 | D+V | Jouer S01–S06 et E01–E08 sur états admissibles puis rejouer | Vignettes uniques, pas de répétition parmi les deux derniers événements |
| T21 | A | Son coupé, aides actives, jouer les trois activités puis contemplation | Aucune consigne exclusivement sonore, sortie sans déplacement |
| T22 | V+A | Tester les formats et tailles du §12, notamment le dialogue final | Les choix et actions restent lisibles et atteignables avec un doigt |
| T23 | A | Exporter après L2, importer sur profil de test puis proposer un fichier invalide | L2 retrouvée, import invalide refusé sans perte |
| T24 | V+A | Comparer captures avant/après et répéter le glissement maintenu derrière les toits | Aucune couture gênante, avatar visible, bâtiments distincts |
| T25 | A | Exécuter le protocole démarrage, fluidité, réponse et mémoire du §12 | Mesures archivées, seuils atteints ou révision documentée et validée |
| T26 | A | Exécuter les interruptions et la session longue du §12 | Aucun plantage, perte d'achat confirmé ou double récompense |
| T27 | A | Installer le build suivant par-dessus la version précédente signée avec le même profil | Profil lisible, progression intacte, migrations testées si nécessaires |
| T28 | A | Refaire Q01–Q03 par glissement et délégation en mode avion avec le build final hors éditeur | Générique, reprise libre et export réussis, aucun défaut bloquant |

## 15 — Livraison et limites

Pour reproduire le build, installer dans Unity Hub l'éditeur consigné en P00 avec Android Build Support, SDK, NDK et OpenJDK compatibles. Ouvrir le projet, restaurer les paquets verrouillés, exécuter les contrôles de contenu, EditMode et PlayMode. Sélectionner le profil Android, orientation portrait, architecture ARM64 validée, sortie APK, scènes Boot et World dans cet ordre. Pour la livraison, désactiver le mode développement, incrémenter le code de version et utiliser la clé personnelle conservée hors dépôt avec une copie de secours privée. Installer une première fois sur le téléphone de test, puis vérifier une mise à jour sans désinstallation. Exporter la sauvegarde avant toute opération susceptible de la supprimer.

La V1 est acceptée quand T01 à T28 sont verts sur les niveaux prévus, le jeu fonctionne en mode avion, les trois chapitres sont terminables sans exigence de rapidité ou de précision, aucune ressource temporaire importante ne subsiste et le guide de build permet de reproduire l'APK. Garder une liste de défauts mineurs et une sauvegarde de test après chaque chapitre. Aucune publication sur un magasin n'est prévue.

**Réserve après V1.** Jardinage interactif, cuisine, duel d'entraînement sans blessure, défense facultative contre des ombres, quatrième région enneigée, saisons et instruments supplémentaires. Choisir une seule extension à la fois en fonction des retours de jeu. Multijoueur, serveur, achats, IA en ligne et monde procédural infini sont hors périmètre.

## 16 — Première consigne pour Codex

> Lis SPEC.md et les consignes du dépôt. Commence uniquement par P00. Inspecte les fichiers existants et les outils installés. Écris la fiche du lot et ses tests avant l'implémentation. Crée un démarrage Android portrait hors ligne avec deux scènes et une preuve minimale de persistance. Documente les versions et les commandes réellement exécutées. Si Unity ou le téléphone est absent, prépare les parties vérifiables localement et indique précisément les validations restantes. N'annonce aucune réussite sur appareil sans preuve. Termine par les fichiers modifiés, les résultats de T01 et T02 et la prochaine tâche débloquée.

**Historique.** Révision 1.0, création du contrat initial. Aucun lot Unity n'est encore implémenté. Les contrôles de cohérence du kit portent uniquement sur les données de départ.
