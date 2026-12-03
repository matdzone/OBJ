public sealed class ExpiredProjectileHandler : ProjectileHandler
{
	public override void Handle(ProjectileContext context)
	{
		if (context.Projectile.IsExpired)
		{
			context.Remove();
			return;
		}

		base.Handle(context);
	}
}