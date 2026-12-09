public interface IGameMediator
{
	Player JoinPlayer(string name, ITankFactory factory, int? team = null);
	bool StartGame(int playerId);
	bool SetPlayerReady(int playerId, bool ready);
	bool SetGameMode(int playerId, string gameMode);
}