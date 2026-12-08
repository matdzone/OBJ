public sealed class HealthBox : Box
{
	public const int HealAmount = 50;

	public override string Kind => "Health";

	public HealthBox(int x, int y)
		: base(x, y)
	{
	}

	protected override bool CanApply(Tank tank)
	{
		return tank.Health < tank.MaxHealth;
	}

	protected override void Apply(ITankUnit tank)
	{
		tank.Heal(HealAmount);
	}
}
