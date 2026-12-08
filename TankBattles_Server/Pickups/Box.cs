public abstract class Box : IPlayerMoveObserver
{
    public Position Position { get; }
    public abstract string Kind { get; }

    protected Box(int x, int y)
    {
        Position = new Position(x, y);
    }

    public void OnPlayerMoved(Player player)
    {
        if (player.X == Position.X && player.Y == Position.Y)
            Collect(player);
    }

    public void Collect(Player player)
    {
        if (!player.Tank.IsAlive)
            return;

        GameSession game = GameManager.Instance.GameSession;

        ITankUnit target = game.PowerUpTarget(player);

        if (!CanApplyTo(target))
            return;

        if (!game.RemoveBox(this))
            return;

        Apply(target);
    }

    private bool CanApplyTo(ITankUnit unit) => unit switch
    {
        Squad squad => squad.Members.OfType<Tank>()
                           .Any(t => t.IsAlive && CanApply(t)),
        Tank tank => tank.IsAlive && CanApply(tank),
        _ => false
    };

    protected abstract bool CanApply(Tank tank);
    protected abstract void Apply(ITankUnit unit);
}