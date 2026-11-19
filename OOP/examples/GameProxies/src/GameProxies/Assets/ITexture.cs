namespace GameProxies.Assets;

public readonly record struct Size(int Width, int Height);

/// <summary>
/// Интерфейс ресурса. Обратите внимание: GetSize() — дешёвый вопрос,
/// на него заместитель сможет ответить САМ, не загружая файл.
/// </summary>
public interface ITexture
{
    string Name { get; }
    Size GetSize();
    void Draw(int x, int y);
}
