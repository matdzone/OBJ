public class TankCheckpoints
{
	private const int MaxPerPlayer = 5;

	private readonly Dictionary<int, List<ITankMemento>> _history = new();
	private readonly object _lock = new();

	public void Save(Player player, string label)
	{
		ITankMemento checkpoint = player.Tank.CreateMemento(label);

		lock (_lock)
		{
			if (!_history.TryGetValue(player.ID, out List<ITankMemento>? checkpoints))
			{
				checkpoints = new List<ITankMemento>();
				_history[player.ID] = checkpoints;
			}

			checkpoints.Add(checkpoint);

			if (checkpoints.Count > MaxPerPlayer)
				checkpoints.RemoveAt(0);
		}
	}

	public ITankMemento? Latest(int playerId)
	{
		lock (_lock)
			return _history.TryGetValue(playerId, out List<ITankMemento>? checkpoints) && checkpoints.Count > 0
				? checkpoints[^1]
				: null;
	}

	public IReadOnlyList<ITankMemento> History(int playerId)
	{
		lock (_lock)
			return _history.TryGetValue(playerId, out List<ITankMemento>? checkpoints)
				? checkpoints.ToList()
				: new List<ITankMemento>();
	}
}
