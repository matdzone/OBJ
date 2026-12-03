public sealed class WallCollisionHandler : ProjectileHandler
{
	public override void Handle(ProjectileContext context)
	{
		Projectile projectile = context.Projectile;

		if (!context.Game.Maze.CanMoveTo(
			projectile.TileX,
			projectile.TileY))
		{
			context.Remove();
			return;
		}

		base.Handle(context);
	}
}