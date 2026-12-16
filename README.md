# Escape Lab VR — Évasion d'un laboratoire scientifique

Projet d'équipe du cours **INFO 4900 — Sujets avancés en informatique** (Université de Moncton, automne 2026, thème : réalité virtuelle et technologies immersives).
Application de réalité virtuelle développée avec **Unity 6.3 LTS** pour le **Meta Quest 3**.

> 📌 Avant de contribuer, lisez le [guide Git de l'équipe](CONTRIBUTING.md).

**Présentation et compétition VR :** mardi 8 décembre 2026

**🎬 Vidéo de démonstration (Meta Quest 3, 2 min 25) :** [EscapeLab_VR_demo.mp4](https://github.com/escape-lab-vr/escape-room-vr/releases/download/v1.0/EscapeLab_VR_demo.mp4) · **📦 Build final :** [release v1.0](https://github.com/escape-lab-vr/escape-room-vr/releases/tag/v1.0) (APK + vidéo)

---

## Membres et responsabilités

| Rôle | Membre | Responsabilités principales |
|---|---|---|
| Gestion de projet et intégration | Allan Rakotozafy Jameson | Organisation, dépôt GitHub, réunions, intégration dans `MainScene`, GameManager, minuteur par salle |
| Interactions VR | Jolin Guérette | Énigmes : cartes d'accès, bécher et fioles du labo 1, ordre des fioles du labo 2 |
| Locomotion, ergonomie et interface | Sarata Ibrahim Traoré | Déplacement, rotation, minuteur, menus (nouvelle partie, pause), rappel des objectifs |
| Environnement et systèmes | Bertrand Brunel Remesha | Pavillon généré par script, laboratoires, portes, ambiance, sons, gaz, lumière |
| Tests, build et performance | Oumar Leyti Ndiaye | Builds sur le casque, tests au casque, performance |

## Objectif

Le joueur doit s'échapper d'un pavillon universitaire envahi par un gaz toxique, en résolvant des énigmes de difficulté progressive avant la fin du temps de chaque salle.

## Scénario

Le joueur arrive au pavillon pour faire des expériences au laboratoire. À son entrée dans le labo 1, une expérience tourne mal : une explosion libère un gaz qui se répand dans le bâtiment. **Sa mission : sortir du bâtiment avant la fin du temps, en résolvant les énigmes de chaque salle.**

| Salle | Temps | Énigme | Ce qui s'ouvre |
|---|---|---|---|
| Hall d'entrée | 3 min | Trouver la bonne **carte d'accès** et la passer sur le lecteur | Porte A, puis porte du labo 1 (carte du labo) |
| Labo 1 (A-111) | 3 min 30, à partir de l'entrée dans le labo | Retrouver les **3 fioles cachées** dans le labo et verser les bonnes dans le **grand bécher** | `PorteLab2` vers le labo 2 |
| Labo 2 | 3 min 30, à partir de l'ouverture de `PorteLab2` | Poser les **5 fioles** sur les socles dans le **bon ordre**, d'après le tableau des consignes | `PorteSortie`, la sortie de secours |
| Dehors | — | Rejoindre le **point de rassemblement** | Victoire |

- **Victoire :** le joueur atteint le point de rassemblement. Les pompiers et l'ambulance arrivent, le minuteur s'arrête et le temps final s'affiche.
- **Game Over :** le temps d'une salle est écoulé. Un voile blanc de décontamination recouvre la vue, puis le menu propose une nouvelle partie.
- **Erreur dans le labo 2 :** si l'ordre des fioles est faux, les anneaux des socles clignotent en rouge avec un son d'erreur, et le joueur recommence.

Les règles affichées dans le jeu sont dans [`docs/jeu/regles-du-jeu.md`](docs/jeu/regles-du-jeu.md), et le plan du décor dans [`docs/environnement/plan-laboratoire.md`](docs/environnement/plan-laboratoire.md).

## Fonctionnalités

| Fonctionnalité | Détails |
|---|---|
| Environnement immersif | Pavillon à l'échelle réelle (entrée, hall sur 3 niveaux, corridor, labo 1, labo 2, extérieur), généré par un script d'éditeur ; lumière calculée (baked) ; explosion et gaz qui s'épaissit avec le temps |
| Locomotion | Déplacement continu, rotation et téléportation (XR Interaction Toolkit) ; saut limité à 45 cm ; sécurité anti-chute |
| Interactions VR | Saisie d'objets, liquides qu'on verse d'un récipient à l'autre, socles qui aimantent les fioles, tiroirs et armoires, ordinateur, extincteur, robinet |
| Énigmes | 4 étapes : carte de la porte A, carte du labo, fioles à verser dans le bécher, ordre des fioles sur les socles |
| Retours utilisateur | Sons des portes et des énigmes, voyants rouge puis vert au-dessus des portes, vibrations des manettes, alarme, toux du joueur quand le gaz est épais |
| Interface immersive | Minuteur et nom de la salle, annonce du temps à chaque nouvelle salle, panneau des règles, rappel des objectifs, menus nouvelle partie et pause |
| Gestion des états | GameManager : démarrage, temps par salle, progression des énigmes, fin proche, victoire, Game Over, nouvelle partie |
| Temps et score | Un compte à rebours par salle ; temps final affiché à la victoire |
| Fonctionnalités avancées | **Audio spatial 3D** (alarme, gaz, hotte, explosion, sirène des pompiers, sons d'erreur des énigmes) et **retour haptique** (vibrations des manettes à l'explosion, aux portes et aux énigmes) |

## Commandes (manettes du Meta Quest 3)

| Action | Commande |
|---|---|
| Avancer | Joystick gauche |
| Tourner, se téléporter | Joystick droit |
| Attraper un objet | Bouton de prise (grip) |
| Utiliser un objet, appuyer sur un bouton | Gâchette |
| Verser un liquide | Attraper la fiole et la pencher au-dessus du récipient |
| Sauter | Bouton A |

## Configuration technique

| Élément | Valeur |
|---|---|
| Version de Unity | **6000.3.28f1** (Unity 6.3 LTS) |
| Plateforme cible | Meta Quest 3 (Android, ARM64, IL2CPP) |
| Rendu | Universal Render Pipeline 17.3.0 |
| XR Interaction Toolkit | 3.5.1 |
| OpenXR | 1.17.1, avec Unity OpenXR: Meta 2.5.1 (groupe de fonctionnalités Meta Quest) |
| XR Plug-in Management | 4.6.1 |
| XR Hands | 1.8.1 |
| Input System | 1.20.1 |
| Modèle de départ | Modèle VR de Unity (VR Template) |

## Ouvrir le projet

1. Installer **Unity Hub**, puis **Unity 6000.3.28f1** avec le module **Android Build Support** (OpenJDK, Android SDK et NDK inclus).
2. Installer **Git** et **Git LFS** (textures, sons et lumière calculée sont stockés avec Git LFS).
3. Cloner le dépôt :
   ```bash
   git clone https://github.com/escape-lab-vr/escape-room-vr.git
   cd escape-room-vr
   git lfs pull
   ```
4. Dans Unity Hub : **Add** → **Add project from disk** → choisir le dossier cloné.
5. Ouvrir `Assets/_Project/Scenes/MainScene` et lancer **Play**. Sans casque, le **XR Interaction Simulator** permet de tester au clavier et à la souris.

**Après une modification du décor** (réservé à l'intégration) : menu **Escape Lab → Construire la greybox du pavillon**, Ctrl+S, puis **Escape Lab → Calculer la lumière**, Ctrl+S. Le builder reconstruit aussi les énigmes et les relie au GameManager.

## Build et installation sur le Quest 3

**Prérequis :** casque en **mode développeur** (application Meta Horizon, compte membre d'une organisation Meta développeur), câble **USB-C de données**, débogage USB autorisé dans le casque.

1. **File → Build Profiles** : vérifier que **Android** est la plateforme active.
2. **Scene List** : `MainScene` doit être la seule scène cochée.
3. **Run Device** : cliquer sur **Refresh** et choisir le Quest 3.
4. Lancer :
   - **Build And Run** : Unity crée l'APK, l'installe et le lance sur le casque ;
   - ou **Build**, puis installer l'APK avec **SideQuest** (*Install APK from folder*) ou `adb install -r escape-lab-vr.apk`.
5. Dans le casque : **Bibliothèque d'applications → Sources inconnues → escape-room-vr**.

L'APK de la version finale (`EscapeLab_v1.0.apk`) est joint à la [**release v1.0**](https://github.com/escape-lab-vr/escape-room-vr/releases/tag/v1.0), avec la vidéo de démonstration.

## Architecture

```
Assets/_Project/
├── Editor/            Génération du pavillon (menu « Escape Lab »)
├── Scripts/
│   ├── GameManager.cs         Déroulement de la partie et temps par salle
│   ├── MinuteurJeu.cs         Compte à rebours et annonce de la salle
│   ├── MenuJeu.cs, MenuPause.cs, RappelObjectifs.cs, RotationJoueur.cs
│   ├── PlacementDepart.cs, VoyantsPortes.cs, ObjetsSansChute.cs
│   ├── Enigmes/               Cartes d'accès, bécher et fioles, ordre des fioles
│   └── Environnement/         Portes, ambiance, gaz, liquides, socles, sons…
├── Prefabs/           ZoneDoor_Double, ZoneDoor_Simple, Enigmes/
├── Scenes/            MainScene (build) + Test/Test_<Nom> (une par membre)
├── Materials/, Art/Textures/, Audio/
└── Settings/
Assets/Transfert_Sarata/   XR Origin du joueur et simulateur XR
```

**Fonctionnement de la partie :** chaque partie se signale au **GameManager**, qui décide de la suite. Les énigmes, les portes et le minuteur ne se connaissent pas entre eux.

| Événement | Source | Réaction du GameManager |
|---|---|---|
| Début de la partie | `GameManager.Start` | Lance le temps du hall (3 min) |
| Entrée dans le labo 1 | `SequenceAmbiance.OnConfinement` | Explosion, gaz, temps du labo 1 (3 min 30) |
| Énigme réussie | Énigme → `GameManager.PuzzleSolved(numéro)` | Ouvre la porte associée (`ZoneDoor.Open()`) |
| Ouverture de `PorteLab2` | `ZoneDoor` | Temps du labo 2 (3 min 30) |
| Dernière minute | `MinuteurJeu` | `AlarmeController.FinProche()` |
| Point de rassemblement atteint | `SequenceAmbiance.OnEvacuationReussie` | Victoire : arrête le minuteur, affiche le temps |
| Temps d'une salle écoulé | `MinuteurJeu` | Game Over : décontamination, menu de fin |

| Numéro | Énigme | Script (Jolin) | Porte ouverte |
|---|---|---|---|
| 0 | Carte de la porte A | `CardReader`, `Keycard` | `PorteA` |
| 1 | Carte du labo | `CardReader`, `Keycard` | `PorteLabo` |
| 2 | Fioles versées dans le bécher | `BecherEnigme`, `FioleId` | `PorteLab2` |
| 3 | Ordre des fioles sur les socles | `OrdreFiolesEnigme`, `SocleFiole` | `PorteSortie` |

Détails des branchements : [`docs/environnement/integration.md`](docs/environnement/integration.md).

**Schéma d'architecture :** [`docs/architecture/README.md`](docs/architecture/README.md).

## Choix techniques importants

- **Unity 6.3 LTS et OpenXR** : version LTS stable, compatible avec le Quest 3 ; OpenXR plutôt qu'un SDK propriétaire.
- **XR Interaction Toolkit** : composants standards pour la téléportation, la saisie d'objets et les socles.
- **Échelle réelle** : 1 unité Unity = 1 mètre, indispensable en VR.
- **Décor généré par script** : le pavillon est reconstruit à l'identique dans chaque scène, ce qui évite les conflits sur les scènes ; le builder recrée aussi les énigmes et les relie au GameManager.
- **Lumière calculée (baked)** : l'éclairage est précalculé pour garder une bonne fluidité sur le Quest 3.
- **Collision continue** sur les objets attrapables : ils se posent sur les tables et les comptoirs même lâchés vite.
- **Une scène de test par membre** : chacun travaille dans `Test_<Nom>` ; seule l'intégration touche `MainScene`.
- **GameManager central** : les énigmes, les portes et le minuteur ne se connaissent pas entre eux, ce qui limite les dépendances.
- **Git** : une branche par tâche, pull requests vers `main` protégée, Git LFS pour les fichiers lourds, fusion des scènes Unity avec UnityYAMLMerge.

## Tests

- Tests au casque en équipe : 4 séances, la dernière le 7 décembre 2026 sur la version finale.
- Historique détaillé de chaque test (points à améliorer, points positifs, évolution du confort) : [`docs/TESTS.md`](docs/TESTS.md).
- Points vérifiés : temps de chaque salle, ouverture de chaque porte, objets posés sur les comptoirs, fioles et socles, retours sonores et vibrations, victoire et Game Over.
- Les bogues trouvés ont été corrigés par pull request (par exemple : fioles qui traversaient les comptoirs, bécher invisible, porte du labo 2 qui ne s'ouvrait pas).

## Limitations connues

- Le gaz et la lumière ne sont corrects dans le build que si le pavillon a été reconstruit dans `MainScene` (menu Escape Lab), puis la lumière recalculée.
- Après une reconstruction du pavillon, la scène doit être recommittée : la scène est lourde (environ 800 000 lignes), ce qui rend ses fusions lentes.
- Les prefabs `Enigme2_Becher` et `Enigme_Fiole_*` ne sont plus utilisés dans `MainScene` : le bécher et les fioles du labo 1 sont construits par le builder.
- Avertissements Unity sans conséquence : Burst bloqué par Windows (Smart App Control), réimport de `OpenXRPackageSettings.asset`, `ZoneDoor.animation` qui masque un membre hérité.

## Traçabilité

- Réunions, décisions, jalons et suivi des tests : [**Journal du projet sur Notion**](https://brook-legend-171.notion.site/Escape-Lab-VR-Journal-du-projet-INFO-4900-4380c3dc1978819a9dc7f68987d566ee)
- Traces de réunions : [`docs/reunions/`](docs/reunions/)
- Historique des tests sur Meta Quest 3 : [`docs/TESTS.md`](docs/TESTS.md)
- Plan du décor et guide d'intégration : [`docs/environnement/`](docs/environnement/)
- Règles du jeu : [`docs/jeu/regles-du-jeu.md`](docs/jeu/regles-du-jeu.md)
- Historique des pull requests et revues : onglet **Pull requests**

## Crédits et licences

| Ressource | Source | Licence |
|---|---|---|
| Modèle VR (VR Template), XR Interaction Toolkit et ses exemples | Unity Technologies | Unity Companion License |
| Polices TextMesh Pro (Liberation Sans) | Unity / Liberation Fonts | SIL Open Font License |
| Toux du joueur (`Toux_1` à `Toux_3`) | Pixabay, freesound_community, sons n° 46034 et 103754 | Licence Pixabay |
| Voix des annonces de confinement et d'évacuation | Piper TTS, voix française « siwis » | CC BY 4.0 |
| Textures du décor, autres sons (alarme, portes, gaz, explosion, sirènes…) | Générés par code par l'équipe | — |

## Utilisation de l'IA générative

- **Allan :** Claude (Anthropic) m'a aidé à corriger le GameManager et les scripts d'intégration (voyants des portes, placement du joueur), à corriger le builder pendant l'intégration. Tout a été relu, testé dans l'éditeur et au casque, et revu en pull request.
- **Brunel :** Claude (Anthropic) m'a aidé à écrire, corriger et améliorer le code de l'environnement et des systèmes.
- **Jolin :** J'ai utilisé Claude pour la compréhension de Unity et les scripts C#.
- **Sarata :** J’ai utilisé Chatgpt pour m’aider à configurer les déplacements en VR dans Unity, notamment la marche au joystick, la téléportation et la rotation par à-coups, ainsi qu’à résoudre les problèmes rencontrés pendant les essais. Je l’ai aussi utilisé pour améliorer la lisibilité du minuteur et mieux comprendre la logique des scripts MinuteurJeu.cs, MenuPause.cs , qui interviennent dans le compte à rebours, le menu pause et les écrans de fin de partie.
- **Oumar :** Claude  m'a aidé à diagnostiquer deux problèmes : le joueur qui s'enfonçait dans le sol sur le casque (cause : XR Simulator actif, confirmée par mes tests) et les conflits Git qui bloquaient la mise à jour de ma branche.Il m'a aussi guidé pour configurer le build Android de Unity pour le Quest 3 (IL2CPP, ARM64, OpenXR, liste des scènes) et pour activer l'affichage d'OVR Metrics Tool dans le casque.
