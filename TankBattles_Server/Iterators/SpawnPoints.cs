using System.Collections;

public class SpawnPoints : IEnumerable<Position>
{
	private readonly Position[] _points;

	public SpawnPoints(MazeGrid grid)
	{
		int right = grid.Width - 3;
		int bottom = grid.Height - 3;

		Position[] corners =
		{
			new Position(2, 2),
			new Position(right, bottom),
			new Position(right, 2),
			new Position(2, bottom)
		};

		_points = corners.Where(p => grid.IsWalkable(p.X, p.Y)).ToArray();

		if (_points.Length == 0)
			_points = new[] { new Position(2, 2) };
	}

	public IEnumerator<Position> GetEnumerator()
	{
		return new SpawnPointIterator(_points);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
