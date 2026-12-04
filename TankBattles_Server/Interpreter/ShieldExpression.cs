
public sealed class ShieldExpression : PlayerExpression
{
    public ShieldExpression(int playerId)
        : base(playerId)
    {
    }

    protected override bool Validate(
        Player player, InterpreterContext context)
    {
        if (player.Tank.Shield > 0)
        {
            Console.WriteLine("Player already has a shield.");
            return false;
        }

        return true;
    }

    protected override void Execute(
        Player player, InterpreterContext context)
    {
        player.Tank.AddShield(ShieldBox.ShieldAmount);

        Console.WriteLine(
            $"Player {_playerId} shield: {player.Tank.Shield}"
        );
    }
}
