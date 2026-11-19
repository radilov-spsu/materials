using System.IO.Compression;
using StorageDecorators.Domain;

namespace StorageDecorators;

/// <summary>
/// ЭТАП 0. Все необязательные возможности — булевыми флагами в конструкторе,
/// и ветвление в каждом методе.
///
/// Задание этапа 0 — НЕ переписывать сразу, а сначала разобрать:
///   1) при N возможностях сколько получается комбинаций поведения? Формула и число для N = 5;
///   2) сколько раз дублируются проверки флагов по методам;
///   3) во что превратится флаг, когда понадобятся ДВА разных шифрования;
///   4) главный вопрос: как выразить флагами ПОРЯДОК — сжать до шифрования
///      в одной сборке и после в другой?
/// </summary>
public sealed class FlaggedStorage : IStorage
{
    private readonly IStorage _inner;
    private readonly bool _compress;
    private readonly bool _encrypt;
    private readonly bool _log;
    private readonly bool _retry;
    private readonly byte _key;

    public FlaggedStorage(IStorage inner, bool compress = false, bool encrypt = false,
                          bool log = false, bool retry = false, byte key = 0x5A)
    {
        _inner = inner;
        _compress = compress;
        _encrypt = encrypt;
        _log = log;
        _retry = retry;
        _key = key;
    }

    public void Save(string key, byte[] data)
    {
        if (_log) Console.WriteLine($"[log] сохранение «{key}», {data.Length} байт");

        if (_compress) data = Compress(data);
        if (_encrypt) data = Xor(data, _key);

        if (_retry)
        {
            for (var attempt = 1; ; attempt++)
            {
                try { _inner.Save(key, data); return; }
                catch (IOException) when (attempt < 3) { if (_log) Console.WriteLine("[log] повтор"); }
            }
        }

        _inner.Save(key, data);
    }

    public byte[] Load(string key)
    {
        if (_log) Console.WriteLine($"[log] загрузка «{key}»");

        var data = _inner.Load(key);

        if (_encrypt) data = Xor(data, _key);
        if (_compress) data = Decompress(data);

        return data;
    }

    public IReadOnlyList<string> Keys() => _inner.Keys();

    // ── вспомогательное: пригодится и после рефакторинга ──────────────────

    public static byte[] Compress(byte[] data)
    {
        using var output = new MemoryStream();
        using (var gzip = new GZipStream(output, CompressionLevel.Optimal, leaveOpen: true))
            gzip.Write(data, 0, data.Length);
        return output.ToArray();
    }

    public static byte[] Decompress(byte[] data)
    {
        using var input = new MemoryStream(data);
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        gzip.CopyTo(output);
        return output.ToArray();
    }

    /// <summary>Игрушечное «шифрование». В отчёте обязательно отметьте, что это не криптография.</summary>
    public static byte[] Xor(byte[] data, byte key)
    {
        var result = new byte[data.Length];
        for (var i = 0; i < data.Length; i++) result[i] = (byte)(data[i] ^ key);
        return result;
    }
}
