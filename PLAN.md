# PLAN — Appartement moderne meublé (VR)

Document de référence de l'équipe. **À lire avant de commencer, à mettre à jour quand une décision change.**

## Le projet

Visite d'un appartement moderne meublé en réalité virtuelle. Le joueur peut :
- se déplacer (marche continue + téléportation + rotation)
- attraper et manipuler des objets (livres, tasses, coussins…)
- interagir avec l'environnement (ouvrir des portes/tiroirs, allumer des lampes…)

Rester **simple** : un appartement propre et cohérent vaut mieux qu'un appartement énorme et vide.

## Répartition

| Qui | Branche | Dossier | Scène de travail |
|---|---|---|---|
| Baptiste | `structure` | `Assets/Appartement/` | `Assets/Appartement/Scenes/Appartement.unity` |
| Thomas | `meubles` | `Assets/Meubles/` | `Assets/Meubles/Scenes/Meubles_Test.unity` |
| Les deux (fin) | `main` | `Assets/Scenes/` | `Assets/Scenes/Main.unity` |

**Règle d'or : on ne modifie jamais une scène ou un dossier de l'autre.**
La scène `Main.unity` est assemblée à la fin, par une seule personne à la fois.

## Conventions (le « contrat » entre structure et meubles)

- **Échelle** : 1 unité Unity = 1 mètre
- **Origine** : le coin intérieur sud-ouest de l'appartement est en (0, 0, 0). X = est, Z = nord, Y = haut
- **Sol** : Y = 0
- **Hauteur sous plafond** : 2,60 m
- **Épaisseur des murs** : 0,15 m (intérieurs) / 0,25 m (extérieurs)
- **Portes** : 0,90 m × 2,10 m (passage libre)
- **Fenêtres** : allège à 0,90 m du sol, hauteur 1,40 m
- **Pivot des meubles** : au sol, au centre de l'objet, face avant tournée vers +Z
- **Nommage** : `PascalCase`, en français, sans accents ni espaces (`CanapeAngle`, `TableBasse`, `LampeSol`)
- **Tout objet réutilisable = un prefab.** On place des prefabs dans les scènes, jamais des objets « en dur »

## Plan de l'appartement (proposition, 7 × 9 m ≈ 60 m²)

```
 Z (nord)
 ↑
 9 ┌──────────────┬──────────┐
   │   Chambre    │   SdB    │
   │   4 × 4      │  3 × 4   │
 5 ├────┬─────────┴───┬──────┤
   │    │             │      │
   │Entrée Salon + cuisine ouverte
   │ 1,5│     5,5 × 5        │
 0 └────┴─────────────────────┘ → X (est)
   0   1,5                    7
```

| Pièce | Dimensions (m) | Position (coin SO) |
|---|---|---|
| Entrée | 1,5 × 5 | (0, 0) |
| Salon + cuisine ouverte | 5,5 × 5 | (1,5, 0) |
| Chambre | 4 × 4 | (0, 5) |
| Salle de bain | 3 × 4 | (4, 5) |

✅ **Structure construite** (branche `structure`) — prefab `Assets/Appartement/Prefabs/Appartement.prefab`.
Sols : parquet (entrée, salon, chambre), carrelage (cuisine x 5→7, salle de bain).

### Ouvertures (à respecter pour placer les meubles)

| Élément | Mur | Position | Taille |
|---|---|---|---|
| Porte d'entrée | Sud (z = 0) | x 0,30 → 1,20 | 0,90 × 2,10 |
| Porte entrée → salon | x = 1,5 | z 2,05 → 2,95 | 0,90 × 2,10 |
| Porte entrée → chambre | z = 5 | x 0,30 → 1,20 | 0,90 × 2,10 |
| Porte cuisine → salle de bain | z = 5 | x 5,05 → 5,95 | 0,90 × 2,10 |
| Fenêtre salon | Sud (z = 0) | x 2,25 → 4,25 | 2,00 × 1,40, allège 0,90 |
| Fenêtre cuisine | Est (x = 7) | z 1,75 → 3,25 | 1,50 × 1,40, allège 0,90 |
| Fenêtre chambre | Nord (z = 9) | x 1,25 → 2,75 | 1,50 × 1,40, allège 0,90 |
| Fenêtre salle de bain | Nord (z = 9) | x 5,10 → 5,90 | 0,80 × 0,60, allège 1,50 |

Murs libres pour les gros meubles : salon mur nord (z = 5, x 1,6 → 5,0), salon mur ouest (x = 1,5, hors porte), chambre murs ouest et est, cuisine mur nord (z = 5, x 5,95 → 7).

## Liste des meubles (à compléter par Thomas)

| Pièce | Meuble | Interactif ? | Statut |
|---|---|---|---|
| Salon | Canapé | non | à faire |
| Salon | Table basse | non | à faire |
| Salon | Meuble TV + TV | bouton on/off | à faire |
| Salon | Lampe sur pied | allumer/éteindre | à faire |
| Cuisine | Plan de travail + placards | portes qui s'ouvrent | à faire |
| Cuisine | Table + 2 chaises | non | à faire |
| Cuisine | Tasses, assiettes | attrapables | à faire |
| Chambre | Lit double | non | à faire |
| Chambre | Bureau + chaise | non | à faire |
| Chambre | Armoire | portes qui s'ouvrent | à faire |
| Salle de bain | Lavabo + miroir | non | à faire |
| Salle de bain | Douche | non | à faire |
| Entrée | Porte d'entrée | s'ouvre | à faire |

## VR — ce qui est déjà en place

- **XR Interaction Toolkit 3.7** + **OpenXR** (PC : Quest via Link/Air Link, Vive, Index)
- Prefab **`Assets/Commun/Prefabs/VR Setup.prefab`** à glisser dans chaque scène : rig VR (casque, manettes, déplacement, téléportation, saisie) + simulateur
- **Sans casque** : le simulateur s'active tout seul en Play (souris + clavier). Les contrôles sont affichés dans le panneau d'aide en bas de l'écran de jeu
- **Avec casque** : le simulateur se désactive tout seul
- Pour qu'un objet soit **attrapable** : `Rigidbody` + `Collider` + composant `XR Grab Interactable`
- Pour qu'un sol soit **téléportable** : composant `Teleportation Area` sur l'objet du sol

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
git commit -m "Ajout du mur nord du salon"
git push
```

Quand une partie est prête : sur GitHub → **Pull requests** → **New** → `ta-branche` vers `main` → **Merge**.

- Commits **petits et fréquents**, messages clairs en français
- **Toujours fermer Unity ou sauvegarder la scène** avant un `git pull` / `git merge`
- Ne jamais commiter `Library/`, `Temp/`, `Logs/`, `UserSettings/` (déjà ignorés)

## Journal des décisions

| Date | Décision |
|---|---|
| 30/11 | Partir du projet Unity 6.3 URP + XR Interaction Toolkit (Starter Assets) |
| 30/11 | Une branche par personne, scènes séparées, assemblage final dans `Main.unity` |
| 30/11 | Plan validé (7 × 9 m, 4 pièces). Structure construite : sols téléportables, murs, plafond, fenêtres vitrées, 1 lumière par pièce |
