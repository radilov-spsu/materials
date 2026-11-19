namespace StorageDecorators.Domain;

/// <summary>Базовый компонент: просто хранит байты. Ничего больше.</summary>
public sealed class MemoryStorage : IStorage
{
    private readonly Dictionary<string, byte[]> _data = new();

    /// <summary>Сколько байт реально лежит в хранилище — нужно для замеров этапа 2.</summary>
    public int TotalBytes => _data.Values.Sum(v => v.Length);

    public int SizeOf(string key) => _data.TryGetValue(key, out var v) ? v.Length : 0;

    public void Save(string key, byte[] data) => _data[key] = data;

    public byte[] Load(string key) =>
        _data.TryGetValue(key, out var data)
            ? data
            : throw new KeyNotFoundException($"Нет сохранения «{key}»");

    public IReadOnlyList<string> Keys() => _data.Keys.ToList();
}
