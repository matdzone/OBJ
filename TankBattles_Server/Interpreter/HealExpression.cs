
public sealed class HealExpression : PlayerExpression
{
    private readonly int _amount;

    public HealExpression(int playerId, int amount)
        : base(playerId)
    {
        _amount = amount;
    }

    protected override bool Validate(
        Player player, InterpreterContext context)
    {
        if (_amount <= 0)
        {
            Console.WriteLine("Heal amount must be positive.");
            return false;
        }

        return true;
    }

    protected override void Execute(
        Player player, InterpreterContext context)
    {
        player.Tank.Heal(_amount);

        Console.WriteLine(
            $"Player {_playerId} health: " +
            $"{player.Tank.Health}/{player.Tank.MaxHealth}"
        );
    }
}
