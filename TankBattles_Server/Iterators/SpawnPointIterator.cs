using System.Collections;

public class SpawnPointIterator : IEnumerator<Position>
{
	private readonly Position[] _points;
	private int _index = -1;

	public SpawnPointIterator(Position[] points)
	{
		_points = points;
	}

	public Position Current => _points[_index];

	object IEnumerator.Current => Current;

	public bool MoveNext()
	{
		return ++_index < _points.Length;
	}

	public void Reset()
	{
		_index = -1;
	}

	public void Dispose()
	{
	}
}
