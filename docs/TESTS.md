# Rapports de tests sur Meta Quest 3

Ce document rassemble les tests réalisés sur casque Meta Quest 3 entre le 11 novembre et le 7 décembre 2026 : ce qui fonctionnait, ce qui restait à améliorer et ce qui a été corrigé par la suite.

## Méthode

1. Réglages avant le build : Android, MainScene seule dans la liste des scènes, XR Simulator désactivé, certaines portes ouvertes au départ.
2. Build de l'APK avec Unity 6.3 (6000.3.28f1).
3. Installation sur le Meta Quest 3 avec Meta Quest Developer Hub.
4. Test au casque et repérage des erreurs.
5. Transmission des erreurs à l'équipe, puis nouveau build.

## Résumé

| Date | Build testé | Points à améliorer | Points positifs |
|---|---|---|---|
| 11 et 16/11 | Premiers builds (`EscapeLab_test`, `EscapeLab_greybox`) | 4 | 1 |
| 19 et 20/11 | Scènes de test de l'équipe | 7 | 3 |
| 26/11 | 3 versions | 2 | 1 |
| 29/11 | 3 versions | 6 | 3 |
| 05/12 | 3 versions | 7 | 4 |
| 06/12 | Branche `feature/minuteur-salles` (PR #32) | 5 | 4 |
| 07/12 | Versions de fin, puis build final | 6, tous corrigés dans le build final | 3 |

## 11 et 16 novembre : premiers builds

**À améliorer**
- Nausées et champ de vision gênant.
- Objets qui restent entre les contrôleurs.
- Certains murs sont traversés en appuyant sur une touche.
- Documentation du projet en anglais.

**Points positifs**
- Le jeu démarre sur le casque, même si l'application n'est pas terminée.

Le build du 16/11 a été publié en Release (`v0.1-greybox`).

## 19 et 20 novembre : scènes de test de l'équipe

**À améliorer**
- Le premier pas de l'escalier est absent.
- Les blocs A à D sont peu réalistes et manquent de profondeur de couloir.
- Le labo A-111 est absent.
- Le champ de vision se réduit pendant les déplacements.
- Pas de téléportation, seulement la rotation.
- Nausées, maux de tête, vertiges : déplacement très inconfortable, malaise après environ 10 minutes.
- Dans une des scènes, le personnage s'enfonce dans le sol. Cause trouvée : le XR Simulator était actif sur le casque.

**Points positifs**
- Le personnage est bien au sol dans la scène de référence.
- Les murs ne sont pas traversés.
- Les sauts fonctionnent.

## 26 novembre

**À améliorer**
- Scène à améliorer : il manque des détails.
- Locomotion à améliorer.

**Points positifs**
- Réduction des nausées.

## 29 novembre

**À améliorer**
- Le joueur peut tomber de l'étage.
- Le déplacement donne toujours des nausées.
- Les énigmes restent à faire.
- Les clés restent bloquées au sol.
- Le personnage apparaît derrière le tableau des règles du jeu (corrigé le 06/12).
- Absence de toux.

**Points positifs**
- Bonne scène et bonne interaction avec les objets.
- Utilisation de l'ordinateur très réussie.
- La respiration augmente au fil du temps.

## 5 décembre

**À améliorer**
- Le bouton « Recommencer » est absent.
- Les cartes d'ouverture des portes s'enfoncent dans le sol.
- La rotation est peu fluide et pas assez naturelle.
- Les stylos du tableau traversent le mur et se posent sur la table au lieu des supports.
- Le personnage ne tousse pas.
- La carte traverse la table.
- Le bruit des oiseaux est trop fort.

**Points positifs**
- La respiration augmente.
- La fin de partie est corrigée.
- Les bonnes cartes ouvrent les bonnes portes.
- Le bouton devient vert pour signaler une porte déverrouillée.

## 6 décembre

Test de la branche `feature/minuteur-salles` (PR #32), avec le XR Simulator désactivé et les portes du labo 2 et de la sortie ouvertes au départ.

| # | Point vérifié | Résultat | Observation |
|---|---|---|---|
| 1 | Départ : annonce « Hall d'entrée » et chrono à 3:00 | À corriger | N'apparaissent pas au début de la partie |
| 2 | Panneau des règles | OK | Lisible |
| 3 | Bandeaux et voyants rouges/verts | OK | Un point vert s'affiche aussi sur la porte entre le labo 1 et le labo 2 |
| 4 | Objets qui ne traversent plus les murs | À corriger | Les cartes lâchées traversent encore les murs |
| 5 | Chrono par salle (3:30 au labo 1) | À corriger | Le chrono démarre à 10 min dès l'entrée au labo 1 |
| 6 | Toux et criquets | Partiel | La respiration s'accélère, mais le personnage ne tousse pas |
| 7 | Rotation | Partiel | Expérience beaucoup plus fluide, mais le joystick vers le bas fait se retourner le personnage au lieu de le téléporter |
| 8 | Game Over | OK | « Échec : temps écoulé » et « Nouvelle partie » |

**Point positif supplémentaire**
- Le personnage apparaît maintenant devant le tableau des règles du jeu.

## 7 décembre

**À améliorer (corrigé dans le build final)**
1. Les clés traversent les murs et ne se posent pas sur les tables.
2. Les fioles traversent aussi les murs.
3. L'énigme du labo 1 n'ouvre pas la porte du labo 2.
4. Certaines fioles se superposent.
5. Un point vert est présent sur les portes.
6. La LED de sortie est verte au lieu de rouge.

**Points positifs**
- Les fioles sont bien cachées dans les salles.
- L'explosion du bâtiment en cas d'échec est bien réalisée.
- Le build final et la vidéo de présentation sont réalisés.

## Évolution du confort

- 19-20/11 : nausées, maux de tête et vertiges, déplacement très inconfortable.
- 26/11 : réduction des nausées.
- 29/11 : le déplacement donne encore des nausées.
- 06/12 : expérience beaucoup plus fluide.