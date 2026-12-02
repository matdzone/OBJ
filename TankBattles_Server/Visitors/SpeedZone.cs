public class SpeedZone
{
	private readonly SpeedZoneVisitor _visitor;

	public double CenterX { get; }
	public double CenterY { get; }

	public SpeedZone(Maze maze)
	{
		CenterX = maze.Width / 2.0;
		CenterY = maze.Height / 2.0;
		_visitor = new SpeedZoneVisitor(CenterX, CenterY);
	}

	public void Update(IEnumerable<Player> players, IEnumerable<Projectile> projectiles)
	{
		foreach (Player player in players.ToList())
			player.Tank.Accept(_visitor);

		foreach (Projectile projectile in projectiles.ToList())
			projectile.Accept(_visitor);
	}
}