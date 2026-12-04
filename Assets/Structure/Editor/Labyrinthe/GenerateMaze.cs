// Adapté du tutoriel « Maze 2 » de Catlike Coding (Jasper Flick)
// https://catlikecoding.com/unity/tutorials/prototypes/maze-2/
// Code d'origine sous licence MIT No Attribution (MIT-0), Copyright 2023 Jasper Flick.
//
// Ce qu'on a changé : le « Job » Burst devient une fonction normale, et le hasard
// vient de System.Random (même graine = même labyrinthe). L'algorithme est le même.

/// <summary>
/// Creuse un labyrinthe avec l'algorithme « growing tree » (arbre qui pousse) :
/// on garde une liste de cases actives. À chaque tour on en prend une (la dernière
/// ajoutée, ou une au hasard), on ouvre un passage vers une voisine encore vide,
/// et la voisine devient active à son tour. Une case sans voisine libre sort de la liste.
/// Ensuite, on ouvre une partie des culs-de-sac et quelques passages au hasard
/// pour créer des boucles.
/// </summary>
public static class GenerateMaze
{
	/// <param name="pickLastProbability">Chance de continuer depuis la dernière case : élevée = longs couloirs, basse = beaucoup d'embranchements.</param>
	/// <param name="openDeadEndProbability">Chance d'ouvrir chaque cul-de-sac vers une case voisine.</param>
	/// <param name="openArbitraryProbability">Chance d'ouvrir chaque mur restant (crée des boucles).</param>
	public static void Execute (
		Maze maze, int seed,
		float pickLastProbability, float openDeadEndProbability, float openArbitraryProbability
	)
	{
		var random = new System.Random(seed);
		var scratchpad = new (int, MazeFlags, MazeFlags)[4];
		var activeIndices = new int[maze.Length];
		int firstActiveIndex = 0, lastActiveIndex = 0;
		activeIndices[firstActiveIndex] = random.Next(maze.Length);

		while (firstActiveIndex <= lastActiveIndex)
		{
			bool pickLast = random.NextDouble() < pickLastProbability;
			int randomActiveIndex, index;
			if (pickLast)
			{
				randomActiveIndex = 0;
				index = activeIndices[lastActiveIndex];
			}
			else
			{
				randomActiveIndex = random.Next(firstActiveIndex, lastActiveIndex + 1);
				index = activeIndices[randomActiveIndex];
			}

			int availablePassageCount = FindAvailablePassages(maze, index, scratchpad);
			if (availablePassageCount <= 1)
			{
				if (pickLast)
				{
					lastActiveIndex -= 1;
				}
				else
				{
					activeIndices[randomActiveIndex] = activeIndices[firstActiveIndex++];
				}
			}
			if (availablePassageCount > 0)
			{
				(int, MazeFlags, MazeFlags) passage =
					scratchpad[random.Next(0, availablePassageCount)];
				maze.Set(index, passage.Item2);
				maze[passage.Item1] = passage.Item3;
				activeIndices[++lastActiveIndex] = passage.Item1;
			}
		}

		if (openDeadEndProbability > 0f)
		{
			OpenDeadEnds(maze, random, scratchpad, openDeadEndProbability);
		}

		if (openArbitraryProbability > 0f)
		{
			OpenArbitraryPassages(maze, random, openArbitraryProbability);
		}
	}

	// Liste les voisines encore vides (jamais visitées) de la case
	static int FindAvailablePassages (
		Maze maze, int index, (int, MazeFlags, MazeFlags)[] scratchpad
	)
	{
		var coordinates = maze.IndexToCoordinates(index);
		int count = 0;
		if (coordinates.x + 1 < maze.SizeEW)
		{
			int i = index + maze.StepE;
			if (maze[i] == MazeFlags.Empty)
			{
				scratchpad[count++] = (i, MazeFlags.PassageE, MazeFlags.PassageW);
			}
		}
		if (coordinates.x > 0)
		{
			int i = index + maze.StepW;
			if (maze[i] == MazeFlags.Empty)
			{
				scratchpad[count++] = (i, MazeFlags.PassageW, MazeFlags.PassageE);
			}
		}
		if (coordinates.y + 1 < maze.SizeNS)
		{
			int i = index + maze.StepN;
			if (maze[i] == MazeFlags.Empty)
			{
				scratchpad[count++] = (i, MazeFlags.PassageN, MazeFlags.PassageS);
			}
		}
		if (coordinates.y > 0)
		{
			int i = index + maze.StepS;
			if (maze[i] == MazeFlags.Empty)
			{
				scratchpad[count++] = (i, MazeFlags.PassageS, MazeFlags.PassageN);
			}
		}
		return count;
	}

	static void OpenDeadEnds (
		Maze maze, System.Random random, (int, MazeFlags, MazeFlags)[] scratchpad, float probability
	)
	{
		for (int i = 0; i < maze.Length; i++)
		{
			MazeFlags cell = maze[i];
			if (cell.HasExactlyOne() && random.NextDouble() < probability)
			{
				int availablePassageCount = FindClosedPassages(maze, i, scratchpad, cell);
				(int, MazeFlags, MazeFlags) passage =
					scratchpad[random.Next(0, availablePassageCount)];
				maze[i] = cell.With(passage.Item2);
				maze.Set(i + passage.Item1, passage.Item3);
			}
		}
	}

	// Liste les passages encore fermés d'une case (sauf celui déjà ouvert)
	static int FindClosedPassages (
		Maze maze, int index, (int, MazeFlags, MazeFlags)[] scratchpad, MazeFlags exclude
	)
	{
		var coordinates = maze.IndexToCoordinates(index);
		int count = 0;
		if (exclude != MazeFlags.PassageE && coordinates.x + 1 < maze.SizeEW)
		{
			scratchpad[count++] = (maze.StepE, MazeFlags.PassageE, MazeFlags.PassageW);
		}
		if (exclude != MazeFlags.PassageW && coordinates.x > 0)
		{
			scratchpad[count++] = (maze.StepW, MazeFlags.PassageW, MazeFlags.PassageE);
		}
		if (exclude != MazeFlags.PassageN && coordinates.y + 1 < maze.SizeNS)
		{
			scratchpad[count++] = (maze.StepN, MazeFlags.PassageN, MazeFlags.PassageS);
		}
		if (exclude != MazeFlags.PassageS && coordinates.y > 0)
		{
			scratchpad[count++] = (maze.StepS, MazeFlags.PassageS, MazeFlags.PassageN);
		}
		return count;
	}

	static void OpenArbitraryPassages (Maze maze, System.Random random, float probability)
	{
		for (int i = 0; i < maze.Length; i++)
		{
			var coordinates = maze.IndexToCoordinates(i);
			if (coordinates.x > 0 && random.NextDouble() < probability)
			{
				maze.Set(i, MazeFlags.PassageW);
				maze.Set(i + maze.StepW, MazeFlags.PassageE);
			}
			if (coordinates.y > 0 && random.NextDouble() < probability)
			{
				maze.Set(i, MazeFlags.PassageS);
				maze.Set(i + maze.StepS, MazeFlags.PassageN);
			}
		}
	}
}
