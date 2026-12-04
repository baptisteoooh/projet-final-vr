// Adapté du tutoriel « Maze 2 » de Catlike Coding (Jasper Flick)
// https://catlikecoding.com/unity/tutorials/prototypes/maze-2/
// Code d'origine sous licence MIT No Attribution (MIT-0), Copyright 2023 Jasper Flick.
//
// Ce qu'on a changé : un simple tableau C# à la place du NativeArray (pas besoin
// des Jobs ni de Burst pour une grille de 10 x 10), Vector2Int à la place de int2,
// et on a retiré les conversions vers les positions du monde (notre outil fait les siennes).

using UnityEngine;

/// <summary>
/// La grille du labyrinthe : une liste de cases, chacune avec ses passages ouverts.
/// Les cases sont rangées ligne par ligne, du sud vers le nord.
/// </summary>
public class Maze
{
	Vector2Int size;

	MazeFlags[] cells;

	public MazeFlags this[int index]
	{
		get => cells[index];
		set => cells[index] = value;
	}

	public int Length => cells.Length;

	public int SizeEW => size.x;

	public int SizeNS => size.y;

	// Pour aller d'une case à sa voisine, on ajoute ces valeurs à l'index
	public int StepN => size.x;

	public int StepE => 1;

	public int StepS => -size.x;

	public int StepW => -1;

	public Maze (Vector2Int size)
	{
		this.size = size;
		cells = new MazeFlags[size.x * size.y];
	}

	public MazeFlags Set (int index, MazeFlags mask) =>
		cells[index] = cells[index].With(mask);

	public MazeFlags Unset (int index, MazeFlags mask) =>
		cells[index] = cells[index].Without(mask);

	public Vector2Int IndexToCoordinates (int index)
	{
		Vector2Int coordinates = default;
		coordinates.y = index / size.x;
		coordinates.x = index - size.x * coordinates.y;
		return coordinates;
	}

	public int CoordinatesToIndex (Vector2Int coordinates) =>
		coordinates.y * size.x + coordinates.x;
}
