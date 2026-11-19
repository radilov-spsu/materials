namespace StorageDecorators.Domain;

/// <summary>
/// Хранилище, которое падает первые N обращений, а потом работает.
/// Нужно для этапа 2: проверить декоратор повторов и порядок журнала.
/// </summary>
public sealed class FlakyStorage : IStorage
{
    private readonly IStorage _inner;
    private int _failuresLeft;

    public FlakyStorage(IStorage inner, int failures)
    {
        _inner = inner;
        _failuresLeft = failures;
    }

    public int Attempts { get; private set; }

    public void Save(string key, byte[] data)
    {
        Attempts++;
        if (_failuresLeft-- > 0) throw new IOException("Хранилище временно недоступно");
        _inner.Save(key, data);
    }

    public byte[] Load(string key)
    {
        Attempts++;
        if (_failuresLeft-- > 0) throw new IOException("Хранилище временно недоступно");
        return _inner.Load(key);
    }

    public IReadOnlyList<string> Keys() => _inner.Keys();
}
