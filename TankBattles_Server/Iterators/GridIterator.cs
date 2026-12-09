using System.Collections;

public class GridIterator : IEnumerator<Position>
{
	private readonly bool[,] _cells;
	private int _index = -1;

	public GridIterator(bool[,] cells)
	{
		_cells = cells;
	}

	public Position Current { get; private set; } = null!;

	object IEnumerator.Current => Current;

	public bool MoveNext()
	{
		int width = _cells.GetLength(0);
		int height = _cells.GetLength(1);

		while (++_index < width * height)
		{
			int x = _index % width;
			int y = _index / width;

			if (_cells[x, y])
			{
				Current = new Position(x, y);
				return true;
			}
		}

		return false;
	}

	public void Reset()
	{
		_index = -1;
	}

	public void Dispose()
	{
	}
}
