# Architecture

Organisation technique d'Escape Lab VR : comment les scènes, le décor, les énigmes, les portes et le déroulement de la partie sont reliés.

## Vue d'ensemble

Le **GameManager** est le centre du jeu. Les énigmes, les portes, le minuteur et l'ambiance ne se connaissent pas entre eux : chacun signale ce qui se passe au GameManager, qui décide de la suite.

```mermaid
flowchart LR
    subgraph Joueur["Joueur (XR Origin, XR Interaction Toolkit)"]
        LOC["Locomotion<br/>marche, téléportation, rotation"]
        MAINS["Manettes<br/>saisie, gâchette"]
    end

    subgraph Enigmes["Énigmes (Jolin)"]
        E0["Carte porte A<br/>CardReader + Keycard"]
        E1["Carte du labo<br/>CardReader + Keycard"]
        E2["Fioles dans le bécher<br/>BecherEnigme + FioleId"]
        E3["Ordre des fioles<br/>OrdreFiolesEnigme + SocleFiole"]
    end

    GM{{"GameManager<br/>états de la partie<br/>temps par salle"}}

    subgraph Interface["Interface (Sarata)"]
        MIN["MinuteurJeu<br/>chrono + annonce de la salle"]
        MENU["MenuJeu / MenuPause<br/>RappelObjectifs"]
    end

    subgraph Environnement["Environnement et systèmes (Brunel)"]
        PORTES["ZoneDoor<br/>+ VoyantsPortes"]
        AMB["SequenceAmbiance<br/>explosion, gaz, alarme, évacuation"]
        FX["Audio spatial 3D<br/>+ HaptiqueManettes"]
    end

    FIN["FinalExplosion<br/>explosions de fin"]

    MAINS --> E0 & E1 & E2 & E3
    E0 -- "PuzzleSolved(0)" --> GM
    E1 -- "PuzzleSolved(1)" --> GM
    E2 -- "PuzzleSolved(2)" --> GM
    E3 -- "PuzzleSolved(3)" --> GM
    GM -- "Open()" --> PORTES
    PORTES -- "OnOpened (PorteLab2)" --> GM
    AMB -- "OnConfinement / OnEvacuationReussie" --> GM
    GM -- "temps de la salle" --> MIN
    MIN -- "OnTempsEcoule" --> GM
    GM -- "victoire / défaite" --> MENU
    GM -- "victoire / Game Over" --> FIN
    AMB --> FX
    PORTES --> FX
```

## Déroulement d'une partie

```mermaid
stateDiagram-v2
    [*] --> Hall: Début, 3 min
    Hall --> Labo1: Cartes A et labo → portes ouvertes
    Labo1 --> Labo2: 3 fioles versées dans le bécher → PorteLab2, 3 min 30
    Labo2 --> Dehors: 5 fioles dans le bon ordre → PorteSortie
    Dehors --> Victoire: Point de rassemblement atteint
    Hall --> GameOver: Temps écoulé
    Labo1 --> GameOver: Temps écoulé
    Labo2 --> GameOver: Temps écoulé
    Victoire --> [*]: Nouvelle partie / Quitter
    GameOver --> [*]: Nouvelle partie / Quitter
```

À l'entrée dans le labo 1 (`SequenceAmbiance.OnConfinement`), l'explosion libère le gaz et le temps du labo 1 (3:30) démarre.

## Énigmes et portes

| Numéro | Énigme | Scripts | Porte ouverte par le GameManager |
|---|---|---|---|
| 0 | Carte de la porte A | `CardReader`, `Keycard` | `PorteA` |
| 1 | Carte du labo | `CardReader`, `Keycard` | `PorteLabo` |
| 2 | Fioles versées dans le bécher | `BecherEnigme`, `FioleId`, `LiquideVersable` | `PorteLab2` |
| 3 | Ordre des fioles sur les socles | `OrdreFiolesEnigme`, `SocleFiole` | `PorteSortie` |

## Construction du décor

Le pavillon n'est pas modifié à la main : il est **généré par des scripts d'éditeur** (menu *Escape Lab*), ce qui évite les conflits Git sur les scènes.

```mermaid
flowchart LR
    B["GreyboxPavillonBuilder<br/>(menu Escape Lab)"] --> P["Greybox_Pavillon<br/>hall, corridor, labo 1, labo 2, extérieur"]
    B --> D["ZoneDoorPrefabBuilder<br/>prefabs ZoneDoor_Simple / Double"]
    B --> E["Énigmes du labo 1<br/>bécher, socle, fioles cachées"]
    B --> L["Lumière calculée (baked)<br/>Escape Lab → Calculer la lumière"]
    B -- "relie portes et énigmes" --> GM{{"GameManager"}}
```

| Étape | Action |
|---|---|
| 1 | **Escape Lab → Construire la greybox du pavillon** : décor, portes, énigmes du labo 1 ; les 4 portes et les énigmes sont reliées automatiquement au GameManager |
| 2 | **Ctrl + S** |
| 3 | **Escape Lab → Calculer la lumière**, puis **Ctrl + S** |

## Organisation des dossiers

```
Assets/_Project/
├── Editor/            GreyboxPavillonBuilder, ZoneDoorPrefabBuilder, ReglageEclairage…
├── Scripts/
│   ├── GameManager.cs, FinalExplosion.cs
│   ├── MinuteurJeu.cs, MenuJeu.cs, MenuPause.cs, RappelObjectifs.cs, RotationJoueur.cs
│   ├── PlacementDepart.cs, VoyantsPortes.cs, ObjetsSansChute.cs
│   ├── Enigmes/               CardReader, Keycard, BecherEnigme, FioleId, OrdreFiolesEnigme
│   └── Environnement/         ZoneDoor, SequenceAmbiance, AlarmeController, GazAmbiant, LiquideVersable,
│                              SocleFiole, HaptiqueManettes, SonsSynthetiques, objets du labo…
├── Prefabs/           ZoneDoor_Double, ZoneDoor_Simple, Enigmes/
├── Scenes/            MainScene (build) + Test/Test_<Nom> (une scène de test par membre)
└── Materials/, Art/Textures/, Audio/
Assets/Transfert_Sarata/   XR Origin du joueur et simulateur XR
```

## Captures d'écran (Meta Quest 3)

| | |
|---|---|
| ![Hall d'entrée](../captures/01_hall.jpg) Hall d'entrée, chrono de 3:00 | ![Carte sur le lecteur](../captures/02_carte_lecteur.jpg) Carte A posée sur le lecteur |
| ![Labo 1](../captures/03_labo1.jpg) Entrée au labo 1 : annonce « il te reste 3 min 30 s » | ![Fiole cachée](../captures/04_fiole_becher.jpg) Une fiole cachée dans le labo 1 |
| ![Verser une fiole](../captures/05_verser_fiole.jpg) Verser une fiole dans le grand bécher | ![Labo 2](../captures/06_labo2_socles.jpg) Labo 2 : les fioles sur les socles, d'après le tableau |
| ![Victoire](../captures/08_victoire.jpg) Victoire au point de rassemblement | |
