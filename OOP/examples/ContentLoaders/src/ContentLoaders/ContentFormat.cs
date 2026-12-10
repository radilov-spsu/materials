namespace ContentLoaders;

using ContentLoaders.Model;

/// <summary>
/// Разбор формата. Общая часть, которую все три загрузчика уже используют;
/// дублирование сидит не здесь, а в порядке вызовов.
///
/// Формат: "v=3;len=12;sum=ab12|тело"
/// </summary>
public static class ContentFormat
{
    public static Header ParseHeader(string text)
    {
        var bar = text.IndexOf('|');
        if (bar < 0) throw new FormatException("нет разделителя заголовка и тела");

        var head = text[..bar];
        var parts = head.Split(';', StringSplitOptions.RemoveEmptyEntries);

        int version = 0, len = 0;
        string sum = "";

        foreach (var part in parts)
        {
            var eq = part.IndexOf('=');
            if (eq < 0) continue;
            var key = part[..eq].Trim();
            var value = part[(eq + 1)..].Trim();

            switch (key)
            {
                case "v": version = int.Parse(value); break;
                case "len": len = int.Parse(value); break;
                case "sum": sum = value; break;
            }
        }

        return new Header(version, len, sum);
    }

    public static string ReadBody(string text)
    {
        var bar = text.IndexOf('|');
        if (bar < 0) throw new FormatException("нет разделителя заголовка и тела");
        return text[(bar + 1)..];
    }

    /// <summary>Нарочито простая «контрольная сумма»: длина плюс сумма кодов по модулю.</summary>
    public static string Checksum(string body)
    {
        var acc = body.Length;
        foreach (var c in body) acc = (acc * 31 + c) % 65521;
        return acc.ToString("x4");
    }

    /// <summary>Собрать корректную строку для тестов и демонстраций.</summary>
    public static string Pack(int version, string body) =>
        $"v={version};len={body.Length};sum={Checksum(body)}|{body}";
}
