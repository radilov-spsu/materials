using System.Diagnostics;
using ContentLoaders.Model;

namespace ContentLoaders;

/// <summary>
/// ЭТАП 0. Загрузчик уровня. Эталон: шаги идут в правильном порядке,
/// источник закрывается, версия проверяется до разбора тела.
///
/// Сравните этот метод с SaveLoader.Load и ModPackLoader.Load строка в строку.
/// </summary>
public sealed class LevelLoader
{
    public const int SupportedVersion = 3;

    public StageLog Log { get; } = new();

    public LoadResult Load(string raw)
    {
        var sw = Stopwatch.StartNew();
        var source = new FakeSource(raw);
        try
        {
            Log.Add("открыть источник");
            var text = source.ReadAll();

            Log.Add("разобрать заголовок");
            var header = ContentFormat.ParseHeader(text);

            Log.Add("проверить версию");
            if (header.Version > SupportedVersion)
                return LoadResult.Fail($"версия {header.Version} не поддерживается");

            Log.Add("прочитать тело");
            var body = ContentFormat.ReadBody(text);

            Log.Add("проверить контрольную сумму");
            if (ContentFormat.Checksum(body) != header.Checksum)
                return LoadResult.Fail("контрольная сумма не сошлась");

            Log.Add("собрать объекты");
            var payload = body.Split(';', StringSplitOptions.RemoveEmptyEntries)
                              .Select(x => "tile:" + x.Trim())
                              .ToArray();

            Log.Add("сообщить о завершении");
            return new LoadResult(true, payload, "уровень загружен", sw.ElapsedMilliseconds);
        }
        finally
        {
            Log.Add("закрыть источник");
            source.Dispose();
        }
    }
}
