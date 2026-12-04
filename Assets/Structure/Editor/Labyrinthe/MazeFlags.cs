// Adapté du tutoriel « Maze 2 » de Catlike Coding (Jasper Flick)
// https://catlikecoding.com/unity/tutorials/prototypes/maze-2/
// Code d'origine sous licence MIT No Attribution (MIT-0), Copyright 2023 Jasper Flick.
//
// Ce qu'on a changé : on garde seulement les 4 passages droits (N, E, S, O),
// on n'a pas besoin des diagonales du tutoriel.

/// <summary>
/// Les passages ouverts d'une case du labyrinthe, codés sur 4 bits.
/// Une case peut avoir plusieurs passages en même temps (ex. Nord + Est).
/// </summary>
[System.Flags]
public enum MazeFlags
{
	Empty = 0,

	PassageN = 0b0001,
	PassageE = 0b0010,
	PassageS = 0b0100,
	PassageW = 0b1000,

	PassagesStraight = 0b1111
}

public static class MazeFlagsExtensions
{
	public static bool Has (this MazeFlags flags, MazeFlags mask) =>
		(flags & mask) == mask;

	public static bool HasAny (this MazeFlags flags, MazeFlags mask) =>
		(flags & mask) != 0;

	public static bool HasNot (this MazeFlags flags, MazeFlags mask) =>
		(flags & mask) != mask;

	// Vrai si la case n'a qu'un seul passage : c'est un cul-de-sac
	public static bool HasExactlyOne (this MazeFlags flags) =>
		flags != 0 && (flags & (flags - 1)) == 0;

	public static MazeFlags With (this MazeFlags flags, MazeFlags mask) =>
		flags | mask;

	public static MazeFlags Without (this MazeFlags flags, MazeFlags mask) =>
		flags & ~mask;
}
