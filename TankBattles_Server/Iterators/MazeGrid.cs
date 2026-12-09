using System.Collections;

public class MazeGrid : IEnumerable<Position>
{
	private readonly bool[,] _walkable;

	public int Width { get; }
	public int Height { get; }

	public MazeGrid(Maze maze)
	{
		Width = maze.Width;
		Height = maze.Height;
		_walkable = new bool[Width, Height];

		for (int x = 0; x < Width; x++)
			for (int y = 0; y < Height; y++)
				_walkable[x, y] = maze.CanMoveTo(x, y);
	}

	public bool IsWalkable(int x, int y)
	{
		return x >= 0 && x < Width && y >= 0 && y < Height && _walkable[x, y];
	}

	public IEnumerator<Position> GetEnumerator()
	{
		return new GridIterator(_walkable);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
