public abstract class ProjectileHandler : IProjectileHandler
{
	private IProjectileHandler? next;

	public IProjectileHandler SetNext(IProjectileHandler handler)
	{
		next = handler;
		return handler;
	}

	public virtual void Handle(ProjectileContext context)
	{
		if (!context.ShouldRemove)
			next?.Handle(context);
	}
}