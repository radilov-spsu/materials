using System.Text;

namespace StorageDecorators.Domain;

/// <summary>Генератор хорошо сжимаемого текстового сохранения — для замеров этапа 2.</summary>
public static class Payload
{
    public static byte[] Generate(int approximateBytes)
    {
        var text = new StringBuilder();
        var line = 0;

        while (text.Length < approximateBytes)
            text.AppendLine($"slot={line % 16}; player=Аня; level={line % 40}; health=84; gold=1200; line={line++}");

        return Encoding.UTF8.GetBytes(text.ToString());
    }
}
