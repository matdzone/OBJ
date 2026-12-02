public class HealingZone
{
	private const double Interval = 1.0;
	private readonly HealingZoneVisitor _visitor;
	private double _timer;
	private readonly double CenterX;
	private readonly double CenterY;

	public HealingZone(Maze maze)
	{
		CenterX = maze.Width / 4.0;
		CenterY = maze.Height / 4.0;
		_visitor = new HealingZoneVisitor(CenterX, CenterY);
	}

	public void Update(double deltaSeconds, IEnumerable<Player> players)
	{
		_timer += deltaSeconds;
		if (_timer < Interval) return;

		_timer -= Interval;

		foreach (Player player in players.ToList())
			player.Tank.Accept(_visitor);
	}
}