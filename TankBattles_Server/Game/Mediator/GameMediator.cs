public sealed class GameMediator : IGameMediator
{
	private readonly GameSession game;
	private readonly Lobby lobby;

	public GameMediator(GameSession game, Lobby lobby)
	{
		this.game = game;
		this.lobby = lobby;
	}

	public Player JoinPlayer(string name, ITankFactory factory, int? team = null)
	{
		Player player = game.AddPlayer(name, factory);

		lobby.AddPlayer(player);
		lobby.AssignTeam(player, team);

		return player;
	}

	public bool StartGame(int playerId)
	{
		bool started = lobby.StartGame(playerId);

		if (started)
		{
			game.BuildTeams(lobby.Players);
			game.ResetTanksToCheckpoints();
		}

		return started;
	}

	public bool SetPlayerReady(int playerId, bool ready)
	{
		Player? player = game.GetPlayer(playerId);

		if (player == null)
			return false;

		player.SetReady(ready);

		return true;
	}

	public bool SetGameMode(int playerId, string gameMode)
	{
		if (lobby.HostId != playerId || lobby.IsStarted)
			return false;

		string[] allowed = { "Deathmatch", "Practice", Lobby.TeamMode };

		if (!allowed.Contains(gameMode))
			return false;

		lobby.SetGameMode(gameMode);
		lobby.ReassignTeams();

		return true;
	}
}