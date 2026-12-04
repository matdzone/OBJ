
public abstract class PlayerExpression : IExpression
{
    protected readonly int _playerId;

    protected PlayerExpression(int playerId)
    {
        _playerId = playerId;
    }

    public void Interpret(InterpreterContext context)
    {
        Player? player = context.Game.GetPlayer(_playerId);

        if (player == null)
        {
            Console.WriteLine("Player not found.");
            return;
        }

        if (!player.Tank.IsAlive)
        {
            Console.WriteLine("Player is dead.");
            return;
        }

        if (!Validate(player, context))
            return;

        Execute(player, context);
    }

    protected virtual bool Validate(
        Player player, InterpreterContext context)
    {
        return true;
    }

    protected abstract void Execute(
        Player player, InterpreterContext context);
}
