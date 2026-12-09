using System.Diagnostics;

public static class ProxyBenchmark
{
	private const int TextureCount = 40;
	private const int UsedTextures = 4;
	private const int RepeatedRequests = 10_000;

	public static void Run()
	{
		string directory = TextureLibrary.DefaultDirectory;
		string path = Path.Combine(directory, "bricks.png");
		long fileSize = new FileInfo(path).Length;

		Console.WriteLine("=== Proxy greitaveikos ir atminties matavimas ===");
		Console.WriteLine($"Tekstura: {path} ({fileSize / 1024.0:F0} KB)");
		Console.WriteLine($"Teksturu skaicius: {TextureCount}, is ju naudojama: {UsedTextures}");
		Console.WriteLine();

		Measure("Be proxy (HeavyTexture)", () => new HeavyTexture(path), directory, quiet: true);

		Console.WriteLine($"{"Realizacija",-28}{"Paleidimas, ms",16}{"Atmintis, MiB",15}{"4 teksturos, ms",17}{"Atmintis po, MiB",18}{"1 kreipinys, ns",17}");

		Measure("Be proxy (HeavyTexture)", () => new HeavyTexture(path), directory);
		Measure("LazyTextureProxy", () => new LazyTextureProxy(path), directory);
		Measure("ProtectedTextureProxy", () => new ProtectedTextureProxy(path, directory, TextureLibrary.DefaultMaxBytes), directory);
		Measure("LoggingTextureProxy", () => new LoggingTextureProxy(path, _ => { }), directory);
	}

	private static void Measure(string label, Func<ITexture> create, string directory, bool quiet = false)
	{
		long before = CollectAndMeasure();
		Stopwatch timer = Stopwatch.StartNew();

		List<ITexture> textures = new(TextureCount);

		for (int i = 0; i < TextureCount; i++)
			textures.Add(create());

		timer.Stop();
		double startupMs = timer.Elapsed.TotalMilliseconds;
		long afterStartup = CollectAndMeasure();

		timer.Restart();

		for (int i = 0; i < UsedTextures; i++)
			textures[i].GetData();

		timer.Stop();
		double firstUseMs = timer.Elapsed.TotalMilliseconds;
		long afterUse = CollectAndMeasure();

		timer.Restart();

		for (int i = 0; i < RepeatedRequests; i++)
			textures[i % UsedTextures].GetData();

		timer.Stop();
		double perRequestNs = timer.Elapsed.TotalMilliseconds * 1_000_000 / RepeatedRequests;

		GC.KeepAlive(textures);

		if (quiet)
			return;

		Console.WriteLine(
			$"{label,-28}{startupMs,16:F2}{ToMiB(afterStartup - before),15:F2}" +
			$"{firstUseMs,17:F2}{ToMiB(afterUse - before),18:F2}{perRequestNs,17:F0}");
	}

	private static long CollectAndMeasure()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();

		return GC.GetTotalMemory(true);
	}

	private static double ToMiB(long bytes)
	{
		return bytes / 1024.0 / 1024.0;
	}
}
