namespace GameProxies.Services;

/// <summary>
/// Канал связи с задержкой и сбоями. Частота сбоев задаётся в конструкторе,
/// чтобы тесты были воспроизводимыми: failEvery = 2 — падает каждый второй вызов.
/// </summary>
public sealed class Channel
{
    private readonly int _latencyMs;
    private readonly int _failEvery;
    private int _calls;

    public Channel(int latencyMs = 50, int failEvery = 0)
    {
        _latencyMs = latencyMs;
        _failEvery = failEvery;
    }

    public int Calls => _calls;

    /// <summary>Передаёт «запрос» на ту сторону. Бросает IOException при сбое канала.</summary>
    public T Send<T>(Func<T> remoteCall, CancellationToken ct = default)
    {
        _calls++;
        ct.ThrowIfCancellationRequested();
        Thread.Sleep(_latencyMs);
        ct.ThrowIfCancellationRequested();

        if (_failEvery > 0 && _calls % _failEvery == 0)
            throw new IOException("Канал недоступен");

        return remoteCall();
    }
}
