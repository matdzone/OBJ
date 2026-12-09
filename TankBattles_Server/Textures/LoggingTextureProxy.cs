using System.Diagnostics;

public class LoggingTextureProxy : ITexture
{
	private readonly HeavyTexture _realTexture;
	private readonly Action<string> _log;
	private int _requestCount;

	public string Name => _realTexture.Name;

	public int RequestCount => _requestCount;

	public LoggingTextureProxy(string path, Action<string>? log = null)
	{
		_log = log ?? Console.WriteLine;

		Stopwatch load = Stopwatch.StartNew();
		_realTexture = new HeavyTexture(path);
		load.Stop();

		_log($"[Texture] {Name} loaded in {load.Elapsed.TotalMilliseconds:F2} ms");
	}

	public byte[] GetData()
	{
		int request = Interlocked.Increment(ref _requestCount);
		Stopwatch timer = Stopwatch.StartNew();

		byte[] data = _realTexture.GetData();

		timer.Stop();
		_log($"[Texture] {Name} request #{request}: {data.Length / 1024} KB in {timer.Elapsed.TotalMilliseconds:F4} ms");

		return data;
	}
}
