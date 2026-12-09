using System.Text.RegularExpressions;

public class ProtectedTextureProxy : ITexture
{
	private static readonly Regex AllowedName =
		new(@"^[a-z0-9_-]+\.png$", RegexOptions.IgnoreCase);

	private readonly string _path;
	private readonly string _textureDirectory;
	private readonly long _maxBytes;
	private readonly object _lock = new();
	private HeavyTexture? _realTexture;

	public string Name { get; }

	public ProtectedTextureProxy(string path, string textureDirectory, long maxBytes)
	{
		_path = path;
		_textureDirectory = textureDirectory;
		_maxBytes = maxBytes;
		Name = Path.GetFileName(path);
	}

	public byte[] GetData()
	{
		if (!AllowedName.IsMatch(Name))
			throw new UnauthorizedAccessException($"Texture name '{Name}' is not allowed.");

		lock (_lock)
		{
			if (_realTexture == null)
			{
				CheckFile();
				_realTexture = new HeavyTexture(_path);
			}
		}

		return _realTexture.GetData();
	}

	private void CheckFile()
	{
		string fullPath = Path.GetFullPath(_path);
		string directory = Path.GetFullPath(_textureDirectory) + Path.DirectorySeparatorChar;

		if (!fullPath.StartsWith(directory, StringComparison.OrdinalIgnoreCase))
			throw new UnauthorizedAccessException($"Texture '{Name}' is outside the texture folder.");

		FileInfo file = new(fullPath);

		if (!file.Exists)
			throw new FileNotFoundException($"Texture '{Name}' does not exist.", fullPath);

		if (file.Length > _maxBytes)
			throw new UnauthorizedAccessException(
				$"Texture '{Name}' is {file.Length} bytes, the limit is {_maxBytes} bytes.");
	}
}
