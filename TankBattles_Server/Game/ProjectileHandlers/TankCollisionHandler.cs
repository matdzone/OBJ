public sealed class TankCollisionHandler : ProjectileHandler
{
	public override void Handle(ProjectileContext context)
	{
		bool hit = context.Game.TryHit(context.Projectile);

		if (hit && !context.Projectile.IsPiercing)
		{
			context.Remove();
			return;
		}

		base.Handle(context);
	}
}