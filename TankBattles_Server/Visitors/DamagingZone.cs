public class DamagingZone
{
	private const double Interval = 1.0;
	private readonly DamagingZoneVisitor _visitor;
	private double _timer;

	public double CenterX { get; }
	public double CenterY { get; }

	public DamagingZone(Maze maze)
	{
		CenterX = maze.Width * 3 / 4.0;
		CenterY = maze.Height * 3 / 4.0;
		_visitor = new DamagingZoneVisitor(CenterX, CenterY);
	}

	public void Update(double deltaSeconds, IEnumerable<Player> players, IEnumerable<Projectile> projectiles)
	{
		// Projectiles are slowed on every tick.
		foreach (Projectile projectile in projectiles.ToList())
			projectile.Accept(_visitor);

		// Tanks are damaged once per interval.
		_timer += deltaSeconds;
		if (_timer < Interval) return;

		_timer -= Interval;

		foreach (Player player in players.ToList())
			player.Tank.Accept(_visitor);
	}
}