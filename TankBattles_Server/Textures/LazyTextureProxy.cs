public class LazyTextureProxy : ITexture
{
	private readonly Lazy<HeavyTexture> _realTexture;

	public string Name { get; }

	public bool IsLoaded => _realTexture.IsValueCreated;

	public LazyTextureProxy(string path)
	{
		Name = Path.GetFileName(path);
		_realTexture = new Lazy<HeavyTexture>(() => new HeavyTexture(path));
	}

	public byte[] GetData()
	{
		return _realTexture.Value.GetData();
	}
}
