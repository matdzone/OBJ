public class DamagingZoneVisitor : IGameVisitor
{
	public const double Radius = 2.0;
	private const int DamageAmount = 5;
	private const double ProjectileSlowFactor = 0.5;

	private readonly double _centerX;
	private readonly double _centerY;

	public DamagingZoneVisitor(double centerX, double centerY)
	{
		_centerX = centerX;
		_centerY = centerY;
	}

	public void Visit(Tank tank)
	{
		if (Contains(tank.X, tank.Y))
			tank.TakeDamage(DamageAmount);
	}

	public void Visit(Projectile projectile)
	{
		if (Contains(projectile.X, projectile.Y))
			projectile.ModifySpeed(ProjectileSlowFactor);
	}

	public void Visit(Wall wall) { }

	private bool Contains(double x, double y)
	{
		double dx = x - _centerX;
		double dy = y - _centerY;

		return dx * dx + dy * dy <= Radius * Radius;
	}
}