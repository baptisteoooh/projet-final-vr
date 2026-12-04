# À lire puis supprimer — modifications de la branche `meubles`

> Fichier de passation écrit par Thomas pour Baptiste. Il résume tout ce qui a changé côté décor,
> textures et éclairage, et pourquoi. **Une fois lu, supprime-le** (`git rm A_LIRE_PUIS_SUPPRIMER.md`, commit, push).

## 1. Ce que tu dois faire en premier

1. Sauvegarder / fermer Unity.
2. Sur ta branche : `git checkout structure`, `git pull`, puis `git merge main`.
   - La branche `structure` contient deux commits faits par Thomas **avec ton accord** (voir section 4).
     Sans `git pull`, tu aurais un conflit sur `Structure.prefab`.
3. Rouvrir Unity : il réimporte les textures et les meubles (une ou deux minutes).

## 2. Répartition (inchangée)

| Qui | Dossier | Scène de travail |
|---|---|---|
| Baptiste | `Assets/Structure/` | `Assets/Structure/Scenes/Structure.unity` |
| Thomas | `Assets/Meubles/` + matériaux `Assets/Commun/Materials/Surfaces/` | `Assets/Meubles/Scenes/Meubles_Test.unity` |
| Les deux (fin) | `Assets/Scenes/` | `Assets/Scenes/Main.unity` (**pas encore assemblée**) |

## 3. Textures des surfaces (dossier `Assets/Commun/`)

Les noms et emplacements des 5 matériaux de surface **n'ont pas changé** (`PapierPeint`, `Moquette`,
`DallesPlafond`, `Neon`, `NeonEteint`), donc ta structure les utilise automatiquement.

| Matériau | Texture | Réglages |
|---|---|---|
| `PapierPeint` | ambientCG **Wallpaper001A** (couleur + normal map) | teinte jaune (0.86, 0.76, 0.42), tiling 1 (1 répétition par mètre, grâce à tes UV en mètres) |
| `Moquette` | ambientCG **Carpet011** | teinte (1, 0.9, 0.7), tiling 1 |
| `DallesPlafond` | ambientCG **OfficeCeiling001** (6 × 6 dalles par image) | tiling 1/3,6 et décalage Y 0,0833 → dalles de 60 cm alignées sur les néons (chaque néon couvre exactement 1 × 2 dalles) |
| `Neon` / `NeonEteint` | textures simples faites par nous (`Neon_Couleur`, `Neon_Emission`) | émission de `Neon` baissée à 1,4 (au lieu de 2,2) pour une ambiance plus sombre |

- ambientCG = licence **CC0** (libre, sans obligation de citer). Sources détaillées : `Assets/Commun/Textures/Sources.txt`.
- Pourquoi : on voulait des textures réalistes, libres de droits et dont on peut citer la source.
- Les fichiers gardent leur nom d'origine (`Carpet011_1K-JPG_Color.jpg`…) pour retrouver la source facilement.
- Version 1K pour rester léger sur le Quest.

## 4. Éclairage et néons (dans TON dossier, fait avec ton accord)

Deux commits sur la branche `structure`, déjà fusionnés dans `main` / `meubles` :

1. **`627728d` — ambiance plus sombre** (pour une ambiance plus pesante)
   - `Structure.prefab` : les 25 lumières du plafond passent de 2,6 à **1,5**.
   - Couloir du capitaine (cul-de-sac nord-est, x 27,5 → 30, z 21 → 30) : `Lumiere_4_4` à **0,35**,
     `Lumiere_4_3` à **0,9**, néons `Neon_9_8` et `Neon_9_9` passés en `NeonEteint`.
   - `Structure.unity` : lumière ambiante (0.30, 0.27, 0.17), brouillard couleur (0.22, 0.20, 0.12), densité **0.045**.
2. **`8d16482` — plus de grésillement**
   - Les deux zones qui grésillaient (`Lumiere_1_0` et `Lumiere_4_2`) sont maintenant **simplement éteintes** :
     leurs néons en `NeonEteint`, leur lumière à **0,3**.
   - Le script `NeonGresillant` a été **supprimé** (plus utilisé nulle part). Pourquoi : rester sur un projet
     simple, niveau débutant ; quelques zones éteintes suffisent pour l'ambiance.

## 5. Décor (dossier `Assets/Meubles/`)

Tout le décor est regroupé dans **un seul prefab : `Assets/Meubles/Prefabs/DecorBackrooms.prefab`**,
en coordonnées monde, à poser en **(0, 0, 0)** dans `Main.unity`. Il contient :

| Groupe | Contenu |
|---|---|
| `Chaises` | 16 chaises (dont 3 renversées) |
| `ChaisesAttrapables` | 3 chaises qu'on peut attraper en VR (Rigidbody + XR Grab Interactable) |
| `ChaisesBuguees` | 7 chaises coincées dans un mur, le sol, le plafond ou un pilier (sans collisions, script `Glitch`) |
| `Piles` | 2 piles de 9 chaises (une contre le mur sud de la grande salle, une au milieu) |
| `Lampadaires` | 3 lampadaires allumés (bout du long couloir, salle à piliers, grande salle) |
| `Taches` | 19 taches d'humidité (murs et plafond) |
| `Personnages` | le capitaine Clarks |

### Meubles : ressources du cours *Create with VR* (VR Development Pathway)
- Copiés depuis la `_Course Library` du VR Room Project dans `Assets/Meubles/Pathway/` :
  chaise `Chair_Rustic_LightBrown`, lampadaire `Lamp_Floor_Square`, leur matériau `Material_Main`
  et la texture `InteriorColourSwatch.png`. Leurs identifiants Unity d'origine sont conservés.
- Nos prefabs les englobent : `ChaiseBois` (décor fixe), `ChaiseBoisAttrapable` (variante attrapable),
  `ChaiseBuguee`, `PileDeChaises`, `PileDeChaises2`, `Lampadaire` (modèle du cours + une Point Light
  chaude dans l'abat-jour, le modèle d'origine n'en a pas).
- Pourquoi : utiliser les meubles vus pendant le pathway plutôt que de les modéliser.
- Les piles ont été posées par simulation physique dans l'éditeur (chaises lâchées les unes sur les
  autres), puis figées : ce sont des chaises fixes, pas des objets physiques.
- **Retirés** (pas d'équivalent dans le cours) : gouvernails, portes, prises électriques, cartons.
  Les anciens modèles, matériaux et textures correspondants ont été supprimés.

### Taches d'humidité
- `TacheHumidite.prefab` : une image de tache avec transparence (`TacheHumidite.png`) sur un plan,
  matériau URP en mode *Transparent*. Dupliquée avec des tailles et rotations différentes.

### Capitaine Clarks
- Image découpée (`CapitaineClarks.png`, fournie par Thomas) sur un plan de 2,55 m de haut
  (plafond à 2,70 m), au fond du cul-de-sac nord-est (x 28,75 ; z 29,2), dans la pénombre.
- Script `FaceAuJoueur` : le plan tourne autour de l'axe vertical pour toujours faire face à la
  caméra, on ne voit donc jamais qu'il est en 2D.

## 6. Scripts du dossier `Assets/Meubles/Scripts/`

| Script | Rôle |
|---|---|
| `Glitch.cs` | fait trembler les chaises buguées quelques fractions de seconde, à intervalles aléatoires |
| `FaceAuJoueur.cs` | oriente le capitaine vers la caméra (rotation sur Y uniquement) |
| `JoueurClavierSouris.cs` | **test uniquement** : joueur ZQSD + souris, désactive le rig VR au lancement |

## 7. Scène de test `Meubles_Test.unity`

- Contient : `Structure.prefab`, `DecorBackrooms.prefab`, le `VR Setup` et l'objet
  `JoueurTest (clavier souris)`.
- Pour tester sans casque : Play, clic dans la vue Game, ZQSD + souris.
- Pour tester en VR / simulateur : décocher `JoueurTest (clavier souris)`.
- Ce joueur clavier n'existe **que** dans cette scène : il ne doit pas aller dans `Main.unity`.

## 8. Assemblage de `Main.unity` (à faire, une seule personne)

1. Ouvrir `Assets/Scenes/Main.unity`.
2. Poser `Assets/Structure/Prefabs/Structure.prefab` en (0, 0, 0).
3. Poser `Assets/Meubles/Prefabs/DecorBackrooms.prefab` en (0, 0, 0).
4. Garder / poser `Assets/Commun/Prefabs/VR Setup.prefab` au point de départ : (0,8 ; 0 ; 13,5),
   rotation Y = 90 (regard vers l'est dans le long couloir).
5. Window > Rendering > Lighting > Environment : Ambient Mode *Color* (0.30, 0.27, 0.17) ;
   Fog activé, *Exponential*, couleur (0.22, 0.20, 0.12), densité 0.045 ; pas de skybox.
6. Supprimer la Directional Light par défaut si elle existe (tout l'éclairage vient des néons).
7. **Ne pas** ajouter `JoueurTest (clavier souris)`.

## 9. À savoir

- `Assets/Settings/Mobile_RPAsset.asset` et `ProjectSettings/URPProjectSettings.asset` apparaissent souvent
  « modifiés » : c'est Unity qui les met à jour tout seul. On ne les a pas commités.
- Project Validation (XR) : il reste « Run In Background » à corriger (bouton Fix, réglage commun) et
  TMP Essentials à importer (Window > TextMeshPro > Import TMP Essential Resources). Les deux alertes
  « [Optional] » d'OpenXR peuvent être ignorées.
