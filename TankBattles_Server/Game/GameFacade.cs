public class GameFacade
{
    private readonly IGameMediator mediator;

    public GameFacade(IGameMediator mediator)
    {
        this.mediator = mediator;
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

        return mediator.JoinPlayer(name, factory, team);
    }

    public bool StartGame(int playerId)
    {
        return mediator.StartGame(playerId);
    }

    public bool SetPlayerReady(int playerId, bool ready)
    {
        return mediator.SetPlayerReady(playerId, ready);
    }

    public bool SetGameMode(int playerId, string gameMode)
    {
        return mediator.SetGameMode(playerId, gameMode);
    }
}