
public sealed class KillExpression : PlayerExpression
{
    public KillExpression(int playerId)
        : base(playerId)
    {
    }

    protected override void Execute(
        Player player, InterpreterContext context)
    {
        int damage = player.Tank.Health + player.Tank.Shield;

        player.Tank.TakeDamage(damage);

        Console.WriteLine($"Player {_playerId} killed.");
    }
}
