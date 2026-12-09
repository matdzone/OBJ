using System.Collections;

public class PlayerRegistry : IEnumerable<Player>
{
	private readonly Dictionary<int, Player> _players = new();
	private readonly object _lock = new();

	public int Count
	{
		get
		{
			lock (_lock)
				return _players.Count;
		}
	}

	public void Add(Player player)
	{
		lock (_lock)
			_players[player.ID] = player;
	}

	public Player? Find(int id)
	{
		lock (_lock)
			return _players.TryGetValue(id, out Player? player) ? player : null;
	}

	public IEnumerator<Player> GetEnumerator()
	{
		lock (_lock)
			return new PlayerIterator(_players);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
