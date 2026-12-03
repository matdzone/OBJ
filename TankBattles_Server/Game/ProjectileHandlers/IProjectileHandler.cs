public interface IProjectileHandler
{
	IProjectileHandler SetNext(IProjectileHandler handler);
	void Handle(ProjectileContext context);
}