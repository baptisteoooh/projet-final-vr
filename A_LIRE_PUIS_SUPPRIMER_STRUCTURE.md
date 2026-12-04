# À lire puis supprimer — nouveau plan de la structure

> Note de Baptiste pour Thomas. **Dès que tu l'as lue, supprime-la** :
> `git rm A_LIRE_PUIS_SUPPRIMER_STRUCTURE.md`, puis commit et push.

## 1. En résumé

- Le **labyrinthe a été régénéré** : il est maintenant creusé avec l'algorithme du tutoriel
  [« Maze 2 » de Catlike Coding](https://catlikecoding.com/unity/tutorials/prototypes/maze-2/) (licence MIT-0, code libre).
- Les **zones fixes ne bougent pas** : salle à piliers (nord-ouest), grande salle vide (sud-est),
  long couloir est-ouest (z 12 → 15), point de départ (0,8 ; 0 ; 13,5).
- **Nouveau : le cul-de-sac du capitaine est maintenant fixe** (x 27 → 30, z 21 → 30, entrée par le sud),
  pour que ton capitaine Clarks reste au fond d'un vrai couloir sans issue.
- **Tes réglages de lumière sont conservés** dans le générateur : lumières à 1,5, les 4 zones sombres
  (`Lumiere_1_0`, `Lumiere_4_2`, `Lumiere_4_3`, `Lumiere_4_4`), les néons éteints de ces zones
  et du cul-de-sac, pas de `NeonGresillant`.
- Ambiance de la scène (ambiant, brouillard) : **pas touchée**, ce sont toujours tes valeurs.
- Les matériaux de surface : **pas touchés**.

## 2. Ce que tu dois faire

1. Sauvegarder / fermer Unity.
2. Une fois la PR de `structure` fusionnée : `git checkout meubles`, `git pull`, `git merge main`.
3. Ouvrir `Meubles_Test.unity` et vérifier ton décor dans le nouveau plan (voir section 4).

## 3. Les fichiers modifiés

| Fichier | Changement |
|---|---|
| `Assets/Structure/Editor/GenerateurNiveau.cs` | **nouveau** : l'outil qui construit la structure (menu **Outils > Générer le niveau Backrooms**) |
| `Assets/Structure/Editor/Labyrinthe/` | **nouveau** : `MazeFlags.cs`, `Maze.cs`, `GenerateMaze.cs`, adaptés de Catlike Coding (crédit en tête de chaque fichier) |
| `Assets/Structure/Prefabs/Structure.prefab` | régénéré avec le nouveau plan (même GUID : tes scènes le retrouvent) |
| `PLAN.md` | nouvelle carte, section « Comment le plan est généré », journal des décisions |
| `README.md` | section Crédits (Catlike Coding). Tu peux y ajouter tes crédits (ambientCG, Create with VR) |

Le dossier `Editor/` ne sert que dans l'éditeur Unity : il n'est pas inclus dans le jeu.

## 4. Ton décor dans le nouveau plan

J'ai comparé les positions de `DecorBackrooms.prefab` (ta branche `meubles`) avec les anciens et les nouveaux murs :

- Les objets posés contre le **mur du tour**, les **piliers**, le **long couloir** et dans la **grande salle**
  sont toujours bien placés (ces murs n'ont pas bougé).
- Les taches d'humidité sur les murs intérieurs (x 10,5 z 14,9 ; x 13 z 12,1 ; x 20,9 z 24) ont toujours leur mur.
- **Une seule chaise buguée a changé de situation** : celle en **x 21 ; z 26,5** (groupe `ChaisesBuguees`)
  se retrouve maintenant **dans** le mur `MurV_7_8`. Comme c'est une chaise buguée, ça peut rester ;
  sinon décale-la un peu.
- Les taches au plafond ne sont pas concernées.

Fais quand même un tour rapide en Play pour vérifier à l'œil.

## 5. Ce que je n'ai pas fait

- `Main.unity` n'est toujours pas assemblée (étapes dans ton fichier de passation, section 8).
