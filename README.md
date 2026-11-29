# Escape Lab VR — Évasion d'un laboratoire scientifique

Projet d'équipe du cours **INFO 4900 — Sujets avancés en informatique** (Université de Moncton, automne 2026, thème : réalité virtuelle et technologies immersives).
Application de réalité virtuelle développée avec **Unity 6.3 LTS** pour le **Meta Quest 3**.

> 📌 Avant de contribuer, lisez le [guide Git de l'équipe](CONTRIBUTING.md).

**Remise :** vendredi 4 décembre 2026 · **Présentation :** mardi 8 décembre 2026

---

## Membres et responsabilités

| Rôle | Membre | Responsabilités principales |
|---|---|---|
| Gestion de projet et intégration | Allan | Organisation, dépôt GitHub, réunions, intégration des parties, GameManager |
| Interactions VR | Jolin | Énigmes et interactions avec les objets |
| Locomotion, ergonomie et interface | Sarata | Déplacement, minuteur, menu, rappel des objectifs |
| Environnement et systèmes | Brunel | Pavillon, laboratoire, portes, ambiance et sons |
| Tests, build et performance | Oumar | Builds sur le casque, tests, performance |

## Objectif

Le joueur doit s'échapper d'un bâtiment de laboratoire envahi par un gaz, en résolvant des énigmes de difficulté progressive avant la fin du temps imparti.

## Scénario d'utilisation

Le joueur se rend au laboratoire du bâtiment pour faire des expériences. Soudain, une expérience tourne mal : une explosion libère un gaz qui se répand progressivement dans le bâtiment. **Sa mission : s'échapper en résolvant des énigmes dans le temps imparti.**

| Salle | Lieu | Minuteur | Objectif |
|---|---|---|---|
| 1 | Accueil du bâtiment | 1 minute, propre à cette salle | Débloquer la porte qui mène au laboratoire |
| 2 | Laboratoire | Environ 9 minutes, partagé avec la salle 3 | Trouver les indices pour débloquer la porte vers la salle 3 |
| 3 | *À définir* | Même minuteur que la salle 2 | Dernière énigme et dernière mécanique pour sortir du bâtiment |

- **Victoire :** le joueur sort du bâtiment avant la fin du temps.
- **Game Over :** le temps est écoulé.

Le détail des énigmes est en cours de rédaction (document « Scénario et énigmes »). Le plan du décor est décrit dans [`docs/environnement/plan-laboratoire.md`](docs/environnement/plan-laboratoire.md).

## Fonctionnalités

| Fonctionnalité | État | Détails |
|---|---|---|
| Environnement immersif | ✅ En place | Pavillon à l'échelle réelle (hall, corridor, laboratoire A-111, extérieur), généré par un script d'éditeur |
| Locomotion | 🟡 En place, à corriger | Téléportation (XR Interaction Toolkit) ; problème de saut vers le plafond à corriger |
| Interactions VR | 🟡 En cours | Objets du décor (tiroirs, liquides à verser, ordinateur, extincteur…) ; énigmes en cours de réalisation |
| Retours utilisateur | 🟡 En cours | Sons et voyants des portes, alarme, gyrophares ; retours des énigmes à ajouter |
| Interface immersive | 🟡 En cours | Minuteur, menu « Nouvelle partie », rappel des objectifs |
| Gestion des états | 🟡 En cours d'intégration | GameManager : démarrage, progression, fin proche, victoire, Game Over, nouvelle partie (PR #10) |
| Temps et score | 🟡 En cours | Compte à rebours ; affichage du temps final à la victoire |
| Fonctionnalité avancée | ❓ À confirmer | Audio spatial ou physique des liquides |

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
2. Installer **Git** et **Git LFS** (les textures et les sons sont stockés avec Git LFS).
3. Cloner le dépôt :
   ```bash
   git clone https://github.com/escape-lab-vr/escape-room-vr.git
   cd escape-room-vr
   git lfs pull
   ```
4. Dans Unity Hub : **Add** → **Add project from disk** → choisir le dossier cloné.
5. Pour voir le décor dans une scène de test : menu **Escape Lab → Construire la greybox du pavillon**.

## Build sur le Quest 3

**Prérequis :** casque en **mode développeur** (application Meta Horizon, compte membre d'une organisation Meta développeur), câble **USB-C de données**, débogage USB autorisé dans le casque.

1. **File → Build Profiles** : vérifier que **Android** est la plateforme active.
2. **Scene List** : `MainScene` doit être la seule scène cochée. Pour tester une scène de test, la changer **en local seulement**, sans la committer.
3. **Run Device** : cliquer sur **Refresh** et choisir le Quest 3.
4. Lancer :
   - **Build And Run** : Unity crée l'APK, l'installe et le lance sur le casque ;
   - ou **Build**, puis installer l'APK avec **SideQuest** (*Install APK from folder*).
5. Dans le casque : **Bibliothèque d'applications → Sources inconnues → escape-room-vr**.

## Architecture

```
Assets/_Project/
├── Editor/            Script de génération du pavillon (menu « Escape Lab »)
├── Scripts/
│   ├── GameManager.cs         Déroulement de la partie (PR #10)
│   ├── MinuteurJeu.cs         Compte à rebours
│   ├── MenuJeu.cs             Nouvelle partie
│   ├── RappelObjectifs.cs     Rappel périodique des objectifs
│   └── Environnement/         Portes, ambiance, alarme, fuite de gaz, objets du labo
├── Prefabs/           ZoneDoor_Double, ZoneDoor_Simple
├── Scenes/            MainScene (scène du build) + Test/Test_<Nom> (une par membre)
├── Materials/, Art/, Audio/
└── Settings/
```

**Fonctionnement de la partie :** chaque partie se signale au **GameManager**, qui décide de la suite.

| Événement | Source | Réaction du GameManager |
|---|---|---|
| Entrée dans le labo | `SequenceAmbiance.OnConfinement` | Démarre le minuteur |
| Énigme réussie | Énigme → `GameManager.PuzzleSolved(numéro)` | Ouvre la porte associée (`ZoneDoor.Open()`) |
| Dernière minute | `MinuteurJeu.TempsRestant` | `AlarmeController.FinProche()` |
| Point de rassemblement atteint | `SequenceAmbiance.OnEvacuationReussie` | Victoire : arrête le minuteur, affiche le temps |
| Temps écoulé | `MinuteurJeu.OnTempsEcoule` | Game Over : `SequenceAmbiance.Decontamination()` |

Détails des branchements : [`docs/environnement/integration.md`](docs/environnement/integration.md). Schéma : [`docs/architecture/`](docs/architecture/) *(à compléter)*.

## Choix techniques importants

- **Unity 6.3 LTS et OpenXR** : version LTS stable, compatible avec le Quest 3 ; OpenXR plutôt qu'un SDK propriétaire.
- **XR Interaction Toolkit** : composants standards pour la téléportation et la saisie d'objets.
- **Échelle réelle** : 1 unité Unity = 1 mètre, indispensable en VR.
- **Décor généré par script** : le pavillon est reconstruit à l'identique dans chaque scène de test, ce qui évite les conflits sur les scènes.
- **Une scène de test par membre** : chacun travaille dans `Test_<Nom>` ; seule l'intégration touche `MainScene`.
- **GameManager central** : les énigmes, les portes et le minuteur ne se connaissent pas entre eux, ce qui limite les dépendances.
- **Git** : une branche par tâche, pull requests vers `main` protégée, Git LFS pour les fichiers lourds, fusion des scènes Unity avec UnityYAMLMerge.

## Limitations connues

*À mettre à jour avant la remise.*

- `MainScene` n'est pas encore assemblée : le jeu complet se teste pour l'instant dans les scènes de test.
- Le joueur peut se cogner au plafond lors des sauts (à corriger).
- Le volume de l'alarme reste fort pendant toute la partie (à baisser après le début).
- La salle 3 et la dernière énigme ne sont pas encore définies.
- Avertissements Unity sans conséquence : Burst bloqué par Windows (Smart App Control), réimport de `OpenXRPackageSettings.asset`.

## Traçabilité

- Traces de réunions : [`docs/reunions/`](docs/reunions/)
- Plan du décor et guide d'intégration : [`docs/environnement/`](docs/environnement/)
- Historique des pull requests et revues : onglet **Pull requests**
- Tâches et jalons : onglets **Issues** et **Projects** du dépôt

## Crédits et licences

| Ressource | Source | Licence |
|---|---|---|
| Modèle VR (VR Template), XR Interaction Toolkit et ses exemples | Unity Technologies | Unity Companion License |
| Polices TextMesh Pro (Liberation Sans) | Unity / Liberation Fonts | SIL Open Font License |
| *À compléter : modèles, textures, sons externes* | *—* | *—* |

## Utilisation de l'IA générative

| Date | Outil | Objectif | Vérification ou adaptation |
|---|---|---|---|
| Nov. 2026 | Claude (Anthropic) | Script de génération du pavillon, textures et sons provisoires (Brunel) | Relu et testé par Brunel dans `Test_Brunel` |
| Nov. 2026 | Claude (Anthropic) | GameManager et ajouts au minuteur (Allan) | Relu et testé par Allan dans `Test_Allan` ; relu par Brunel (PR #10) |
| *À compléter* | *—* | *—* | *—* |
