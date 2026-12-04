
public sealed class TeleportExpression : PlayerExpression
{
    private readonly int _x;
    private readonly int _y;

    public TeleportExpression(int playerId, int x, int y)
        : base(playerId)
    {
        _x = x;
        _y = y;
    }

    protected override bool Validate(
        Player player, InterpreterContext context)
    {
        if (!context.Game.Maze.CanMoveTo(_x, _y))
        {
            Console.WriteLine("Invalid teleport position.");
            return false;
        }

        return true;
    }

    protected override void Execute(
        Player player, InterpreterContext context)
    {
        player.Tank.PlaceOnTile(_x, _y);

        Console.WriteLine(
            $"Player {_playerId} teleported to ({_x}, {_y})."
        );
    }
}
