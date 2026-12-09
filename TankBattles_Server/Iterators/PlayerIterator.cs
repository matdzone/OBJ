using System.Collections;

public class PlayerIterator : IEnumerator<Player>
{
	private readonly Player[] _snapshot;
	private int _index = -1;

	public PlayerIterator(Dictionary<int, Player> players)
	{
		_snapshot = players.Values.OrderBy(player => player.ID).ToArray();
	}

	public Player Current => _snapshot[_index];

	object IEnumerator.Current => Current;

	public bool MoveNext()
	{
		return ++_index < _snapshot.Length;
	}

	public void Reset()
	{
		_index = -1;
	}

	public void Dispose()
	{
	}
}
