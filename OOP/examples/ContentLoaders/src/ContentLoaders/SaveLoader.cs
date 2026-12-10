using System.Diagnostics;
using ContentLoaders.Model;

namespace ContentLoaders;

/// <summary>
/// ЭТАП 0. Загрузчик сохранения. Скопирован с LevelLoader и поправлен руками —
/// в процессе порядок двух шагов разъехался.
///
/// Задание этапа 0: найдите расхождение в порядке и объясните, к чему оно приводит
/// на файле с неподдерживаемой версией.
/// </summary>
public sealed class SaveLoader
{
    public const int SupportedVersion = 2;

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

            Log.Add("прочитать тело");
            var body = ContentFormat.ReadBody(text);

            Log.Add("собрать объекты");
            var slots = body.Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => "slot:" + x.Trim())
                            .ToArray();

            Log.Add("проверить версию");
            if (header.Version > SupportedVersion)
                return LoadResult.Fail($"версия {header.Version} не поддерживается");

            Log.Add("проверить контрольную сумму");
            if (ContentFormat.Checksum(body) != header.Checksum)
                return LoadResult.Fail("контрольная сумма не сошлась");

            Log.Add("сообщить о завершении");
            return new LoadResult(true, slots, "сохранение загружено", sw.ElapsedMilliseconds);
        }
        finally
        {
            Log.Add("закрыть источник");
            source.Dispose();
        }
    }
}
