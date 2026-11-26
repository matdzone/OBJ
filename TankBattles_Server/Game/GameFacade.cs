public class GameFacade
{
    private readonly GameSession game;
    private readonly Lobby lobby;

    public GameFacade()
    {
        GameManager manager = GameManager.Instance;

        game = manager.GameSession;
        lobby = manager.Lobby;
    }


    public Player JoinGame(string name, string tankType, int? team = null)
    {
        ITankFactory factory;

        if (tankType == "light")
        {
            factory = new LightTankFactory();
        }
        // else if (tankType == "medium")
        // {
        //     factory = new MediumTankFactory();
        // }
        else
        {
            factory = new HeavyTankFactory();
        }

        Player player = game.AddPlayer(name, factory);

        lobby.AddPlayer(player);
        lobby.AssignTeam(player, team);

        return player;
    }
    public bool StartGame(int playerId)
    {
        bool started = lobby.StartGame(playerId);

        if (started)
            game.BuildTeams(lobby.Players);   // groups players by TeamId into Squads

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