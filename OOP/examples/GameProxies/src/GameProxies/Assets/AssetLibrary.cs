namespace GameProxies.Assets;

/// <summary>
/// ЭТАП 0. Библиотека грузит ВСЕ ресурсы при создании — независимо от того,
/// понадобятся ли они в этой сессии.
///
/// Задание этапа 0: запустить, записать время запуска и объём памяти,
/// посчитать долю ресурсов, которые в сценарии так и не понадобились.
/// </summary>
public sealed class AssetLibrary
{
    private readonly Dictionary<string, Texture> _textures = new();

    /// <summary>Каталог: имя и размер известны ЗАРАНЕЕ, из заголовка пакета.</summary>
    public static readonly (string Name, Size Size)[] Catalog =
    [
        ("hero",       new Size(256, 256)),
        ("crypt-wall", new Size(512, 512)),
        ("crypt-floor",new Size(512, 512)),
        ("skeleton",   new Size(128, 128)),
        ("ghoul",      new Size(128, 128)),
        ("ui-atlas",   new Size(1024, 1024)),
        ("boss",       new Size(1024, 1024)),
        ("ending",     new Size(2048, 1024))
    ];

    public AssetLibrary()
    {
        foreach (var (name, size) in Catalog)
            _textures[name] = new Texture(name, size);      // грузим всё и сразу
    }

    public ITexture Get(string name) => _textures[name];

    public long BytesInMemory => _textures.Values.Sum(t => (long)t.BytesInMemory);
}
