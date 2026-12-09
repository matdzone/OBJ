public class TextureLibrary
{
	public const string DefaultDirectory = "wwwroot/texture";
	public const long DefaultMaxBytes = 2 * 1024 * 1024;

	private static TextureLibrary? _default;
	private static readonly object DefaultLock = new();

	private readonly Dictionary<string, ITexture> _textures = new(StringComparer.OrdinalIgnoreCase);
	private readonly object _lock = new();

	public TextureProxyMode Mode { get; }
	public string Directory { get; }
	public long MaxBytes { get; }

	public TextureLibrary(TextureProxyMode mode, string directory = DefaultDirectory, long maxBytes = DefaultMaxBytes)
	{
		Mode = mode;
		Directory = directory;
		MaxBytes = maxBytes;
	}

	public static TextureLibrary Default
	{
		get
		{
			lock (DefaultLock)
				return _default ??= new TextureLibrary(TextureProxyMode.Lazy);
		}
	}

	public static void Configure(TextureProxyMode mode, long maxBytes = DefaultMaxBytes)
	{
		lock (DefaultLock)
			_default = new TextureLibrary(mode, DefaultDirectory, maxBytes);
	}

	public ITexture Get(string name)
	{
		string fileName = Path.GetFileName(name);

		lock (_lock)
		{
			if (!_textures.TryGetValue(fileName, out ITexture? texture))
			{
				texture = Create(Path.Combine(Directory, fileName));
				_textures[fileName] = texture;
			}

			return texture;
		}
	}

	private ITexture Create(string path)
	{
		return Mode switch
		{
			TextureProxyMode.Lazy => new LazyTextureProxy(path),
			TextureProxyMode.Protected => new ProtectedTextureProxy(path, Directory, MaxBytes),
			TextureProxyMode.Logging => new LoggingTextureProxy(path),
			_ => new HeavyTexture(path)
		};
	}
}
