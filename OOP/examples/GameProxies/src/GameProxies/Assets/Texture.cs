namespace GameProxies.Assets;

/// <summary>
/// Настоящая текстура: при создании «читает файл» — долго и в память.
/// </summary>
public sealed class Texture : ITexture
{
    /// <summary>Сколько раз за процесс реально читали диск. По нему проверяется ленивость.</summary>
    public static int LoadCount { get; private set; }

    public static void ResetCounters() => LoadCount = 0;

    private readonly byte[] _pixels;

    public Texture(string name, Size size)
    {
        Name = name;
        Size = size;

        Thread.Sleep(40);                                   // имитация чтения с диска
        _pixels = new byte[size.Width * size.Height * 4];   // имитация памяти
        LoadCount++;
    }

    public string Name { get; }
    public Size Size { get; }
    public int BytesInMemory => _pixels.Length;

    public Size GetSize() => Size;

    public void Draw(int x, int y) => System.Console.WriteLine($"  рисую «{Name}» в ({x},{y})");
}
