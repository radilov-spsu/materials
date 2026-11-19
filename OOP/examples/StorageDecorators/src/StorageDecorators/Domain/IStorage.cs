namespace StorageDecorators.Domain;

/// <summary>
/// Контракт хранилища. Все декораторы реализуют ИМЕННО его и ничего к нему не добавляют.
/// </summary>
public interface IStorage
{
    void Save(string key, byte[] data);
    byte[] Load(string key);
    IReadOnlyList<string> Keys();
}
