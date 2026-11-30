# PLAN — Backrooms (niveau jaune) en VR

Document de référence de l'équipe. **À lire avant de commencer, à mettre à jour quand une décision change.**

## Le concept

Exploration en réalité virtuelle d'un espace type **Backrooms**, le niveau « jaune » :
papier peint jaune délavé, moquette humide, plafond en dalles avec des néons qui grésillent,
couloirs et salles vides qui se ressemblent toutes.

- **Ambiance pesante** : liminale, silencieuse à part le bourdonnement des néons, éclairage plat et jaunâtre
- **Objets aléatoires disposés çà et là** : chaises isolées, empilements, lampadaire seul, objets incongrus au mur
- **Des chaises « buguées » qui traversent les murs**, le sol ou le plafond (comme un glitch)
- **Exploration libre, pas de fin** : le joueur se balade et ressent l'ambiance
- Taille : **30 × 30 m** (~900 m²), **plan fixe** dessiné (toujours le même)

Références visuelles : couloirs jaunes à piliers, grande salle avec chaises dispersées et empilées, lampadaire isolé avec roues de gouvernail au mur.

## Répartition

| Qui | Branche | Dossier | Scène de travail | Rôle |
|---|---|---|---|---|
| Baptiste | `structure` | `Assets/Structure/` | `Assets/Structure/Scenes/Structure.unity` | Le plan : murs, piliers, sol, plafond, néons et éclairage |
| Thomas | `meubles` | `Assets/Meubles/` | `Assets/Meubles/Scenes/Meubles_Test.unity` | Les objets et meubles, les chaises buguées, les surfaces (papier peint, moquette, dalles), le décor |
| Les deux (fin) | `main` | `Assets/Scenes/` | `Assets/Scenes/Main.unity` | Assemblage final |

**Règle d'or : on ne modifie jamais une scène ou un dossier de l'autre.**

### Les matériaux de surface (cas particulier)

`Assets/Commun/Materials/Surfaces/` contient les matériaux utilisés par la structure :
`PapierPeint`, `Moquette`, `DallesPlafond`, `Neon`, `NeonEteint`.

- Ce sont des **couleurs unies provisoires**.
- **Thomas en est responsable** : il les améliore (textures, normal maps, tiling) **sans les renommer ni les déplacer**.
  La structure se met à jour automatiquement.
- Baptiste ne les modifie plus.

## Conventions (le « contrat » entre structure et décor)

- **Échelle** : 1 unité Unity = 1 mètre
- **Origine** : le coin intérieur sud-ouest de l'espace est en (0, 0, 0). X = est, Z = nord, Y = haut
- **Emprise** : x 0 → 30, z 0 → 30
- **Sol** : Y = 0 (moquette)
- **Hauteur sous plafond** : 2,70 m
- **Grille** : cases de 3 × 3 m (les murs suivent les lignes de la grille)
- **Épaisseur des murs** : 0,20 m
- **Piliers** : 0,60 × 0,60 m
- **Néons** : un panneau au centre de chaque case, au plafond
- **Pivot des objets** : au sol, au centre de l'objet, face avant tournée vers +Z
- **Nommage** : `PascalCase`, en français, sans accents ni espaces (`ChaiseBois`, `PileDeChaises`, `Lampadaire`)
- **Tout objet réutilisable = un prefab**

## Le plan (construit — branche `structure`)

Prefab : `Assets/Structure/Prefabs/Structure.prefab`. Vue de dessus, nord en haut, 1 case = 3 × 3 m :

```
z=30 +---+---+---+---+---+---+---+---+---+---+
     |                           |       |   |
     +   o   o   o   +---+---+   +   +   +   +
     |   SALLE A PILIERS     |       |   :   |
     +   o   o   o   +   +   +---+   +   +   +
     |               |   :       |   |       |
     +   o   o   o   +   +---+   +   +---+   +
     |                       :           :   |
     +   +   +---+   +  -+   +---+---+-  +   +
     |           |   |   :                   |
z=15 +---+   +---+---+   +---+---+   +---+---+
     | D>   LONG COULOIR EST-OUEST           |
z=12 +---+---+   +---+---+   +---+---+   +---+
     |   |       :   |   |                   |
     +   +   +   +   +   +   +   +   +   +   +
     |       |   |       |   GRANDE SALLE    |
     +---+---+   +---+---+   +   VIDE    +   +
     |       |           |   |  (chaises)    |
     +   +   +  -+   +   +   +   +   +   +   +
     |   |           :                       |
z=0  +---+---+---+---+---+---+---+---+---+---+
     x=0                                  x=30
```

`---` / `|` mur plein · `-  ` / `:` demi-mur (passage de 1,5 m) · `o` pilier · `D>` point de départ (regard vers l'est)

- **Salle à piliers** (nord-ouest, x 0→12, z 18→30) : 9 piliers de 0,60 m
- **Grande salle vide** (sud-est, x 18→30, z 0→12) : idéale pour les chaises dispersées et empilées
- **Long couloir** (z 12→15) qui traverse tout l'espace
- Le reste : labyrinthe de couloirs et de petites salles, avec des boucles et des culs-de-sac
- **Néons** : 100 panneaux, dont 15 morts. 2 zones grésillent (script `NeonGresillant`)
- **Ambiance** (réglée dans la scène, à reprendre dans `Main.unity`) : lumière ambiante jaune, brouillard jaune léger, pas de ciel
- Les murs ont des **UV en mètres** : une texture avec un tiling de 1 = 1 répétition par mètre, pareil sur tous les murs

## Idées de décor (Thomas)

| Objet | Détail | Interactif ? |
|---|---|---|
| Chaises en bois | Isolées, renversées, au milieu des pièces | quelques-unes attrapables |
| Chaises buguées | À moitié dans un mur, le sol ou le plafond | non (collider retiré) |
| Pile de chaises | Empilement instable contre un mur | non |
| Lampadaire | Seul dans un couloir, allumé | non |
| Roues de gouvernail | Accrochées au mur, objet incongru | non |
| Portes fermées | Plaquées sur un mur, ne mènent nulle part | poignée qui ne s'ouvre pas ? |
| Cartons, prises électriques, taches d'humidité | Détails de remplissage | cartons attrapables |
| Néons cassés | Panneau éteint ou suspendu | non |

Pour les **chaises buguées** : pas de `Rigidbody`, et retirer ou réduire le `Collider` pour que le joueur ne se cogne pas dans la partie cachée.

## VR — ce qui est déjà en place

- **XR Interaction Toolkit 3.7** + **OpenXR** (PC : Quest via Link/Air Link, Vive, Index)
- Prefab **`Assets/Commun/Prefabs/VR Setup.prefab`** à glisser dans chaque scène : rig VR (casque, manettes, déplacement, téléportation, saisie) + simulateur
- **Sans casque** : le simulateur s'active tout seul en Play (souris + clavier). Les contrôles sont affichés dans le panneau d'aide en bas de l'écran de jeu
- **Avec casque** : le simulateur se désactive tout seul
- Pour qu'un objet soit **attrapable** : `Rigidbody` + `Collider` + composant `XR Grab Interactable`
- Pour qu'un sol soit **téléportable** : composant `Teleportation Area` avec le calque d'interaction **Teleport**

## Workflow Git (simple)

Au début de chaque session de travail :
```
git checkout <ta-branche>
git pull
git merge main        # récupérer ce que l'autre a déjà fusionné
```

Pendant / à la fin :
```
git add .
git commit -m "Ajout des piliers de la grande salle"
git push
```

Quand une partie est prête : sur GitHub → **Pull requests** → **New** → `ta-branche` vers `main` → **Merge**.

- Commits **petits et fréquents**, messages clairs en français
- **Toujours sauvegarder la scène / fermer Unity** avant un `git pull`, `git merge` ou `git checkout`
- Ne jamais commiter `Library/`, `Temp/`, `Logs/`, `UserSettings/` (déjà ignorés)

## Journal des décisions

| Date | Décision |
|---|---|
| 30/11 | Projet Unity 6.3 URP + XR Interaction Toolkit (Starter Assets) |
| 30/11 | Une branche par personne, scènes séparées, assemblage final dans `Main.unity` |
| 30/11 | **Changement de concept** : l'appartement moderne est abandonné au profit des Backrooms (niveau jaune), 30 × 30 m, plan fixe, exploration libre sans fin |
