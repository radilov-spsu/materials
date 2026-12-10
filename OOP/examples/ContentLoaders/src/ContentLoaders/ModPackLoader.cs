using System.Diagnostics;
using ContentLoaders.Model;

namespace ContentLoaders;

/// <summary>
/// ЭТАП 0. Загрузчик мод-пакета. Тоже скопирован — и при копировании потерялся шаг.
///
/// Задание этапа 0: какой шаг забыли и что из этого следует?
/// Подсказка: у FakeSource есть свойство IsClosed, посмотрите на него после загрузки.
/// </summary>
public sealed class ModPackLoader
{
    public const int SupportedVersion = 5;

    public StageLog Log { get; } = new();

    /// <summary>Последний открытый источник. Оставлен, чтобы было видно, что с ним стало.</summary>
    public FakeSource? LastSource { get; private set; }

    public LoadResult Load(string raw)
    {
        var sw = Stopwatch.StartNew();
        var source = new FakeSource(raw);
        LastSource = source;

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
        var mods = body.Split(';', StringSplitOptions.RemoveEmptyEntries)
                       .Select(x => "mod:" + x.Trim())
                       .ToArray();

        Log.Add("зарегистрировать мод-пакет");   // шаг, которого нет у остальных

        Log.Add("сообщить о завершении");
        return new LoadResult(true, mods, "мод-пакет загружен", sw.ElapsedMilliseconds);
    }
}
