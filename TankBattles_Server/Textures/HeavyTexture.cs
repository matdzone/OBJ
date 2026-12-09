public class HeavyTexture : ITexture
{
	private readonly byte[] _data;

	public string Name { get; }

	public HeavyTexture(string path)
	{
		Name = Path.GetFileName(path);
		_data = File.ReadAllBytes(path);
	}

	public byte[] GetData()
	{
		return _data;
	}
}
