namespace ContentLoaders.Model;

public sealed record Header(int Version, int BodyLength, string Checksum);

public sealed record LoadResult(bool Ok, object? Payload, string Message, long ElapsedMs)
{
    public static LoadResult Fail(string message) => new(false, null, message, 0);
}

/// <summary>
/// Журнал стадий. Тесты сравнивают последовательность стадий у разных
/// загрузчиков — это надёжнее, чем проверять результат.
/// </summary>
public sealed class StageLog
{
    private readonly List<string> _stages = new();

    public IReadOnlyList<string> Stages => _stages;

    public void Add(string stage) => _stages.Add(stage);

    public void Clear() => _stages.Clear();

    public override string ToString() => string.Join(" → ", _stages);
}

/// <summary>Источник данных. В заготовке — просто строка в памяти.</summary>
public sealed class FakeSource : IDisposable
{
    private readonly string _text;
    public bool IsClosed { get; private set; }

    public FakeSource(string text) => _text = text;

    public string ReadAll()
    {
        if (IsClosed) throw new ObjectDisposedException(nameof(FakeSource));
        return _text;
    }

    public void Dispose() => IsClosed = true;
}
