public sealed class MoveProjectileHandler : ProjectileHandler
{
	public override void Handle(ProjectileContext context)
	{
		context.Projectile.Move(context.DeltaSeconds);

		base.Handle(context);
	}
}