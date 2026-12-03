public sealed class ProjectileContext
{
	public Projectile Projectile { get; }
	public GameSession Game { get; }
	public double DeltaSeconds { get; }

	public bool ShouldRemove { get; private set; }

	public ProjectileContext(
		Projectile projectile,
		GameSession game,
		double deltaSeconds)
	{
		Projectile = projectile;
		Game = game;
		DeltaSeconds = deltaSeconds;
	}

	public void Remove()
	{
		ShouldRemove = true;
	}
}