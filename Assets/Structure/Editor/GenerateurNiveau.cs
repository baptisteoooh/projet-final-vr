using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

/// <summary>
/// Outil d'éditeur : construit la structure des Backrooms (murs, sol, plafond, néons,
/// lumières) et l'enregistre dans Assets/Structure/Prefabs/Structure.prefab.
/// Menu : Outils > Générer le niveau Backrooms.
///
/// Étapes :
///   1. Le labyrinthe de base est creusé avec l'algorithme du tutoriel « Maze 2 »
///      de Catlike Coding (dossier Labyrinthe/, licence MIT-0).
///   2. On y ajoute nos zones fixes : salle à piliers, grande salle vide,
///      long couloir est-ouest et cul-de-sac du capitaine.
///   3. On vérifie que toutes les cases sont accessibles depuis le départ.
///   4. Une partie des murs devient des demi-murs, puis on construit tout en 3D.
/// </summary>
public static class GenerateurNiveau
{
    // ---------- Réglages ----------
    const int N = 10;          // 10 x 10 cases
    const float C = 3f;        // une case = 3 m  -> 30 x 30 m
    const float H = 2.7f;      // hauteur sous plafond
    const int GRAINE = 4242;   // même graine = même plan à chaque fois

    // Réglages de l'algorithme de Catlike Coding
    const float CONTINUER_DERNIERE_CASE = 0.5f; // pickLastProbability
    const float OUVRIR_CULS_DE_SAC = 0.3f;      // openDeadEndProbability
    const float OUVRIR_AU_HASARD = 0.1f;        // openArbitraryProbability

    const double PART_DEMI_MURS = 0.18;  // murs pleins transformés en demi-murs
    const double PART_NEONS_MORTS = 0.1; // néons éteints au hasard

    // Case de départ du joueur : bout ouest du long couloir
    static readonly Vector2Int DEPART = new Vector2Int(0, 4);

    // Réglages de lumière de Thomas (ambiance plus sombre)
    const float INTENSITE_LUMIERE = 1.5f;
    static readonly Dictionary<string, float> lumieresSombres = new Dictionary<string, float>
    {
        { "Lumiere_1_0", 0.3f },  // zone éteinte (sud)
        { "Lumiere_4_2", 0.3f },  // zone éteinte (bout est du long couloir)
        { "Lumiere_4_3", 0.9f },  // entrée du cul-de-sac du capitaine
        { "Lumiere_4_4", 0.35f }, // fond du cul-de-sac du capitaine
    };
    static readonly HashSet<string> neonsEteints = new HashSet<string>
    {
        "Neon_2_0", "Neon_2_1", "Neon_3_0", "Neon_3_1", // sous Lumiere_1_0
        "Neon_8_4", "Neon_8_5", "Neon_9_4", "Neon_9_5", // sous Lumiere_4_2
        "Neon_9_8", "Neon_9_9",                         // cul-de-sac du capitaine
    };

    // État d'un mur
    const int ABSENT = 0, PLEIN = 1, DEMI_A = 2, DEMI_B = 3;

    // vMur[i,j] : mur vertical sur la ligne x = 3i, dans la rangée j
    // hMur[i,j] : mur horizontal sur la ligne z = 3j, dans la colonne i
    static int[,] vMur, hMur;
    static HashSet<(int, int)> mursProteges; // murs imposés par nos zones
    static Dictionary<string, Mesh> blocs;
    static Material papier, moquette, dalles, neon, neonEteint;

    [MenuItem("Outils/Générer le niveau Backrooms")]
    public static void Generer()
    {
        mursProteges = new HashSet<(int, int)>();
        blocs = new Dictionary<string, Mesh>();
        ChargerMateriaux();

        // 1. Labyrinthe de base (algorithme de Catlike Coding)
        var maze = new Maze(new Vector2Int(N, N));
        GenerateMaze.Execute(maze, GRAINE,
            CONTINUER_DERNIERE_CASE, OUVRIR_CULS_DE_SAC, OUVRIR_AU_HASARD);

        // 2 et 3. Nos zones, puis vérification de l'accès
        AjouterZones(maze);
        VerifierAcces(maze);

        // 4. Murs, demi-murs et construction en 3D
        var hasard = new System.Random(GRAINE);
        ConvertirEnMurs(maze);
        AjouterDemiMurs(hasard);
        Construire(hasard);

        Debug.Log("Niveau Backrooms généré. Plan vu de dessus :\n" + PlanTexte());
    }

    // =====================================================================
    // 1. LE PLAN
    // =====================================================================

    static void AjouterZones(Maze maze)
    {
        // Salle à piliers (nord-ouest) : cases x 0-3, z 6-9
        OuvrirSalle(maze, 0, 3, 6, 9);

        // Grande salle vide (sud-est) : cases x 6-9, z 0-3
        OuvrirSalle(maze, 6, 9, 0, 3);

        // Long couloir est-ouest sur la rangée 4 (z 12 -> 15)
        for (int x = 0; x < N - 1; x++) Ouvrir(maze, new Vector2Int(x, 4), new Vector2Int(x + 1, 4));
        for (int x = 0; x < N; x++)
        {
            // côté sud : 3 ouvertures
            if (x == 2 || x == 5 || x == 8) Ouvrir(maze, new Vector2Int(x, 3), new Vector2Int(x, 4));
            else Fermer(maze, new Vector2Int(x, 3), new Vector2Int(x, 4));
            // côté nord : 3 ouvertures
            if (x == 1 || x == 4 || x == 7) Ouvrir(maze, new Vector2Int(x, 4), new Vector2Int(x, 5));
            else Fermer(maze, new Vector2Int(x, 4), new Vector2Int(x, 5));
        }

        // Cul-de-sac du capitaine (nord-est) : colonne 9, cases z 7-9, entrée par le sud
        Ouvrir(maze, new Vector2Int(9, 6), new Vector2Int(9, 7));
        Ouvrir(maze, new Vector2Int(9, 7), new Vector2Int(9, 8));
        Ouvrir(maze, new Vector2Int(9, 8), new Vector2Int(9, 9));
        for (int z = 7; z <= 9; z++) Fermer(maze, new Vector2Int(8, z), new Vector2Int(9, z));
    }

    // Retire tous les murs à l'intérieur d'un rectangle de cases
    static void OuvrirSalle(Maze maze, int x0, int x1, int z0, int z1)
    {
        for (int x = x0; x <= x1; x++)
            for (int z = z0; z <= z1; z++)
            {
                if (x < x1) Ouvrir(maze, new Vector2Int(x, z), new Vector2Int(x + 1, z));
                if (z < z1) Ouvrir(maze, new Vector2Int(x, z), new Vector2Int(x, z + 1));
            }
    }

    static void VerifierAcces(Maze maze)
    {
        // Tant qu'une case n'est pas accessible depuis le départ, on ouvre un mur vers elle
        while (true)
        {
            var atteint = CasesAccessibles(maze);
            bool ouvert = false;
            for (int x = 0; x < N && !ouvert; x++)
                for (int z = 0; z < N && !ouvert; z++)
                {
                    if (!atteint[x, z]) continue;
                    var ici = new Vector2Int(x, z);
                    foreach (var d in Directions)
                    {
                        var v = ici + d;
                        if (!DansLaGrille(v) || atteint[v.x, v.y] || mursProteges.Contains(Cle(ici, v))) continue;
                        Ouvrir(maze, ici, v);
                        ouvert = true;
                        break;
                    }
                }
            if (!ouvert) break;
        }
    }

    // Parcours en largeur depuis la case de départ
    static bool[,] CasesAccessibles(Maze maze)
    {
        var vu = new bool[N, N];
        var file = new Queue<Vector2Int>();
        file.Enqueue(DEPART);
        vu[DEPART.x, DEPART.y] = true;
        while (file.Count > 0)
        {
            var p = file.Dequeue();
            foreach (var d in Directions)
            {
                var v = p + d;
                if (!DansLaGrille(v) || vu[v.x, v.y] || !maze[Index(p)].Has(Passage(d))) continue;
                vu[v.x, v.y] = true;
                file.Enqueue(v);
            }
        }
        return vu;
    }

    // Les passages du labyrinthe deviennent nos deux tableaux de murs
    static void ConvertirEnMurs(Maze maze)
    {
        vMur = new int[N + 1, N + 1];
        hMur = new int[N + 1, N + 1];
        for (int i = 1; i < N; i++) for (int j = 0; j < N; j++)
            vMur[i, j] = maze[Index(new Vector2Int(i, j))].Has(MazeFlags.PassageW) ? ABSENT : PLEIN;
        for (int i = 0; i < N; i++) for (int j = 1; j < N; j++)
            hMur[i, j] = maze[Index(new Vector2Int(i, j))].Has(MazeFlags.PassageS) ? ABSENT : PLEIN;
    }

    // Une partie des murs pleins devient des demi-murs (passage de 1,5 m),
    // sauf les murs imposés par nos zones
    static void AjouterDemiMurs(System.Random hasard)
    {
        for (int i = 1; i < N; i++) for (int j = 0; j < N; j++)
            if (vMur[i, j] == PLEIN && !mursProteges.Contains(Cle(new Vector2Int(i - 1, j), new Vector2Int(i, j)))
                && hasard.NextDouble() < PART_DEMI_MURS)
                vMur[i, j] = hasard.NextDouble() < 0.5 ? DEMI_A : DEMI_B;
        for (int i = 0; i < N; i++) for (int j = 1; j < N; j++)
            if (hMur[i, j] == PLEIN && !mursProteges.Contains(Cle(new Vector2Int(i, j - 1), new Vector2Int(i, j)))
                && hasard.NextDouble() < PART_DEMI_MURS)
                hMur[i, j] = hasard.NextDouble() < 0.5 ? DEMI_A : DEMI_B;
    }

    static readonly Vector2Int[] Directions =
        { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

    static bool DansLaGrille(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < N && c.y < N;

    static int Index(Vector2Int c) => c.y * N + c.x;

    // Le passage à ouvrir pour aller dans la direction d
    static MazeFlags Passage(Vector2Int d) =>
        d.x > 0 ? MazeFlags.PassageE : d.x < 0 ? MazeFlags.PassageW :
        d.y > 0 ? MazeFlags.PassageN : MazeFlags.PassageS;

    // Identifiant d'un mur entre deux cases voisines (le même dans les deux sens)
    static (int, int) Cle(Vector2Int a, Vector2Int b) =>
        (Mathf.Min(Index(a), Index(b)), Mathf.Max(Index(a), Index(b)));

    static void Ouvrir(Maze maze, Vector2Int a, Vector2Int b)
    {
        maze.Set(Index(a), Passage(b - a));
        maze.Set(Index(b), Passage(a - b));
    }

    static void Fermer(Maze maze, Vector2Int a, Vector2Int b)
    {
        maze.Unset(Index(a), Passage(b - a));
        maze.Unset(Index(b), Passage(a - b));
        mursProteges.Add(Cle(a, b));
    }

    // =====================================================================
    // 2. LA CONSTRUCTION EN 3D
    // =====================================================================

    static void Construire(System.Random hasard)
    {
        // On construit un objet temporaire, on l'enregistre en prefab, puis on le supprime.
        // Les scènes qui utilisent Structure.prefab se mettent à jour toutes seules.
        var racineGo = new GameObject("Structure");
        var racine = racineGo.transform;

        // --- Sol et plafond en blocs de 6 x 6 m ---
        InteractionLayerMask calqueTeleport = 1 << 31; // calque "Teleport"
        var sols = Groupe("Sol", racine);
        var plafond = Groupe("Plafond", racine);
        var lumieres = Groupe("Lumieres", racine);
        var neons = Groupe("Neons", racine);

        for (int a = 0; a < 5; a++) for (int b = 0; b < 5; b++)
        {
            var sol = Bloc("Sol_" + a + "_" + b, sols, new Vector3(6 * a, -0.1f, 6 * b), new Vector3(6 * a + 6, 0, 6 * b + 6), moquette);
            sol.AddComponent<TeleportationArea>().interactionLayers = calqueTeleport;
            Bloc("Plafond_" + a + "_" + b, plafond, new Vector3(6 * a, H, 6 * b), new Vector3(6 * a + 6, H + 0.1f, 6 * b + 6), dalles);
        }

        // --- Un néon par case : 10 % morts au hasard, plus les zones éteintes ---
        for (int i = 0; i < N; i++) for (int j = 0; j < N; j++)
        {
            string nom = "Neon_" + i + "_" + j;
            bool mort = hasard.NextDouble() < PART_NEONS_MORTS || neonsEteints.Contains(nom);
            float cx = C * i + 1.5f, cz = C * j + 1.5f;
            var p = Bloc(nom, neons,
                new Vector3(cx - 0.3f, H - 0.03f, cz - 0.6f), new Vector3(cx + 0.3f, H, cz + 0.6f),
                mort ? neonEteint : neon, collision: false);
            p.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        // --- Une lumière par bloc de 6 x 6 m ---
        for (int a = 0; a < 5; a++) for (int b = 0; b < 5; b++)
        {
            var go = new GameObject("Lumiere_" + a + "_" + b);
            go.transform.SetParent(lumieres, false);
            go.transform.localPosition = new Vector3(6 * a + 3, H - 0.3f, 6 * b + 3);
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 8.5f;
            l.intensity = lumieresSombres.TryGetValue(go.name, out float sombre) ? sombre : INTENSITE_LUMIERE;
            l.color = new Color(1f, 0.96f, 0.82f);
            l.shadows = LightShadows.None;
        }

        // --- Murs du tour ---
        var murs = Groupe("Murs", racine);
        var tour = Groupe("Perimetre", murs);
        Bloc("Mur_Sud", tour, new Vector3(-0.2f, 0, -0.2f), new Vector3(30.2f, H, 0), papier);
        Bloc("Mur_Nord", tour, new Vector3(-0.2f, 0, 30), new Vector3(30.2f, H, 30.2f), papier);
        Bloc("Mur_Ouest", tour, new Vector3(-0.2f, 0, 0), new Vector3(0, H, 30), papier);
        Bloc("Mur_Est", tour, new Vector3(30, 0, 0), new Vector3(30.2f, H, 30), papier);

        // --- Murs intérieurs (20 cm d'épaisseur) + poteaux d'angle ---
        var interieurs = Groupe("Interieurs", murs);
        var angles = new HashSet<Vector2Int>();
        for (int i = 1; i < N; i++) for (int j = 0; j < N; j++)
        {
            int etat = vMur[i, j];
            if (etat == ABSENT) continue;
            float x = C * i, z0 = C * j + 0.1f, z1 = C * j + 2.9f;
            if (etat == DEMI_A) z1 = C * j + 1.4f;
            if (etat == DEMI_B) z0 = C * j + 1.6f;
            Bloc("MurV_" + i + "_" + j, interieurs, new Vector3(x - 0.1f, 0, z0), new Vector3(x + 0.1f, H, z1), papier);
            if (etat != DEMI_B) angles.Add(new Vector2Int(i, j));
            if (etat != DEMI_A) angles.Add(new Vector2Int(i, j + 1));
        }
        for (int i = 0; i < N; i++) for (int j = 1; j < N; j++)
        {
            int etat = hMur[i, j];
            if (etat == ABSENT) continue;
            float z = C * j, x0 = C * i + 0.1f, x1 = C * i + 2.9f;
            if (etat == DEMI_A) x1 = C * i + 1.4f;
            if (etat == DEMI_B) x0 = C * i + 1.6f;
            Bloc("MurH_" + i + "_" + j, interieurs, new Vector3(x0, 0, z - 0.1f), new Vector3(x1, H, z + 0.1f), papier);
            if (etat != DEMI_B) angles.Add(new Vector2Int(i, j));
            if (etat != DEMI_A) angles.Add(new Vector2Int(i + 1, j));
        }
        var groupeAngles = Groupe("Angles", murs);
        foreach (var p in angles)
            Bloc("Angle_" + p.x + "_" + p.y, groupeAngles,
                new Vector3(C * p.x - 0.1f, 0, C * p.y - 0.1f), new Vector3(C * p.x + 0.1f, H, C * p.y + 0.1f), papier);

        // --- 9 piliers dans la salle à piliers ---
        var piliers = Groupe("Piliers", racine);
        for (int i = 1; i <= 3; i++) for (int j = 7; j <= 9; j++)
            Bloc("Pilier_" + i + "_" + j, piliers,
                new Vector3(C * i - 0.3f, 0, C * j - 0.3f), new Vector3(C * i + 0.3f, H, C * j + 0.3f), papier);

        // --- Enregistrement du prefab ---
        PrefabUtility.SaveAsPrefabAsset(racineGo, "Assets/Structure/Prefabs/Structure.prefab");
        Object.DestroyImmediate(racineGo);
        AssetDatabase.SaveAssets();
    }

    // Plan vu de dessus en texte (nord en haut), pour vérifier et pour PLAN.md
    static string PlanTexte()
    {
        var s = new StringBuilder();
        for (int j = N; j >= 0; j--)
        {
            // Ligne des murs horizontaux z = 3j
            for (int i = 0; i < N; i++)
            {
                bool pilier = i >= 1 && i <= 3 && j >= 7 && j <= 9;
                s.Append(pilier ? 'o' : '+');
                int etat = (j == 0 || j == N) ? PLEIN : hMur[i, j];
                s.Append(etat == PLEIN ? "---" : etat == DEMI_A ? "-  " : etat == DEMI_B ? "  -" : "   ");
            }
            s.Append("+\n");
            if (j == 0) break;

            // Ligne des cases de la rangée j - 1, avec les murs verticaux
            for (int i = 0; i <= N; i++)
            {
                int etat = (i == 0 || i == N) ? PLEIN : vMur[i, j - 1];
                s.Append(etat == PLEIN ? '|' : etat == ABSENT ? ' ' : ':');
                if (i < N) s.Append("   ");
            }
            s.Append('\n');
        }
        return s.ToString();
    }

    // =====================================================================
    // 3. OUTILS
    // =====================================================================

    // Crée un bloc entre deux coins (min et max), avec matériau et collision
    static GameObject Bloc(string nom, Transform parent, Vector3 min, Vector3 max, Material mat, bool collision = true)
    {
        var taille = max - min;
        var go = new GameObject(nom);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = (min + max) * 0.5f;
        go.AddComponent<MeshFilter>().sharedMesh = MeshDeBloc(taille);
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        if (collision) go.AddComponent<BoxCollider>().size = taille;
        GameObjectUtility.SetStaticEditorFlags(go,
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic |
            StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ContributeGI);
        return go;
    }

    // Fabrique un pavé dont les coordonnées de texture (UV) sont en mètres :
    // la texture garde la même taille quelle que soit la longueur du mur
    static Mesh MeshDeBloc(Vector3 t)
    {
        string nom = ("Bloc_" + t.x.ToString("0.00") + "x" + t.y.ToString("0.00") + "x" + t.z.ToString("0.00")).Replace(',', '.');
        if (blocs.TryGetValue(nom, out var m)) return m;

        string chemin = "Assets/Structure/Meshes/" + nom + ".asset";
        m = AssetDatabase.LoadAssetAtPath<Mesh>(chemin);
        if (m == null)
        {
            m = new Mesh { name = nom };
            var sommets = new List<Vector3>();
            var normales = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();

            void Face(Vector3 normale, Vector3 haut, float largeur, float hauteur, float distance)
            {
                Vector3 droite = Vector3.Cross(normale, haut);
                Vector3 centre = normale * distance;
                int d = sommets.Count;
                sommets.Add(centre - droite * largeur / 2 - haut * hauteur / 2);
                sommets.Add(centre - droite * largeur / 2 + haut * hauteur / 2);
                sommets.Add(centre + droite * largeur / 2 + haut * hauteur / 2);
                sommets.Add(centre + droite * largeur / 2 - haut * hauteur / 2);
                uv.Add(new Vector2(0, 0)); uv.Add(new Vector2(0, hauteur));
                uv.Add(new Vector2(largeur, hauteur)); uv.Add(new Vector2(largeur, 0));
                for (int k = 0; k < 4; k++) normales.Add(normale);
                triangles.AddRange(new[] { d, d + 1, d + 2, d, d + 2, d + 3 });
            }

            Face(Vector3.right,   Vector3.up,      t.z, t.y, t.x / 2);
            Face(Vector3.left,    Vector3.up,      t.z, t.y, t.x / 2);
            Face(Vector3.forward, Vector3.up,      t.x, t.y, t.z / 2);
            Face(Vector3.back,    Vector3.up,      t.x, t.y, t.z / 2);
            Face(Vector3.up,      Vector3.forward, t.x, t.z, t.y / 2);
            Face(Vector3.down,    Vector3.forward, t.x, t.z, t.y / 2);

            m.SetVertices(sommets);
            m.SetNormals(normales);
            m.SetUVs(0, uv);
            m.SetTriangles(triangles, 0);
            m.RecalculateBounds();
            m.RecalculateTangents();
            Unwrapping.GenerateSecondaryUVSet(m);
            AssetDatabase.CreateAsset(m, chemin);
        }
        blocs[nom] = m;
        return m;
    }

    static Transform Groupe(string nom, Transform parent)
    {
        var t = new GameObject(nom).transform;
        t.SetParent(parent, false);
        return t;
    }

    static void ChargerMateriaux()
    {
        const string dossier = "Assets/Commun/Materials/Surfaces/";
        papier     = AssetDatabase.LoadAssetAtPath<Material>(dossier + "PapierPeint.mat");
        moquette   = AssetDatabase.LoadAssetAtPath<Material>(dossier + "Moquette.mat");
        dalles     = AssetDatabase.LoadAssetAtPath<Material>(dossier + "DallesPlafond.mat");
        neon       = AssetDatabase.LoadAssetAtPath<Material>(dossier + "Neon.mat");
        neonEteint = AssetDatabase.LoadAssetAtPath<Material>(dossier + "NeonEteint.mat");
    }
}
